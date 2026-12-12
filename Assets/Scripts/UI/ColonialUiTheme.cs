using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class ColonialUiTheme : ScriptableObject
{
    public Sprite harbor;
    public Sprite map;
    public Sprite panel;
    public Sprite button;
    public Sprite primaryButton;
    public Sprite[] dialoguePortraits;

    public static readonly Color Cream = new Color(1f, .94f, .8f);
    public static readonly Color Gold = new Color(.94f, .75f, .42f);

    public static RectTransform Place(RectTransform rect, float left, float bottom, float right, float top)
    {
        rect.anchorMin = new Vector2(left, bottom);
        rect.anchorMax = new Vector2(right, top);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.localScale = Vector3.one;
        return rect;
    }

    public static void Apply(Image image, Sprite sprite, Color color, bool preserveAspect = false)
    {
        image.sprite = sprite;
        image.type = Image.Type.Simple;
        image.color = color;
        image.preserveAspect = preserveAspect;
    }

    public static Image Picture(RectTransform parent, string name, Sprite sprite, bool keepAspect = false)
    {
        Image image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        image.rectTransform.SetParent(parent, false);
        Place(image.rectTransform, 0, 0, 1, 1);
        Apply(image, sprite, Color.white, keepAspect);
        image.raycastTarget = false;
        return image;
    }

    public static TMP_Text Label(RectTransform parent, string name, string content, float size, Color color)
    {
        TMP_Text label = ColonialPanelText.Add(parent, name, size);
        label.text = content;
        label.color = color;
        label.enableAutoSizing = true;
        label.fontSizeMin = size * .72f;
        label.fontSizeMax = size;
        return label;
    }

    public void SkinButton(Button target, bool primary = false)
    {
        if (target.targetGraphic is not Image image)
            return;

        Apply(image, primary ? primaryButton : button, Color.white);
        target.transition = Selectable.Transition.ColorTint;
        target.colors = new ColorBlock
        {
            normalColor = Color.white,
            highlightedColor = new Color(1f, .89f, .66f),
            pressedColor = new Color(.82f, .64f, .43f),
            selectedColor = new Color(1f, .89f, .66f),
            disabledColor = new Color(.65f, .65f, .65f, .75f),
            colorMultiplier = 1f,
            fadeDuration = .12f
        };

        TMP_Text label = target.GetComponentInChildren<TMP_Text>(true);
        if (label != null)
        {
            label.color = Cream;
            label.fontStyle = FontStyles.Bold;
            label.enableAutoSizing = true;
            label.fontSizeMin = 12;
            label.fontSizeMax = Mathf.Clamp(label.fontSize, 22, 36);
            label.raycastTarget = false;
        }
    }
}
