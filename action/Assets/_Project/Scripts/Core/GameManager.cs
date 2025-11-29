using UnityEngine;

namespace Megaloot
{
    /// <summary>
    /// 游戏主管理器 - 单例模式
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("游戏状态")]
        [SerializeField] private GameState currentState = GameState.MainMenu;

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

        public void ChangeState(GameState newState)
        {
            currentState = newState;
            OnStateChanged(newState);
        }

        private void OnStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.MainMenu:
                    break;
                case GameState.Inventory:
                    break;
                case GameState.Combat:
                    break;
                case GameState.Reward:
                    break;
                case GameState.GameOver:
                    break;
            }
        }

        public GameState GetCurrentState() => currentState;
    }

    public enum GameState
    {
        MainMenu,
        Inventory,
        Combat,
        Reward,
        GameOver
    }
}
