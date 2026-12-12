using TMPro;
using UnityEngine;

public static class ColonialPanelText
{
    public static TMP_Text Add(RectTransform parent, string objectName, float fontSize)
    {
        var text = new GameObject(objectName, typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        RectTransform rect = text.rectTransform;
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        text.fontSize = fontSize;
        text.color = new Color(1f, 0.93f, 0.74f);
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        return text;
    }
}
