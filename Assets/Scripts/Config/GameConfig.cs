using UnityEngine;

namespace Game.Config
{
    /// <summary>
    /// 游戏配置常量
    /// </summary>
    public static class GameConfig
    {
        // API配置
        public const string API_BASE_URL = "https://api.heroking.example.com";
        public const int API_TIMEOUT_MS = 10000;

        // 战斗配置
        public const float BATTLE_TICK_INTERVAL = 1.0f / 30f; // 30fps
        public const int MAX_BATTLE_SPEED = 4;
        public const float DAMAGE_NUMBER_DURATION = 0.6f;

        // UI配置
        public const float UI_ENTER_DURATION = 0.3f;
        public const float UI_EXIT_DURATION = 0.25f;

        // 资源刷新
        public const int ENERGY_RECOVERY_INTERVAL_MINUTES = 5;
        public const int MAX_ENERGY_CAP = 100;

        // 版本
        public const string GAME_VERSION = "1.0.0";
        public const string GAME_CHANNEL = "official";
    }
}
