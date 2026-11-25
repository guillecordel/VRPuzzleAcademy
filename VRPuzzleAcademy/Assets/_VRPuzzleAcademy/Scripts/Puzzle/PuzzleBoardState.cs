using System;

namespace VRPuzzleAcademy.Puzzle
{
    public sealed class PuzzleBoardState
    {
        private readonly string[] occupants;
        private readonly CubePose[] poses;

        public PuzzleBoardState(int slotCount = 6)
        {
            if (slotCount <= 0) throw new ArgumentOutOfRangeException(nameof(slotCount));
            occupants = new string[slotCount];
            poses = new CubePose[slotCount];
        }

        public int OccupiedCount { get; private set; }
        public int SlotCount => occupants.Length;
        public string PieceAt(int slot) => occupants[slot];
        public CubePose PoseAt(int slot) => poses[slot];

        public bool TryPlace(string id, int slot, CubePose pose)
        {
            if (string.IsNullOrWhiteSpace(id) || slot < 0 || slot >= occupants.Length ||
                occupants[slot] != null || pose.Face < 0 || pose.Face >= 6 ||
                pose.Turn < 0 || pose.Turn >= 4)
                return false;
            for (var i = 0; i < occupants.Length; i++)
                if (string.Equals(occupants[i], id, StringComparison.OrdinalIgnoreCase))
                    return false;
            occupants[slot] = id;
            poses[slot] = pose;
            OccupiedCount++;
            return true;
        }

        public bool Remove(string id)
        {
            for (var i = 0; i < occupants.Length; i++)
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
