using System;
using System.Collections.Generic;
using UnityEngine;

namespace VRPuzzleAcademy.Puzzle
{
    [Serializable]
    public sealed class PuzzlePieceDefinition
    {
        public string id;
        public int slot;
        public int face;
        public int turn;
    }

    [Serializable]
    public sealed class PuzzleDefinition
    {
        public string animalId;
        public string displayName;
        public string atlasResourcePath;
        public PuzzlePieceDefinition[] pieces;

        public bool TryValidate(out string error)
        {
            if (string.IsNullOrWhiteSpace(animalId) || string.IsNullOrWhiteSpace(displayName) ||
                string.IsNullOrWhiteSpace(atlasResourcePath))
            {
                error = "Faltan datos de identidad o textura del puzzle.";
                return false;
            }
            if (pieces == null || pieces.Length != 6)
            {
                error = "El puzzle debe definir exactamente seis piezas.";
                return false;
            }
            var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var slots = new HashSet<int>();
            foreach (var piece in pieces)
            {
                if (piece == null || string.IsNullOrWhiteSpace(piece.id) || !ids.Add(piece.id))
                {
                    error = "Los identificadores de pieza deben ser únicos y no vacíos.";
                    return false;
                }
                if (piece.slot < 0 || piece.slot >= 6 || !slots.Add(piece.slot) ||
                    piece.face < 0 || piece.face >= 6 || piece.turn < 0 || piece.turn >= 4)
                {
                    error = $"Posición, cara u orientación inválida en {piece.id}.";
                    return false;
                }
            }
            error = null;
            return true;
        }

        public static bool TryParse(string json, out PuzzleDefinition definition, out string error)
        {
            definition = null;
            if (string.IsNullOrWhiteSpace(json))
            {
                error = "El JSON del puzzle está vacío.";
                return false;
            }
            try { definition = JsonUtility.FromJson<PuzzleDefinition>(json); }
            catch (ArgumentException exception)
            {
                error = $"JSON del puzzle incorrecto: {exception.Message}";
                return false;
            }
            if (definition == null)
            {
                error = "El JSON del puzzle no contiene una definición.";
                return false;
            }
            if (!definition.TryValidate(out error))
            {
                definition = null;
                return false;
            }
            return true;
        }
    }
}
