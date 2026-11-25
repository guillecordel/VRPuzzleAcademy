using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Events;

namespace VRPuzzleAcademy.Interaction
{
    /// <summary>Simple, accessible response for the first world-space UI interaction.</summary>
    [RequireComponent(typeof(Button))]
    public sealed class WelcomeButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
        IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
    {
        [SerializeField] private TMP_Text statusLabel;
        [SerializeField] private string confirmationMessage = "¡Interacción detectada!";
        [SerializeField] private Color hoverColor = new Color(0.16f, 0.7f, 0.93f);
        [SerializeField] private Color pressedColor = new Color(0.06f, 0.36f, 0.54f);
        [SerializeField] private Color successColor = new Color(0.12f, 0.72f, 0.38f);

        private Button button;
        private Image buttonImage;
        private Color normalColor;
        private bool isHovered;
        private bool isPressed;
        private UnityAction persistentClickAction;

        public bool hasExecutedClick { get; private set; }

        private void Awake()
        {
            button = GetComponent<Button>();
            buttonImage = button.targetGraphic as Image;
            if (buttonImage != null)
                normalColor = buttonImage.color;
            persistentClickAction = Activate;
            button.onClick.AddListener(persistentClickAction);
            LogDiagnostic("READY", $"Button interactable={button.interactable}; Image raycast={buttonImage != null && buttonImage.raycastTarget}");
        }

        private void OnDestroy()
        {
            if (button != null)
                button.onClick.RemoveListener(persistentClickAction);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            isHovered = true;
            UpdateColor(hoverColor);
            LogDiagnostic("POINTER_ENTER", PointerDetails(eventData));
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isHovered = false;
            isPressed = false;
            UpdateColor(normalColor);
            LogDiagnostic("POINTER_EXIT", PointerDetails(eventData));
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            isPressed = true;
            UpdateColor(pressedColor);
            SetStatus("Botón pulsado…");
            LogDiagnostic("POINTER_DOWN", PointerDetails(eventData));
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            isPressed = false;
            UpdateColor(isHovered ? hoverColor : normalColor);
            LogDiagnostic("POINTER_UP", PointerDetails(eventData));
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            LogDiagnostic("POINTER_CLICK", PointerDetails(eventData));
        }

        public void Activate()
        {
            hasExecutedClick = true;
            SetStatus(confirmationMessage);
            if (buttonImage != null)
                buttonImage.color = successColor;
            LogDiagnostic("ONCLICK_EXECUTED", "Estado cambiado a ¡Interacción detectada!.");
        }

        private void UpdateColor(Color color)
        {
            if (!isPressed && buttonImage != null)
                buttonImage.color = color;
        }

        private void SetStatus(string message)
        {
            if (statusLabel != null)
                statusLabel.text = message;
            else
                LogDiagnostic("STATE_FAILURE", "No hay StatusLabel asignado.");
        }

        private static string PointerDetails(PointerEventData eventData)
        {
            return $"pointerId={eventData.pointerId}; current={eventData.pointerCurrentRaycast.gameObject?.name ?? "none"}; press={eventData.pointerPress?.name ?? "none"}";
        }

        private void LogDiagnostic(string stage, string details)
        {
            Debug.Log($"[UI-DIAG] {stage}: {details}", this);
        }
    }
}
