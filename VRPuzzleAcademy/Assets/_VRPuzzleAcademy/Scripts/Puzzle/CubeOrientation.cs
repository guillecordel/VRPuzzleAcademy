using UnityEngine;

namespace VRPuzzleAcademy.Puzzle
{
    public readonly struct CubePose
    {
        public readonly int Face;
        public readonly int Turn;
        public CubePose(int face, int turn) { Face = face; Turn = turn; }
    }

    public static class CubeOrientation
    {
        public static Quaternion Rotation(CubePose pose)
        {
            var baseRotation = Quaternion.FromToRotation(PuzzlePieceFactory.FaceNormal(pose.Face), Vector3.up);
            var imageUp = baseRotation * PuzzlePieceFactory.FaceUp(pose.Face);
            var align = Vector3.SignedAngle(imageUp, Vector3.forward, Vector3.up);
            return Quaternion.AngleAxis(align + 90f * pose.Turn, Vector3.up) * baseRotation;
        }

        public static CubePose Nearest(Quaternion rotation)
        {
            var best = new CubePose(0, 0);
            var bestDot = -1f;
            for (var face = 0; face < 6; face++)
                for (var turn = 0; turn < 4; turn++)
                {
                    var candidate = new CubePose(face, turn);
                    var dot = Mathf.Abs(Quaternion.Dot(rotation, Rotation(candidate)));
                    if (dot <= bestDot) continue;
                    bestDot = dot;
                    best = candidate;
                }
            return best;
        }
    }
}
