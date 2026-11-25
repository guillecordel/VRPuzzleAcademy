using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace VRPuzzleAcademy.Quiz
{
    public sealed class QuizView : MonoBehaviour
    {
        private TMP_Text subjectLabel;
        private TMP_Text progressLabel;
        private TMP_Text promptLabel;
        private TMP_Text feedbackLabel;
        private TMP_Text piecesLabel;
        private readonly Button[] answerButtons = new Button[4];
        private readonly TMP_Text[] answerLabels = new TMP_Text[4];
        private readonly QuizAnswerPointerFeedback[] pointerFeedback = new QuizAnswerPointerFeedback[4];
        private Button puzzleButton;
        private bool initialized;

        public event Action<int> AnswerSelected;
        public event Action RestartRequested;
        public event Action PuzzleRequested;
        public Button[] AnswerButtons => answerButtons;
        public Button PuzzleButton => puzzleButton;

        public void Initialize()
        {
            if (initialized) return;
            initialized = true;
            var rect = GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(900f, 540f);
            var background = GetComponent<Image>();
            background.color = new Color(0.055f, 0.09f, 0.14f, 0.98f);
            background.raycastTarget = false;

            subjectLabel = CreateText("Asignatura", new Vector2(-65f, 220f), new Vector2(650f, 55f), 32f);
            progressLabel = CreateText("Progreso", new Vector2(-280f, 170f), new Vector2(300f, 48f), 26f);
            piecesLabel = CreateText("Piezas", new Vector2(285f, 170f), new Vector2(270f, 48f), 26f);
            promptLabel = CreateText("Enunciado", new Vector2(0f, 93f), new Vector2(820f, 120f), 30f);
            feedbackLabel = CreateText("Feedback", new Vector2(0f, -222f), new Vector2(820f, 78f), 26f);

            for (var i = 0; i < answerButtons.Length; i++)
            {
                var index = i;
                var button = CreateButton($"Respuesta {i + 1}", new Vector2(i % 2 == 0 ? -208f : 208f,
                    i < 2 ? -30f : -135f), new Vector2(400f, 90f));
                answerButtons[i] = button;
                answerLabels[i] = CreateText("Texto", Vector2.zero, new Vector2(370f, 84f), 24f, button.transform);
                pointerFeedback[i] = button.GetComponent<QuizAnswerPointerFeedback>();
                button.onClick.AddListener(() => AnswerSelected?.Invoke(index));
            }

            var restart = CreateButton("Reiniciar", new Vector2(357f, 223f), new Vector2(110f, 56f));
            CreateText("Texto", Vector2.zero, new Vector2(105f, 52f), 19f, restart.transform).text = "Reiniciar";
            restart.onClick.AddListener(() => RestartRequested?.Invoke());
            puzzleButton = CreateButton("Entrar al puzzle", new Vector2(0f, -75f), new Vector2(470f, 100f));
            CreateText("Texto", Vector2.zero, new Vector2(450f, 90f), 30f, puzzleButton.transform)
                .text = "Entrar al puzzle";
            puzzleButton.onClick.AddListener(() => PuzzleRequested?.Invoke());
            puzzleButton.gameObject.SetActive(false);
        }

        public void ShowQuestion(QuizSession session)
        {
            subjectLabel.text = session.Subject;
            progressLabel.text = $"Pregunta {session.CurrentIndex + 1} de {session.QuestionCount}";
            piecesLabel.text = $"Piezas: {session.PieceCount}/{session.QuestionCount}";
            promptLabel.text = session.CurrentQuestion.prompt;
            feedbackLabel.text = "Selecciona una respuesta.";
            for (var i = 0; i < answerButtons.Length; i++)
            {
                answerLabels[i].text = session.CurrentQuestion.answers[i];
                pointerFeedback[i].ResetVisual();
                answerButtons[i].interactable = true;
            }
        }

        public void ShowAnswerResult(int index, bool correct, string message, int pieceCount, int questionCount)
        {
            pointerFeedback[index].ShowResult(correct);
            feedbackLabel.text = message;
            piecesLabel.text = $"Piezas: {pieceCount}/{questionCount}";
            if (correct)
                foreach (var button in answerButtons) button.interactable = false;
        }

        public void ShowPuzzleReady(int questionCount)
        {
            progressLabel.text = "Cuestionario completado";
            promptLabel.text = "¡Has conseguido todas las piezas!";
            feedbackLabel.text = "Pulsa Entrar al puzzle para montar la imagen.";
            piecesLabel.text = $"Piezas: {questionCount}/{questionCount}";
            foreach (var button in answerButtons) button.gameObject.SetActive(false);
            puzzleButton.gameObject.SetActive(true);
        }

        public void ShowPuzzleError(string error) => feedbackLabel.text = $"Error del puzzle: {error}";

        public void EnableAnswers()
        {
            foreach (var button in answerButtons) button.gameObject.SetActive(true);
            puzzleButton.gameObject.SetActive(false);
        }

        private TMP_Text CreateText(string name, Vector2 position, Vector2 size, float fontSize, Transform parent = null)
        {
            var gameObject = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            gameObject.transform.SetParent(parent == null ? transform : parent, false);
            var rect = gameObject.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            var label = gameObject.GetComponent<TextMeshProUGUI>();
            label.fontSize = fontSize;
            label.color = Color.white;
            label.alignment = TextAlignmentOptions.Center;
            label.textWrappingMode = TextWrappingModes.Normal;
            label.raycastTarget = false;
            return label;
        }

        private Button CreateButton(string name, Vector2 position, Vector2 size)
        {
            var gameObject = new GameObject(name, typeof(RectTransform), typeof(Image),
                typeof(Button), typeof(QuizAnswerPointerFeedback));
            gameObject.transform.SetParent(transform, false);
            var rect = gameObject.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            var button = gameObject.GetComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.GetComponent<QuizAnswerPointerFeedback>().ResetVisual();
            return button;
        }
    }
}
