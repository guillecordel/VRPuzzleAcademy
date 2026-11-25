using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VRPuzzleAcademy.Puzzle;

namespace VRPuzzleAcademy.Quiz
{
    public enum GamePhase { Welcome, Quiz, Puzzle, Victory, GameOver }

    [RequireComponent(typeof(Canvas))]
    public sealed class QuizGameController : MonoBehaviour
    {
        [SerializeField] private string questionBankResourcePath = "QuestionBanks/interfaces_usuario";
        [SerializeField] private TMP_Text welcomeStatus;
        [SerializeField] private string puzzleResourcePath = "Puzzles/lion";

        private QuizBank bank;
        private readonly List<QuizBank> availableBanks = new List<QuizBank>();
        private readonly List<string> bankPaths = new List<string>();
        private int selectedBankIndex;
        private TMP_Text bankLabel;
        private QuizSession session;
        private PieceRewardLedger rewards;
        private QuizView view;
        private GameObject[] welcomeItems;
        private Coroutine advanceCoroutine;
        private PuzzleManager puzzle;

        public GamePhase Phase { get; private set; } = GamePhase.Welcome;
        public bool CanEnterPuzzle => session != null && session.IsComplete && session.PieceCount == 6;

        private void Awake()
        {
            var canvas = GetComponent<Canvas>();
            if (canvas.renderMode != RenderMode.WorldSpace ||
                GetComponent<UnityEngine.XR.Interaction.Toolkit.UI.TrackedDeviceGraphicRaycaster>() == null)
            {
                ReportError("El Canvas XR del cuestionario no está configurado.");
                return;
            }

            foreach (var asset in Resources.LoadAll<TextAsset>("QuestionBanks"))
            {
                if (QuizBankLoader.TryParse(asset.text, out var parsedBank, out var error))
                {
                    availableBanks.Add(parsedBank);
                    bankPaths.Add($"QuestionBanks/{asset.name}");
                }
                else
                    ReportError($"{asset.name}: {error}");
            }
            if (availableBanks.Count == 0)
            {
                ReportError("No hay cuestionarios JSON válidos en Resources/QuestionBanks.");
                return;
            }

            var configuredIndex = bankPaths.IndexOf(questionBankResourcePath);
            selectedBankIndex = configuredIndex >= 0 ? configuredIndex : 0;
            if (configuredIndex < 0)
                ReportError($"No se encontró '{questionBankResourcePath}'; se seleccionó el primer cuestionario válido.");
            CreateWelcomeSelector();
            SelectBank(selectedBankIndex);

            welcomeItems = new GameObject[transform.childCount];
            for (var i = 0; i < welcomeItems.Length; i++)
                welcomeItems[i] = transform.GetChild(i).gameObject;

            var panel = new GameObject("Quiz Panel", typeof(RectTransform), typeof(Image), typeof(QuizView));
            panel.transform.SetParent(transform, false);
            view = panel.GetComponent<QuizView>();
            view.Initialize();
            view.AnswerSelected += SubmitAnswer;
            view.RestartRequested += RestartQuiz;
            view.PuzzleRequested += () => EnterPuzzle();
            panel.SetActive(false);
        }

        private void SelectBank(int index)
        {
            if (Phase != GamePhase.Welcome) return;
            selectedBankIndex = index;
            questionBankResourcePath = bankPaths[index];
            bank = availableBanks[index];
            rewards = new PieceRewardLedger();
            rewards.PieceAwarded += number => Debug.Log($"[QUIZ] Pieza {number}/6 concedida.", this);
            session = new QuizSession(bank, rewards);
            bankLabel.text = $"Asignatura: {bank.subject}";
        }

        private void CreateWelcomeSelector()
        {
            if (welcomeStatus != null)
                welcomeStatus.rectTransform.anchoredPosition = new Vector2(0f, -235f);
            var labelObject = new GameObject("Banco seleccionado", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(transform, false);
            var labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchoredPosition = new Vector2(0f, -165f);
            labelRect.sizeDelta = new Vector2(590f, 65f);
            bankLabel = labelObject.GetComponent<TextMeshProUGUI>();
            bankLabel.fontSize = 28f;
            bankLabel.color = Color.white;
            bankLabel.alignment = TextAlignmentOptions.Center;
            bankLabel.raycastTarget = false;
            if (availableBanks.Count < 2) return;

            CreateSelectorButton("Asignatura anterior", "<", -355f, () =>
                SelectBank((selectedBankIndex + availableBanks.Count - 1) % availableBanks.Count));
            CreateSelectorButton("Asignatura siguiente", ">", 355f, () =>
                SelectBank((selectedBankIndex + 1) % availableBanks.Count));
        }

        private void CreateSelectorButton(string name, string caption, float x, UnityEngine.Events.UnityAction action)
        {
            var buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image),
                typeof(Button), typeof(QuizAnswerPointerFeedback));
            buttonObject.transform.SetParent(transform, false);
            var rect = buttonObject.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(x, -165f);
            rect.sizeDelta = new Vector2(100f, 65f);
            var button = buttonObject.GetComponent<Button>();
            button.transition = Selectable.Transition.None;
            buttonObject.GetComponent<QuizAnswerPointerFeedback>().ResetVisual();
            button.onClick.AddListener(action);
            var textObject = new GameObject("Flecha", typeof(RectTransform), typeof(TextMeshProUGUI));
            textObject.transform.SetParent(buttonObject.transform, false);
            textObject.GetComponent<RectTransform>().sizeDelta = new Vector2(95f, 60f);
            var text = textObject.GetComponent<TextMeshProUGUI>();
            text.text = caption;
            text.fontSize = 32f;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
        }

