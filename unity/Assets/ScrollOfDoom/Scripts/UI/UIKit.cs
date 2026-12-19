using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ScrollOfDoom
{
    /// Small helpers to build uGUI hierarchies from code (the whole UI is created at runtime,
    /// so the project needs no prefabs and the scene only needs the bootstrap).
    public static class UIKit
    {
        // palette from style.css
        public static readonly Color Bg = Util.Hex("#14141c");
        public static readonly Color Panel = Util.Hex("#1f1f2b");
        public static readonly Color Panel2 = Util.Hex("#2a2a3a");
        public static readonly Color TextCol = Util.Hex("#ececf3");
        public static readonly Color Muted = Util.Hex("#c4c4d6");
        public static readonly Color Accent = Util.Hex("#ff2d55");
        public static readonly Color Good = Util.Hex("#3ddc84");
        public static readonly Color Bad = Util.Hex("#ff5c5c");

        public static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform)) { layer = 5 };
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        public static RectTransform Stretch(this RectTransform rt, float left = 0, float top = 0, float right = 0, float bottom = 0)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom); rt.offsetMax = new Vector2(-right, -top);
            return rt;
        }

        /// Anchor to a point of the parent (0..1) with a pivot, position and size.
        public static RectTransform Place(this RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = anchor; rt.pivot = pivot;
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            return rt;
        }

        /// Anchor to a fractional area of the parent (x0,y0)-(x1,y1), y up.
        public static RectTransform Area(this RectTransform rt, float x0, float y0, float x1, float y1, float inset = 0)
        {
            rt.anchorMin = new Vector2(x0, y0); rt.anchorMax = new Vector2(x1, y1);
            rt.offsetMin = new Vector2(inset, inset); rt.offsetMax = new Vector2(-inset, -inset);
            return rt;
        }

        public static Image Box(Transform parent, string name, Color color, float radius = 0)
        {
            var img = Rect(name, parent).gameObject.AddComponent<Image>();
            img.color = color;
            if (radius > 0) Round(img, radius);
            img.raycastTarget = false;
            return img;
        }

        public static Image Round(Image img, float radius)
        {
            img.sprite = GameArt.Rounded;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 16f / Mathf.Max(0.5f, radius);
            return img;
        }

        public static Image CircleImg(Transform parent, string name, Color color)
        {
            var img = Box(parent, name, color);
            img.sprite = GameArt.Circle;
            return img;
        }

        public static Text Label(Transform parent, string text, int size, Color color, TextAnchor align = TextAnchor.MiddleLeft, bool bold = false)
        {
            var t = Rect("Text", parent).gameObject.AddComponent<Text>();
            t.font = GameArt.Font;
            t.fontSize = Mathf.Max(1, size);
            t.color = color;
            t.alignment = align;
            t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.supportRichText = true;
            t.raycastTarget = false;
            t.lineSpacing = 1f;
            t.text = Util.StripEmoji(text);
            return t;
        }

        public static void SetText(this Text t, string text) => t.text = Util.StripEmoji(text);

        public static Image Icon(Transform parent, string emoji, float size)
        {
            var img = Rect("Icon " + emoji, parent).gameObject.AddComponent<Image>();
            img.sprite = GameArt.Emoji(emoji);
            img.preserveAspect = true;
            img.raycastTarget = false;
            if (!img.sprite) img.color = Color.clear;
            img.rectTransform.sizeDelta = new Vector2(size, size);
            img.LE(size, size, size, size);
            return img;
        }

        public static Button Btn(Transform parent, string label, Color bg, UnityAction onClick, int size = 16, Color? textColor = null, string icon = null)
        {
            var img = Box(parent, "Button " + label, bg, 8);
            img.raycastTarget = true;
            var b = img.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            b.navigation = new Navigation { mode = Navigation.Mode.None }; // so Space never "clicks" the last pressed button
            var cb = b.colors;
            cb.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1);
            cb.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1);
            cb.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.6f);
            cb.colorMultiplier = 1;
            b.colors = cb;
            if (onClick != null) b.onClick.AddListener(onClick);
            var row = img.HLayout(new RectOffset(12, 12, 6, 6), 6, TextAnchor.MiddleCenter);
            if (icon != null) Icon(img.transform, icon, size * 1.15f);
            var t = Label(img.transform, label, size, textColor ?? TextCol, TextAnchor.MiddleCenter);
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.name = "Label";
            return b;
        }

        public static Text BtnLabel(this Button b) => b.transform.Find("Label")?.GetComponent<Text>();

        public static LayoutElement LE(this Component c, float minW = -1, float minH = -1, float prefW = -1, float prefH = -1, float flexW = -1, float flexH = -1)
        {
            var le = c.GetComponent<LayoutElement>();
            if (!le) le = c.gameObject.AddComponent<LayoutElement>();
            le.minWidth = minW; le.minHeight = minH; le.preferredWidth = prefW; le.preferredHeight = prefH;
            le.flexibleWidth = flexW; le.flexibleHeight = flexH;
            return le;
        }

        public static VerticalLayoutGroup VLayout(this Component c, RectOffset pad = null, float spacing = 0, TextAnchor align = TextAnchor.UpperLeft)
        {
            var g = c.gameObject.AddComponent<VerticalLayoutGroup>();
            g.padding = pad ?? new RectOffset(0, 0, 0, 0);
            g.spacing = spacing; g.childAlignment = align;
            g.childControlWidth = g.childControlHeight = true;
            g.childForceExpandWidth = true; g.childForceExpandHeight = false;
            return g;
        }

        public static HorizontalLayoutGroup HLayout(this Component c, RectOffset pad = null, float spacing = 0, TextAnchor align = TextAnchor.MiddleLeft)
        {
            var g = c.gameObject.AddComponent<HorizontalLayoutGroup>();
            g.padding = pad ?? new RectOffset(0, 0, 0, 0);
            g.spacing = spacing; g.childAlignment = align;
            g.childControlWidth = g.childControlHeight = true;
            g.childForceExpandWidth = false; g.childForceExpandHeight = false;
            return g;
        }

        public static ContentSizeFitter FitHeight(this Component c)
        {
            var f = c.gameObject.AddComponent<ContentSizeFitter>();
            f.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return f;
        }

        public static RectOffset Pad(int all) => new RectOffset(all, all, all, all);
        public static RectOffset Pad(int h, int v) => new RectOffset(h, h, v, v);

        /// Vertical scroll view; returns the ScrollRect, `content` gets a VerticalLayoutGroup.
        public static ScrollRect Scroll(Transform parent, out RectTransform content, float spacing = 6)
        {
            var root = Rect("Scroll", parent);
            var sr = root.gameObject.AddComponent<ScrollRect>();
            var bg = root.gameObject.AddComponent<Image>(); bg.color = Color.clear; // catch the wheel
            var viewport = Rect("Viewport", root).Stretch();
            viewport.gameObject.AddComponent<RectMask2D>();
            content = Rect("Content", viewport);
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1); content.pivot = new Vector2(0.5f, 1);
            content.sizeDelta = Vector2.zero;
            content.VLayout(new RectOffset(0, 8, 0, 0), spacing);
            content.FitHeight();
            sr.viewport = viewport; sr.content = content;
            sr.horizontal = false; sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.scrollSensitivity = 30;
            return sr;
        }

        public static Slider MakeSlider(Transform parent, float min, float max, float value, Action<float> onChange)
        {
            var root = Rect("Slider", parent);
            root.LE(minH: 22, prefH: 22, flexW: 1);
            var track = Box(root, "Track", Panel2, 4); track.rectTransform.Stretch(0, 8, 0, 8);
            var fillArea = Rect("Fill Area", root).Stretch(0, 8, 0, 8);
            var fill = Box(fillArea, "Fill", Accent, 4); fill.rectTransform.Stretch();
            var handleArea = Rect("Handle Area", root).Stretch(8, 0, 8, 0);
            var handle = CircleImg(handleArea, "Handle", Color.white); handle.raycastTarget = true;
            handle.rectTransform.sizeDelta = new Vector2(20, 0);
            var s = root.gameObject.AddComponent<Slider>();
            s.fillRect = fill.rectTransform; s.handleRect = handle.rectTransform; s.targetGraphic = handle;
            s.direction = Slider.Direction.LeftToRight;
            s.navigation = new Navigation { mode = Navigation.Mode.None };
            s.minValue = min; s.maxValue = max; s.wholeNumbers = true; s.value = value;
            var hit = root.gameObject.AddComponent<Image>(); hit.color = Color.clear; // click anywhere on the slider
            if (onChange != null) s.onValueChanged.AddListener(v => onChange(v));
            return s;
        }

        /// Horizontal progress bar; returns the fill image (set its anchorMax.x to the value).
        public static RectTransform Bar(Transform parent, Color fillColor, float height, out Image fill)
        {
            var bar = Box(parent, "Bar", Util.Hex("#0e0e15"), height / 2);
            bar.LE(minH: height, prefH: height, flexW: 1);
            fill = Box(bar.transform, "Fill", fillColor, height / 2);
            fill.rectTransform.anchorMin = Vector2.zero; fill.rectTransform.anchorMax = new Vector2(0, 1);
            fill.rectTransform.offsetMin = fill.rectTransform.offsetMax = Vector2.zero;
            return bar.rectTransform;
        }

        public static void SetFill(this Image fill, float v)
        {
            var rt = fill.rectTransform;
            rt.anchorMax = new Vector2(Mathf.Clamp01(v), 1);
            fill.enabled = v > 0.001f;
        }

        public static void Clear(this Transform t)
        {
            for (int i = t.childCount - 1; i >= 0; i--)
            {
                var c = t.GetChild(i).gameObject;
                c.SetActive(false);
                UnityEngine.Object.Destroy(c);
            }
        }
    }
}
