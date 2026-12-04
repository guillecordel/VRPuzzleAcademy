using System.Collections;
using UnityEngine;
using UnityEngine.XR;

namespace VRPuzzleAcademy.Catalog
{
    public readonly struct MenuPlacementPose
    {
        public Vector3 Position { get; }
        public Quaternion Rotation { get; }

        public MenuPlacementPose(Vector3 position, Quaternion rotation)
        {
            Position = position;
            Rotation = rotation;
        }
    }

    /// <summary>Places the shared world-space Canvas once, after XR head tracking is valid.</summary>
    public sealed class InitialMenuPlacement : MonoBehaviour
    {
        public const float DefaultDistance = 1.7f;
        private Canvas canvas;
        private Coroutine placementRoutine;

        public bool IsPlaced { get; private set; }
        public float Distance { get; private set; } = DefaultDistance;

        public void Initialize(Canvas targetCanvas, float distance = DefaultDistance)
        {
            canvas = targetCanvas;
            Distance = Mathf.Clamp(distance, 1.5f, 2f);
            if (placementRoutine != null) StopCoroutine(placementRoutine);
            placementRoutine = StartCoroutine(PlaceAfterTracking());
        }

        public static MenuPlacementPose CalculatePose(Vector3 cameraPosition, Vector3 cameraForward,
            float distance = DefaultDistance)
        {
            var horizontal = Vector3.ProjectOnPlane(cameraForward, Vector3.up);
            if (horizontal.sqrMagnitude < .0001f) horizontal = Vector3.forward;
            horizontal.Normalize();
            var position = cameraPosition + horizontal * Mathf.Clamp(distance, 1.5f, 2f);
            position.y = cameraPosition.y;
            return new MenuPlacementPose(position, Quaternion.LookRotation(horizontal, Vector3.up));
        }

        public bool PlaceNow(Transform cameraTransform)
        {
            if (IsPlaced || canvas == null || cameraTransform == null) return false;
            var pose = CalculatePose(cameraTransform.position, cameraTransform.forward, Distance);
            canvas.transform.SetPositionAndRotation(pose.Position, pose.Rotation);
            IsPlaced = true;
            Debug.Log($"[XR-MENU] Canvas colocado una vez a {Distance:F1} m de la pose de cabeza válida.", this);
            return true;
        }

        private IEnumerator PlaceAfterTracking()
        {
            var consecutiveTrackedFrames = 0;
            while (!IsPlaced)
            {
                var head = InputDevices.GetDeviceAtXRNode(XRNode.Head);
                var tracked = head.isValid &&
                              head.TryGetFeatureValue(CommonUsages.isTracked, out var isTracked) && isTracked &&
                              head.TryGetFeatureValue(CommonUsages.devicePosition, out _) &&
                              head.TryGetFeatureValue(CommonUsages.deviceRotation, out _);
                consecutiveTrackedFrames = tracked ? consecutiveTrackedFrames + 1 : 0;
                if (consecutiveTrackedFrames >= 2 && canvas != null && canvas.worldCamera != null)
                {
                    PlaceNow(canvas.worldCamera.transform);
                    yield break;
                }
                yield return null;
            }
        }

        private void OnDestroy()
        {
            if (placementRoutine != null) StopCoroutine(placementRoutine);
        }
    }
}
