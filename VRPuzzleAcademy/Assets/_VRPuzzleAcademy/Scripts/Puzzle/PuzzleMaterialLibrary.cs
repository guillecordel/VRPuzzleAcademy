using System;
using UnityEngine;

namespace VRPuzzleAcademy.Puzzle
{
    public static class PuzzleMaterialLibrary
    {
        public const string ResourcePath = "PuzzleImages/PuzzleSurface";

        public static Material Create(string name)
        {
            var template = Resources.Load<Material>(ResourcePath);
            if (template == null || template.shader == null || !template.shader.isSupported)
                throw new InvalidOperationException("Falta el material URP compatible del puzzle en Resources/PuzzleImages/PuzzleSurface.");
            var material = new Material(template) { name = name };
            return material;
        }
    }
}
