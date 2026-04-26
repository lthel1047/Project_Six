using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace ProjectSix.Core
{

/// <summary>
/// Main menu: game title, PLAY button, and stub access screen info.
/// Builds all UI via ProtoUI — no prefabs required.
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

        // Background
        ProtoUI.CreatePanel(root, "Background", ProtoUI.BgDark);

        // Left accent bar
        ProtoUI.CreatePanel(root, "LeftBar", ProtoUI.Crimson)
               .GetComponent<RectTransform>()
               .SetRect(0, 0, 0.004f, 1f);

        // Right accent bar
        ProtoUI.CreatePanel(root, "RightBar", ProtoUI.Crimson)
               .GetComponent<RectTransform>()
               .SetRect(0.996f, 0, 1f, 1f);

        // ── Left Panel: Title + Lore ──────────────────────────────────────────
        ProtoUI.CreateText(root, "GameTitle",
            "3-SECOND\nSOUL",
            fontSize: 80, color: ProtoUI.Crimson,
            anchorMin: new Vector2(0.08f, 0.5f), anchorMax: new Vector2(0.08f, 0.5f),
            anchoredPos: new Vector2(0, 120), sizeDelta: new Vector2(600, 220),
            alignment: TMPro.TextAlignmentOptions.Left);

        ProtoUI.CreateText(root, "LoreText",
            "Every memory fades in 3 seconds.\nGrab weapons. Chain souls. Climb the tower.",
            fontSize: 22, color: ProtoUI.TextGray,
            anchorMin: new Vector2(0.08f, 0.5f), anchorMax: new Vector2(0.08f, 0.5f),
            anchoredPos: new Vector2(0, 0), sizeDelta: new Vector2(520, 80),
            alignment: TMPro.TextAlignmentOptions.Left);

        // Divider
        ProtoUI.CreatePanel(root, "HDivider", new Color(0.8f, 0.08f, 0.1f, 0.35f))
               .GetComponent<RectTransform>()
               .SetRect(0.08f, 0.43f, 0.42f, 0.435f);

        // ── Right Panel: Buttons ──────────────────────────────────────────────
        float btnX = 380f;
        float btnW = 300f;
        float btnH = 64f;

        ProtoUI.CreateButton(root, "PlayBtn", "▶  ENTER TOWER",
            fontSize: 28,
            anchorMin: new Vector2(0.5f, 0.5f), anchorMax: new Vector2(0.5f, 0.5f),
            anchoredPos: new Vector2(btnX, 80), sizeDelta: new Vector2(btnW, btnH),
            bgColor: ProtoUI.Crimson, textColor: Color.white,
            onClick: OnPlayClicked);

        ProtoUI.CreateButton(root, "SettingsBtn", "⚙  SETTINGS",
            fontSize: 24,
            anchorMin: new Vector2(0.5f, 0.5f), anchorMax: new Vector2(0.5f, 0.5f),
            anchoredPos: new Vector2(btnX, 0), sizeDelta: new Vector2(btnW, btnH),
            bgColor: ProtoUI.PanelDark, textColor: ProtoUI.TextWhite,
            onClick: null); // stub

        ProtoUI.CreateButton(root, "QuitBtn", "✕  QUIT",
            fontSize: 24,
            anchorMin: new Vector2(0.5f, 0.5f), anchorMax: new Vector2(0.5f, 0.5f),
            anchoredPos: new Vector2(btnX, -80), sizeDelta: new Vector2(btnW, btnH),
            bgColor: ProtoUI.PanelDark, textColor: ProtoUI.TextGray,
            onClick: OnQuitClicked);

        // ── Stats Strip (bottom) ──────────────────────────────────────────────
        ProtoUI.CreatePanel(root, "StatsBar", ProtoUI.PanelDark)
               .GetComponent<RectTransform>()
               .SetRect(0, 0, 1f, 0.10f);

        ProtoUI.CreateText(root, "StatsBestFloor",
            "BEST FLOOR : —",
            fontSize: 20, color: ProtoUI.TextGray,
            anchorMin: new Vector2(0.1f, 0), anchorMax: new Vector2(0.1f, 0),
            anchoredPos: new Vector2(0, 52), sizeDelta: new Vector2(260, 32),
            alignment: TMPro.TextAlignmentOptions.Left);

        ProtoUI.CreateText(root, "StatsBestCombo",
            "BEST CHAIN : —",
            fontSize: 20, color: ProtoUI.TextGray,
            anchorMin: new Vector2(0.35f, 0), anchorMax: new Vector2(0.35f, 0),
            anchoredPos: new Vector2(0, 52), sizeDelta: new Vector2(260, 32),
            alignment: TMPro.TextAlignmentOptions.Left);

        // Player tag
        ProtoUI.CreateText(root, "PlayerTag",
            "SOUL #0001",
            fontSize: 18, color: ProtoUI.Gold,
            anchorMin: new Vector2(0.85f, 0), anchorMax: new Vector2(0.85f, 0),
            anchoredPos: new Vector2(0, 52), sizeDelta: new Vector2(200, 32),
            alignment: TMPro.TextAlignmentOptions.Right);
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
