using System.Collections.Generic;
using UnityEngine;

namespace VRPuzzleAcademy.Puzzle
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class PuzzleSafetyFloor : MonoBehaviour
    {
        public const float DefaultTopHeight = .04f;
        public const float DefaultRecoveryLimit = -.60f;
        public static readonly Vector3 DefaultSize = new Vector3(3f, .08f, 2.5f);

        [SerializeField] private float recoveryLimit = DefaultRecoveryLimit;
        private readonly Dictionary<PuzzlePiece, int> pieces = new Dictionary<PuzzlePiece, int>();
        private PuzzleBoard board;
        private bool assemblyEnabled;

        public float TopHeight { get; private set; }
        public float RecoveryLimit => recoveryLimit;
        public int RegisteredPieceCount => pieces.Count;
        public int RecoveryCount { get; private set; }
        public BoxCollider FloorCollider { get; private set; }

        public void Initialize(PuzzleBoard puzzleBoard, float topHeight = DefaultTopHeight,
            float lostPieceLimit = DefaultRecoveryLimit)
        {
            board = puzzleBoard;
            TopHeight = topHeight;
            recoveryLimit = Mathf.Min(lostPieceLimit, topHeight - .25f);
            transform.SetPositionAndRotation(
                new Vector3(board.transform.position.x, topHeight - DefaultSize.y * .5f,
                    board.transform.position.z),
                Quaternion.identity);
            transform.localScale = Vector3.one;
            FloorCollider = GetComponent<BoxCollider>();
            FloorCollider.isTrigger = false;
            FloorCollider.size = DefaultSize;
        }

        public void Register(PuzzlePiece piece, int storageIndex)
        {
            if (piece == null || board == null || storageIndex < 0 ||
                storageIndex >= board.State.SlotCount)
                return;
            pieces[piece] = storageIndex;
        }

        public void SetAssemblyEnabled(bool enabled)
        {
            assemblyEnabled = enabled;
            foreach (var pair in pieces)
                if (pair.Key != null) pair.Key.SetGrabbable(enabled);
        }

        public bool RecoverNow(PuzzlePiece piece)
        {
            if (piece == null || piece.IsHeld || board == null ||
                !pieces.TryGetValue(piece, out var storageIndex))
                return false;

            board.RemoveFromSlot(piece);
            var body = piece.GetComponent<Rigidbody>();
            body.isKinematic = false;
            body.useGravity = true;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            piece.transform.position = board.StorageSpawnPosition(storageIndex);
            piece.SetGrabbable(assemblyEnabled);
            RecoveryCount++;
            Debug.Log($"[PUZZLE] {piece.PieceId} recuperada sobre la base azul sin alterar recompensas ni slots.", this);
            return true;
        }

        private void FixedUpdate()
        {
            foreach (var pair in pieces)
                if (pair.Key != null && pair.Key.transform.position.y < recoveryLimit)
                    RecoverNow(pair.Key);
        }
    }
}
