using System;
using UnityEngine;
using UnityEngine.UI;
using VeBinhCoThach.Audio;

namespace VeBinhCoThach.Gameplay
{
    internal sealed class CastleUi : IDisposable
    {
        public static readonly Color Cream = new(.94f, .89f, .79f);
        public static readonly Color Gold = new(.86f, .75f, .55f);
        public static readonly Color Muted = new(.65f, .75f, .75f);
        private readonly Font _font;
        private readonly RosterSkin _skin = new();
        private readonly RectTransform _safe;
        private readonly RectTransform _stage;
        private Vector2 _fit;

        public RectTransform Stage => _stage;

        public CastleUi(Transform root, Font font)
        {
            _font = font;
            _safe = Rect(root, "Safe area", new Rect(0, 0, 1600, 900));
            _safe.anchorMin = Vector2.zero;
            _safe.anchorMax = Vector2.one;
            _safe.offsetMin = _safe.offsetMax = Vector2.zero;
            _safe.gameObject.AddComponent<BattleSafeArea>();
            _stage = Rect(_safe, "Castle stage", new Rect(0, 0, 1600, 900));
            _stage.anchorMin = _stage.anchorMax = _stage.pivot = new Vector2(.5f, .5f);
            _stage.anchoredPosition = Vector2.zero;
        }

        public void Fit()
        {
            Vector2 size = _safe.rect.size;
            if (_fit == size)
                return;
            _fit = size;
            _stage.localScale = Vector3.one * Mathf.Min(size.x / 1600, size.y / 900);
        }

        public static RectTransform Rect(Transform parent, string name, Rect bounds)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(bounds.x, -bounds.y);
            rect.sizeDelta = bounds.size;
            return rect;
        }

        public Image Picture(Transform parent, string name, Sprite sprite, Rect bounds, bool preserveAspect = true)
        {
            var rect = Rect(parent, name, bounds);
            rect.pivot = Vector2.one * .5f;
            rect.anchoredPosition += new Vector2(bounds.width, -bounds.height) * .5f;
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = preserveAspect;
            image.raycastTarget = false;
            return image;
        }

        public Text Label(Transform parent, string name, string value, Rect bounds, int size,
            Color color, TextAnchor alignment = TextAnchor.UpperLeft)
        {
            var label = Rect(parent, name, bounds).gameObject.AddComponent<Text>();
            label.font = _font;
            label.fontSize = size;
            label.color = color;
            label.text = value;
            label.alignment = alignment;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Truncate;
            label.raycastTarget = false;
            return label;
        }

        public Button Button(Transform parent, string name, Rect bounds, Action action)
        {
            var rect = Rect(parent, name, bounds);
            var image = rect.gameObject.AddComponent<Image>();
            image.color = Color.clear;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() => action());
            rect.gameObject.AddComponent<UiAudioFeedback>();
            return button;
        }

        public Image Frame(Transform parent, string name, Sprite sprite, Rect bounds, float padding = 22)
        {
            return Picture(parent, name, sprite,
                new Rect(bounds.x - padding, bounds.y - padding, bounds.width + padding * 2, bounds.height + padding * 2),
                false);
        }

        public Image Card(Transform parent, string name, Rect bounds, Color color, bool selected)
        {
            var image = Picture(parent, name, null, bounds, false);
            _skin.Paint(image, color, selected ? Gold : new Color(.45f, .58f, .58f, .33f));
            return image;
        }

        public void PaintCard(Image image, Color element, bool selected)
        {
            Color fill = selected
                ? new Color(.12f + element.r * .05f, .23f + element.g * .05f, .28f + element.b * .04f)
                : new Color(.075f, .16f, .20f);
            _skin.Paint(image, fill, selected ? Gold : new Color(.45f, .58f, .58f, .33f));
        }

        public void Dispose() => _skin.Dispose();
    }
}
