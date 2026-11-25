using System;
using System.Collections.Generic;
using UnityEngine;

namespace VRPuzzleAcademy.Puzzle
{
    public readonly struct PuzzleGridCell
    {
        public readonly int Slot;
        public readonly int Row;
        public readonly int Column;
        public readonly int RowCount;
        public readonly float RowStart;

        public PuzzleGridCell(int slot, int row, int column, int rowCount, float rowStart)
        {
            Slot = slot;
            Row = row;
            Column = column;
            RowCount = rowCount;
            RowStart = rowStart;
        }

        public Rect UvRect(int columns, int rows)
        {
            var minY = (rows - 1 - Row) / (float)rows;
            return new Rect((RowStart + Column) / (float)columns, minY,
                1f / columns, 1f / rows);
        }
    }

    public sealed class PuzzleGridLayout
    {
        private PuzzleGridLayout(int count, int columns, int rows, PuzzleGridCell[] cells)
        {
            Count = count;
            Columns = columns;
            Rows = rows;
            Cells = cells;
        }

        public int Count { get; }
        public int Columns { get; }
        public int Rows { get; }
        public IReadOnlyList<PuzzleGridCell> Cells { get; }
        public float AspectRatio => Columns / (float)Rows;

        public static PuzzleGridLayout Create(int count)
        {
            if (count <= 0)
                throw new ArgumentOutOfRangeException(nameof(count), "El puzzle necesita al menos una pieza.");

            var columns = ChooseColumns(count);
            var rows = Mathf.CeilToInt(count / (float)columns);
            var cells = new List<PuzzleGridCell>(count);
            var slot = 0;
            for (var row = 0; row < rows; row++)
            {
                var rowCount = Mathf.Min(columns, count - slot);
                var rowStart = (columns - rowCount) * .5f;
                for (var column = 0; column < rowCount; column++)
                    cells.Add(new PuzzleGridCell(slot++, row, column, rowCount, rowStart));
            }
            return new PuzzleGridLayout(count, columns, rows, cells.ToArray());
        }

        private static int ChooseColumns(int count)
        {
            if (count == 6) return 3;

            var desiredAspect = 1.5f;
            var bestDivisor = 0;
            var bestError = float.MaxValue;
            for (var candidate = 1; candidate <= count; candidate++)
            {
                if (count % candidate != 0) continue;
                var aspect = candidate / (float)(count / candidate);
                var error = Mathf.Abs(Mathf.Log(aspect / desiredAspect));
                if (error >= bestError) continue;
                bestError = error;
                bestDivisor = candidate;
            }

            if (bestDivisor != 0)
            {
                var rectangularAspect = bestDivisor / (float)(count / bestDivisor);
                if (rectangularAspect >= .75f && rectangularAspect <= 2.25f)
                    return bestDivisor;
            }
            return Mathf.Max(1, Mathf.CeilToInt(Mathf.Sqrt(count * desiredAspect)));
        }
    }
}
