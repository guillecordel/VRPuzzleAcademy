using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace VRPuzzleAcademy.Catalog
{
    public sealed class WorldSpaceKeyboard : MonoBehaviour
    {
        private static readonly string[][] Letters =
        {
            new[] { "q", "w", "e", "r", "t", "y", "u", "i", "o", "p" },
            new[] { "a", "s", "d", "f", "g", "h", "j", "k", "l", "ñ" },
            new[] { "z", "x", "c", "v", "b", "n", "m" }
        };

        private static readonly string[][] Symbols =
        {
            new[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "0" },
            new[] { "á", "é", "í", "ó", "ú", "ü", "¿", "?", "¡", "!" },
            new[] { "-", "_", ".", ",", ":", ";", "(", ")", "/" }
        };

        private RectTransform keysRoot;
        private CanvasGroup owner;
        private bool uppercase;
        private bool symbols;
        private int caret;
        private string originalText;

        public TMP_InputField Target { get; private set; }
        public bool IsOpen => gameObject.activeSelf && Target != null;

        public void Initialize(Transform canvasRoot)
        {
            transform.SetParent(canvasRoot, false);
            name = "Teclado virtual";
            var rect = gameObject.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(940f, 450f);
            rect.anchoredPosition = new Vector2(0f, -120f);
            gameObject.GetComponent<Image>().color = new Color(.025f, .045f, .085f, .995f);
            keysRoot = new GameObject("Teclas", typeof(RectTransform)).GetComponent<RectTransform>();
            keysRoot.SetParent(transform, false);
            keysRoot.sizeDelta = rect.sizeDelta;
            gameObject.SetActive(false);
        }

        public void Open(TMP_InputField target, CanvasGroup panelOwner)
        {
            if (target == null) return;
            Target = target;
            owner = panelOwner;
            originalText = target.text ?? string.Empty;
            caret = target.text?.Length ?? 0;
            uppercase = false;
            symbols = false;
            if (owner != null) { owner.interactable = false; owner.blocksRaycasts = false; }
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            RebuildKeys();
        }

        public void InputCharacter(string value)
        {
            if (Target == null || string.IsNullOrEmpty(value)) return;
            var current = Target.text ?? string.Empty;
            caret = Mathf.Clamp(caret, 0, current.Length);
            var inserted = uppercase && !symbols ? value.ToUpperInvariant() : value;
            caret += inserted.Length;
            SetTargetText(current.Insert(caret - inserted.Length, inserted));
        }

        public void Backspace()
        {
            if (Target == null || caret <= 0) return;
            var current = Target.text ?? string.Empty;
            caret = Mathf.Clamp(caret, 0, current.Length);
            if (caret == 0) return;
            caret--;
            SetTargetText(current.Remove(caret, 1));
        }

        public void MoveCaret(int offset)
        {
            if (Target == null) return;
            caret = Mathf.Clamp(caret + offset, 0, (Target.text ?? string.Empty).Length);
        }

        public void Close(bool commit)
        {
            if (Target != null)
            {
                if (!commit) SetTargetText(originalText);
                if (commit) Target.onEndEdit.Invoke(Target.text);
                Target.DeactivateInputField();
            }
            Target = null;
            if (owner != null) { owner.interactable = true; owner.blocksRaycasts = true; }
            owner = null;
            gameObject.SetActive(false);
        }

        private void RebuildKeys()
        {
            for (var index = keysRoot.childCount - 1; index >= 0; index--)
            {
                var previousKey = keysRoot.GetChild(index).gameObject;
                previousKey.SetActive(false);
                Destroy(previousKey);
            }

            var rows = symbols ? Symbols : Letters;
            for (var row = 0; row < rows.Length; row++)
            {
                var width = rows[row].Length * 78f;
                for (var column = 0; column < rows[row].Length; column++)
                {
                    var value = rows[row][column];
                    CreateKey(uppercase && !symbols ? value.ToUpperInvariant() : value,
                        new Vector2(-width * .5f + 39f + column * 78f, 145f - row * 72f),
                        new Vector2(68f, 60f), () => InputCharacter(value));
                }
            }

            CreateKey("Mayús", new Vector2(-380f, -85f), new Vector2(135f, 58f), () =>
            {
                uppercase = !uppercase;
                RebuildKeys();
            });
            CreateKey(symbols ? "ABC" : "123/Á", new Vector2(-232f, -85f), new Vector2(135f, 58f), () =>
            {
                symbols = !symbols;
                uppercase = false;
                RebuildKeys();
            });
            CreateKey("Espacio", new Vector2(-32f, -85f), new Vector2(245f, 58f), () => InputCharacter(" "));
            CreateKey("⌫", new Vector2(145f, -85f), new Vector2(90f, 58f), Backspace);
            CreateKey("←", new Vector2(245f, -85f), new Vector2(82f, 58f), () => MoveCaret(-1));
            CreateKey("→", new Vector2(335f, -85f), new Vector2(82f, 58f), () => MoveCaret(1));
            CreateKey("Cancelar", new Vector2(-175f, -160f), new Vector2(240f, 60f), () => Close(false), true);
            CreateKey("Aceptar", new Vector2(175f, -160f), new Vector2(240f, 60f), () => Close(true));
        }

        private void CreateKey(string caption, Vector2 position, Vector2 size,
            UnityEngine.Events.UnityAction action, bool secondary = false)
        {
            var key = new GameObject($"Tecla {caption}", typeof(RectTransform), typeof(Image), typeof(Button));
            key.transform.SetParent(keysRoot, false);
            var rect = key.GetComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            var image = key.GetComponent<Image>();
            image.color = secondary ? new Color(.32f, .18f, .22f) : new Color(.10f, .38f, .68f);
            var button = key.GetComponent<Button>();
            button.onClick.AddListener(action);
            button.colors = AccessibleColors(image.color);
            var text = new GameObject("Etiqueta", typeof(RectTransform), typeof(TextMeshProUGUI))
                .GetComponent<TextMeshProUGUI>();
            text.transform.SetParent(key.transform, false);
            text.rectTransform.sizeDelta = size;
            text.text = caption;
            text.fontSize = caption.Length > 3 ? 22f : 28f;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
        }

        private void SetTargetText(string value)
        {
            Target.SetTextWithoutNotify(value);
            Target.onValueChanged.Invoke(value);
            Target.stringPosition = Mathf.Clamp(caret, 0, value.Length);
        }

        private static ColorBlock AccessibleColors(Color normal)
        {
            var colors = ColorBlock.defaultColorBlock;
            colors.normalColor = normal;
            colors.highlightedColor = new Color(.18f, .62f, .92f);
            colors.pressedColor = new Color(.05f, .24f, .45f);
            colors.selectedColor = colors.highlightedColor;
            colors.disabledColor = new Color(.2f, .22f, .25f, .55f);
            colors.colorMultiplier = 1f;
            colors.fadeDuration = .08f;
            return colors;
        }
    }
}
