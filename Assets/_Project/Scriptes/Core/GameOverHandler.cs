using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

namespace ProjectSix.Core
{

/// <summary>
/// Handles player death (combo timer expiry) and restart from floor 1.
/// "You have forgotten everything" — the soul is lost, memory wiped, tower resets.
///
/// Timeline (~3.8 s total, unscaled time):
///   0.00s  Crimson flash fills screen
///   0.50s  "SOUL  LOST" text slams in with scale bounce (EaseOutBack)
///   1.20s  "...you have forgotten everything" fades in beneath
///   2.80s  Full fade to black begins
///   3.50s  FloorManager.ResetToFloor1(), Ingame scene reloads
///
/// sortOrder 998 — below FloorTransition (999), above HUD (10).
/// Auto-creates itself on play via BeforeSceneLoad.
/// </summary>
public class GameOverHandler : MonoBehaviour
{
    public static GameOverHandler Instance { get; private set; }

    // Domain Reload off (RULE-01)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Instance = null;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoCreate()
    {
        if (Instance != null) return;
        var go = new GameObject("GameOverHandler");
        DontDestroyOnLoad(go);
        go.AddComponent<GameOverHandler>();
    }

    // ── Inspector — Timings ────────────────────────────────────────────────────
    [Header("Timings (seconds)")]
    [SerializeField] private float m_FlashDuration    = 0.50f;
    [SerializeField] private float m_SettleDuration   = 0.20f;
    [SerializeField] private float m_TitleDuration    = 0.50f;
    [SerializeField] private float m_SubTextDuration  = 1.00f;
    [SerializeField] private float m_HoldDuration     = 0.60f;
    [SerializeField] private float m_FadeOutDuration  = 0.70f;

    [Header("Text")]
    [SerializeField] private string m_TitleString  = "SOUL  LOST";
    [SerializeField] private string m_SubtitleString = "...you have forgotten everything";

    public bool IsActive { get; private set; }

    // ── UI refs ────────────────────────────────────────────────────────────────
    private Canvas          m_Canvas;
    private Image           m_Background;   // crimson overlay
    private TextMeshProUGUI m_TitleText;    // "SOUL  LOST"
    private TextMeshProUGUI m_SubText;      // "...you have forgotten everything"
    private Image           m_FadeToBlack;  // final blackout

    private static readonly Color k_Crimson = new Color(0.52f, 0.02f, 0.04f, 1f);

    // ── Lifecycle ──────────────────────────────────────────────────────────────

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        BuildUI();
        m_Canvas.gameObject.SetActive(false);
    }

    // ── Public API ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Call when the player's combo expires (soul lost).
    /// Ignored if a game-over sequence is already running.
    /// </summary>
    public void TriggerDeath()
    {
        if (IsActive) return;
        StartCoroutine(RunGameOver());
    }

    // ── Coroutine ──────────────────────────────────────────────────────────────

    private IEnumerator RunGameOver()
    {
        IsActive = true;
        m_Canvas.gameObject.SetActive(true);
        ResetUI();

        // ── Phase 1: Crimson flash ────────────────────────────────────────────
        yield return StartCoroutine(FadeBackground(0f, 1f, m_FlashDuration));
        yield return StartCoroutine(FadeBackground(1f, 0.75f, m_SettleDuration));

        // ── Phase 2: Title slams in ───────────────────────────────────────────
        m_TitleText.gameObject.SetActive(true);
        yield return StartCoroutine(AnimateTitle(m_TitleDuration));

        // ── Phase 3: Sub-text fades in ────────────────────────────────────────
        m_SubText.gameObject.SetActive(true);
        yield return StartCoroutine(FadeTMP(m_SubText, 0f, 1f, m_SubTextDuration));

        // ── Hold ──────────────────────────────────────────────────────────────
        yield return new WaitForSecondsRealtime(m_HoldDuration);

        // ── Phase 4: Fade to black ────────────────────────────────────────────
        yield return StartCoroutine(FadeBlackOut(m_FadeOutDuration));

        // ── Reset and reload ──────────────────────────────────────────────────
        Combat.FloorManager.Instance?.ResetToFloor1();
        yield return new WaitForSecondsRealtime(0.15f);
        SceneManager.LoadScene(GameManager.Scenes.Ingame);
    }

    // ── Phase helpers ──────────────────────────────────────────────────────────

