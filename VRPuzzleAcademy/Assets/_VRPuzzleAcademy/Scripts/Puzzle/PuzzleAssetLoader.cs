using UnityEngine;

namespace VRPuzzleAcademy.Puzzle
{
    public static class PuzzleAssetLoader
    {
        public static bool TryLoad(string resourcePath, out PuzzleDefinition definition,
            out Texture2D atlas, out string error)
        {
            definition = null;
            atlas = null;
            var json = Resources.Load<TextAsset>(resourcePath);
            if (json == null)
            {
                error = $"No se encontró el puzzle '{resourcePath}'.";
                return false;
            }
            if (!PuzzleDefinition.TryParse(json.text, out definition, out error))
                return false;
            atlas = Resources.Load<Texture2D>(definition.atlasResourcePath);
            if (atlas == null)
            {
                error = $"No se encontró la ilustración '{definition.atlasResourcePath}'.";
                definition = null;
                return false;
            }
            error = null;
            return true;
        }
    }
}
