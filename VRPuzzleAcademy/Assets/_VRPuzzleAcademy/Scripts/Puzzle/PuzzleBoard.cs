using System.Collections.Generic;
using UnityEngine;

namespace VRPuzzleAcademy.Puzzle
{
    public sealed class PuzzleBoard : MonoBehaviour
    {
        public const float SnapRadius = .20f;
        private const float BoardSpacing = .172f;
        private const float StorageSpacing = .20f;
        private PuzzleBoardState state = new PuzzleBoardState();
        private readonly List<PuzzlePiece> pieces = new List<PuzzlePiece>();
        private Transform[] slotTargets = new Transform[0];
        private Renderer[] markers = new Renderer[0];
        private PuzzlePiece selectedPiece;
        private bool initialized;
        private static Material markerMaterial;
        public bool AssemblyVisible { get; private set; }

        public void SetAssemblyVisible(bool visible)
        {
            AssemblyVisible = visible;
            foreach (var marker in markers)
                if (marker != null) marker.enabled = visible;
        }

        public PuzzleBoardState State => state;
        public PuzzleGridLayout Layout { get; private set; }
        public PuzzlePieceStorageArea StorageArea { get; private set; }
        public PuzzleTableSafetyBoundary PlayerBoundary { get; private set; }
        public Vector2 TableSize { get; private set; }
        public Vector3 SlotPosition(int slot) => slotTargets[slot].position;
        public Vector3 StoragePosition(int pieceIndex)
        {
            var cell = Layout.Cells[pieceIndex];
            var storageColumns = Layout.Columns;
            var storageRows = Mathf.CeilToInt(Layout.Count / (float)storageColumns);
            var storageWidth = storageColumns * StorageSpacing + .04f;
            var boardWidth = Layout.Columns * BoardSpacing + PuzzlePieceFactory.Side;
            var tableWidth = storageWidth + .20f + boardWidth;
            var storageCenterX = -tableWidth * .5f + storageWidth * .5f;
            var column = cell.RowStart + cell.Column;
            var localX = storageCenterX + (column - (storageColumns - 1) * .5f) * StorageSpacing;
            var localZ = ((storageRows - 1) * .5f - cell.Row) * StorageSpacing;
            return transform.TransformPoint(new Vector3(localX, .013f + PuzzlePieceFactory.Side * .5f, localZ));
        }

        public Vector3 StorageSpawnPosition(int pieceIndex) =>
            StoragePosition(pieceIndex) + transform.up * .42f;

        public void Initialize(int slotCount = 6)
        {
            if (initialized) return;
            initialized = true;
            Layout = PuzzleGridLayout.Create(slotCount);
            state = new PuzzleBoardState(slotCount);
            slotTargets = new Transform[slotCount];
            markers = new Renderer[slotCount];

            var storageColumns = Layout.Columns;
            var storageRows = Mathf.CeilToInt(slotCount / (float)storageColumns);
            var storageWidth = storageColumns * StorageSpacing + .04f;
            var storageDepth = storageRows * StorageSpacing + .04f;
            var boardWidth = Layout.Columns * BoardSpacing + PuzzlePieceFactory.Side;
            var boardDepth = Layout.Rows * BoardSpacing + PuzzlePieceFactory.Side;
            var tableWidth = storageWidth + .20f + boardWidth;
            var tableDepth = Mathf.Max(storageDepth, boardDepth) + .12f;
            TableSize = new Vector2(tableWidth, tableDepth);
            var storageCenterX = -tableWidth * .5f + storageWidth * .5f;
            var boardCenterX = tableWidth * .5f - boardWidth * .5f;

            var table = GameObject.CreatePrimitive(PrimitiveType.Cube);
            table.name = "Mesa de montaje";
            table.layer = Physics.IgnoreRaycastLayer;
            table.transform.SetParent(transform, false);
            table.transform.localPosition = new Vector3(0f, -.055f, 0f);
            table.transform.localScale = new Vector3(tableWidth, .10f, tableDepth);
            SetColor(table.GetComponent<Renderer>(), new Color(.28f, .20f, .15f));

            var storage = GameObject.CreatePrimitive(PrimitiveType.Cube);
            storage.name = "Base azul de piezas ganadas";
            storage.layer = Physics.IgnoreRaycastLayer;
            storage.transform.SetParent(transform, false);
            storage.transform.localPosition = new Vector3(storageCenterX, .001f, 0f);
            storage.transform.localScale = new Vector3(storageWidth, .024f, storageDepth);
            StorageArea = storage.AddComponent<PuzzlePieceStorageArea>();
            SetColor(storage.GetComponent<Renderer>(), new Color(.06f, .28f, .92f));

            for (var i = 0; i < slotCount; i++)
            {
                var cell = Layout.Cells[i];
                var column = cell.RowStart + cell.Column;
                var x = boardCenterX + (column - (Layout.Columns - 1) * .5f) * BoardSpacing;
                var z = ((Layout.Rows - 1) * .5f - cell.Row) * BoardSpacing;
                var marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
                marker.name = $"Slot vacío {i}";
                marker.layer = Physics.IgnoreRaycastLayer;
                marker.transform.SetParent(transform, false);
                marker.transform.localPosition = new Vector3(x, .001f, z);
                marker.transform.localScale = new Vector3(.165f, .012f, .165f);
                markers[i] = marker.GetComponent<Renderer>();
                var target = new GameObject($"Snap point vacío {i}").transform;
                target.SetParent(transform, false);
                target.localPosition = marker.transform.localPosition + Vector3.up * .088f;
                slotTargets[i] = target;
                UpdateMarker(i);
            }
            SetAssemblyVisible(false);
        }

