using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

namespace ProjectSix.Core
{

/// <summary>
/// Title screen: shows game logo and START button.
/// Builds all UI via ProtoUI — no prefabs required.
/// </summary>
public class TitleScene : BaseScene
{
    private TextMeshProUGUI m_PressAnyText;
    private float           m_BlinkTimer;
    private bool            m_InputLocked;

    protected override void Init()
    {
        base.Init();
        CurrentSceneType = SceneType.Title;
        BuildUI();
    }

    private void BuildUI()
    {
        var canvas = ProtoUI.CreateCanvas("TitleCanvas");
        var root   = canvas.transform;

        // Full-screen dark background
        ProtoUI.CreatePanel(root, "Background", ProtoUI.BgDark);

        // Decorative top bar
        ProtoUI.CreatePanel(root, "TopBar", ProtoUI.Crimson)
               .GetComponent<RectTransform>()
               .SetRect(0, 0.97f, 1, 1f);

        // Bottom bar
        ProtoUI.CreatePanel(root, "BottomBar", ProtoUI.Crimson)
               .GetComponent<RectTransform>()
               .SetRect(0, 0, 1, 0.03f);

        // Game title
        ProtoUI.CreateText(root, "Title",
            "3-SECOND SOUL",
            fontSize: 96, color: ProtoUI.Crimson,
            anchorMin: new Vector2(0.5f, 0.5f), anchorMax: new Vector2(0.5f, 0.5f),
            anchoredPos: new Vector2(0, 120),
            sizeDelta: new Vector2(1200, 140));

        // Sub-title
        ProtoUI.CreateText(root, "SubTitle",
            "The Berserker of 3-Second Memory — Tower of Oblivion",
            fontSize: 28, color: ProtoUI.Gold,
            anchorMin: new Vector2(0.5f, 0.5f), anchorMax: new Vector2(0.5f, 0.5f),
            anchoredPos: new Vector2(0, 40),
            sizeDelta: new Vector2(900, 50));

        // Divider
        ProtoUI.CreatePanel(root, "Divider", new Color(0.8f, 0.08f, 0.1f, 0.4f))
               .GetComponent<RectTransform>()
               .SetRect(0.3f, 0.465f, 0.7f, 0.470f);

        // Press any key hint
        m_PressAnyText = ProtoUI.CreateText(root, "PressAny",
            "[ PRESS ANY KEY TO START ]",
            fontSize: 30, color: ProtoUI.TextGray,
            anchorMin: new Vector2(0.5f, 0.5f), anchorMax: new Vector2(0.5f, 0.5f),
            anchoredPos: new Vector2(0, -100),
            sizeDelta: new Vector2(700, 50));

        // START Button
        ProtoUI.CreateButton(root, "StartBtn", "START GAME",
            fontSize: 34,
            anchorMin: new Vector2(0.5f, 0.5f), anchorMax: new Vector2(0.5f, 0.5f),
            anchoredPos: new Vector2(0, -190),
            sizeDelta: new Vector2(340, 70),
            bgColor: ProtoUI.Crimson, textColor: Color.white,
            onClick: OnStartClicked);

        // Version label
        ProtoUI.CreateText(root, "Version",
            "PROTOTYPE v0.1",
            fontSize: 18, color: ProtoUI.TextGray,
            anchorMin: Vector2.zero, anchorMax: Vector2.zero,
            anchoredPos: new Vector2(120, 30),
            sizeDelta: new Vector2(200, 30));
    }

    private void Update()
    {
        // Blink "press any key" text
        m_BlinkTimer += Time.deltaTime;
        if (m_PressAnyText != null)
        {
            float alpha = Mathf.Abs(Mathf.Sin(m_BlinkTimer * 1.5f));
            var c = m_PressAnyText.color;
            m_PressAnyText.color = new Color(c.r, c.g, c.b, alpha);
        }

        if (!m_InputLocked && Input.anyKeyDown)
            OnStartClicked();
    }

    private void OnStartClicked()
    {
        if (m_InputLocked) return;
        m_InputLocked = true;
        SceneManager.LoadScene(GameManager.Scenes.Loading);
    }

    public override void Clear() { }
}

} // namespace ProjectSix.Core

// Extension to make RectTransform setup concise
internal static class RectTransformExt
{
    internal static void SetRect(this UnityEngine.RectTransform rt,
        float xMin, float yMin, float xMax, float yMax)
    {
        rt.anchorMin = new Vector2(xMin, yMin);
        rt.anchorMax = new Vector2(xMax, yMax);
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }
}
