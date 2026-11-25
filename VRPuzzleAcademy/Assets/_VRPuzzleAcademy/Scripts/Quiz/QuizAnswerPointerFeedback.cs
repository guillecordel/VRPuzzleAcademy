using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace VRPuzzleAcademy.Quiz
{
    [RequireComponent(typeof(Image))]
    public sealed class QuizAnswerPointerFeedback : MonoBehaviour, IPointerEnterHandler,
        IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
    {
        private static readonly Color Normal = new Color(0.09f, 0.34f, 0.49f);
        private static readonly Color Hover = new Color(0.12f, 0.62f, 0.81f);
        private static readonly Color Pressed = new Color(0.04f, 0.26f, 0.36f);
        private static readonly Color Correct = new Color(0.08f, 0.58f, 0.28f);
        private static readonly Color Incorrect = new Color(0.72f, 0.18f, 0.16f);

        private Image image;
        private bool hovered;
        private bool locked;

        public bool ReceivedPointerEnter { get; private set; }
        public bool ReceivedPointerDown { get; private set; }
        public bool ReceivedPointerUp { get; private set; }
        public bool ReceivedPointerClick { get; private set; }

        private void Awake() => image = GetComponent<Image>();

        private void EnsureImage()
        {
            if (image == null) image = GetComponent<Image>();
        }

        public void ResetVisual()
        {
            EnsureImage();
            locked = false;
            hovered = false;
            image.color = Normal;
        }

        public void ShowResult(bool correct)
        {
            EnsureImage();
            locked = correct;
            image.color = correct ? Correct : Incorrect;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            EnsureImage();
            ReceivedPointerEnter = true;
            hovered = true;
            if (!locked) image.color = Hover;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            EnsureImage();
            hovered = false;
            if (!locked) image.color = Normal;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            EnsureImage();
            ReceivedPointerDown = true;
            if (!locked) image.color = Pressed;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            EnsureImage();
            ReceivedPointerUp = true;
            if (!locked) image.color = hovered ? Hover : Normal;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            ReceivedPointerClick = true;
            Debug.Log($"[QUIZ-UI] POINTER_CLICK {gameObject.name}", this);
        }
    }
}
