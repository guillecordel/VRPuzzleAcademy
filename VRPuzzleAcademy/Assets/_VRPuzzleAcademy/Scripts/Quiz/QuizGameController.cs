using System.Collections;
using System.Collections.Generic;
using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VRPuzzleAcademy.Puzzle;

namespace VRPuzzleAcademy.Quiz
{
    public enum GamePhase { Welcome, Quiz, PuzzleAssembly, PuzzleSolved, GameOver }

    [RequireComponent(typeof(Canvas))]
    public sealed class QuizGameController : MonoBehaviour
    {
        [SerializeField] private string questionBankResourcePath = "QuestionBanks/interfaces_usuario";
        [SerializeField] private TMP_Text welcomeStatus;
        [SerializeField] private string puzzleImageCatalogResourcePath = "PuzzleImages/puzzles";

        private QuizBank bank;
        private PuzzleImageCatalog puzzleCatalog;
        private PuzzleImageSource selectedPuzzleImage;
        private readonly System.Random puzzleRandom = new System.Random();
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
        public PuzzleImageSource SelectedPuzzleImage => selectedPuzzleImage;
        public string CurrentSubject => session?.Subject;
        public QuizQuestion CurrentQuestion => session?.CurrentQuestion;
        public int CurrentQuestionNumber => session == null ? 0 : session.CurrentIndex + 1;
        public int QuestionCount => session?.QuestionCount ?? 0;
        public int CorrectAnswerCount => session?.PieceCount ?? 0;
        public PuzzleManager CurrentPuzzle => puzzle;
        public event Action ReturnedToWelcome;
        public void AnswerQuestion(int answerIndex) => SubmitAnswer(answerIndex);
        public bool ConfigureExternalBank(QuizBank externalBank, out string error)
        {
            error = null;
            if (Phase != GamePhase.Welcome)
            {
                error = "Solo se puede elegir examen desde la bienvenida.";
                return false;
            }
            if (!QuizBankLoader.TryParse(JsonUtility.ToJson(externalBank), out var validated, out error))
                return false;
            bank = validated;
            rewards = new PieceRewardLedger();
            rewards.PieceAwarded += number => Debug.Log($"[QUIZ] Pieza {number}/{bank.questions.Length} concedida.", this);
            session = new QuizSession(bank, rewards);
            if (bankLabel != null) bankLabel.text = $"Asignatura: {bank.subject}";
            return true;
        }
        public bool CanEnterPuzzle => session != null && session.IsComplete &&
                                      session.PieceCount == session.QuestionCount && puzzle != null &&
                                      puzzle.SpawnedPieceCount == session.QuestionCount;

        public void SetWelcomeScreenVisible(bool visible)
        {
            if (welcomeItems == null) return;
            foreach (var item in welcomeItems)
                if (item != null) item.SetActive(visible);
        }

