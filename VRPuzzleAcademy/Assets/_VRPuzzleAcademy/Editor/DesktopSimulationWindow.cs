using System.Linq;
using UnityEditor;
using UnityEditor.PackageManager.UI;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;
using UnityEngine.XR.Interaction.Toolkit.UI;
using VRPuzzleAcademy.Puzzle;
using VRPuzzleAcademy.Quiz;

namespace VRPuzzleAcademy.Editor
{
    [InitializeOnLoad]
    public sealed class DesktopSimulationWindow : EditorWindow
    {
        private const string MenuPath = "VR Puzzle Academy/Testing/Desktop Simulation";
        private const string PreferenceKey = "VRPuzzleAcademy.DesktopSimulation.Enabled";
        private const string SampleRoot = "Assets/Samples/XR Interaction Toolkit/3.3.2";
        private static double nextSimulatorCheck;
        private static DesktopSimulationWindow window;
        private int pieceIndex;
        private int slotIndex;
        private int face;
        private int turn;

        static DesktopSimulationWindow()
        {
            EditorApplication.update += UpdateSimulator;
        }

        [MenuItem(MenuPath)]
        private static void Toggle()
        {
            var enabled = !EditorPrefs.GetBool(PreferenceKey);
            EditorPrefs.SetBool(PreferenceKey, enabled);
            Menu.SetChecked(MenuPath, enabled);
            if (enabled) EnsureSampleImported();
            if (!enabled && EditorApplication.isPlaying)
            {
                foreach (var simulator in Object.FindObjectsByType<XRInteractionSimulator>(FindObjectsSortMode.None))
                    if (simulator.gameObject.name == "XR Interaction Simulator [Editor only]")
                        Object.Destroy(simulator.gameObject);
            }
            GetWindow<DesktopSimulationWindow>("M4 Desktop Simulation").Show();
        }

        [MenuItem(MenuPath, true)]
        private static bool ValidateMenu()
        {
            Menu.SetChecked(MenuPath, EditorPrefs.GetBool(PreferenceKey));
            return true;
        }

        private static void EnsureSampleImported()
        {
            if (FindSimulatorPrefab() != null) return;
            var sample = Sample.FindByPackage("com.unity.xr.interaction.toolkit", string.Empty)
                .FirstOrDefault(item => item.displayName == "XR Interaction Simulator");
            if (string.IsNullOrEmpty(sample.displayName))
            {
                Debug.LogError("[DESKTOP] XRI 3.3.2 no ofrece el sample XR Interaction Simulator.");
                EditorPrefs.SetBool(PreferenceKey, false);
                return;
            }
            if (!sample.isImported)
                sample.Import(Sample.ImportOptions.OverridePreviousImports);
            AssetDatabase.Refresh();
        }

        private static GameObject FindSimulatorPrefab()
        {
            foreach (var guid in AssetDatabase.FindAssets("XR Interaction Simulator t:Prefab", new[] { SampleRoot }))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                if (prefab != null && prefab.GetComponent<XRInteractionSimulator>() != null)
                    return prefab;
            }
            return null;
        }

        private static void UpdateSimulator()
        {
            if (window != null) window.Repaint();
            if (!EditorPrefs.GetBool(PreferenceKey) || !EditorApplication.isPlaying ||
                EditorApplication.timeSinceStartup < nextSimulatorCheck)
                return;
            nextSimulatorCheck = EditorApplication.timeSinceStartup + 1d;
            if (Object.FindFirstObjectByType<QuizGameController>() == null ||
                Object.FindFirstObjectByType<XRInteractionSimulator>() != null)
                return;
            var prefab = FindSimulatorPrefab();
            if (prefab != null)
            {
                Object.Instantiate(prefab).name = "XR Interaction Simulator [Editor only]";
                Debug.Log("[DESKTOP] XR Interaction Simulator activado con el XR Origin existente.");
            }
        }

        private void OnEnable() => window = this;
        private void OnDisable()
        {
            if (window == this) window = null;
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Simulación de escritorio M4", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Modo", EditorPrefs.GetBool(PreferenceKey) ? "Activo" : "Inactivo");
            if (!EditorApplication.isPlaying)
            {
                EditorGUILayout.HelpBox("Abre MainScene y pulsa Play. El sample oficial mueve los dispositivos simulados; el XRUIInputModule existente acepta ratón. Esta ventana ofrece controles de depuración si la UI no recibe el clic.", MessageType.Info);
                return;
            }

