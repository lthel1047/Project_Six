using UnityEngine;

namespace ProjectSix.Core
{

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // Scene name constants — single source of truth for SceneManager.LoadScene calls
    public static class Scenes
    {
        public const string Title    = "Title";
        public const string Loading  = "Loading";
        public const string MainMenu = "MainMenu";
        public const string Ingame   = "Ingame";
    }

    public enum GameState
    {
        None,
        Init,
        Loading,
        Ready,
        MainMenu,
        Playing,
        Paused,
        GameOver
    }

    public GameState CurrentState { get; private set; } = GameState.None;
    public event System.Action<GameState> OnGameStateChanged;

    // Domain Reload off: static must be reset each play session (RULE-01)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Instance = null;

    // Auto-create before any scene Awake runs — eliminates execution-order dependency.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AutoCreate()
    {
        if (Instance != null) return;
        var go = new GameObject("GameManager");
        Object.DontDestroyOnLoad(go);
        go.AddComponent<GameManager>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void Start()
    {
        ChangeState(GameState.Init);
    }

    public void ChangeState(GameState state)
    {
        if (CurrentState == state) return;

        CurrentState = state;
        ApplyStateEffects(CurrentState);
        OnGameStateChanged?.Invoke(CurrentState);
    }

    private void ApplyStateEffects(GameState state)
    {
        switch (state)
        {
            case GameState.Playing:
                Time.timeScale = 1f;
                break;
            case GameState.Paused:
                Time.timeScale = 0f;
                break;
        }
    }
}

} // namespace ProjectSix.Core
