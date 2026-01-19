using UnityEngine;
using System;
using UnityEngine.Rendering;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UIElements;

namespace SimpleSpaceFlight
{
    public abstract class RendererObjectDef : ScriptableObject
    {
        public abstract TransparentObject TransparentObject { get; }
    }

}