        private void Awake()
        {
            var canvas = GetComponent<Canvas>();
            if (canvas.renderMode != RenderMode.WorldSpace ||
                GetComponent<UnityEngine.XR.Interaction.Toolkit.UI.TrackedDeviceGraphicRaycaster>() == null)
            {
                ReportError("El Canvas XR del cuestionario no está configurado.");
                return;
            }

            if (!PuzzleImageCatalogLoader.TryLoad(puzzleImageCatalogResourcePath, out puzzleCatalog, out var catalogError))
            {
                ReportError(catalogError);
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

        private void Start()
        {
            var portalType = AppDomain.CurrentDomain.GetAssemblies()
                .Select(assembly => assembly.GetType("VRPuzzleAcademy.Catalog.RolePortalController"))
                .FirstOrDefault(type => type != null);
            if (portalType != null && GetComponent(portalType) == null)
                gameObject.AddComponent(portalType);
        }

        private void SelectBank(int index)
        {
            if (Phase != GamePhase.Welcome) return;
            selectedBankIndex = index;
            questionBankResourcePath = bankPaths[index];
            bank = availableBanks[index];
            rewards = new PieceRewardLedger();
            rewards.PieceAwarded += number => Debug.Log($"[QUIZ] Pieza {number}/{bank.questions.Length} concedida.", this);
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
            if (!CreatePuzzleStage()) return false;

            SetWelcomeScreenVisible(false);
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
            DestroyPuzzleStage();
            session.Reset();
            if (!CreatePuzzleStage())
            {
                view.ShowPuzzleError("No se pudo preparar una nueva partida.");
                return;
            }
            Phase = GamePhase.Quiz;
            view.EnableAnswers();
            view.ShowQuestion(session);
            Debug.Log("[QUIZ] Partida reiniciada.", this);
        }

        public bool EnterPuzzle()
        {
            if (Phase != GamePhase.Quiz || !CanEnterPuzzle) return false;
            return EnterPuzzleAssembly();
        }

        private bool EnterPuzzleAssembly()
        {
            if (puzzle == null || !CanEnterPuzzle || puzzle.AssemblyUIVisible) return false;
            puzzle.ShowAssemblyUI(true);
            view.gameObject.SetActive(false);
            Phase = GamePhase.PuzzleAssembly;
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
                DestroyPuzzleStage();
            session.Reset();
            Phase = GamePhase.Welcome;
            view.gameObject.SetActive(false);
            SetWelcomeScreenVisible(true);
            ReturnedToWelcome?.Invoke();
            Debug.Log("[QUIZ] Partida reiniciada desde bienvenida.", this);
        }

        private void OnPuzzleSolved()
        {
            Phase = GamePhase.PuzzleSolved;
            Debug.Log("[PUZZLE] Puzzle Resuelto.", this);
        }

        private bool CreatePuzzleStage()
        {
            if (puzzleCatalog == null || puzzleCatalog.imageSources == null || puzzleCatalog.imageSources.Length == 0)
            {
                view?.ShowPuzzleError("No hay imágenes válidas para una partida nueva.");
                return false;
            }
            selectedPuzzleImage = puzzleCatalog.SelectRandom(puzzleRandom);
            var stage = new GameObject("Puzzle Stage", typeof(PuzzleManager));
            puzzle = stage.GetComponent<PuzzleManager>();
            if (!puzzle.Initialize(GetComponent<Canvas>(), session.QuestionCount, session.Subject,
                selectedPuzzleImage, RestartGame, OnPuzzleSolved, out var error))
            {
                Debug.LogError($"[PUZZLE] {error}", this);
                DestroyPuzzleObject(stage);
                puzzle = null;
                return false;
            }
            rewards.PieceAwarded += OnPieceAwarded;
            Debug.Log($"[PUZZLE] Imagen fijada para esta partida: {selectedPuzzleImage.id}.", this);
            return true;
        }

        private void OnPieceAwarded(int pieceNumber)
        {
            if (puzzle == null || !puzzle.SpawnRewardPiece(pieceNumber))
                Debug.LogError($"[PUZZLE] No se pudo materializar la recompensa {pieceNumber}.", this);
        }

        private void DestroyPuzzleStage()
        {
            if (rewards != null) rewards.PieceAwarded -= OnPieceAwarded;
            if (puzzle == null) return;
            DestroyPuzzleObject(puzzle.gameObject);
            puzzle = null;
            selectedPuzzleImage = null;
        }

        private static void DestroyPuzzleObject(GameObject gameObject)
        {
            if (Application.isPlaying) Destroy(gameObject);
            else DestroyImmediate(gameObject);
        }

        private void OnDestroy() => DestroyPuzzleStage();

        private void SubmitAnswer(int answerIndex)
        {
            if (Phase != GamePhase.Quiz || advanceCoroutine != null)
                return;
            var result = session.Submit(answerIndex);
            if (result == AnswerResult.Incorrect)
            {
                view.ShowAnswerResult(answerIndex, false, "Incorrecto. Inténtalo de nuevo.",
                    session.PieceCount, session.QuestionCount);
                Debug.Log($"[QUIZ] Respuesta incorrecta en pregunta {session.CurrentIndex + 1}.", this);
            }
            else if (result == AnswerResult.Correct)
            {
                var explanation = session.CurrentQuestion.explanation;
                view.ShowAnswerResult(answerIndex, true,
                    string.IsNullOrWhiteSpace(explanation) ? "¡Correcto! Has conseguido una pieza." : $"¡Correcto! {explanation}",
                    session.PieceCount, session.QuestionCount);
                Debug.Log($"[QUIZ] Respuesta correcta en pregunta {session.CurrentIndex + 1}; piezas {session.PieceCount}/{session.QuestionCount}.", this);
                if (session.IsComplete)
                {
                    view.ShowPuzzleReady(session.QuestionCount);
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
