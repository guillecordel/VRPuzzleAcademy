using System;
using UnityEngine;
using UnityEngine.UI;

namespace VRPuzzleAcademy.Puzzle
{
    public sealed class PuzzleManager : MonoBehaviour
    {
        [SerializeField] private string puzzleResourcePath = "Puzzles/lion";
        private PuzzleDefinition definition;
        private PuzzleBoard board;
        private PuzzlePiece[] pieces;
        private PuzzleUIController ui;
        private Action onRestart;
        private Action onSolved;
        private bool solved;

        public PuzzleBoard Board => board;
        public PuzzlePiece[] Pieces => pieces;
        public PuzzleDefinition Definition => definition;
        public string PuzzleResourcePath
        {
            get => puzzleResourcePath;
            set => puzzleResourcePath = value;
        }

        public bool Initialize(Canvas canvas, int rewardCount, string subject,
            Action restart, Action solvedCallback, out string error)
        {
            if (rewardCount != 6)
            {
                error = "El rompecabezas requiere seis piezas conseguidas.";
                return false;
            }
            if (canvas == null || canvas.worldCamera == null)
            {
                error = "Falta la cámara XR del Canvas.";
                return false;
            }
            if (!PuzzleAssetLoader.TryLoad(puzzleResourcePath, out definition, out var atlas, out error))
                return false;
            onRestart = restart;
            onSolved = solvedCallback;

            var cameraTransform = canvas.worldCamera.transform;
            var forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
            if (forward.sqrMagnitude < .01f) forward = Vector3.forward;
            var boardObject = new GameObject("Tablero 3x2", typeof(PuzzleBoard));
            boardObject.transform.SetParent(transform, false);
            boardObject.transform.SetPositionAndRotation(
                cameraTransform.position + forward * .72f - Vector3.up * .48f,
                Quaternion.LookRotation(forward, Vector3.up));
            board = boardObject.GetComponent<PuzzleBoard>();
            board.Initialize();
            pieces = new PuzzlePiece[6];
            for (var i = 0; i < 6; i++)
            {
                var local = new Vector3(i < 3 ? -.48f : .48f, .092f,
                    (1 - i % 3) * .18f);
                var position = board.transform.TransformPoint(local);
                var piece = PuzzlePieceFactory.Create(definition.pieces[i], atlas, position, transform);
                var startPose = new CubePose((definition.pieces[i].face + 1) % 6, (i + 1) % 4);
                piece.transform.rotation = board.transform.rotation * CubeOrientation.Rotation(startPose);
                board.AttachPiece(piece);
                pieces[i] = piece;
            }

            var panel = new GameObject("Puzzle UI", typeof(RectTransform), typeof(Image),
                typeof(PuzzleUIController));
            panel.transform.SetParent(canvas.transform, false);
            ui = panel.GetComponent<PuzzleUIController>();
            ui.Initialize(definition.displayName, subject);
            ui.CheckRequested += () => Check();
            ui.RestartRequested += Restart;
            Debug.Log($"[PUZZLE] Iniciado {definition.displayName} para {subject} con seis piezas.", this);
            error = null;
            return true;
        }

        public PuzzleCheckResult Check()
        {
            var result = PuzzleValidator.Check(definition, board?.State);
            ui?.ShowResult(result);
            Debug.Log($"[PUZZLE] Comprobar: {result}.", this);
            if (result == PuzzleCheckResult.Solved && !solved)
            {
                solved = true;
                onSolved?.Invoke();
            }
            return result;
        }

        private void Restart() => onRestart?.Invoke();

        private void OnDestroy()
        {
            if (ui == null) return;
            if (Application.isPlaying) Destroy(ui.gameObject);
            else DestroyImmediate(ui.gameObject);
        }
    }
}