        public bool StartQuiz()
        {
            if (session == null)
            {
                ReportError("No hay un cuestionario válido para comenzar.");
                return false;
            }
            if (Phase != GamePhase.Welcome)
                return false;

            foreach (var item in welcomeItems) item.SetActive(false);
            Phase = GamePhase.Quiz;
            view.gameObject.SetActive(true);
            view.EnableAnswers();
            view.ShowQuestion(session);
            Debug.Log($"[QUIZ] Inicio: {session.Subject}.", this);
            return true;
        }

        public void RestartQuiz()
        {
            if (session == null || Phase == GamePhase.Welcome)
                return;
            if (advanceCoroutine != null)
            {
                StopCoroutine(advanceCoroutine);
                advanceCoroutine = null;
            }
            session.Reset();
            Phase = GamePhase.Quiz;
            view.EnableAnswers();
            view.ShowQuestion(session);
            Debug.Log("[QUIZ] Partida reiniciada.", this);
        }

        public bool EnterPuzzle()
        {
            if (Phase != GamePhase.Puzzle || !CanEnterPuzzle || puzzle != null)
                return false;
            var stage = new GameObject("Puzzle Stage", typeof(PuzzleManager));
            puzzle = stage.GetComponent<PuzzleManager>();
            puzzle.PuzzleResourcePath = puzzleResourcePath;
            if (!puzzle.Initialize(GetComponent<Canvas>(), session.PieceCount, session.Subject,
                RestartGame, OnPuzzleSolved, out var error))
            {
                DestroyPuzzleObject(stage);
                puzzle = null;
                view.ShowPuzzleError(error);
                Debug.LogError($"[PUZZLE] {error}", this);
                return false;
            }
            view.gameObject.SetActive(false);
            return true;
        }

        public void RestartGame()
        {
            if (session == null) return;
            if (advanceCoroutine != null)
            {
                StopCoroutine(advanceCoroutine);
                advanceCoroutine = null;
            }
            if (puzzle != null)
            {
                DestroyPuzzleObject(puzzle.gameObject);
                puzzle = null;
            }
            session.Reset();
            Phase = GamePhase.Welcome;
            view.gameObject.SetActive(false);
            foreach (var item in welcomeItems) item.SetActive(true);
            Debug.Log("[QUIZ] Partida reiniciada desde bienvenida.", this);
        }

        private void OnPuzzleSolved()
        {
            Phase = GamePhase.Victory;
            Debug.Log("[PUZZLE] Puzzle Resuelto.", this);
        }

        private static void DestroyPuzzleObject(GameObject gameObject)
        {
            if (Application.isPlaying) Destroy(gameObject);
            else DestroyImmediate(gameObject);
        }

        private void SubmitAnswer(int answerIndex)
        {
            if (Phase != GamePhase.Quiz || advanceCoroutine != null)
                return;
            var result = session.Submit(answerIndex);
            if (result == AnswerResult.Incorrect)
            {
                view.ShowAnswerResult(answerIndex, false, "Incorrecto. Inténtalo de nuevo.", session.PieceCount);
                Debug.Log($"[QUIZ] Respuesta incorrecta en pregunta {session.CurrentIndex + 1}.", this);
            }
            else if (result == AnswerResult.Correct)
            {
                var explanation = session.CurrentQuestion.explanation;
                view.ShowAnswerResult(answerIndex, true,
                    string.IsNullOrWhiteSpace(explanation) ? "¡Correcto! Has conseguido una pieza." : $"¡Correcto! {explanation}",
                    session.PieceCount);
                Debug.Log($"[QUIZ] Respuesta correcta en pregunta {session.CurrentIndex + 1}; piezas {session.PieceCount}/6.", this);
                if (session.IsComplete)
                {
                    Phase = GamePhase.Puzzle;
                    view.ShowPuzzleReady();
                }
                else
                    advanceCoroutine = StartCoroutine(AdvanceAfterFeedback());
            }
        }

        private IEnumerator AdvanceAfterFeedback()
        {
            yield return new WaitForSeconds(2f);
            advanceCoroutine = null;
            if (Phase == GamePhase.Quiz && session.Advance())
                view.ShowQuestion(session);
        }

        private void ReportError(string message)
        {
            if (welcomeStatus != null)
                welcomeStatus.text = $"Error de cuestionario: {message}";
            Debug.LogError($"[QUIZ] {message}", this);
        }
    }
}
