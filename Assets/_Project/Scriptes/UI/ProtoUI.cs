using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

namespace ProjectSix.Core
{

/// <summary>
/// Static factory for building prototype UI elements entirely via code.
/// No prefabs required — creates Canvas, panels, buttons, and text on demand.
/// Replace individual elements with real prefabs as art assets become available.
/// </summary>
public static class ProtoUI
{
    // ── Palette ────────────────────────────────────────────────────────────────
    public static readonly Color BgDark       = new Color(0.04f, 0.04f, 0.06f, 1f);
    public static readonly Color PanelDark    = new Color(0.08f, 0.08f, 0.12f, 0.95f);
    public static readonly Color Crimson      = new Color(0.80f, 0.08f, 0.10f, 1f);
    public static readonly Color CrimsonHover = new Color(1.00f, 0.15f, 0.18f, 1f);
    public static readonly Color Gold         = new Color(1.00f, 0.84f, 0.00f, 1f);
    public static readonly Color TextWhite    = new Color(0.95f, 0.92f, 0.88f, 1f);
    public static readonly Color TextGray     = new Color(0.55f, 0.52f, 0.50f, 1f);

    // ── Canvas ─────────────────────────────────────────────────────────────────

    /// <summary>Creates a full-screen ScreenSpaceOverlay Canvas.</summary>
    public static Canvas CreateCanvas(string name, int sortOrder = 0)
    {
        var go = new GameObject(name);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortOrder;

        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        go.AddComponent<GraphicRaycaster>();

        // Buttons require an EventSystem — create one if the scene doesn't have it yet.
        if (Object.FindObjectOfType<EventSystem>() == null)
        {
            var esGO = new GameObject("EventSystem");
            esGO.AddComponent<EventSystem>();
            esGO.AddComponent<StandaloneInputModule>();
        }

        return canvas;
    }

    // ── Layout ─────────────────────────────────────────────────────────────────

    /// <summary>Creates a RectTransform child that fills the parent.</summary>
    public static RectTransform CreatePanel(Transform parent, string name, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);

        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;

        var img = go.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return rt;
    }

    // ── Text ───────────────────────────────────────────────────────────────────

    /// <summary>Creates a TextMeshProUGUI at anchored position.</summary>
    public static TextMeshProUGUI CreateText(
        Transform parent, string name, string text,
        float fontSize, Color color,
        Vector2 anchorMin, Vector2 anchorMax,
        Vector2 anchoredPos, Vector2 sizeDelta,
        TextAlignmentOptions alignment = TextAlignmentOptions.Center)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);

        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin      = anchorMin;
        rt.anchorMax      = anchorMax;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta      = sizeDelta;

        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text      = text;
        tmp.fontSize  = fontSize;
        tmp.color     = color;
        tmp.alignment = alignment;
        tmp.raycastTarget = false;
        return tmp;
    }

    // ── Button ─────────────────────────────────────────────────────────────────

    /// <summary>Creates a styled button with TMP label.</summary>
    public static Button CreateButton(
        Transform parent, string name, string label,
        float fontSize,
        Vector2 anchorMin, Vector2 anchorMax,
        Vector2 anchoredPos, Vector2 sizeDelta,
        Color bgColor, Color textColor,
        System.Action onClick)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);

        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin        = anchorMin;
        rt.anchorMax        = anchorMax;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta        = sizeDelta;

        var img = go.AddComponent<Image>();
        img.color = bgColor;

        var btn = go.AddComponent<Button>();
        var colors = btn.colors;
        colors.normalColor      = bgColor;
        colors.highlightedColor = Color.Lerp(bgColor, Color.white, 0.25f);
        colors.pressedColor     = Color.Lerp(bgColor, Color.black, 0.3f);
        btn.colors = colors;

        // Label
        var labelGO = new GameObject("Label");
        labelGO.transform.SetParent(go.transform, false);
        var labelRT = labelGO.AddComponent<RectTransform>();
        labelRT.anchorMin = Vector2.zero;
        labelRT.anchorMax = Vector2.one;
        labelRT.offsetMin = labelRT.offsetMax = Vector2.zero;

        var tmp = labelGO.AddComponent<TextMeshProUGUI>();
        tmp.text      = label;
        tmp.fontSize  = fontSize;
        tmp.color     = textColor;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontStyle = FontStyles.Bold;
        tmp.raycastTarget = false;

        if (onClick != null)
            btn.onClick.AddListener(() => onClick());

        return btn;
    }

    // ── Fill Bar ───────────────────────────────────────────────────────────────

    /// <summary>Creates a horizontal fill bar (bg + fill child).</summary>
    public static Image CreateFillBar(
        Transform parent, string name,
        Vector2 anchorMin, Vector2 anchorMax,
        Vector2 anchoredPos, Vector2 sizeDelta,
        Color bgColor, Color fillColor)
    {
        // Background
        var bgGO = new GameObject(name + "_BG");
        bgGO.transform.SetParent(parent, false);
        var bgRT = bgGO.AddComponent<RectTransform>();
        bgRT.anchorMin        = anchorMin;
        bgRT.anchorMax        = anchorMax;
        bgRT.anchoredPosition = anchoredPos;
        bgRT.sizeDelta        = sizeDelta;
        var bgImg = bgGO.AddComponent<Image>();
        bgImg.color = bgColor;
        bgImg.raycastTarget = false;

        // Fill
        var fillGO = new GameObject(name + "_Fill");
        fillGO.transform.SetParent(bgGO.transform, false);
        var fillRT = fillGO.AddComponent<RectTransform>();
        fillRT.anchorMin = Vector2.zero;
        fillRT.anchorMax = Vector2.one;
        fillRT.offsetMin = fillRT.offsetMax = Vector2.zero;

        var fillImg = fillGO.AddComponent<Image>();
        fillImg.color     = fillColor;
        fillImg.type      = Image.Type.Filled;
        fillImg.fillMethod = Image.FillMethod.Horizontal;
        fillImg.fillAmount = 1f;
        fillImg.raycastTarget = false;
        return fillImg;
    }
}

} // namespace ProjectSix.Core
