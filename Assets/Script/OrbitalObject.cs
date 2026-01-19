using System;
using UnityEngine;
using Unity.Mathematics;

namespace SimpleSpaceFlight
{
    public abstract class OrbitalObject
    {
        /*
L = r_0^2 * θ_0'
C_2 = m * g / L^2
C_1 = √((1 / r_0 - C_2)^2 + (r_0')^2 / L^2)
b_1^2 = 1 / (C_2^2 - C_1^2)
b_2^2 = 1 / (C_1^2 - C_2^2)
a = C_2 * b_1^2
c = C_1 * b_1^2
r(θ) = 1 / (C_1 * cos(θ) + C_2)
r'(θ) = L * C_1 * sin(θ)j
2S(θ) = (b^2 > 0) ?
    atan2(r(θ) * sin(θ) / b_1, (r(θ) * cos(θ) + c) / a) * a * b_1 - r(θ) * sin(θ) * c :
    2 * C_2 * atanh((C_2 - C_1) * tan(θ / 2) * b_2) * b_2^3 + C_1 * sin(θ) * b_2^2 / (C_1 * cos(θ) + C_2)
T(θ) = 2S(θ) / L
https://www.geogebra.org/classic/dps4jpq9
        */
        private double time = 0;
        public double Energy { get; private set; } = 0;
        public double EccentricityMinusOne { get; private set; } = double.PositiveInfinity;
        public double3 ClosestPointDirection { get; private set; } = new double3(1,0,0);
        public double3 AngularMomentum { get; private set; } = new double3(0,0,0);
        public IOrbitingTarget OrbitingTarget { get; private set; }

        // public const double G = 6.67430e-11;
        public const double SQRT_2 = 1.4142135623730950488016887242097;

        private static readonly double ParmEpsilon;

        static OrbitalObject()
        {
            ParmEpsilon = (1UL << 28) * Math.Sqrt(double.Epsilon);
        }

        // public bool IsVerticalOrbit
        // {
        //     get
        //     {
        //         double k = Math.Abs(EccentricityMinusOne);
        //         double a = ClosestDistance;
        //         return k <= ParmEpsilon || a <= ParmEpsilon;
        //     }
        // }

        public double Eccentricity 
        {
            get => EccentricityMinusOne + 1;
            private set => EccentricityMinusOne = value - 1;
        }

        public double ClosestDistance
        {
            get
            {
                double u = OrbitingTarget?.GraviteAtOneUnit ?? 0;
                return math.lengthsq(AngularMomentum) / (u * (EccentricityMinusOne + 2));
            }
        }

        public double Height
        {
            get => GetHeightByTime(time);
            set
            {
                double3 pos = math.normalize(Position);
                pos *= value;
                Position = pos;
            }
        }

        public double NormalVelocity
        {
            get => GetNormalVelocityByTime(time);
            set
            {
                double3 pos = GetPostionByTime(time);
                double3 vel = GetVelocityByTime(time);
                double3 dir = math.normalize(pos);
                vel += (value - math.dot(dir, vel)) * dir;
                SetPostionAndVelocity(pos, vel);
            }
        }

        public double TangentVelocity
        {
            get => GetTangentVelocityByTime(time);
            set
            {
                double3 pos = GetPostionByTime(time);
                double3 vel = GetVelocityByTime(time);
                double3 dir = math.cross(AngularMomentum, pos);
                double d = math.length(dir);
                dir = d == 0 ? dir : dir / d;
                vel += (value - math.dot(dir, vel)) * dir;
                SetPostionAndVelocity(pos, vel);
            }
        }

        public double AngularVelocity
        {
            get => GetAngularVelocityByTime(time);
            set
            {
                double3 pos = GetPostionByTime(time);
                double3 vel = GetVelocityByTime(time);
                double3 dir = math.cross(AngularMomentum, pos);
                double d = math.length(dir);
                dir = d == 0 ? dir : dir / d;
                vel += (value * math.length(pos) - math.dot(dir, vel)) * dir;
                SetPostionAndVelocity(pos, vel);
            }
        }

