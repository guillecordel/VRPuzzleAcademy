using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace VRPuzzleAcademy.Puzzle
{
    [RequireComponent(typeof(BoxCollider), typeof(Rigidbody), typeof(XRGrabInteractable))]
    public sealed class PuzzlePiece : MonoBehaviour
    {
        [SerializeField] private string pieceId;
        private Rigidbody body;
        private XRGrabInteractable grab;

        public string PieceId => pieceId;
        public int CorrectSlot { get; internal set; }
        public int CorrectFace { get; internal set; }
        public bool IsHeld => grab != null && grab.isSelected;
        public bool IsSnapped { get; internal set; }
        public event Action<PuzzlePiece> Grabbed;
        public event Action<PuzzlePiece> Released;

        public void Initialize(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("El identificador de pieza es obligatorio.", nameof(id));
            pieceId = id;
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            grab = GetComponent<XRGrabInteractable>();
            grab.selectEntered.AddListener(OnGrabbed);
            grab.selectExited.AddListener(OnReleased);
        }

        private void OnDestroy()
        {
            if (grab == null) return;
            grab.selectEntered.RemoveListener(OnGrabbed);
            grab.selectExited.RemoveListener(OnReleased);
        }

        private void OnGrabbed(UnityEngine.XR.Interaction.Toolkit.SelectEnterEventArgs args)
        {
            IsSnapped = false;
            Grabbed?.Invoke(this);
        }

        private void OnReleased(UnityEngine.XR.Interaction.Toolkit.SelectExitEventArgs args)
        {
            Released?.Invoke(this);
            if (!IsSnapped)
            {
                body.isKinematic = false;
                body.useGravity = true;
            }
        }

        private void LateUpdate()
        {
            if (!IsHeld && !IsSnapped && body != null && body.isKinematic)
            {
                body.isKinematic = false;
                body.useGravity = true;
            }
        }
    }
}
