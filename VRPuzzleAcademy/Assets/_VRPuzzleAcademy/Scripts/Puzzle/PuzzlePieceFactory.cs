using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace VRPuzzleAcademy.Puzzle
{
    public static class PuzzlePieceFactory
    {
        public const float Side = 0.16f;

        public static PuzzlePiece Create(string id, Vector3 position, Transform parent = null)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = $"Pieza {id}";
            cube.transform.SetParent(parent, false);
            cube.transform.position = position;
            cube.transform.localScale = Vector3.one * Side;
            var body = cube.AddComponent<Rigidbody>();
            body.mass = 0.25f;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.linearDamping = 2f;
            body.angularDamping = 3f;
            var grab = cube.AddComponent<XRGrabInteractable>();
            grab.movementType = XRBaseInteractable.MovementType.Kinematic;
            grab.useDynamicAttach = true;
            grab.throwOnDetach = false;
            grab.interactionLayers = 1;
            var piece = cube.AddComponent<PuzzlePiece>();
            piece.Initialize(id);
            return piece;
        }
    }
}
