using System.Collections.Generic;
using UnityEngine;

namespace VRPuzzleAcademy.Puzzle
{
    public sealed class PuzzleBoard : MonoBehaviour
    {
        public const float SnapRadius = .20f;
        private readonly PuzzleBoardState state = new PuzzleBoardState();
        private readonly List<PuzzlePiece> pieces = new List<PuzzlePiece>();
        private readonly Transform[] slotTargets = new Transform[6];
        private readonly Renderer[] markers = new Renderer[6];
        private PuzzlePiece selectedPiece;
        private bool initialized;
        private static Material markerMaterial;

        public PuzzleBoardState State => state;
        public Vector3 SlotPosition(int slot) => slotTargets[slot].position;

        public void Initialize()
        {
            if (initialized) return;
            initialized = true;
            var table = GameObject.CreatePrimitive(PrimitiveType.Cube);
            table.name = "Mesa del puzzle";
            table.transform.SetParent(transform, false);
            table.transform.localPosition = new Vector3(0f, -.055f, 0f);
            table.transform.localScale = new Vector3(1.35f, .10f, .64f);
            SetColor(table.GetComponent<Renderer>(), new Color(.25f, .19f, .14f));

            for (var i = 0; i < 6; i++)
            {
                var marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
                marker.name = $"Casilla {i}";
                marker.transform.SetParent(transform, false);
                marker.transform.localPosition = new Vector3((i % 3 - 1) * .172f, .001f,
                    (i < 3 ? .086f : -.086f));
                marker.transform.localScale = new Vector3(.165f, .012f, .165f);
                markers[i] = marker.GetComponent<Renderer>();
                var target = new GameObject($"Centro pieza {i}").transform;
                target.SetParent(transform, false);
                target.localPosition = marker.transform.localPosition + Vector3.up * .088f;
                slotTargets[i] = target;
                UpdateMarker(i);
            }
        }

        public void AttachPiece(PuzzlePiece piece)
        {
            if (pieces.Contains(piece)) return;
            pieces.Add(piece);
            piece.Grabbed += OnGrabbed;
            piece.Released += OnReleased;
        }

        public bool TrySnap(PuzzlePiece piece)
        {
            if (!initialized || piece == null || piece.IsHeld) return false;
            var bestSlot = -1;
            var bestDistance = SnapRadius;
            for (var i = 0; i < 6; i++)
            {
                var distance = Vector3.Distance(piece.transform.position, SlotPosition(i));
                if (distance >= bestDistance) continue;
                bestDistance = distance;
                bestSlot = i;
            }
            if (bestSlot < 0) return false;
            if (state.PieceAt(bestSlot) != null) return false;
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
            Debug.Log($"[PUZZLE] {piece.PieceId} colocada en casilla {bestSlot}, cara {pose.Face}, giro {pose.Turn}.", this);
            return true;
        }

        private void OnGrabbed(PuzzlePiece piece)
        {
            for (var i = 0; i < 6; i++)
                if (state.PieceAt(i) == piece.PieceId)
                {
                    state.Remove(piece.PieceId);
                    UpdateMarker(i);
                    break;
                }
            selectedPiece = piece;
            for (var i = 0; i < 6; i++) UpdateMarker(i);
        }

        private void OnReleased(PuzzlePiece piece)
        {
            selectedPiece = null;
            TrySnap(piece);
            for (var i = 0; i < 6; i++) UpdateMarker(i);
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
                markerMaterial = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            renderer.sharedMaterial = markerMaterial;
            var block = new MaterialPropertyBlock();
            block.SetColor("_BaseColor", color);
            renderer.SetPropertyBlock(block);
        }

        private void OnDestroy()
        {
            foreach (var piece in pieces)
            {
                if (piece == null) continue;
                piece.Grabbed -= OnGrabbed;
                piece.Released -= OnReleased;
            }
        }
    }
}