    private IEnumerator FadeBackground(float fromAlpha, float toAlpha, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(fromAlpha, toAlpha, t / duration);
            m_Background.color = new Color(k_Crimson.r, k_Crimson.g, k_Crimson.b, alpha);
            yield return null;
        }
        m_Background.color = new Color(k_Crimson.r, k_Crimson.g, k_Crimson.b, toAlpha);
    }

    private IEnumerator AnimateTitle(float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float p     = Mathf.Clamp01(t / duration);
            float eased = EaseOutBack(p);

            // Alpha: fully opaque at p=0.25
            m_TitleText.color = new Color(1f, 1f, 1f, Mathf.Clamp01(p / 0.25f));

            // Scale: 1.5 → 1.0 with overshoot
            float scale = Mathf.Lerp(1.5f, 1f, eased);
            m_TitleText.transform.localScale = Vector3.one * scale;
            yield return null;
        }
        m_TitleText.color                = Color.white;
        m_TitleText.transform.localScale = Vector3.one;
    }

    private IEnumerator FadeTMP(TextMeshProUGUI tmp, float from, float to, float duration)
    {
        float t = 0f;
        Color c = tmp.color;
        while (t < duration)
        {
            t  += Time.unscaledDeltaTime;
            c.a = Mathf.Lerp(from, to, t / duration);
            tmp.color = c;
            yield return null;
        }
        c.a       = to;
        tmp.color = c;
    }

    private IEnumerator FadeBlackOut(float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            m_FadeToBlack.color = new Color(0f, 0f, 0f, t / duration);
            yield return null;
        }
        m_FadeToBlack.color = Color.black;
    }

    // ── Easing ────────────────────────────────────────────────────────────────

    /// <summary>Bounces past 1 then settles — gives the "slam" feel.</summary>
    private static float EaseOutBack(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
    }

    // ── UI Reset ──────────────────────────────────────────────────────────────

    private void ResetUI()
    {
        m_Background.color               = new Color(k_Crimson.r, k_Crimson.g, k_Crimson.b, 0f);
        m_TitleText.color                = Color.clear;
        m_TitleText.transform.localScale = Vector3.one;
        m_TitleText.gameObject.SetActive(false);
        m_SubText.color = Color.clear;
        m_SubText.gameObject.SetActive(false);
        m_FadeToBlack.color = Color.clear;
    }

    // ── UI Construction ────────────────────────────────────────────────────────

    private void BuildUI()
    {
        var canvasGO = new GameObject("GameOverCanvas");
        canvasGO.transform.SetParent(transform, false);

        m_Canvas = canvasGO.AddComponent<Canvas>();
        m_Canvas.renderMode   = RenderMode.ScreenSpaceOverlay;
        m_Canvas.sortingOrder = 998;

        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        canvasGO.AddComponent<GraphicRaycaster>();

        var root = canvasGO.transform;

        // Crimson background overlay
        m_Background = MakeImg(root, "Background", Color.clear);
        Stretch(m_Background.rectTransform);

        // "SOUL  LOST"
        m_TitleText = MakeTMP(root, "SoulLostText",
            text:      m_TitleString,
            fontSize:  96f,
            bold:      true,
            italic:    false,
            color:     Color.clear,
            align:     TextAlignmentOptions.Center,
            anchorMin: new Vector2(0.1f, 0.48f),
            anchorMax: new Vector2(0.9f, 0.64f));

        // "...you have forgotten everything"
        m_SubText = MakeTMP(root, "SubText",
            text:      m_SubtitleString,
            fontSize:  28f,
            bold:      false,
            italic:    true,
            color:     new Color(0.78f, 0.78f, 0.78f, 0f),
            align:     TextAlignmentOptions.Center,
            anchorMin: new Vector2(0.15f, 0.38f),
            anchorMax: new Vector2(0.85f, 0.47f));

        // Full-screen blackout (rendered last = on top)
        m_FadeToBlack = MakeImg(root, "FadeToBlack", Color.clear);
        Stretch(m_FadeToBlack.rectTransform);
    }

    private static Image MakeImg(Transform parent, string name, Color color)
    {
        var go  = new GameObject(name);
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color         = color;
        img.raycastTarget = false;
        return img;
    }

    private static TextMeshProUGUI MakeTMP(Transform parent, string name,
                                            string text, float fontSize,
                                            bool bold, bool italic, Color color,
                                            TextAlignmentOptions align,
                                            Vector2 anchorMin, Vector2 anchorMax)
    {
        var go  = new GameObject(name);
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text          = text;
        tmp.fontSize      = fontSize;
        tmp.fontStyle     = (bold   ? FontStyles.Bold   : FontStyles.Normal)
                          | (italic ? FontStyles.Italic : FontStyles.Normal);
        tmp.color         = color;
        tmp.alignment     = align;
        tmp.raycastTarget = false;
        var rt = tmp.rectTransform;
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return tmp;
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }
}

} // namespace ProjectSix.Core
