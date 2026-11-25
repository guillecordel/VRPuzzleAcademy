using System;

namespace VRPuzzleAcademy.Puzzle
{
    public sealed class PuzzleBoardState
    {
        private readonly string[] occupants = new string[6];
        private readonly CubePose[] poses = new CubePose[6];

        public int OccupiedCount { get; private set; }
        public string PieceAt(int slot) => occupants[slot];
        public CubePose PoseAt(int slot) => poses[slot];

        public bool TryPlace(string id, int slot, CubePose pose)
        {
            if (string.IsNullOrWhiteSpace(id) || slot < 0 || slot >= 6 ||
                occupants[slot] != null || pose.Face < 0 || pose.Face >= 6 ||
                pose.Turn < 0 || pose.Turn >= 4)
                return false;
            for (var i = 0; i < 6; i++)
                if (string.Equals(occupants[i], id, StringComparison.OrdinalIgnoreCase))
                    return false;
            occupants[slot] = id;
            poses[slot] = pose;
            OccupiedCount++;
            return true;
        }

        public bool Remove(string id)
        {
            for (var i = 0; i < 6; i++)
            {
                if (!string.Equals(occupants[i], id, StringComparison.OrdinalIgnoreCase)) continue;
                occupants[i] = null;
                OccupiedCount--;
                return true;
            }
            return false;
        }

        public void Reset()
        {
            Array.Clear(occupants, 0, occupants.Length);
            OccupiedCount = 0;
        }
    }
}
