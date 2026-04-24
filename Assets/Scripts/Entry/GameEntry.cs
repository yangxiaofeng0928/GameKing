using UnityEngine;
using Game.UI;
using Game.Network;
using Game.Battle;
using Game.Skills;

namespace Game
{
    /// <summary>
    /// 游戏入口脚本 - 挂载到场景根对象
    /// 负责全局初始化和生命周期管理
    /// </summary>
    public class GameEntry : MonoBehaviour
    {
        [Header("Core Managers")]
        [SerializeField] private UIManager uiManager;
        [SerializeField] private BattleManager battleManager;
        [SerializeField] private SkillManager skillManager;
        [SerializeField] private PlayerDataManager playerDataManager;

        [Header("Config")]
        [SerializeField] private bool enableDebugLog = true;
        [SerializeField] private string gameVersion = "1.0.0";

        void Awake()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            if (enableDebugLog)
            {
                Debug.Log($"[GameEntry] HeroKing v{gameVersion} initializing...");
            }

            InitializeCoreSystems();
        }

        void Start()
        {
            // 显示主界面
            ShowMainWindow();
        }

        private void InitializeCoreSystems()
        {
            // UI系统初始化（框架自带）
            if (uiManager == null)
            {
                var go = new GameObject("UIManager");
                uiManager = go.AddComponent<UIManager>();
            }

            // 战斗系统初始化
            if (battleManager == null)
            {
                var go = new GameObject("BattleManager");
                battleManager = go.AddComponent<BattleManager>();
            }

            // 技能系统初始化
            if (skillManager == null)
            {
                var go = new GameObject("SkillManager");
                skillManager = go.AddComponent<SkillManager>();
            }

            // 玩家数据中心
            if (playerDataManager == null)
            {
                var go = new GameObject("PlayerDataManager");
                playerDataManager = go.AddComponent<PlayerDataManager>();
            }

            DontDestroyOnLoad(gameObject);
            Debug.Log("[GameEntry] All core systems initialized.");
        }

        private async void ShowMainWindow()
        {
            await new System.Threading.Tasks.Task.Delay(200);
            uiManager.ShowWindow<MainWindow>();
        }

        void OnApplicationPause(bool pause)
        {
            if (!pause)
            {
                // 从后台恢复，刷新玩家数据
                _ = playerDataManager.RefreshAsync();
            }
        }
    }
}
