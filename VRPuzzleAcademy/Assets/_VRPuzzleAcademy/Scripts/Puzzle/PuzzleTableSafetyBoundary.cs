using UnityEngine;

namespace VRPuzzleAcademy.Puzzle
{
    /// <summary>
    /// Warns a room-scale user before their head enters the puzzle table. It has no collider and
    /// never writes the tracked head or XR Origin transforms.
    /// </summary>
    public sealed class PuzzleTableSafetyBoundary : MonoBehaviour
    {
        public const float DefaultMargin = .18f;
        public const float SafeStepOffset = .02f;
        private Transform trackedHead;
        private Vector2 tableSize;
        private LineRenderer warningLine;
        private CharacterController characterController;
        private float originalStepOffset;
        private bool controllerAdjusted;

        public bool IsWarningVisible => warningLine != null && warningLine.enabled;
        public Vector2 TableSize => tableSize;
        public float Margin { get; private set; } = DefaultMargin;
        public CharacterController CharacterController => characterController;

        public void Initialize(Transform head, Vector2 size, float margin = DefaultMargin)
        {
            trackedHead = head;
            tableSize = size;
            Margin = Mathf.Max(0f, margin);
            characterController = head != null ? head.GetComponentInParent<CharacterController>() : null;
            if (characterController != null)
            {
                originalStepOffset = characterController.stepOffset;
                characterController.stepOffset = Mathf.Min(characterController.stepOffset, SafeStepOffset);
                controllerAdjusted = true;
                Debug.Log($"[XR-SAFETY] stepOffset limitado de {originalStepOffset:F2} m a " +
                          $"{characterController.stepOffset:F2} m durante el puzzle.", this);
            }
            CreateWarningLine();
            RefreshWarning();
        }

        public static Vector3 ConstrainArtificialDelta(Vector3 localHeadPosition, Vector3 requestedLocalDelta,
            Vector2 size, float margin = DefaultMargin)
        {
            var result = requestedLocalDelta;
            result.y = 0f;
            var half = size * .5f + Vector2.one * Mathf.Max(0f, margin);
            var current = new Vector2(localHeadPosition.x, localHeadPosition.z);
            var next = current + new Vector2(result.x, result.z);
            var currentInside = IsInside(current, half);
            var nextInside = IsInside(next, half);
            if (nextInside && (!currentInside || next.sqrMagnitude < current.sqrMagnitude))
            {
                result.x = 0f;
                result.z = 0f;
            }
            return result;
        }

        public bool ContainsHeadInWarningArea()
        {
            if (trackedHead == null) return false;
            var local = transform.InverseTransformPoint(trackedHead.position);
            var half = tableSize * .5f + Vector2.one * Margin;
            return IsInside(new Vector2(local.x, local.z), half);
        }

        public void RefreshWarning()
        {
            if (warningLine != null) warningLine.enabled = ContainsHeadInWarningArea();
        }

        private void LateUpdate() => RefreshWarning();

        public void RestoreControllerSettings()
        {
            if (!controllerAdjusted || characterController == null) return;
            characterController.stepOffset = originalStepOffset;
            controllerAdjusted = false;
        }

        private void OnDestroy() => RestoreControllerSettings();

        private void CreateWarningLine()
        {
            var lineObject = new GameObject("Aviso de proximidad de la mesa", typeof(LineRenderer));
            lineObject.transform.SetParent(transform, false);
            warningLine = lineObject.GetComponent<LineRenderer>();
            warningLine.useWorldSpace = false;
            warningLine.loop = true;
            warningLine.positionCount = 4;
            warningLine.widthMultiplier = .018f;
            warningLine.sharedMaterial = PuzzleMaterialLibrary.Create("Límite de seguridad del puzzle");
            var half = tableSize * .5f + Vector2.one * Margin;
            warningLine.SetPositions(new[]
            {
                new Vector3(-half.x, .035f, -half.y), new Vector3(-half.x, .035f, half.y),
                new Vector3(half.x, .035f, half.y), new Vector3(half.x, .035f, -half.y)
            });
            var block = new MaterialPropertyBlock();
            block.SetColor("_BaseColor", new Color(1f, .32f, .04f, 1f));
            warningLine.SetPropertyBlock(block);
            warningLine.enabled = false;
        }

        private static bool IsInside(Vector2 point, Vector2 half) =>
            Mathf.Abs(point.x) <= half.x && Mathf.Abs(point.y) <= half.y;
    }
}
