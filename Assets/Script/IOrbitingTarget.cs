using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace SimpleSpaceFlight
{
    public interface IOrbitingTarget
    {
        double GraviteAtOneUnit { get;}
        double OrbitingRange { get; }
        double4x4 Transfrom { get; }
        double4x4 InvTransfrom { get; }
    }

    public class OrbitHrlper
    {

    }
}