        public double CycleTime
        {
            get
            {
                if(EccentricityMinusOne >= 0) return double.PositiveInfinity;
                double a =-ClosestDistance / EccentricityMinusOne;
                double u = OrbitingTarget?.GraviteAtOneUnit ?? 0;
                return 2 * Math.PI * Math.Sqrt(a * a * a / u);
            }
        }

        public double Time
        {
            get
            {
                double cycleTime = CycleTime;
                if(!double.IsInfinity(cycleTime))
                {
                    time %= cycleTime;
                    if(time > cycleTime * 0.5)
                    {
                        time -= cycleTime;
                    }
                }
                return time;
            }
            set
            {
                double cycleTime = CycleTime;
                if(!double.IsInfinity(cycleTime))
                {
                    value %= cycleTime;
                    if(value > cycleTime * 0.5)
                    {
                        value -= cycleTime;
                    }
                }
                time = value;
            }
        }

        public double3 ClosestPoint
        {
            get
            {
                return ClosestPointDirection * ClosestDistance;
            }
        }

        public double3 FarPoint
        {
            get
            {
                if(EccentricityMinusOne >= 0) return double.NegativeInfinity * ClosestPointDirection;
                double3 c = ClosestPoint;
                return 2 * c / EccentricityMinusOne + c;
            }
        }

        public double3 Position
        {
            get => GetPostionByTime(time);
            set => SetPostionAndVelocity(value, Velocity);
        }

        public double3 Velocity
        {
            get => GetVelocityByTime(time);
            set => SetPostionAndVelocity(Position, value);
        }

        public double GetHeightByTime(double time)
            => math.length(GetPostionByTime(time));

        public double GetNormalVelocityByTime(double time)
        {
            // double2 position2D = GetPosition2DByTime(time, out _, out _);
            double2 position2D = GetPosition2DByTime(time, out _);
            return math.length(AngularMomentum) * position2D.y * Eccentricity / (ClosestDistance * math.length(position2D) * (EccentricityMinusOne + 2));
        }

        public double GetTangentVelocityByTime(double time)
        {
            // if (IsVerticalOrbit) return 0;
            double r = GetHeightByTime(time);
            return math.length(AngularMomentum) / r;
        }

        public double GetAngularVelocityByTime(double time)
        {
            // if (IsVerticalOrbit) return 0;
            double r = GetHeightByTime(time);
            return math.length(AngularMomentum) / (r * r);
        }

        public double GetHeightByAngleFarToNear(double angleFarToNear)
        {
            double y = Math.Sin(angleFarToNear / 2);
            return ClosestDistance * (EccentricityMinusOne + 2) / (2 * Eccentricity * y * y - EccentricityMinusOne); // 30.0000000204922
            // double u = (OrbitingTarget?.Mass ?? 0) * G;
            // return math.lengthsq(AngularMomentum) / (u * (2 * Eccentricity * y * y + (1 - Eccentricity))); //30.0000000204922
        }

        public double GetNormalVelocityByAngleFarToNear(double angleFarToNear)
            => math.length(AngularMomentum) * Math.Sin(angleFarToNear) * Eccentricity / (ClosestDistance * (EccentricityMinusOne + 2));
            // => (OrbitingTarget?.Mass ?? 0) * G * Math.Sin(angleFarToNear) * Eccentricity / math.length(AngularMomentum);

        public double GetTangentVelocityByAngleFarToNear(double angleFarToNear)
        {
            // if (IsVerticalOrbit) return 0;
            double r = GetHeightByAngleFarToNear(angleFarToNear);
            return math.length(AngularMomentum) / r;
        }

        public double GetAngularVelocityByAngleFarToNear(double angleFarToNear)
        {
            // if (IsVerticalOrbit) return 0;
            double r = GetHeightByAngleFarToNear(angleFarToNear);
            return math.length(AngularMomentum) / (r * r);
        }

