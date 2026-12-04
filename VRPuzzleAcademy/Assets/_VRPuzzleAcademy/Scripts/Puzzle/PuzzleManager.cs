using System;
using UnityEngine;
using UnityEngine.UI;

namespace VRPuzzleAcademy.Puzzle
{
    public sealed class PuzzleManager : MonoBehaviour
    {
        private PuzzleDefinition definition;
        private PuzzleGridLayout layout;
        private PuzzleBoard board;
        private PuzzleSafetyFloor safetyFloor;
        private PuzzlePiece[] pieces;
        private bool[] spawned;
        private PuzzleUIController ui;
        private Texture2D generatedAtlas;
        private Action onRestart;
        private Action onSolved;
        private bool solved;

        public PuzzleBoard Board => board;
        public PuzzleSafetyFloor SafetyFloor => safetyFloor;
        public PuzzlePiece[] Pieces => pieces;
        public int SpawnedPieceCount { get; private set; }
        public PuzzleDefinition Definition => definition;
        public PuzzleImageSource SelectedImage { get; private set; }
        public bool AssemblyUIVisible => ui != null && ui.gameObject.activeSelf;
        public bool AssemblyEnabled { get; private set; }

        public bool Initialize(Canvas canvas, int pieceCount, string subject, PuzzleImageSource image,
            Action restart, Action solvedCallback, out string error)
        {
            if (pieceCount <= 0)
            {
                error = "El cuestionario no tiene preguntas para construir el puzzle.";
                return false;
            }
            if (canvas == null || canvas.worldCamera == null)
            {
                error = "Falta la cámara XR del Canvas.";
                return false;
            }
            if (image == null)
            {
                error = "No se eligió una imagen para esta partida.";
                return false;
            }

            SelectedImage = image;
            var source = Resources.Load<Texture2D>(image.ResourcePath);
            if (source == null)
            {
                error = $"No se encontró la imagen '{image.ResourcePath}'.";
                return false;
            }

            layout = PuzzleGridLayout.Create(pieceCount);
            definition = PuzzleDefinition.Create(image, layout);
            if (!definition.TryValidate(out error)) return false;
            try { generatedAtlas = PuzzleImageTiler.CreateContainedAtlas(source, layout); }
            catch (Exception exception)
            {
                error = $"No se pudieron dividir los fragmentos de {image.displayName}: {exception.Message}";
                return false;
            }

            onRestart = restart;
            onSolved = solvedCallback;
            var cameraTransform = canvas.worldCamera.transform;
            var forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
            if (forward.sqrMagnitude < .01f) forward = Vector3.forward;
            var boardObject = new GameObject("Tablero y base de piezas", typeof(PuzzleBoard));
            boardObject.transform.SetParent(transform, false);
            var tableHeight = Mathf.Clamp(cameraTransform.position.y - .85f, .60f, .75f);
            boardObject.transform.SetPositionAndRotation(
                cameraTransform.position + forward * .72f + Vector3.up * (tableHeight + .005f - cameraTransform.position.y),
                Quaternion.LookRotation(forward, Vector3.up));
            board = boardObject.GetComponent<PuzzleBoard>();
            board.Initialize(pieceCount);
            board.ConfigurePlayerBoundary(cameraTransform);
            var floorObject = new GameObject("SafetyFloor invisible", typeof(BoxCollider),
                typeof(PuzzleSafetyFloor));
            floorObject.transform.SetParent(transform, true);
            safetyFloor = floorObject.GetComponent<PuzzleSafetyFloor>();
            safetyFloor.Initialize(board);
            pieces = new PuzzlePiece[pieceCount];
            spawned = new bool[pieceCount];

            var panel = new GameObject("Puzzle UI", typeof(RectTransform), typeof(Image),
                typeof(PuzzleUIController));
            panel.transform.SetParent(canvas.transform, false);
            ui = panel.GetComponent<PuzzleUIController>();
            ui.Initialize(definition.displayName, subject, pieceCount);
            ui.CheckRequested += () => Check();
            ui.RestartRequested += Restart;
            panel.SetActive(false);
            Debug.Log($"[PUZZLE] Partida seleccionada: {image.id}; {pieceCount} preguntas y slots vacíos.", this);
            error = null;
            return true;
        }

        public bool SpawnRewardPiece(int pieceNumber)
        {
            var index = pieceNumber - 1;
            if (AssemblyEnabled || pieces == null || index < 0 || index >= pieces.Length || spawned[index] ||
                index != SpawnedPieceCount)
                return false;

            var spec = definition.pieces[index];
            var piece = PuzzlePieceFactory.Create(spec, generatedAtlas, layout.Cells[index], layout,
                board.StorageSpawnPosition(index), transform, false);
            piece.transform.rotation = board.transform.rotation * CubeOrientation.Rotation(
                new CubePose(UnityEngine.Random.Range(0, 6), UnityEngine.Random.Range(0, 4)));
            board.AttachPiece(piece);
            safetyFloor.Register(piece, index);
            pieces[index] = piece;
            spawned[index] = true;
            SpawnedPieceCount++;
            Debug.Log($"[PUZZLE] Recompensa {pieceNumber}/{pieces.Length}: {spec.id} cae hacia la base azul.", this);
            return true;
        }

        public void ShowAssemblyUI(bool visible)
        {
            AssemblyEnabled = visible;
            board?.SetAssemblyVisible(visible);
            safetyFloor?.SetAssemblyEnabled(visible);
            if (pieces != null)
                foreach (var piece in pieces)
                    if (piece != null) piece.SetGrabbable(visible);
            if (ui != null) ui.gameObject.SetActive(visible);
        }

        public PuzzleCheckResult Check()
        {
            if (!AssemblyEnabled) return PuzzleCheckResult.Incomplete;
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
            if (ui != null)
            {
                if (Application.isPlaying) Destroy(ui.gameObject);
                else DestroyImmediate(ui.gameObject);
            }
            PuzzlePieceFactory.ReleaseAtlas(generatedAtlas);
        }
    }
}