        public void ConfigurePlayerBoundary(Transform trackedHead)
        {
            if (!initialized || trackedHead == null || PlayerBoundary != null) return;
            PlayerBoundary = gameObject.AddComponent<PuzzleTableSafetyBoundary>();
            PlayerBoundary.Initialize(trackedHead, TableSize);
        }

        public void AttachPiece(PuzzlePiece piece)
        {
            if (piece == null || pieces.Contains(piece)) return;
            pieces.Add(piece);
            piece.Grabbed += OnGrabbed;
            piece.Released += OnReleased;
        }

        public bool RemoveFromSlot(PuzzlePiece piece)
        {
            if (piece == null) return false;
            for (var i = 0; i < slotTargets.Length; i++)
            {
                if (state.PieceAt(i) != piece.PieceId) continue;
                state.Remove(piece.PieceId);
                piece.IsSnapped = false;
                UpdateMarker(i);
                return true;
            }
            piece.IsSnapped = false;
            return false;
        }

        public bool TrySnap(PuzzlePiece piece)
        {
            if (!initialized || piece == null || piece.IsHeld) return false;
            var bestSlot = -1;
            var bestDistance = SnapRadius;
            for (var i = 0; i < slotTargets.Length; i++)
            {
                var distance = Vector3.Distance(piece.transform.position, SlotPosition(i));
                if (distance >= bestDistance) continue;
                bestDistance = distance;
                bestSlot = i;
            }
            if (bestSlot < 0 || bestSlot != piece.CorrectSlot || state.PieceAt(bestSlot) != null)
                return false;
            var pose = CubeOrientation.Nearest(Quaternion.Inverse(transform.rotation) * piece.transform.rotation);
            if (!state.TryPlace(piece.PieceId, bestSlot, pose)) return false;
            var body = piece.GetComponent<Rigidbody>();
            if (!body.isKinematic)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
            body.isKinematic = true;
            piece.IsSnapped = true;
            piece.transform.SetPositionAndRotation(SlotPosition(bestSlot), transform.rotation * CubeOrientation.Rotation(pose));
            UpdateMarker(bestSlot);
            Debug.Log($"[PUZZLE] {piece.PieceId} encajada en su slot {bestSlot}, cara {pose.Face}, giro {pose.Turn}.", this);
            return true;
        }

        private void OnGrabbed(PuzzlePiece piece)
        {
            RemoveFromSlot(piece);
            selectedPiece = piece;
            for (var i = 0; i < slotTargets.Length; i++) UpdateMarker(i);
        }

        private void OnReleased(PuzzlePiece piece)
        {
            selectedPiece = null;
            TrySnap(piece);
            for (var i = 0; i < slotTargets.Length; i++) UpdateMarker(i);
        }

        private void UpdateMarker(int slot)
        {
            var color = state.PieceAt(slot) != null ? new Color(.9f, .65f, .18f) :
                selectedPiece != null ? new Color(.25f, .52f, .95f) : new Color(.18f, .65f, .53f);
            if (markers[slot] != null) SetColor(markers[slot], color);
        }

        private static void SetColor(Renderer renderer, Color color)
        {
            if (markerMaterial == null)
                markerMaterial = PuzzleMaterialLibrary.Create("Marcadores del puzzle");
            renderer.sharedMaterial = markerMaterial;
            var block = new MaterialPropertyBlock();
            block.SetColor("_BaseColor", color);
            renderer.SetPropertyBlock(block);
        }

        private void OnDestroy()
        {
            PlayerBoundary?.RestoreControllerSettings();
            foreach (var piece in pieces)
            {
                if (piece == null) continue;
                piece.Grabbed -= OnGrabbed;
                piece.Released -= OnReleased;
            }
        }
    }
}