        public double GetTimeByPosition2D(double2 position)
        {
            if(double.IsNaN(position.x) || double.IsNaN(position.y)) return double.NaN;
            double l = math.length(AngularMomentum);
            double sgY = Math.Sign(position.y);
            if (sgY == 0) sgY = Math.Sign(1 / position.y);
            if (l == 0)
            {
                double u = OrbitingTarget?.GraviteAtOneUnit ?? 0;
                double sqrt_u = Math.Sqrt(u);
                double sqrt_energy = Math.Sqrt(Math.Abs(Energy));
                position.x = Math.Sqrt(Math.Abs(position.x));
                if (Energy == 0)
                {
                    return sgY * SQRT_2 * position.x * position.x * position.x / (3 * sqrt_u);
                }
                else if (Energy > 0)
                {
                    position.x *= sqrt_energy / sqrt_u; //sinh(E)
                    position.y = Math.Sqrt(1 + position.x * position.x); //cosh(E)
                    double E = Math.Log(position.x + position.y);
                    double M = position.x * position.y - E;// sinh(E)*cosh(E) = sinh(2E)/2
                    return sgY * u * M / (sqrt_energy * sqrt_energy * sqrt_energy * SQRT_2);
                }
                else
                {
                    position.x *= sqrt_energy / sqrt_u; //sin(E)
                    position.y = Math.Sqrt(1 - position.x * position.x); //cos(E)
                    double E = Math.Atan2(position.x, position.y);
                    double M = E - position.x * position.y;// sin(E)*cos(E) = sin(2E)/2
                    return sgY * u * M / (sqrt_energy * sqrt_energy * sqrt_energy * SQRT_2); 
                }
            }
            else
            {
                double e = Eccentricity;
                double a = ClosestDistance;
                position.x /= a;
                if (EccentricityMinusOne == 0)
                {
                    position.y = 1 - position.x;
                    position.y = Math.Sqrt(Math.Abs(position.y)) * sgY;
                    double E = position.y * position.y * position.y / 3;
                    double M = E + position.y;
                    return 2 * M * a * a / l;
                }
                else if (EccentricityMinusOne < 0)
                {
                    double k = Math.Abs(EccentricityMinusOne);
                    double b = Math.Sqrt(k / (1 + e));
                    position.x *= k;
                    position.y = position.x + e;
                    position.y = Math.Sqrt(Math.Abs(1 - position.y * position.y)) * sgY;
                    double E = Math.Atan2(position.y, position.x + e);
                    double M = E - e * position.y;
                    return M * a * a / (l * b * k);
                }
                else
                {
                    double k = Math.Abs(EccentricityMinusOne);
                    double b = Math.Sqrt(k / (1 + e));
                    position.x *= k;
                    position.y = e - position.x;
                    position.y = Math.Sqrt(Math.Abs(position.y * position.y - 1)) * sgY;
                    double E = sgY * Math.Log(Math.Abs(sgY * position.y - position.x + e));
                    if (double.IsInfinity(E))
                    {
                        E = 0;
                        e = (e + k) / 2;
                    }
                    double M = e * position.y - E;
                    return M * a * a / (l * b * k);
                }
            }
        }

        public static double NewtonIteration(uint maxIterations, double initialGuess, double targetValue, Func<double, double> function, Func<double, double> derivative, out double loss)
        {
            int count = 0;
            double currentGuess;
            double currentDerivative;
            double currentLose;

            double nextGuess = initialGuess;
            double nextDerivative = derivative(nextGuess);
            double nextLose = targetValue - function(nextGuess);
            do
            {
                currentGuess = nextGuess;
                currentDerivative = nextDerivative;
                currentLose = nextLose;

                nextGuess = currentGuess + currentLose / currentDerivative;
                nextDerivative = derivative(nextGuess);
                nextLose = targetValue - function(nextGuess);

                count++;
            }
            while (count < maxIterations && (Math.Abs(nextLose) < Math.Abs(currentLose) || (count == 1 && currentDerivative < nextDerivative)));
            if (count >= maxIterations)
                Debug.LogError("iteator count : " + count);
            loss = currentLose;
            return currentGuess;
        }

