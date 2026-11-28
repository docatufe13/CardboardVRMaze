using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Ftn.MinotaurMaze.EditorTools
{
    [CustomEditor(typeof(ChestMotion))]
    public sealed class ChestMotionEditor : Editor
    {
        const string WoodChestModelGuid = "1cc6cc20abc7a464a9dec49ee02361cf";

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var chest = (ChestMotion)target;

        }
    }
}
