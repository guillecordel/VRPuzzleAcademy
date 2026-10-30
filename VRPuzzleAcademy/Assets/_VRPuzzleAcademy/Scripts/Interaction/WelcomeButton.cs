using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace VRPuzzleAcademy.Interaction
{
    /// <summary>Simple, accessible response for the first world-space UI interaction.</summary>
    [RequireComponent(typeof(Button))]
    public sealed class WelcomeButton : MonoBehaviour
    {
        [SerializeField] private TMP_Text statusLabel;
        [SerializeField] private string confirmationMessage = "¡Listo! La interacción responde.";

        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(ShowConfirmation);
        }

        private void OnDestroy()
        {
            if (TryGetComponent(out Button button))
            {
                button.onClick.RemoveListener(ShowConfirmation);
            }
        }

        private void ShowConfirmation()
        {
            if (statusLabel != null)
            {
                statusLabel.text = confirmationMessage;
            }
        }
    }
}