        public double2 GetPosition2DByTime(double time, out double timeLoss/**, out bool yIsError**/)
        {
            double sg = Math.Sign(time);
            double l = math.length(AngularMomentum);
            if (l == 0)
            {
                double u = OrbitingTarget?.GraviteAtOneUnit ?? 0;
                double sqrt_u = Math.Sqrt(u);
                double sqrt_energy = Math.Sqrt(Math.Abs(Energy));
                if (Energy == 0)
                {
                    double rate = 3 * sg * sqrt_u / SQRT_2;
                    double M = time * rate;
                    // sgY * SQRT_2 * position.x * position.x * position.x / (3 * sqrt_u)
                    timeLoss = 0;
                    return new double2(
                        -Math.Pow(M, 2d / 3d),
                        sg / double.PositiveInfinity
                    );
                }
                else if (Energy > 0)
                {
                    double rate = sg * sqrt_energy * sqrt_energy * sqrt_energy * SQRT_2 / u;
                    double M = time * rate;
                    double initE = M < Math.E ? Math.Pow(1.5d * M, 1d / 3d) : Math.Log(2 * M + Math.Sqrt(4 * M * M + 1)) / 2;
                    double E = NewtonIteration(
                        32,
                        initE,
                        M,
                        x => Math.Sinh(2 * x) / 2 - x,
                        x => Math.Cosh(2 * x) - 1,
                        out timeLoss
                    );
                    timeLoss *= rate;
                    E = Math.Sinh(E) * sqrt_u / sqrt_energy;
                    return new double2(
                        -E * E,
                        sg / double.PositiveInfinity
                    );
                }
                else
                {
                    double rate = sg * sqrt_energy * sqrt_energy * sqrt_energy * SQRT_2 / u;
                    double M = time * rate;
                    M %= Math.PI;
                    if (2 * M > Math.PI)
                    {
                        M = Math.PI - M;
                        sg = -sg;
                    }

                    double initE = Math.Pow(3d * M, 1d / 3d);
                    double E = NewtonIteration(
                        32,
                        initE,
                        M,
                        x => x - Math.Sin(2 * x) / 2,
                        x => 1 - Math.Cos(2 * x),
                        out timeLoss
                    );
                    timeLoss *= rate;
                    E = Math.Sin(E) * sqrt_u / sqrt_energy;
                    return new double2(
                        -E * E,
                        sg / double.PositiveInfinity
                    );
                }
            }
            else
            {
                double e = Eccentricity;
                double k = Math.Abs(EccentricityMinusOne);
                double a = ClosestDistance;
                double b = Math.Sqrt(k / (1 + e));
                double M = sg * time * l;
                if (EccentricityMinusOne == 0)
                {

                    M /= 2 * a * a;

                    double initE = Math.Sqrt(9d * M * M / 4d + 1);
                    double E = 3d * M / 2d - initE;
                    E = Math.Pow(3d * M / 2d + initE, 1d / 3d) + Math.Sign(E) * Math.Pow(Math.Abs(E), 1d / 3d);
                    timeLoss = 0;
                    // if (setZeroIfIsErrorRange && (k <= ParmEpsilon || a <= ParmEpsilon) && Math.Abs(currentCos) > ParmEpsilon) currentSin *= 0;
                    // yIsError = IsVerticalOrbit && Math.Abs(currentCos) > a;
                    return new double2(
                        (1 - E * E) * a,
                        2 * E * sg * a
                    );
                }
                else if (EccentricityMinusOne < 0)
                {
                    M *= b * k / (a * a);
                    M %= 2 * Math.PI;
                    if (M > Math.PI)
                    {
                        M = 2 * Math.PI - M;
                        sg = -sg;
                    }

                    double initE = Math.PI * e > 6 ? Math.Pow(6d * M / e, 1d / 3d) : M;

                    double E = NewtonIteration(
                        32,
                        initE,
                        M,
                        x => x - e * Math.Sin(x),
                        x => 1 - e * Math.Cos(x),
                        out timeLoss
                    );
                    // if (setZeroIfIsErrorRange && (k <= ParmEpsilon || a <= ParmEpsilon) && Math.Abs(currentCos) > ParmEpsilon) currentSin *= 0;
                    // yIsError = IsVerticalOrbit && Math.Abs(currentCos) > a;
                    
                    timeLoss *= sg * a * a / (l * b * k);
                    return new double2(
                        (Math.Cos(E) - e) * a / k,
                        Math.Sin(E) * sg * a / b
                    );
                    // double resultWithLoss = Math.Atan2(currentSin,-currentCos) * sg;
                    // return resultWithLoss - GetAngularVelocityByAngleFarToNear(resultWithLoss) * timeLoss;
                    // return Math.Atan2(currentSin,-currentCos) * sg;
                }
                else
                {
                    M *= b * k / (a * a);

                    double initE = Math.Log(e * M + Math.Sqrt(e * e * M * M + 1));

                    double E = NewtonIteration(
                        32,
                        initE,
                        M,
                        x => e * Math.Sinh(x) - x,
                        x => e * Math.Cosh(x) - 1,
                        out timeLoss
                    );

                    timeLoss *= sg * a * a / (l * b * k);
                    // if (setZeroIfIsErrorRange && (k <= ParmEpsilon || a <= ParmEpsilon) && Math.Abs(currentCos) > ParmEpsilon) currentSin *= 0;
                    // yIsError = IsVerticalOrbit && Math.Abs(currentCos) > a;
                    return new double2(
                        (e - Math.Cosh(E)) * a / k,
                        Math.Sinh(E) * sg * a / b
                    );
                    // double resultWithLoss = Math.Atan2(currentSin,-currentCos) * sg;
                    // return resultWithLoss - GetAngularVelocityByAngleFarToNear(resultWithLoss) * timeLoss;
                    // return Math.Atan2(currentSin,-currentCos) * sg;
                }
            }
        }

