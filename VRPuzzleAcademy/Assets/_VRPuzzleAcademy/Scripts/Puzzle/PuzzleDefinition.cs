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
        public int row;
        public int column;
        public int rowCount;
        public float rowStart;
    }

    [Serializable]
    public sealed class PuzzleDefinition
    {
        public string animalId;
        public string displayName;
        public string atlasResourcePath;
        public int gridColumns;
        public int gridRows;
        public PuzzlePieceDefinition[] pieces;

        public bool TryValidate(out string error)
        {
            if (string.IsNullOrWhiteSpace(animalId) || string.IsNullOrWhiteSpace(displayName) ||
                string.IsNullOrWhiteSpace(atlasResourcePath))
            {
                error = "Faltan datos de identidad o textura del puzzle.";
                return false;
            }
            if (pieces == null || pieces.Length == 0)
            {
                error = "El puzzle debe definir al menos una pieza.";
                return false;
            }
            if ((gridColumns == 0) != (gridRows == 0) || gridColumns < 0 || gridRows < 0)
            {
                error = "Las dimensiones de la cuadrícula están incompletas o no son válidas.";
                return false;
            }
            var grid = gridColumns > 0 ? PuzzleGridLayout.Create(pieces.Length) : null;
            if (grid != null && (grid.Columns != gridColumns || grid.Rows != gridRows))
            {
                error = "Las dimensiones de la cuadrícula no corresponden al número de piezas.";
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
                if (piece.slot < 0 || piece.slot >= pieces.Length || !slots.Add(piece.slot) ||
                    piece.face < 0 || piece.face >= 6 || piece.turn < 0 || piece.turn >= 4)
                {
                    error = $"Posición, cara u orientación inválida en {piece.id}.";
                    return false;
                }
            }
            error = null;
            return true;
        }

        public static PuzzleDefinition Create(PuzzleImageSource image, PuzzleGridLayout grid)
        {
            if (image == null) throw new ArgumentNullException(nameof(image));
            if (grid == null) throw new ArgumentNullException(nameof(grid));
            var pieces = new PuzzlePieceDefinition[grid.Count];
            for (var i = 0; i < pieces.Length; i++)
            {
                var cell = grid.Cells[i];
                pieces[i] = new PuzzlePieceDefinition
                {
                    id = $"{image.id}-{i + 1}",
                    slot = i,
                    face = i % 6,
                    turn = 0,
                    row = cell.Row,
                    column = cell.Column,
                    rowCount = cell.RowCount,
                    rowStart = cell.RowStart
                };
            }
            return new PuzzleDefinition
            {
                animalId = image.id,
                displayName = image.displayName,
                atlasResourcePath = image.ResourcePath,
                gridColumns = grid.Columns,
                gridRows = grid.Rows,
                pieces = pieces
            };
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
