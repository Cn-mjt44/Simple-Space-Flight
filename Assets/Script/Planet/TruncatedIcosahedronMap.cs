using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SimpleSpaceFlight.Planet
{
    public class TruncatedIcosahedronMap
    {
        // TODO: position to grid id
        // TODO: near by grid scanner
        public struct IcosahedronFace : IReadOnlyList<uint>
        {
            public Vector3 Normal;
            public uint PolygonVert0;
            public uint PolygonVert1;
            public uint PolygonVert2;

            public uint this[int index]
            {
                get
                {
                    if(index >= Count || index < 0) throw new IndexOutOfRangeException(nameof(index));
                    switch(index)
                    {
                        case 0:
                            return PolygonVert0;
                        case 1:
                            return PolygonVert1;
                        case 2:
                            return PolygonVert2;
                        default:
                        throw new IndexOutOfRangeException(nameof(index));
                    }
                }
                set
                {
                    if(index >= Count || index < 0) throw new IndexOutOfRangeException(nameof(index));
                    switch(index)
                    {
                        case 0:
                            PolygonVert0 = value;
                            return;
                        case 1:
                            PolygonVert1 = value;
                            return;
                        case 2:
                            PolygonVert2 = value;
                            return;
                        default:
                        throw new IndexOutOfRangeException(nameof(index));
                    }
                }
            }

            public int Count => 3;

            public bool Contains(uint item, byte from, byte to)
            =>  (PolygonVert0 == item && from <= 0 && to > 0) ||
                (PolygonVert1 == item && from <= 1 && to > 1) ||
                (PolygonVert2 == item && from <= 2 && to > 2);

            public IEnumerator<uint> GetEnumerator()
            {
                yield return PolygonVert0;
                yield return PolygonVert1;
                yield return PolygonVert2;
            }

            public void EstablishPolygon(List<DodecahedronFace> vertices)
            {
                Vector3 posA = vertices[(int)PolygonVert0].Normal;
                Vector3 posB = vertices[(int)PolygonVert1].Normal;
                float cross = Vector3.Dot(Vector3.Cross(posA - Normal, posB - Normal), Normal);
                if(cross < 0)
                {
                    uint temp = PolygonVert0;
                    PolygonVert0 = PolygonVert1;
                    PolygonVert1 = temp;
                }
            }

            public void PolygonToTringles(List<int> targetTriangles)
            {
                targetTriangles.Add((int)PolygonVert0);
                targetTriangles.Add((int)PolygonVert1);
                targetTriangles.Add((int)PolygonVert2);
            }

            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }

        public struct DodecahedronFace : IList<uint>
        {
            public Vector3 Normal;
            public uint PolygonVert0;
            public uint PolygonVert1;
            public uint PolygonVert2;
            public uint PolygonVert3;
            public uint PolygonVert4;
            public uint PolygonVert5;
            public byte count;

            public uint this[int index]
            {
                get
                {
                    if(index >= count || index < 0) throw new IndexOutOfRangeException(nameof(index));
                    switch(index)
                    {
                        case 0:
                            return PolygonVert0;
                        case 1:
                            return PolygonVert1;
                        case 2:
                            return PolygonVert2;
                        case 3:
                            return PolygonVert3;
                        case 4:
                            return PolygonVert4;
                        case 5:
                            return PolygonVert5;
                        default:
                        throw new IndexOutOfRangeException(nameof(index));
                    }
                }
                set
                {
                    if(index >= count || index < 0) throw new IndexOutOfRangeException(nameof(index));
                    switch(index)
                    {
                        case 0:
                            PolygonVert0 = value;
                            return;
                        case 1:
                            PolygonVert1 = value;
                            return;
                        case 2:
                            PolygonVert2 = value;
                            return;
                        case 3:
                            PolygonVert3 = value;
                            return;
                        case 4:
                            PolygonVert4 = value;
                            return;
                        case 5:
                            PolygonVert5 = value;
                            return;
                        default:
                        throw new IndexOutOfRangeException(nameof(index));
                    }
                }
            }

            public int Count => count;

            public bool IsReadOnly => false;

            public void Add(uint item)
            {
                switch(count)
                {
                    case 0:
                        count++;
                        PolygonVert0 = item;
                        return;
                    case 1:
                        count++;
                        PolygonVert1 = item;
                        return;
                    case 2:
                        count++;
                        PolygonVert2 = item;
                        return;
                    case 3:
                        count++;
                        PolygonVert3 = item;
                        return;
                    case 4:
                        count++;
                        PolygonVert4 = item;
                        return;
                    case 5:
                        count++;
                        PolygonVert5 = item;
                        return;
                    default:
                    throw new IndexOutOfRangeException(nameof(count));
                }
            }

            public void Clear()
            {
                count = 0;
            }

            public bool Contains(uint item)
            {
                if(count > 0 && PolygonVert0 == item) return true;
                if(count > 1 && PolygonVert1 == item) return true;
                if(count > 2 && PolygonVert2 == item) return true;
                if(count > 3 && PolygonVert3 == item) return true;
                if(count > 4 && PolygonVert4 == item) return true;
                if(count > 5 && PolygonVert5 == item) return true;
                return false;
            }

            public void CopyTo(uint[] array, int arrayIndex)
            {
                if(array == null) throw new ArgumentNullException(nameof(array));
                if(arrayIndex < 0) throw new ArgumentOutOfRangeException(nameof(arrayIndex));
                if(array.Length - arrayIndex < Count) throw new ArgumentOutOfRangeException(nameof(arrayIndex));
                
                if(count > 0) array[arrayIndex + 0] = PolygonVert0;
                if(count > 1) array[arrayIndex + 1] = PolygonVert1;
                if(count > 2) array[arrayIndex + 2] = PolygonVert2;
                if(count > 3) array[arrayIndex + 3] = PolygonVert3;
                if(count > 4) array[arrayIndex + 4] = PolygonVert4;
                if(count > 5) array[arrayIndex + 5] = PolygonVert5;
            }

            public IEnumerator<uint> GetEnumerator()
            {
                if(count > 0) yield return PolygonVert0;
                if(count > 1) yield return PolygonVert1;
                if(count > 2) yield return PolygonVert2;
                if(count > 3) yield return PolygonVert3;
                if(count > 4) yield return PolygonVert4;
                if(count > 5) yield return PolygonVert5;
            }

            public int IndexOf(uint item)
            {
                if(count > 0 && PolygonVert0 == item) return 0;
                if(count > 1 && PolygonVert1 == item) return 1;
                if(count > 2 && PolygonVert2 == item) return 2;
                if(count > 3 && PolygonVert3 == item) return 3;
                if(count > 4 && PolygonVert4 == item) return 4;
                if(count > 5 && PolygonVert5 == item) return 5;
                return -1;
            }

            public void Insert(int index, uint item)
            {
                if(count >= 6) throw new IndexOutOfRangeException(nameof(count));
                if(index > count || index < 0) throw new IndexOutOfRangeException(nameof(index));
                count++;
                if(index < 5) PolygonVert5 = PolygonVert4;
                if(index < 4) PolygonVert4 = PolygonVert3;
                if(index < 3) PolygonVert3 = PolygonVert2;
                if(index < 2) PolygonVert2 = PolygonVert1;
                if(index < 1) PolygonVert1 = PolygonVert0;
                this[index] = item;
            }

            public bool Remove(uint item)
            {
                int index = IndexOf(item);
                if(index < 0) return false;
                RemoveAt(index);
                return true;
            }

            public void RemoveAt(int index)
            {
                if(count <= 0) throw new IndexOutOfRangeException(nameof(count));
                if(index >= count || index < 0) throw new IndexOutOfRangeException(nameof(index));
                count--;
                if(index < 1) PolygonVert0 = PolygonVert1;
                if(index < 2) PolygonVert1 = PolygonVert2;
                if(index < 3) PolygonVert2 = PolygonVert3;
                if(index < 4) PolygonVert3 = PolygonVert4;
                if(index < 5) PolygonVert4 = PolygonVert5;
            }

            public void EstablishPolygon(List<IcosahedronFace> vertices)
            {
                for(int i = 0; i < count - 1; i++)
                {
                    float max = float.NegativeInfinity;
                    Vector3 posA = vertices[(int)this[i]].Normal;
                    for(int j = i + 1; j < count; j++)
                    {
                        Vector3 posB = vertices[(int)this[j]].Normal;
                        float dot = Vector3.Dot(posA, posB);
                        float cross = Vector3.Dot(Vector3.Cross(posA - Normal, posB - Normal), Normal);
                        if(dot > max && cross > 0)
                        {
                            max = dot;
                            uint temp = this[i+1];
                            this[i+1] = this[j];
                            this[j] = temp;
                        }
                    }
                }
            }

            public void PolygonToTringles(List<int> targetTriangles)
            {
                DodecahedronFace copy = this;
                while(copy.Count > 2)
                {
                    targetTriangles.Add((int)copy[0]);
                    targetTriangles.Add((int)copy[1]);
                    targetTriangles.Add((int)copy[2]);
                    copy.RemoveAt(1);
                }
            }

            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }

        private byte generation;
        private readonly List<DodecahedronFace> dodecahedronFaceList;//12 FACE ON DEFAULT, ICOSAHEDRON NORMALS AS VERTEX
        private readonly List<IcosahedronFace> icosahedronFaceList;//20 FACE ON DEFAULT, DODECAHEDRON NORMALS AS VERTEX
        private Mesh dodecahedronMesh;
        private Mesh icosahedronMesh;

        private const float godenRatio = 1.6180339887498948482045868343656f;
        private const float defaultIcosahedronLength = 1.9021130325903071442328786667588f;
        private const float defaultDodecahedronLength = 1.7320508075688772935274463415059f;

        private readonly static List<TruncatedIcosahedronMap> GenCaches = new List<TruncatedIcosahedronMap>(){new TruncatedIcosahedronMap()};

        private byte Generation => generation;
        public List<IcosahedronFace> IcosahedronFaceList => new List<IcosahedronFace>(this.icosahedronFaceList);
        public List<DodecahedronFace> DodecahedronFaceList => new List<DodecahedronFace>(this.dodecahedronFaceList);

        private TruncatedIcosahedronMap()
        {
            this.generation = 0;
            this.dodecahedronFaceList = new List<DodecahedronFace>(12)
            {
                //x+
                new DodecahedronFace()
                {
                    Normal = new Vector3( godenRatio, 1, 0) / defaultIcosahedronLength
                },//0
                new DodecahedronFace()
                {
                    Normal = new Vector3( godenRatio,-1, 0) / defaultIcosahedronLength
                },//1
                //x-
                new DodecahedronFace()
                {
                    Normal = new Vector3(-godenRatio, 1, 0) / defaultIcosahedronLength
                },//2
                new DodecahedronFace()
                {
                    Normal = new Vector3(-godenRatio,-1, 0) / defaultIcosahedronLength
                },//3
                //y+
                new DodecahedronFace()
                {
                    Normal = new Vector3( 0, godenRatio, 1) / defaultIcosahedronLength
                },//4
                new DodecahedronFace()
                {
                    Normal = new Vector3( 0, godenRatio,-1) / defaultIcosahedronLength
                },//5
                //y-
                new DodecahedronFace()
                {
                    Normal = new Vector3( 0,-godenRatio, 1) / defaultIcosahedronLength
                },//6
                new DodecahedronFace()
                {
                    Normal = new Vector3( 0,-godenRatio,-1) / defaultIcosahedronLength
                },//7
                //z+
                new DodecahedronFace()
                {
                    Normal = new Vector3( 1, 0, godenRatio) / defaultIcosahedronLength
                },//8
                new DodecahedronFace()
                {
                
                    Normal = new Vector3(-1, 0, godenRatio) / defaultIcosahedronLength
                },//9
                //z-
                new DodecahedronFace()
                {
                    Normal = new Vector3( 1, 0,-godenRatio) / defaultIcosahedronLength
                },//10
                new DodecahedronFace()
                {
                    Normal = new Vector3(-1, 0,-godenRatio) / defaultIcosahedronLength
                },//11
            };
            this.icosahedronFaceList = new List<IcosahedronFace>(20)
            {
                #region center cube
                new IcosahedronFace()
                {
                    Normal = new Vector3( 1, 1, 1) / defaultDodecahedronLength,
                },//0
                new IcosahedronFace()
                {
                    Normal = new Vector3( 1, 1,-1) / defaultDodecahedronLength,
                },//1
                new IcosahedronFace()
                {
                    Normal = new Vector3( 1,-1, 1) / defaultDodecahedronLength,
                },//2
                new IcosahedronFace()
                {
                    Normal = new Vector3( 1,-1,-1) / defaultDodecahedronLength,
                },//3
                new IcosahedronFace()
                {
                    Normal = new Vector3(-1, 1, 1) / defaultDodecahedronLength,
                },//4
                new IcosahedronFace()
                {
                    Normal = new Vector3(-1, 1,-1) / defaultDodecahedronLength,
                },//5
                new IcosahedronFace()
                {
                    Normal = new Vector3(-1,-1, 1) / defaultDodecahedronLength,
                },//6
                new IcosahedronFace()
                {
                    Normal = new Vector3(-1,-1,-1) / defaultDodecahedronLength,
                },//7
                #endregion
                #region x
                new IcosahedronFace()
                {
                    Normal = new Vector3( godenRatio, 0, 1 / godenRatio) / defaultDodecahedronLength,
                },
                new IcosahedronFace()
                {
                    Normal = new Vector3( godenRatio, 0,-1 / godenRatio) / defaultDodecahedronLength
                },
                new IcosahedronFace()
                {
                    Normal = new Vector3(-godenRatio, 0, 1 / godenRatio) / defaultDodecahedronLength
                },
                new IcosahedronFace()
                {
                    Normal = new Vector3(-godenRatio, 0,-1 / godenRatio) / defaultDodecahedronLength
                },
                #endregion
                #region y
                new IcosahedronFace()
                {
                    Normal = new Vector3( 1 / godenRatio, godenRatio, 0) / defaultDodecahedronLength
                },
                new IcosahedronFace()
                {
                    Normal = new Vector3(-1 / godenRatio, godenRatio, 0) / defaultDodecahedronLength
                },
                new IcosahedronFace()
                {
                    Normal = new Vector3( 1 / godenRatio,-godenRatio, 0) / defaultDodecahedronLength
                },
                new IcosahedronFace()
                {
                    Normal = new Vector3(-1 / godenRatio,-godenRatio, 0) / defaultDodecahedronLength
                },
                #endregion
                #region z
                new IcosahedronFace()
                {
                    Normal = new Vector3( 0, 1 / godenRatio, godenRatio) / defaultDodecahedronLength
                },
                new IcosahedronFace()
                {
                    Normal = new Vector3( 0,-1 / godenRatio, godenRatio) / defaultDodecahedronLength
                },
                new IcosahedronFace()
                {
                    Normal = new Vector3( 0, 1 / godenRatio,-godenRatio) / defaultDodecahedronLength
                },
                new IcosahedronFace()
                {
                    Normal = new Vector3( 0,-1 / godenRatio,-godenRatio) / defaultDodecahedronLength
                },
                #endregion
            };

            for(int i = 0; i < icosahedronFaceList.Count; i++)
            {
                IcosahedronFace face = icosahedronFaceList[i];
                for(byte j = 0; j < face.Count; j++)
                {
                    uint index = 0;
                    float max = float.NegativeInfinity;
                    for(uint k = 0; k < dodecahedronFaceList.Count; k++)
                    {
                        if(face.Contains(k, 0, j)) continue;
                        float dot = Vector3.Dot(dodecahedronFaceList[(int)k].Normal, face.Normal);
                        if(max < dot)
                        {
                            max = dot;
                            index = k;
                        }
                    }
                    face[j] = index;
                    DodecahedronFace target = dodecahedronFaceList[(int)index];
                    target.Add((uint)i);
                    dodecahedronFaceList[(int)index] = target;
                }
                icosahedronFaceList[i] = face;
            }
            EstablishPolygon();
        }

        private TruncatedIcosahedronMap(TruncatedIcosahedronMap other)
        {
            this.generation = other.generation;
            this.icosahedronFaceList = new List<IcosahedronFace>(other.icosahedronFaceList);
            this.dodecahedronFaceList = new List<DodecahedronFace>(other.dodecahedronFaceList);
        }

        public IEnumerable<uint> IcosahedronFaceNearByFace(uint faceIndex) // level 0
        {
            IcosahedronFace face = this.icosahedronFaceList[(int)faceIndex];
            foreach(uint index in face) // level 1
            {
                DodecahedronFace connected = this.dodecahedronFaceList[(int)index];
                for(int i = 0; i < connected.Count; i++)
                {
                    uint near = connected[i];
                    if(near == faceIndex)
                    {
                        yield return connected[(i + 1) % connected.Count];
                        break;
                    }
                }
            }
        }

        public IEnumerable<uint> DodecahedronFaceNearByFace(uint faceIndex) // level 0
        {
            DodecahedronFace face = this.dodecahedronFaceList[(int)faceIndex];
            foreach(uint index in face) // level 1
            {
                IcosahedronFace connected = this.icosahedronFaceList[(int)index];
                for(int i = 0; i < connected.Count; i++)
                {
                    uint near = connected[i];
                    if(near == faceIndex)
                    {
                        yield return connected[(i + 1) % connected.Count];
                        break;
                    }
                }
            }
        }

        private void EstablishPolygon()
        {
            for(int i = 0; i < dodecahedronFaceList.Count; i++)
            {
                DodecahedronFace face = this.dodecahedronFaceList[i];
                face.EstablishPolygon(icosahedronFaceList);
                this.dodecahedronFaceList[i] = face;
            }
            for(int i = 0; i < icosahedronFaceList.Count; i++)
            {
                IcosahedronFace face = this.icosahedronFaceList[i];
                face.EstablishPolygon(dodecahedronFaceList);
                this.icosahedronFaceList[i] = face;
            }
        }

        public Mesh GetDodecahedronMesh()
        {
            if(dodecahedronMesh == null)
            {
                List<int> indices = new List<int>(this.dodecahedronFaceList.Count * 12);
                List<Vector3> positions = new List<Vector3>(this.icosahedronFaceList.Count);
                foreach(IcosahedronFace face in this.icosahedronFaceList)
                {
                    positions.Add(face.Normal);
                }
                foreach(DodecahedronFace face in this.dodecahedronFaceList)
                {
                    face.PolygonToTringles(indices);
                }

                dodecahedronMesh = new Mesh()
                {
                    vertices = positions.ToArray(),
                    triangles = indices.ToArray()
                };
            }
            return dodecahedronMesh;
        }

        public Mesh GetIcosahedronMesh()
        {
            if(icosahedronMesh == null)
            {
                List<int> indices = new List<int>(this.icosahedronFaceList.Count * 3);
                List<Vector3> positions = new List<Vector3>(this.dodecahedronFaceList.Count);
                foreach(DodecahedronFace face in this.dodecahedronFaceList)
                {
                    positions.Add(face.Normal);
                }
                foreach(IcosahedronFace face in this.icosahedronFaceList)
                {
                    face.PolygonToTringles(indices);
                }

                icosahedronMesh = new Mesh()
                {
                    vertices = positions.ToArray(),
                    triangles = indices.ToArray()
                };
            }
            return icosahedronMesh;
        }

        public void NearByDodecahedronFaceIndexOfNormal(Vector3 normal, out uint index, out float dotValue, out DodecahedronFace face)
        {
            // normal = Vector3.Normalize(normal);
            if(Generation != 0)
            {
                TruncatedIcosahedronMap prveGen = GetByGen((byte)(Generation - 1));
                prveGen.NearByDodecahedronFaceIndexOfNormal(normal, out index, out dotValue, out _);
                face = dodecahedronFaceList[(int)index];
                foreach(uint i in DodecahedronFaceNearByFace(index))
                {
                    DodecahedronFace next = dodecahedronFaceList[(int)i];
                    float dot = Vector3.Dot(next.Normal, normal);
                    if(dot > dotValue)
                    {
                        index = i;
                        dotValue = dot;
                        face = next;
                    }
                }
            }
            else
            {
                index = 0;
                dotValue = float.NegativeInfinity;
                face = default;
                for(uint i = 0; i < this.dodecahedronFaceList.Count; i++)
                {
                    DodecahedronFace next = dodecahedronFaceList[(int)i];
                    float dot = Vector3.Dot(next.Normal, normal);
                    if(dot > dotValue)
                    {
                        dotValue = dot;
                        index = i;
                        face = next;
                    }
                }
            }
        }

        public void NearByIcosahedronFaceIndexOfNormal(Vector3 normal, out uint index, out float dotValue, out IcosahedronFace face)
        {
            // normal = Vector3.Normalize(normal);
            if(Generation != 0)
            {
                TruncatedIcosahedronMap prveGen = GetByGen((byte)(Generation - 1));
                prveGen.NearByIcosahedronFaceIndexOfNormal(normal, out index, out dotValue, out _);
                face = icosahedronFaceList[(int)index];
                foreach(uint i in IcosahedronFaceNearByFace(index))
                {
                    IcosahedronFace next = icosahedronFaceList[(int)i];
                    float dot = Vector3.Dot(next.Normal, normal);
                    if(dot > dotValue)
                    {
                        index = i;
                        dotValue = dot;
                        face = next;
                    }
                }
            }
            else
            {
                index = 0;
                dotValue = float.NegativeInfinity;
                face = default;
                for(uint i = 0; i < this.dodecahedronFaceList.Count; i++)
                {
                    IcosahedronFace next = icosahedronFaceList[(int)i];
                    float dot = Vector3.Dot(next.Normal, normal);
                    if(dot > dotValue)
                    {
                        index = i;
                        dotValue = dot;
                        face = next;
                    }
                }
            }
        }

        public static TruncatedIcosahedronMap GetByGen(byte gen)
        {
            if(GenCaches.Count > gen)
            {
                return GenCaches[(int)gen];
            }
            else
            {
                TruncatedIcosahedronMap prveGen = GetByGen((byte)(gen - 1));
                TruncatedIcosahedronMap nextGen = new TruncatedIcosahedronMap(prveGen);
                nextGen.generation = gen;
                nextGen.icosahedronFaceList.Capacity = nextGen.icosahedronFaceList.Count << 2;
                nextGen.dodecahedronFaceList.Capacity = 42 + (nextGen.dodecahedronFaceList.Count - 12) * 3;
                for(int i = 0; i < nextGen.dodecahedronFaceList.Count; i++)
                {
                    DodecahedronFace face = prveGen.dodecahedronFaceList[i];
                    face.Clear();
                    nextGen.dodecahedronFaceList[i] = face;
                }
                Dictionary<ulong, uint> map = new Dictionary<ulong, uint>((nextGen.dodecahedronFaceList.Capacity - nextGen.dodecahedronFaceList.Count) << 1);
                for(int i = 0; i < prveGen.icosahedronFaceList.Count; i++)
                {
                    IcosahedronFace face = nextGen.icosahedronFaceList[i];
                    DodecahedronFace A = nextGen.dodecahedronFaceList[(int)face.PolygonVert0];
                    DodecahedronFace B = nextGen.dodecahedronFaceList[(int)face.PolygonVert1];
                    DodecahedronFace C = nextGen.dodecahedronFaceList[(int)face.PolygonVert2];
                    DodecahedronFace AB, BC, CA;
                    ulong scanCodeA = (((ulong)face.PolygonVert0) << 32) | ((ulong)face.PolygonVert1);
                    ulong scanCodeB = (((ulong)face.PolygonVert1) << 32) | ((ulong)face.PolygonVert0);
                    uint indexAB;
                    if(!map.TryGetValue(scanCodeA, out indexAB) && !map.TryGetValue(scanCodeB, out indexAB))
                    {
                        AB = new DodecahedronFace()
                        {
                            Normal = Vector3.Normalize(A.Normal + B.Normal)
                        };
                        indexAB = (uint)nextGen.dodecahedronFaceList.Count;
                        nextGen.dodecahedronFaceList.Add(AB);
                        map[scanCodeA] = indexAB;
                        map[scanCodeB] = indexAB;
                    }
                    else
                    {
                        AB = nextGen.dodecahedronFaceList[(int)indexAB];
                    }
                    scanCodeA = (((ulong)face.PolygonVert1) << 32) | ((ulong)face.PolygonVert2);
                    scanCodeB = (((ulong)face.PolygonVert2) << 32) | ((ulong)face.PolygonVert1);
                    uint indexBC;
                    if(!map.TryGetValue(scanCodeA, out indexBC) && !map.TryGetValue(scanCodeB, out indexBC))
                    {
                        BC = new DodecahedronFace()
                        {
                            Normal = Vector3.Normalize(B.Normal + C.Normal)
                        };
                        indexBC = (uint)nextGen.dodecahedronFaceList.Count;
                        nextGen.dodecahedronFaceList.Add(BC);
                        map[scanCodeA] = indexBC;
                        map[scanCodeB] = indexBC;
                    }
                    else
                    {
                        BC = nextGen.dodecahedronFaceList[(int)indexBC];
                    }
                    scanCodeA = (((ulong)face.PolygonVert2) << 32) | ((ulong)face.PolygonVert0);
                    scanCodeB = (((ulong)face.PolygonVert0) << 32) | ((ulong)face.PolygonVert2);
                    uint indexCA;
                    if(!map.TryGetValue(scanCodeA, out indexCA) && !map.TryGetValue(scanCodeB, out indexCA))
                    {
                        CA = new DodecahedronFace()
                        {
                            Normal = Vector3.Normalize(C.Normal + A.Normal)
                        };
                        indexCA = (uint)nextGen.dodecahedronFaceList.Count;
                        nextGen.dodecahedronFaceList.Add(CA);
                        map[scanCodeA] = indexCA;
                        map[scanCodeB] = indexCA;
                    }
                    else
                    {
                        CA = nextGen.dodecahedronFaceList[(int)indexCA];
                    }
                    
                    AB.Add((uint)i);
                    BC.Add((uint)i);
                    CA.Add((uint)i);
                    IcosahedronFace newFace = face;
                    newFace.PolygonVert0 = indexAB;
                    newFace.PolygonVert1 = indexBC;
                    newFace.PolygonVert2 = indexCA;
                    nextGen.icosahedronFaceList[i] = newFace;

                    A.Add((uint)nextGen.icosahedronFaceList.Count);
                    CA.Add((uint)nextGen.icosahedronFaceList.Count);
                    AB.Add((uint)nextGen.icosahedronFaceList.Count);
                    newFace.Normal = Vector3.Normalize(A.Normal + CA.Normal + AB.Normal);
                    newFace.PolygonVert0 = face.PolygonVert0;
                    newFace.PolygonVert1 = indexCA;
                    newFace.PolygonVert2 = indexAB;
                    nextGen.icosahedronFaceList.Add(newFace);

                    B.Add((uint)nextGen.icosahedronFaceList.Count);
                    AB.Add((uint)nextGen.icosahedronFaceList.Count);
                    BC.Add((uint)nextGen.icosahedronFaceList.Count);
                    newFace.Normal = Vector3.Normalize(B.Normal + AB.Normal + BC.Normal);
                    newFace.PolygonVert0 = face.PolygonVert1;
                    newFace.PolygonVert1 = indexAB;
                    newFace.PolygonVert2 = indexBC;
                    nextGen.icosahedronFaceList.Add(newFace);

                    C.Add((uint)nextGen.icosahedronFaceList.Count);
                    BC.Add((uint)nextGen.icosahedronFaceList.Count);
                    CA.Add((uint)nextGen.icosahedronFaceList.Count);
                    newFace.Normal = Vector3.Normalize(C.Normal + BC.Normal + CA.Normal);
                    newFace.PolygonVert0 = face.PolygonVert2;
                    newFace.PolygonVert1 = indexBC;
                    newFace.PolygonVert2 = indexCA;
                    nextGen.icosahedronFaceList.Add(newFace);
                    
                    nextGen.dodecahedronFaceList[(int)face.PolygonVert0] = A;
                    nextGen.dodecahedronFaceList[(int)face.PolygonVert1] = B;
                    nextGen.dodecahedronFaceList[(int)face.PolygonVert2] = C;
                    nextGen.dodecahedronFaceList[(int)indexAB] = AB;
                    nextGen.dodecahedronFaceList[(int)indexBC] = BC;
                    nextGen.dodecahedronFaceList[(int)indexCA] = CA;
                }
                nextGen.EstablishPolygon();
                GenCaches.Add(nextGen);
                return nextGen;
            }
        }
    }
}