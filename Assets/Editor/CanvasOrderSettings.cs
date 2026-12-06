/*************************************************************************
 *  Copyright © 2026 Mogoson All rights reserved.
 *------------------------------------------------------------------------
 *  File         :  CanvasOrderSettings.cs
 *  Description  :  Default.
 *------------------------------------------------------------------------
 *  Author       :  Mogoson
 *  Version      :  1.0.0
 *  Date         :  12/06/2026
 *  Description  :  Initial development version.
 *************************************************************************/

using System;
using UnityEngine;

namespace MGS.Canvas.Editor
{
    public class CanvasOrderSettings : ScriptableObject
    {
        public CanvasOrderOption[] options;
    }

    [Serializable]
    public struct CanvasOrderOption
    {
        public string name;
        public int value;
    }
}