        public double3 GetPostionByAngleFarToNear(double angleFarToNear)
        {
            double a = ClosestDistance;
            double c = a * Eccentricity;
            double y = Math.Sin(angleFarToNear / 2);
            // double u = (OrbitingTarget?.Mass ?? 0) * G;
            double3 dirA = ClosestPointDirection;
            double3 dirB = math.cross(AngularMomentum, dirA);
            double d = math.length(dirB);
            dirB = d == 0 ? dirB : dirB / d;
            return (dirB * Math.Sin(angleFarToNear) - dirA * Math.Cos(angleFarToNear)) * (a + c) / (2 * Eccentricity * y * y - EccentricityMinusOne);
            // return (dirB * Math.Sin(angleFarToNear) - dirA * Math.Cos(angleFarToNear)) * math.lengthsq(AngularMomentum) / (u * (2 * Eccentricity * y * y + (1 - Eccentricity)));
        }

        public double3 GetVelocityByAngleFarToNear(double angleFarToNear)
        {
            double a = ClosestDistance;
            double c = a * Eccentricity;
            double x =-Math.Cos(angleFarToNear);
            double y = Math.Sin(angleFarToNear);
            double yh = Math.Sin(angleFarToNear / 2);
            double3 dirA = ClosestPointDirection;
            double3 dirB = math.cross(AngularMomentum, dirA);
            double d = math.length(dirB);
            dirB = d == 0 ? dirB : dirB / d;
            double l = math.length(AngularMomentum);
            // double u = (OrbitingTarget?.Mass ?? 0) * G;
            double r = (a + c) / (2 * Eccentricity * yh * yh - EccentricityMinusOne);
            // double r = l * l / (u * (2 * Eccentricity * yh * yh + (1 - Eccentricity)));
            dirA = dirA * x + dirB * y;
            dirB = math.cross(AngularMomentum, dirA);
            d = math.length(dirB);
            dirB = d == 0 ? dirB : dirB / d;
            dirA *= l * y * Eccentricity / (a + c);
            dirB *= l / r;
            return dirA + dirB;
        }

        public double3 GetPostionByTime(double time)
        {
            // double c = a * Eccentricity;
            // double2 position2D = GetPosition2DByTime(time, out _, out bool yIsError);
            double2 position2D = GetPosition2DByTime(time, out _);
            double3 dirA = ClosestPointDirection;
            double3 dirB = math.cross(AngularMomentum, dirA);
            double d = math.length(dirB);
            dirB = d == 0 ? dirB : dirB / d;
            // if (yIsError) position2D.y *= 0;
            return dirA * position2D.x + dirB * position2D.y;
        }

