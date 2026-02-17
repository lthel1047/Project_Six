using UnityEngine;

namespace ProjectSix.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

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

        private void Awake()
        {
            if( Instance != null && Instance != this )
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

        public void ChangeState(GameState state) {
            if( CurrentState == state )
                return;

            CurrentState = state;
            HandheldStatusChange(CurrentState);
            OnGameStateChanged?.Invoke(CurrentState);
        }

        private void HandheldStatusChange(GameState state)
        {
            switch( state )
            {
                case GameState.Init:

                    break;

                case GameState.Ready:
                    break;

                case GameState.Playing:
                    Time.timeScale = 1f;
                    break;

                case GameState.Paused:
                    Time.timeScale = 0f;
                    break;
            }
        }
    }
}
