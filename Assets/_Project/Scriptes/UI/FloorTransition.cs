using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ProjectSix.Core
{

/// <summary>
/// "Crimson Tear + Glitch Collapse" floor transition.
/// Purely UGUI — no shaders, no prefabs. Auto-creates itself on first play session.
///
/// Phase timeline (~1.15 s total, all run on unscaled time):
///   0.00–0.25s  GlitchEntry   — RGB noise bars flicker, dark overlay fades in
///   0.25–0.60s  TearOpen      — left/right panels split apart, crimson void bleeds in
///   0.60–0.75s  FloorReveal   — "FLOOR N" text assembles from glitch chars, white flash
///   0.75–1.15s  TearClose     — panels rejoin, crimson void fades, floor label dissolves
///
/// HUD canvas (sortOrder 10) stays visible the entire time — timer keeps ticking.
/// If timer ≤ 0.5 s when transition starts, the void color intensifies to signal danger.
///
/// Usage:
///   FloorTransition.Instance.Play(nextFloor, onMidpoint);
///   onMidpoint fires at peak (~0.60s) — do FloorManager.AdvanceFloor() / scene prep there.
/// </summary>
public class FloorTransition : MonoBehaviour
{
    public static FloorTransition Instance { get; private set; }

    // Domain Reload off (RULE-01)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Instance = null;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoCreate()
    {
        if (Instance != null) return;
        var go = new GameObject("FloorTransition");
        DontDestroyOnLoad(go);
        go.AddComponent<FloorTransition>();
    }

    // ── Inspector — Phase Timings ──────────────────────────────────────────────
    [Header("Phase Timings (seconds)")]
    [SerializeField] private float m_GlitchDuration  = 0.25f;
    [SerializeField] private float m_TearDuration    = 0.35f;
    [SerializeField] private float m_RevealDuration  = 0.15f;
    [SerializeField] private float m_CloseDuration   = 0.40f;

    [Header("Shake")]
    [SerializeField] private float m_PeakShakeAmount = 14f;

    [Header("Glitch Bars")]
    [Range(0f, 1f)]
    [SerializeField] private float m_GlitchBarRate   = 0.35f;   // probability per bar per frame

    [Header("Danger Threshold")]
    [Tooltip("Timer value (seconds) at which the void turns deep red instead of crimson.")]
    [SerializeField] private float m_DangerTimerThreshold = 0.5f;

    // ── State ──────────────────────────────────────────────────────────────────
    public bool IsPlaying { get; private set; }

    // ── UI refs ────────────────────────────────────────────────────────────────
    private GameObject      m_CanvasRoot;
    private RectTransform   m_CanvasRT;     // shaken during glitch

    private RectTransform   m_LeftPanel;    // slides left  (pivot right-center)
    private RectTransform   m_RightPanel;   // slides right (pivot left-center)
    private Image           m_LeftImg;
    private Image           m_RightImg;

    private Image           m_CenterVoid;   // crimson fill between panels
    private Image           m_FullFlash;    // full-screen white / dark overlay

    private Image[]         m_GlitchBars;  // horizontal noise strips
    private TextMeshProUGUI m_FloorLabel;
    private TextMeshProUGUI m_CorruptText;

    // ── Constants ──────────────────────────────────────────────────────────────
    private const int   k_GlitchBarCount = 10;
    private const float k_HalfWidth      = 960f;   // 1920 / 2
    private const string k_GlitchChars   = "!@#$%^/<>[]|\\01X?-+";

    private static readonly Color k_PanelDark   = new Color(0.03f, 0.01f, 0.02f, 1f);
    private static readonly Color k_PanelClear  = new Color(0.03f, 0.01f, 0.02f, 0f);
    private static readonly Color k_CrimsonVoid = new Color(0.50f, 0.02f, 0.04f, 1f);
    private static readonly Color k_DangerVoid  = new Color(0.70f, 0.01f, 0.01f, 1f); // timer < 0.5s

    // ── Lifecycle ──────────────────────────────────────────────────────────────

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        BuildUI();
        m_CanvasRoot.SetActive(false);
    }

    // ── Public API ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Starts the transition coroutine.
    /// <paramref name="nextFloor"/> is shown in the floor label.
    /// <paramref name="onMidpoint"/> is invoked at peak — advance the floor / reset spawner there.
    /// <paramref name="timerRemainingAtTrigger"/> tints the void red-hot when ≤ 0.5 s.
    /// </summary>
    public void Play(int nextFloor,
                     System.Action onMidpoint = null,
                     float timerRemainingAtTrigger = 99f)
    {
        if (IsPlaying) return;
        StartCoroutine(RunTransition(nextFloor, onMidpoint, timerRemainingAtTrigger));
    }

    // ── Coroutine ──────────────────────────────────────────────────────────────

    private IEnumerator RunTransition(int nextFloor, System.Action onMidpoint, float timerLeft)
    {
        IsPlaying = true;
        m_CanvasRoot.SetActive(true);
        ResetPanels();

        Color voidColor = timerLeft <= m_DangerTimerThreshold ? k_DangerVoid : k_CrimsonVoid;

        yield return StartCoroutine(PhaseGlitchEntry(m_GlitchDuration));
        yield return StartCoroutine(PhaseTearOpen(m_TearDuration, voidColor));

        // ── Midpoint: do game-state changes here ──────────────────────────────
        onMidpoint?.Invoke();

        yield return StartCoroutine(PhaseFloorReveal(nextFloor, m_RevealDuration));
        yield return StartCoroutine(PhaseTearClose(m_CloseDuration, voidColor));

        m_CanvasRoot.SetActive(false);
        IsPlaying = false;
    }

    // ── Phase 1 — GlitchEntry ─────────────────────────────────────────────────

    private IEnumerator PhaseGlitchEntry(float duration)
    {
        float t = 0f;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float p = t / duration;

            // Darkening overlay
            m_FullFlash.color = new Color(0f, 0f, 0f, Mathf.Lerp(0f, 0.65f, p));

            // Random horizontal glitch bars
            foreach (var bar in m_GlitchBars)
            {
                if (Random.value < m_GlitchBarRate)
                {
                    var brt = bar.rectTransform;
                    brt.anchoredPosition = new Vector2(0f, Random.Range(-540f, 540f));
                    brt.sizeDelta        = new Vector2(1920f, Random.Range(3f, 28f));
                    float r              = Random.value < 0.5f ? 0.85f : 0.12f;
                    bar.color            = new Color(r, 0.02f, 0.04f, Random.Range(0.25f, 0.75f));
                    bar.enabled          = true;
                }
                else
                {
                    bar.enabled = false;
                }
            }

            // Corrupted text fade-in
            float alpha = Mathf.Lerp(0f, 1f, p);
            m_CorruptText.text  = ShuffleText("// BREACH  DETECTED", p);
            m_CorruptText.color = new Color(0.85f, 0.15f, 0.15f, alpha);

            // Canvas shake builds up
            float shake = Mathf.Lerp(0f, 9f, p);
            m_CanvasRT.anchoredPosition = RandomShake(shake);

            yield return null;
        }

        HideGlitchBars();
    }

    // ── Phase 2 — TearOpen ────────────────────────────────────────────────────

    private IEnumerator PhaseTearOpen(float duration, Color voidColor)
    {
        float t = 0f;
        m_LeftImg.color  = k_PanelDark;
        m_RightImg.color = k_PanelDark;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float ease = EaseInCubic(t / duration);

            // Slide panels apart
            m_LeftPanel.anchoredPosition  = new Vector2(Mathf.Lerp(0f, -k_HalfWidth, ease), 0f);
            m_RightPanel.anchoredPosition = new Vector2(Mathf.Lerp(0f,  k_HalfWidth, ease), 0f);

            // Crimson void bleeds in through the gap
            m_CenterVoid.color = Color.Lerp(Color.clear, voidColor, ease);

            // Residual edge glitch
            foreach (var bar in m_GlitchBars)
            {
                if (Random.value < 0.12f)
                {
                    bar.rectTransform.anchoredPosition = new Vector2(0f, Random.Range(-540f, 540f));
                    bar.rectTransform.sizeDelta        = new Vector2(1920f, Random.Range(2f, 10f));
                    bar.color   = new Color(1f, 0.08f, 0.08f, 0.35f);
                    bar.enabled = true;
                }
                else bar.enabled = false;
            }

            // Shake peaks at tear
            float shake = m_PeakShakeAmount * ease;
            m_CanvasRT.anchoredPosition = RandomShake(shake);

            yield return null;
        }

        HideGlitchBars();
        m_CanvasRT.anchoredPosition = Vector2.zero;
    }

    // ── Phase 3 — FloorReveal ─────────────────────────────────────────────────

    private IEnumerator PhaseFloorReveal(int floor, float duration)
    {
        string finalText = $"FLOOR  {floor}";
        float  t         = 0f;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float p = t / duration;

            // Text assembles from glitch chars → final label
            m_FloorLabel.text = p < 0.55f
                ? ShuffleText(finalText, p / 0.55f)
                : finalText;

            // Color: white flash → gold
            m_FloorLabel.color = p < 0.25f
                ? Color.white
                : Color.Lerp(Color.white, new Color(1f, 0.85f, 0.18f, 1f), (p - 0.25f) / 0.75f);

            // Brief full-screen white flash at start
            if (p < 0.25f)
                m_FullFlash.color = new Color(1f, 1f, 1f, Mathf.Lerp(0.75f, 0f, p / 0.25f));
            else
                m_FullFlash.color = Color.clear;

            yield return null;
        }

        m_FloorLabel.text  = finalText;
        m_FloorLabel.color = new Color(1f, 0.85f, 0.18f, 1f);
        m_FullFlash.color  = Color.clear;
    }

    // ── Phase 4 — TearClose ───────────────────────────────────────────────────

    private IEnumerator PhaseTearClose(float duration, Color voidColor)
    {
        float t = 0f;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float ease = EaseOutCubic(t / duration);
            float p    = t / duration;

            // Panels rejoin
            m_LeftPanel.anchoredPosition  = new Vector2(Mathf.Lerp(-k_HalfWidth, 0f, ease), 0f);
            m_RightPanel.anchoredPosition = new Vector2(Mathf.Lerp( k_HalfWidth, 0f, ease), 0f);

            // Void fades
            m_CenterVoid.color = Color.Lerp(voidColor, Color.clear, ease);

            // Labels fade in second half
            if (p > 0.5f)
            {
                float fade = (p - 0.5f) / 0.5f;
                var lc = m_FloorLabel.color;
                m_FloorLabel.color = new Color(lc.r, lc.g, lc.b, 1f - fade);
                var cc = m_CorruptText.color;
                m_CorruptText.color = new Color(cc.r, cc.g, cc.b, 1f - fade);
            }

            yield return null;
        }

        m_FullFlash.color   = Color.clear;
        m_FloorLabel.color  = Color.clear;
        m_CorruptText.color = Color.clear;
    }

    // ── Helpers ────────────────────────────────────────────────────────────────

    private void ResetPanels()
    {
        m_LeftPanel.anchoredPosition  = Vector2.zero;
        m_RightPanel.anchoredPosition = Vector2.zero;
        m_LeftImg.color               = k_PanelClear;
        m_RightImg.color              = k_PanelClear;
        m_CenterVoid.color            = Color.clear;
        m_FullFlash.color             = Color.clear;
        m_FloorLabel.color            = Color.clear;
        m_CorruptText.color           = Color.clear;
        m_CanvasRT.anchoredPosition   = Vector2.zero;
        HideGlitchBars();
    }

    private void HideGlitchBars()
    {
        foreach (var bar in m_GlitchBars) bar.enabled = false;
    }

    private static Vector2 RandomShake(float amount)
        => new Vector2(Random.Range(-amount, amount), Random.Range(-amount, amount));

    private string ShuffleText(string target, float resolve)
    {
        var sb = new StringBuilder(target.Length);
        for (int i = 0; i < target.Length; i++)
        {
            if (target[i] == ' ' || Random.value < resolve)
                sb.Append(target[i]);
            else
                sb.Append(k_GlitchChars[Random.Range(0, k_GlitchChars.Length)]);
        }
        return sb.ToString();
    }

    private static float EaseInCubic(float t)  => t * t * t;
    private static float EaseOutCubic(float t)  { float f = 1f - t; return 1f - f * f * f; }

    // ── UI Construction ────────────────────────────────────────────────────────

    private void BuildUI()
    {
        // Canvas — sortOrder 999 sits above HUD (10) and GameOver (998)
        m_CanvasRoot = new GameObject("TransitionCanvas");
        m_CanvasRoot.transform.SetParent(transform, false);

        var canvas = m_CanvasRoot.AddComponent<Canvas>();
        canvas.renderMode   = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        var scaler = m_CanvasRoot.AddComponent<CanvasScaler>();
        scaler.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        m_CanvasRoot.AddComponent<GraphicRaycaster>();
        m_CanvasRT = m_CanvasRoot.GetComponent<RectTransform>();

        var root = m_CanvasRoot.transform;

        // ── Full-screen flash / dark overlay ──────────────────────────────────
        m_FullFlash = MakeImg(root, "FullFlash", Color.clear);
        Stretch(m_FullFlash.rectTransform);

        // ── Left tear panel ───────────────────────────────────────────────────
        // Pivot (1, 0.5) = right edge anchored at canvas center → covers left half at pos (0,0)
        m_LeftImg = MakeImg(root, "LeftPanel", k_PanelClear);
        m_LeftPanel = m_LeftImg.rectTransform;
        m_LeftPanel.anchorMin      = new Vector2(0.5f, 0.5f);
        m_LeftPanel.anchorMax      = new Vector2(0.5f, 0.5f);
        m_LeftPanel.pivot          = new Vector2(1f, 0.5f);
        m_LeftPanel.sizeDelta      = new Vector2(k_HalfWidth, 1080f);
        m_LeftPanel.anchoredPosition = Vector2.zero;

        // ── Right tear panel ──────────────────────────────────────────────────
        // Pivot (0, 0.5) = left edge anchored at canvas center → covers right half at pos (0,0)
        m_RightImg = MakeImg(root, "RightPanel", k_PanelClear);
        m_RightPanel = m_RightImg.rectTransform;
        m_RightPanel.anchorMin       = new Vector2(0.5f, 0.5f);
        m_RightPanel.anchorMax       = new Vector2(0.5f, 0.5f);
        m_RightPanel.pivot           = new Vector2(0f, 0.5f);
        m_RightPanel.sizeDelta       = new Vector2(k_HalfWidth, 1080f);
        m_RightPanel.anchoredPosition = Vector2.zero;

        // ── Crimson void (gap between panels) ─────────────────────────────────
        m_CenterVoid = MakeImg(root, "CenterVoid", Color.clear);
        Stretch(m_CenterVoid.rectTransform);

        // ── Glitch bars ────────────────────────────────────────────────────────
        m_GlitchBars = new Image[k_GlitchBarCount];
        for (int i = 0; i < k_GlitchBarCount; i++)
        {
            m_GlitchBars[i] = MakeImg(root, $"GlitchBar{i}", Color.clear);
            var brt = m_GlitchBars[i].rectTransform;
            brt.anchorMin = brt.anchorMax = new Vector2(0.5f, 0.5f);
            brt.sizeDelta = new Vector2(1920f, 10f);
            m_GlitchBars[i].enabled = false;
        }

        // ── Corrupted status text ──────────────────────────────────────────────
        m_CorruptText = MakeTMP(root, "CorruptText", 16, Color.clear, TextAlignmentOptions.Center);
        var ctRT = m_CorruptText.rectTransform;
        ctRT.anchorMin = new Vector2(0.25f, 0.595f);
        ctRT.anchorMax = new Vector2(0.75f, 0.645f);
        ctRT.offsetMin = ctRT.offsetMax = Vector2.zero;

        // ── Floor number label ────────────────────────────────────────────────
        m_FloorLabel = MakeTMP(root, "FloorLabel", 80, Color.clear, TextAlignmentOptions.Center);
        m_FloorLabel.fontStyle = FontStyles.Bold;
        var flRT = m_FloorLabel.rectTransform;
        flRT.anchorMin = new Vector2(0.1f, 0.38f);
        flRT.anchorMax = new Vector2(0.9f, 0.62f);
        flRT.offsetMin = flRT.offsetMax = Vector2.zero;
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
                                            float fontSize, Color color,
                                            TextAlignmentOptions align)
    {
        var go  = new GameObject(name);
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.fontSize      = fontSize;
        tmp.color         = color;
        tmp.alignment     = align;
        tmp.raycastTarget = false;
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
