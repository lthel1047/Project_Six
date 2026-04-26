using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace ProjectSix.Core
{

/// <summary>
/// Main menu: game title, PLAY button, and stub access screen info.
/// Builds all UI via ProtoUI — no prefabs required.
/// Laid out for 1920×1080 reference resolution (ProtoUI CanvasScaler).
///
/// Layout (x in pixels at 1920 wide):
///   Left column  center x ≈ 480  (anchor 0.25)  — title, lore
///   Right column center x ≈ 1382 (anchor 0.72)  — buttons
///   Bottom strip                                  — stats
/// </summary>
public class MainMenuScene : BaseScene
{
    protected override void Init()
    {
        base.Init();
        GameManager.Instance.ChangeState(GameManager.GameState.MainMenu);
        BuildUI();
    }

    private void BuildUI()
    {
        var canvas = ProtoUI.CreateCanvas("MainMenuCanvas");
        var root   = canvas.transform;

        // ── Background ────────────────────────────────────────────────────────
        ProtoUI.CreatePanel(root, "Background", ProtoUI.BgDark);

        // Accent bars (left / right edges)
        ProtoUI.CreatePanel(root, "LeftBar",  ProtoUI.Crimson).SetRect(0,      0, 0.004f, 1f);
        ProtoUI.CreatePanel(root, "RightBar", ProtoUI.Crimson).SetRect(0.996f, 0, 1f,     1f);

        // Center divider between left and right panels
        ProtoUI.CreatePanel(root, "VDivider", new Color(0.8f, 0.08f, 0.1f, 0.18f))
               .SetRect(0.499f, 0.1f, 0.501f, 0.9f);

        // ── Left Panel: Title + Lore ──────────────────────────────────────────
        // Anchor 0.25 → pixel x 480.  sizeDelta 720 → spans x 120–840. Safe on 1920.

        ProtoUI.CreateText(root, "GameTitle",
            "3-SECOND\nSOUL",
            fontSize: 80, color: ProtoUI.Crimson,
            anchorMin: new Vector2(0.25f, 0.5f), anchorMax: new Vector2(0.25f, 0.5f),
            anchoredPos: new Vector2(0, 110), sizeDelta: new Vector2(720, 220),
            alignment: TextAlignmentOptions.Left);

        ProtoUI.CreateText(root, "LoreText",
            "Every memory fades in 3 seconds.\nGrab weapons. Chain souls. Climb the tower.",
            fontSize: 22, color: ProtoUI.TextGray,
            anchorMin: new Vector2(0.25f, 0.5f), anchorMax: new Vector2(0.25f, 0.5f),
            anchoredPos: new Vector2(0, -60), sizeDelta: new Vector2(680, 80),
            alignment: TextAlignmentOptions.Left);

        // Horizontal divider between title and lore  (y ≈ 525 / 1080 = 0.486)
        ProtoUI.CreatePanel(root, "HDivider", new Color(0.8f, 0.08f, 0.1f, 0.35f))
               .SetRect(0.05f, 0.483f, 0.46f, 0.487f);

        // ── Right Panel: Buttons ──────────────────────────────────────────────
        // Anchor 0.72 → pixel x 1382.  sizeDelta 360 → spans x 1202–1562. Safe on 1920.
        const float btnW = 360f;
        const float btnH = 72f;

        ProtoUI.CreateButton(root, "PlayBtn", "▶  ENTER TOWER",
            fontSize: 28,
            anchorMin: new Vector2(0.72f, 0.5f), anchorMax: new Vector2(0.72f, 0.5f),
            anchoredPos: new Vector2(0,   100), sizeDelta: new Vector2(btnW, btnH),
            bgColor: ProtoUI.Crimson, textColor: Color.white,
            onClick: OnPlayClicked);

        ProtoUI.CreateButton(root, "SettingsBtn", "⚙  SETTINGS",
            fontSize: 24,
            anchorMin: new Vector2(0.72f, 0.5f), anchorMax: new Vector2(0.72f, 0.5f),
            anchoredPos: new Vector2(0,     0), sizeDelta: new Vector2(btnW, btnH),
            bgColor: ProtoUI.PanelDark, textColor: ProtoUI.TextWhite,
            onClick: null);

        ProtoUI.CreateButton(root, "QuitBtn", "✕  QUIT",
            fontSize: 24,
            anchorMin: new Vector2(0.72f, 0.5f), anchorMax: new Vector2(0.72f, 0.5f),
            anchoredPos: new Vector2(0,  -100), sizeDelta: new Vector2(btnW, btnH),
            bgColor: ProtoUI.PanelDark, textColor: ProtoUI.TextGray,
            onClick: OnQuitClicked);

        // ── Stats Strip (bottom 10 %) ─────────────────────────────────────────
        // Strip: y 0–108 px.  Text centers at y 54 (vertically centered in strip).
        ProtoUI.CreatePanel(root, "StatsBar", ProtoUI.PanelDark)
               .SetRect(0, 0, 1f, 0.10f);

        ProtoUI.CreateText(root, "StatsBestFloor",
            "BEST FLOOR : —",
            fontSize: 20, color: ProtoUI.TextGray,
            anchorMin: new Vector2(0.05f, 0f), anchorMax: new Vector2(0.05f, 0f),
            anchoredPos: new Vector2(130, 54), sizeDelta: new Vector2(260, 36),
            alignment: TextAlignmentOptions.Left);

        ProtoUI.CreateText(root, "StatsBestCombo",
            "BEST CHAIN : —",
            fontSize: 20, color: ProtoUI.TextGray,
            anchorMin: new Vector2(0.38f, 0f), anchorMax: new Vector2(0.38f, 0f),
            anchoredPos: new Vector2(0, 54), sizeDelta: new Vector2(260, 36),
            alignment: TextAlignmentOptions.Left);

        ProtoUI.CreateText(root, "PlayerTag",
            "SOUL  #0001",
            fontSize: 18, color: ProtoUI.Gold,
            anchorMin: new Vector2(0.82f, 0f), anchorMax: new Vector2(0.82f, 0f),
            anchoredPos: new Vector2(0, 54), sizeDelta: new Vector2(240, 36),
            alignment: TextAlignmentOptions.Right);
    }

    private void OnPlayClicked()
    {
        GameManager.Instance.ChangeState(GameManager.GameState.Playing);
        SceneManager.LoadScene(GameManager.Scenes.Ingame);
    }

    private void OnQuitClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public override void Clear() { }
}

} // namespace ProjectSix.Core