        public double3 GetVelocityByTime(double time)
        {
            double a = ClosestDistance;
            double c = a * Eccentricity;
            // double2 position2D = GetPosition2DByTime(time, out _, out bool yIsError);
            double2 position2D = GetPosition2DByTime(time, out _);
            double3 dirA = ClosestPointDirection;
            double3 dirB = math.cross(AngularMomentum, dirA);
            double d = math.length(dirB);
            dirB = d == 0 ? dirB : dirB / d;
            double l = math.length(AngularMomentum);
            // if (yIsError)
            // {
            //     dirA *= l * position2D.y * Eccentricity / (position2D.x * (a + c));
            //     dirB = double3.zero;
            // }
            // else
            // {
                dirA = dirA * position2D.x + dirB * position2D.y;
                dirB = math.cross(AngularMomentum, dirA);
                d = math.length(dirB);
                dirB = d == 0 ? dirB : dirB / d;
                dirB = dirB * l / math.length(position2D);
                dirA *= l * position2D.y * Eccentricity / (math.lengthsq(position2D) * (a + c));
            // }
            return dirA + dirB;
        }

        public void SetPostionAndVelocity(double3 position, double3 velocity)
        {
            double u = OrbitingTarget?.GraviteAtOneUnit ?? 0;
            double r = math.length(position);
            double v = math.lengthsq(velocity);
            Energy = 0.5 * v - u / r;
            AngularMomentum = math.cross(position, velocity);
            double l_sqr = math.lengthsq(AngularMomentum);
            // double div = Math.Min(1, Math.Abs(ra));
            double3 ev = math.cross(velocity, AngularMomentum) / u - position / r;
            double MinL_Sqr = u * u > 1 ? u * u * ParmEpsilon : ParmEpsilon;
            if (l_sqr < MinL_Sqr)
            {
                r *= r;
                if (v > r)
                {
                    position = velocity * math.dot(position, velocity) / v;
                }
                else
                {
                    velocity = position * math.dot(position, velocity) / r;
                }
                r = math.length(position);
                v = math.lengthsq(velocity);
                Energy = 0.5 * v - u / r;
                AngularMomentum = 0;
                l_sqr = 0;
                if (r == 0)
                {
                    ev = -math.normalize(velocity);
                }
                else
                {
                    ev = -position / r;
                }
            }

            double e = math.length(ev);
            ev = e == 0 ? position / r : ev / e;
            ClosestPointDirection = ev;
            EccentricityMinusOne = Energy * (2 * l_sqr / (u * u * (e + 1)));
            time = GetTimeByPosition2D(new double2(
                math.dot(ev, position),
                math.dot(ev,-velocity)
            ));
        }

        public void SetOrbitalTarget(IOrbitingTarget orbitingTarget)
        {
            if(this.OrbitingTarget != orbitingTarget)
            {
                double3 pos = this.OrbitingTarget == null ? double3.zero : math.mul(this.OrbitingTarget?.Transfrom ?? double4x4.identity, new double4(this.Position, 1)).xyz;
                double3 vel = this.OrbitingTarget == null ? double3.zero : math.mul(this.OrbitingTarget?.Transfrom ?? double4x4.identity, new double4(this.Velocity, 1)).xyz;
                this.OrbitingTarget = orbitingTarget;
                pos = math.mul(this.OrbitingTarget?.InvTransfrom ?? double4x4.identity, new double4(pos, 1)).xyz;
                vel = math.mul(this.OrbitingTarget?.InvTransfrom ?? double4x4.identity, new double4(vel, 1)).xyz;
                this.SetPostionAndVelocity(pos, vel);
            }
        }

        public void GetOrbitalPath(double3[] path)
        {
            double range = EccentricityMinusOne < 0 ? 0 : Math.Max(8D / (1 << 23), Math.Acos(1 / Eccentricity));
            GetOrbitalPath(path,range - Math.PI, 2 * (Math.PI - range));
        }

        public void GetOrbitalPath(double3[] path, double start, double range)
        {
            start %= 2 * Math.PI;
            if(start < 0) start += 2 * Math.PI;
            if(start > Math.PI) start -= 2 * Math.PI;
            range %= 2 * Math.PI;
            if (range == 0) range = 2 * Math.PI;
            double delta = range / (path.Length - 1);
            for(int i = 0; i < path.Length; i++)
            {
                path[i] = GetPostionByAngleFarToNear(Math.PI - delta * i - start);
            }
        }

        public override string ToString() =>
$@"Time : {time};
Energy : {Energy};
EccentricityMinusOne : {EccentricityMinusOne};
ClosestPointDirection : {ClosestPointDirection};
AngularMomentum : {AngularMomentum};
OrbitingTarget : {OrbitingTarget};";
    }
}