            var game = Object.FindFirstObjectByType<QuizGameController>();
            if (game == null)
            {
                EditorGUILayout.HelpBox("No se encontró QuizGameController. Abre MainScene.", MessageType.Warning);
                return;
            }
            var stage = game.CurrentPuzzle;
            var pieces = stage?.Pieces;
            var board = stage?.Board;
            EditorGUILayout.LabelField("Estado", game.Phase.ToString());
            EditorGUILayout.LabelField("Asignatura", game.CurrentSubject ?? "—");
            EditorGUILayout.LabelField("Pregunta", $"{game.CurrentQuestionNumber}/{game.QuestionCount}");
            EditorGUILayout.LabelField("Aciertos", game.CorrectAnswerCount.ToString());
            EditorGUILayout.LabelField("Piezas generadas", (stage?.SpawnedPieceCount ?? 0).ToString());
            EditorGUILayout.LabelField("Piezas en base", pieces == null ? "0" : pieces.Count(piece => piece != null && piece.HasLandedInStorage && !piece.IsSnapped).ToString());
            EditorGUILayout.LabelField("Piezas agarrables", pieces == null ? "0" : pieces.Count(piece => piece != null && piece.IsGrabbable).ToString());
            EditorGUILayout.LabelField("Imagen", game.SelectedPuzzleImage?.displayName ?? "—");
            EditorGUILayout.LabelField("Slots", board == null ? "—" :
                string.Join(" | ", Enumerable.Range(0, board.State.SlotCount).Select(i => $"{i}:{board.State.PieceAt(i) ?? "vacío"}")));
            EditorGUILayout.LabelField("UI XR", Object.FindObjectsByType<XRUIInputModule>(FindObjectsSortMode.None).Length.ToString());

            EditorGUI.BeginDisabledGroup(!EditorPrefs.GetBool(PreferenceKey));
            if (game.Phase == GamePhase.Welcome)
            {
                if (GUILayout.Button("Asignatura siguiente")) ClickNamedButton("Asignatura siguiente");
                if (GUILayout.Button("Comenzar (OnClick real)")) ClickNamedButton("Start Button");
            }
            if (game.Phase == GamePhase.Quiz && game.CurrentQuestion != null)
            {
                EditorGUILayout.LabelField(game.CurrentQuestion.prompt, EditorStyles.wordWrappedLabel);
                for (var i = 0; i < game.CurrentQuestion.answers.Length; i++)
                {
                    var answer = i;
                    if (GUILayout.Button($"{i + 1}. {game.CurrentQuestion.answers[i]}")) game.AnswerQuestion(answer);
                }
                if (GUILayout.Button("Simular incorrecta"))
                    game.AnswerQuestion(Enumerable.Range(0, 4).First(i => i != game.CurrentQuestion.correctIndex));
                if (GUILayout.Button("Simular correcta")) game.AnswerQuestion(game.CurrentQuestion.correctIndex);
                if (game.CanEnterPuzzle && GUILayout.Button("Entrar al montaje")) game.EnterPuzzle();
            }
            if (game.Phase == GamePhase.PuzzleAssembly && pieces != null && board != null)
            {
                pieceIndex = EditorGUILayout.IntSlider("Pieza", pieceIndex, 0, pieces.Length - 1);
                slotIndex = EditorGUILayout.IntSlider("Slot", slotIndex, 0, board.State.SlotCount - 1);
                face = EditorGUILayout.IntSlider("Cara", face, 0, 5);
                turn = EditorGUILayout.IntSlider("Giro", turn, 0, 3);
                if (GUILayout.Button("Colocar pieza (snap real)")) DebugPlacePiece(pieces[pieceIndex], board);
                if (GUILayout.Button("Comprobar solución")) stage.Check();
            }
            if (GUILayout.Button("Reiniciar a WELCOME")) game.RestartGame();
            EditorGUI.EndDisabledGroup();
        }

        private static void ClickNamedButton(string name)
        {
            var button = GameObject.Find(name)?.GetComponent<Button>();
            if (button != null) button.onClick.Invoke();
            else Debug.LogWarning($"[DESKTOP] No se encontró el botón activo '{name}'.");
        }

        private void DebugPlacePiece(PuzzlePiece piece, PuzzleBoard board)
        {
            if (piece == null || piece.IsSnapped)
            {
                Debug.LogWarning("[DESKTOP] Elige una pieza ganada que no esté encajada.");
                return;
            }
            var previousPosition = piece.transform.position;
            var previousRotation = piece.transform.rotation;
            piece.transform.SetPositionAndRotation(board.SlotPosition(slotIndex),
                board.transform.rotation * CubeOrientation.Rotation(new CubePose(face, turn)));
            var snapped = board.TrySnap(piece);
            if (!snapped) piece.transform.SetPositionAndRotation(previousPosition, previousRotation);
            Debug.Log($"[DESKTOP] Snap de {piece.PieceId} en slot {slotIndex}: {snapped}.");
        }
    }
}
