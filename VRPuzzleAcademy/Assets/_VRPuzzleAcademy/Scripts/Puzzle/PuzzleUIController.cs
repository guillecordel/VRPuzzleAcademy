using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace VRPuzzleAcademy.Puzzle
{
    public sealed class PuzzleUIController : MonoBehaviour
    {
        private TMP_Text title;
        private TMP_Text instructions;
        private TMP_Text feedback;
        private Button checkButton;
        private Button restartButton;

        public Button CheckButton => checkButton;
        public Button RestartButton => restartButton;
        public event Action CheckRequested;
        public event Action RestartRequested;

        public void Initialize(string imageName, string subject, int pieceCount)
        {
            var rect = GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.anchoredPosition = new Vector2(0f, 145f);
            rect.sizeDelta = new Vector2(900f, 250f);
            var image = GetComponent<Image>();
            image.color = new Color(.055f, .09f, .14f, .97f);
            image.raycastTarget = false;
            title = CreateText("Título", new Vector2(0f, 92f), new Vector2(830f, 50f), 30f);
            instructions = CreateText("Instrucciones", new Vector2(0f, 30f), new Vector2(830f, 70f), 24f);
            feedback = CreateText("Resultado", new Vector2(0f, -105f), new Vector2(830f, 47f), 27f);
            title.text = $"{subject} · Puzzle de {imageName} · {pieceCount}/{pieceCount} piezas";
            instructions.text = "Las piezas ganadas están en la base azul. Agarra, gira y colócalas en su slot.";
            feedback.text = $"Coloca las {pieceCount} piezas y pulsa Comprobar.";
            checkButton = CreateButton("Comprobar", "Comprobar", new Vector2(-220f, -45f));
            restartButton = CreateButton("Reiniciar", "Reiniciar", new Vector2(220f, -45f));
            checkButton.onClick.AddListener(() => CheckRequested?.Invoke());
            restartButton.onClick.AddListener(() => RestartRequested?.Invoke());
        }

        public void ShowResult(PuzzleCheckResult result)
        {
            feedback.text = result == PuzzleCheckResult.Solved ? "Puzzle Resuelto" :
                result == PuzzleCheckResult.Incomplete ? "Puzzle incompleto: faltan casillas." :
                "Puzzle Incorrecto. Reorganiza los cubos y vuelve a comprobar.";
            feedback.color = result == PuzzleCheckResult.Solved ? new Color(.35f, 1f, .55f) :
                new Color(1f, .75f, .35f);
        }

        private TMP_Text CreateText(string name, Vector2 position, Vector2 size, float fontSize)
        {
            var child = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            child.transform.SetParent(transform, false);
            var rect = child.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            var label = child.GetComponent<TextMeshProUGUI>();
            label.fontSize = fontSize;
            label.color = Color.white;
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;
            return label;
        }

        private Button CreateButton(string name, string caption, Vector2 position)
        {
            var child = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            child.transform.SetParent(transform, false);
            var rect = child.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(280f, 73f);
            var image = child.GetComponent<Image>();
            image.raycastTarget = true;
            var button = child.GetComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.ColorTint;
            var colors = button.colors;
            colors.normalColor = new Color(.15f, .43f, .57f);
            colors.highlightedColor = new Color(.28f, .68f, .85f);
            colors.pressedColor = new Color(.92f, .7f, .26f);
            colors.selectedColor = colors.highlightedColor;
            button.colors = colors;
            var label = CreateText(name + " texto", Vector2.zero, new Vector2(268f, 68f), 28f);
            label.transform.SetParent(child.transform, false);
            label.text = caption;
            return button;
        }
    }
}
