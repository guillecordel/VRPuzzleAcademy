namespace VRPuzzleAcademy.Puzzle
{
    public enum PuzzleCheckResult
    {
        Incomplete,
        IncorrectPosition,
        IncorrectFace,
        IncorrectRotation,
        Solved
    }

    public static class PuzzleValidator
    {
        public static PuzzleCheckResult Check(PuzzleDefinition definition, PuzzleBoardState board)
        {
            if (definition == null || definition.pieces == null || board == null ||
                board.SlotCount != definition.pieces.Length ||
                board.OccupiedCount != definition.pieces.Length)
                return PuzzleCheckResult.Incomplete;
            foreach (var piece in definition.pieces)
                if (board.PieceAt(piece.slot) != piece.id)
                    return PuzzleCheckResult.IncorrectPosition;
            foreach (var piece in definition.pieces)
                if (board.PoseAt(piece.slot).Face != piece.face)
                    return PuzzleCheckResult.IncorrectFace;
            foreach (var piece in definition.pieces)
                if (board.PoseAt(piece.slot).Turn != piece.turn)
                    return PuzzleCheckResult.IncorrectRotation;
            return PuzzleCheckResult.Solved;
        }
    }
}
