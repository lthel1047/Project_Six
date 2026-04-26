using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

namespace ProjectSix.Core
{

/// <summary>
/// Loading screen: shows a progress bar and status message, then loads MainMenu.
/// PlayFab login is attempted but bypassed on failure so development isn't blocked.
/// </summary>
public class LoadingScene : BaseScene
{
    private Image            m_ProgressFill;
    private TextMeshProUGUI  m_MessageText;
    private TextMeshProUGUI  m_PercentText;

    protected override void Init()
    {
        base.Init();
        GameManager.Instance.ChangeState(GameManager.GameState.Loading);
        BuildUI();
        StartCoroutine(LoadProcess());
    }

    private void BuildUI()
    {
        var canvas = ProtoUI.CreateCanvas("LoadingCanvas");
        var root   = canvas.transform;

        ProtoUI.CreatePanel(root, "Background", ProtoUI.BgDark);

        // Title
        ProtoUI.CreateText(root, "Title",
            "3-SECOND SOUL",
            fontSize: 52, color: ProtoUI.Crimson,
            anchorMin: new Vector2(0.5f, 0.5f), anchorMax: new Vector2(0.5f, 0.5f),
            anchoredPos: new Vector2(0, 80), sizeDelta: new Vector2(700, 80));

        // Status message
        m_MessageText = ProtoUI.CreateText(root, "Message",
            "Initializing...",
            fontSize: 24, color: ProtoUI.TextGray,
            anchorMin: new Vector2(0.5f, 0.5f), anchorMax: new Vector2(0.5f, 0.5f),
            anchoredPos: new Vector2(0, -10), sizeDelta: new Vector2(600, 40));

        // Progress bar
        m_ProgressFill = ProtoUI.CreateFillBar(root, "Progress",
            anchorMin: new Vector2(0.5f, 0.5f), anchorMax: new Vector2(0.5f, 0.5f),
            anchoredPos: new Vector2(0, -60),
            sizeDelta: new Vector2(600, 12),
            bgColor: new Color(0.15f, 0.15f, 0.2f, 1f),
            fillColor: ProtoUI.Crimson);
        m_ProgressFill.fillAmount = 0f;

        // Percent label
        m_PercentText = ProtoUI.CreateText(root, "Percent",
            "0%",
            fontSize: 20, color: ProtoUI.TextGray,
            anchorMin: new Vector2(0.5f, 0.5f), anchorMax: new Vector2(0.5f, 0.5f),
            anchoredPos: new Vector2(0, -85), sizeDelta: new Vector2(200, 30));
    }

    private IEnumerator LoadProcess()
    {
        // Step 1: basic init
        SetProgress("System initializing...", 0.1f);
        yield return new WaitForSeconds(0.3f);

        // Step 2: try PlayFab login (with timeout)
        SetProgress("Connecting to server...", 0.3f);

        bool loginOk = false;
        if (NetworkManager.Instance != null)
        {
            var loginTask = NetworkManager.Instance.Login();
            float elapsed = 0f;
            while (!loginTask.IsCompleted && elapsed < 3f)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }
            loginOk = loginTask.IsCompleted && loginTask.Result;
        }

        if (loginOk)
            SetProgress("Login successful", 0.6f);
        else
            SetProgress("Proceeding offline", 0.6f); // dev bypass

        yield return new WaitForSeconds(0.4f);

        // Step 3: asset ready
        SetProgress("Ready", 1.0f);
        yield return new WaitForSeconds(0.5f);

        SceneManager.LoadScene(GameManager.Scenes.MainMenu);
    }

    private void SetProgress(string message, float progress)
    {
        if (m_MessageText  != null) m_MessageText.text  = message;
        if (m_ProgressFill != null) m_ProgressFill.fillAmount = progress;
        if (m_PercentText  != null) m_PercentText.text  = $"{Mathf.RoundToInt(progress * 100)}%";
    }

    public override void Clear() { }
}

} // namespace ProjectSix.Core
