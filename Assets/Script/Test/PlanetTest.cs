using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.Mathematics;
using UnityEngine;

namespace SimpleSpaceFlight.Test
{
    
    [RequireComponent(typeof(LineRenderer))]
    public class PlanetTest : MonoBehaviour, IOrbitingTarget
    {
        private class Planet : OrbitalObject
        {
            // public Planet()
        }
        public double graviteAtOneUnit;
        public double3 pos;
        public double3 vel;
        public GameObject planetKepModeObject;
        public GameObject planetValueModeObject;
        private bool stop;
        private double startTime;
        private double currentTime;
        private double lastTime;
        private double3 currentPos;
        private double3 currentVel;
        private OrbitalObject orbitalObject;
        private LineRenderer lineRenderer;
        private Stopwatch stopwatch;

        public double GraviteAtOneUnit => graviteAtOneUnit;

        public double OrbitingRange => 10000;

        public double4x4 Transfrom
        {
            get
            {
                Matrix4x4 matrix = base.transform.localToWorldMatrix;
                return new double4x4(
                    matrix.m00, matrix.m01, matrix.m02, matrix.m03,
                    matrix.m10, matrix.m11, matrix.m12, matrix.m13,
                    matrix.m20, matrix.m21, matrix.m22, matrix.m23,
                    matrix.m30, matrix.m31, matrix.m32, matrix.m33
                );
            }
        }

        public double4x4 InvTransfrom
        {
            get
            {
                Matrix4x4 matrix = base.transform.worldToLocalMatrix;
                return new double4x4(
                    matrix.m00, matrix.m01, matrix.m02, matrix.m03,
                    matrix.m10, matrix.m11, matrix.m12, matrix.m13,
                    matrix.m20, matrix.m21, matrix.m22, matrix.m23,
                    matrix.m30, matrix.m31, matrix.m32, matrix.m33
                );
            }
        }

        // Start is called before the first frame update
        void Start()
        {
            orbitalObject = new Planet();
            orbitalObject.SetOrbitalTarget(this);
            orbitalObject.SetPostionAndVelocity(new double3(pos), new double3(vel));
            startTime = orbitalObject.Time;
            currentTime = startTime;
            lastTime = startTime;
            currentPos = pos;
            currentVel = vel;
            lineRenderer = GetComponent<LineRenderer>();
            lineRenderer.positionCount = 256;
            double3[] points = new double3[256];
            orbitalObject.GetOrbitalPath(points);
            Vector3[] positions = new Vector3[256];
            for(int i = 0; i < 256; i++)
            {
                positions[i] = (float3)points[i];
            }
            lineRenderer.SetPositions(positions);
            stopwatch = new Stopwatch();
            stop = true;
            // stopwatch.Start();
        }

        // Update is called once per frame
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                stop = !stop;
                if (stop)
                    stopwatch.Stop();
                else
                    stopwatch.Start();
            }
            currentTime = stopwatch.Elapsed.TotalSeconds + startTime;
            if (planetKepModeObject)
            {
                orbitalObject.Time = currentTime;
                // orbitalObject.Time += Time.deltaTime;
                // orbitalObject.Time = Time.timeAsDouble + startTime;
                // orbitalObject.SetPostionAndVelocity(orbitalObject.Position, orbitalObject.Velocity);
                planetKepModeObject.transform.position = (float3)orbitalObject.Position;
            }
            if (planetValueModeObject)
            {
                double d = currentTime - lastTime;
                currentPos += currentVel * d;
                double pos_lsqr = math.dot(currentPos, currentPos);
                double3 dir = currentPos / Math.Sqrt(pos_lsqr);
                currentVel -= d * dir * GraviteAtOneUnit / pos_lsqr;
                planetValueModeObject.transform.position = (float3)currentPos;
            }
            lastTime = currentTime;
        }

        void OnGUI()
        {
            if(planetKepModeObject)
            {
                GUI.TextField(new Rect(10, 10, 640, 320),
$@"------dynamic info------
OriginalTime: {currentTime}
CycleTime: {orbitalObject.CycleTime}
Height: {orbitalObject.Height}
NormalVelocity: {orbitalObject.NormalVelocity}
TangentVelocity: {orbitalObject.TangentVelocity}
Position: {orbitalObject.Position}
Velocity: {orbitalObject.Velocity}
FarPoint: {orbitalObject.FarPoint}
------members info------
{orbitalObject}
------initial info------
GraviteAtOneUnit: {graviteAtOneUnit}
Pos: {pos}
Vel: {vel}");
                // GUI.Label(new Rect(10, 10, 600, 20), $"Time: {orbitalObject.Time}");
                // GUI.Label(new Rect(10, 30, 600, 20), $"OriginalTime: {Time.timeAsDouble + startTime}");
                // GUI.Label(new Rect(10, 30, 600, 20), $"OriginalTime: {Time.timeAsDouble}");
                // GUI.Label(new Rect(10, 50, 600, 20), $"CurrentAngle: {orbitalObject.AngleNearToFar}");
                // GUI.Label(new Rect(10, 70, 600, 20), $"Height: {orbitalObject.Height}");
                // GUI.Label(new Rect(10, 90, 600, 20), $"NormalVelocity: {orbitalObject.NormalVelocity}");
                // GUI.Label(new Rect(10, 110, 600, 20), $"TangentVelocity: {orbitalObject.TangentVelocity}");
                // GUI.Label(new Rect(10, 130, 600, 20), $"Eccentricity: {orbitalObject.Eccentricity}");
                // GUI.Label(new Rect(10, 150, 600, 20), $"ClosestPoint: {orbitalObject.ClosestPoint}");
                // GUI.Label(new Rect(10, 170, 600, 20), $"AngularMomentum: {orbitalObject.AngularMomentum}");
                // GUI.Label(new Rect(10, 190, 600, 20), $"Position: {orbitalObject.Position}");
                // GUI.Label(new Rect(10, 210, 600, 20), $"Velocity: {orbitalObject.Velocity}");
            }
        }
    }
}
