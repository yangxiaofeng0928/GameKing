using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Network
{
    /// <summary>
    /// 网络通道 - REST API 调用封装
    /// 对应技术架构文档：REST通道（管理操作）
    /// 
    /// 已与Charlie后端对齐（2026-04-24互审确认）
    /// </summary>
    public static class ApiClient
    {
        private static string _baseUrl = "https://api.heroking.example.com";

        // 请求超时时间（毫秒）
        private const int _timeout = 10000;

        #region GET/POST 基础方法

        /// <summary>
        /// GET请求
        /// </summary>
        public static async System.Threading.Tasks.Task<T> GetAsync<T>(string path)
        {
            string url = $"{_baseUrl}{path}";
            Debug.Log($"[ApiClient] GET: {url}");

            // 简化实现（实际项目使用UnityWebRequest或HttpClient）
            await new System.Threading.Tasks.Task.Delay(100);
            return default(T);
        }

        /// <summary>
        /// POST请求
        /// </summary>
        public static async System.Threading.Tasks.Task<T> PostAsync<T>(string path, object body)
        {
            string url = $"{_baseUrl}{path}";
            string jsonBody = JsonUtility.ToJson(body);
            Debug.Log($"[ApiClient] POST: {url}, body: {jsonBody}");

            await new System.Threading.Tasks.Task.Delay(100);
            return default(T);
        }

        #endregion

        #region 扫荡接口（对应 T-17 联调）

        /// <summary>
        /// 获取历史最优战斗结果（用于扫荡）
        /// 路径：GET /api/v1/battle/sweep/best-result?stage_id={stageId}
        /// 响应：has_result + star（对齐后端）
        /// </summary>
        public static async System.Threading.Tasks.Task<BestResultResponse> GetBestBattleResult(int stageId)
        {
            return await GetAsync<BestResultResponse>($"/api/v1/battle/sweep/best-result?stage_id={stageId}");
        }

        #endregion

        #region 资源经济接口

        /// <summary>
        /// 获取玩家资源钱包
        /// 路径：GET /api/v1/wallet/balance
        /// 响应：energy/max_energy（对齐后端）
        /// </summary>
        public static async System.Threading.Tasks.Task<WalletResponse> GetWallet()
        {
            return await GetAsync<WalletResponse>("/api/v1/wallet/balance");
        }

        /// <summary>
        /// 消耗资源（后端路径不同）
        /// 路径：POST /api/v1/wallet/consume
        /// </summary>
        public static async System.Threading.Tasks.Task<WalletUpdateResponse> ConsumeWallet(WalletConsumeRequest request)
        {
            return await PostAsync<WalletUpdateResponse>("/api/v1/wallet/consume", request);
        }

        #endregion

        #region 武将/装备接口

        /// <summary>
        /// 获取武将列表
        /// 路径：GET /api/v1/hero/list
        /// </summary>
        public static async System.Threading.Tasks.Task<HeroListResponse> GetHeroList()
        {
            return await GetAsync<HeroListResponse>("/api/v1/hero/list");
        }

        /// <summary>
        /// 获取装备列表
        /// 路径：GET /api/v1/equipment/list
        /// </summary>
        public static async System.Threading.Tasks.Task<EquipmentListResponse> GetEquipmentList()
        {
            return await GetAsync<EquipmentListResponse>("/api/v1/equipment/list");
        }

        #endregion

        #region 公会接口

        /// <summary>
        /// 获取我的公会信息
        /// 路径：GET /api/v1/guild/my（对齐后端）
        /// </summary>
        public static async System.Threading.Tasks.Task<GuildInfoResponse> GetMyGuild()
        {
            return await GetAsync<GuildInfoResponse>("/api/v1/guild/my");
        }

        /// <summary>
        /// 获取公会成员列表（需传入guildId）
        /// 路径：GET /api/v1/guild/{guildId}/members
        /// </summary>
        public static async System.Threading.Tasks.Task<GuildMembersResponse> GetGuildMembers(int guildId)
        {
            return await GetAsync<GuildMembersResponse>($"/api/v1/guild/{guildId}/members");
        }

        #endregion

        #region 竞技场接口

        /// <summary>
        /// 获取竞技场对手列表
        /// 路径：GET /api/v1/arena/match（无s，对齐后端）
        /// </summary>
        public static async System.Threading.Tasks.Task<ArenaMatchesResponse> GetArenaMatch()
        {
            return await GetAsync<ArenaMatchesResponse>("/api/v1/arena/match");
        }

        /// <summary>
        /// 获取竞技场排行
        /// 路径：GET /api/v1/arena/rank（无s，对齐后端）
        /// </summary>
        public static async System.Threading.Tasks.Task<ArenaRankingsResponse> GetArenaRank()
        {
            return await GetAsync<ArenaRankingsResponse>("/api/v1/arena/rank");
        }

        #endregion
    }

    #region 扫荡相关响应（已对齐后端字段）

    [Serializable]
    public class BestResultResponse
    {
        public int stage_id;          // 字段名对齐Go
        public bool has_result;       // 后端用has_result
        public int star;              // 后端用star（非starRating）
        public int hp_percent;        // 后端有此字段
        public int battle_time_ms;     // 后端用毫秒
        public List<RewardItem> reward; // 后端用reward（非rewardItems/rewardAmounts）
    }

    [Serializable]
    public class RewardItem
    {
        public string type;           // "gold"/"exp"/"item"
        public int template_id;       // 字段名对齐Go
        public int count;
    }

    #endregion

    #region 资源经济（已对齐后端字段）

    [Serializable]
    public class WalletResponse
    {
        public long gold;            // Go int64 → C# long
        public long diamond;        // Go int64 → C# long
        public int energy;           // 一致
        public int max_energy;       // 后端用下划线
        public long honor;           // 后端有honor字段
        public int vip;              // 后端有vip字段
        // 注意：后端无level字段，需单独接口
    }

    [Serializable]
    public class WalletConsumeRequest
    {
        public string currency_type;  // 下划线格式对齐Go
        public long amount;          // Go int64 → C# long
        public string reason;         // 下划线格式对齐Go
    }

    [Serializable]
    public class WalletUpdateResponse
    {
        public bool success;
        public long new_value;       // 下划线格式对齐Go
    }

    #endregion

    #region 武将/装备

    [Serializable]
    public class HeroListResponse
    {
        public List<HeroData> heroes;
    }

    [Serializable]
    public class HeroData
    {
        public int hero_id;
        public int template_id;
        public int level;
        public int star;
        public int power;
    }

    [Serializable]
    public class EquipmentListResponse
    {
        public List<EquipmentData> equipments;
    }

    [Serializable]
    public class EquipmentData
    {
        public int equipment_id;
        public int template_id;
        public int slot_type;
        public int strength_level;
    }

    #endregion

    #region 公会（已对齐后端字段）

    [Serializable]
    public class GuildInfoResponse
    {
        public GuildData guild;         // 后端返回 {guild: {...}}
    }

    [Serializable]
    public class GuildData
    {
        public int id;
        public string name;
        public int level;
        public long leader_id;        // Go int64
        public string leader_name;     // 后端计算后返回
        public int member_count;        // 下划线格式
        public int max_member;        // 下划线格式
        public string notice;
    }

    [Serializable]
    public class GuildMembersResponse
    {
        public List<GuildMemberData> list; // 后端返回{list: [...]}
    }

    [Serializable]
    public class GuildMemberData
    {
        public int role_id;
        public string name;
        public int level;
        public int power;
        public int title;             // 0=成员 1=副会长 2=会长
        public bool is_online;        // 下划线格式
        public string joined_at;      // 时间字符串
    }

    #endregion

    #region 竞技场（已对齐后端字段）

    [Serializable]
    public class ArenaMatchesResponse
    {
        public int my_rank;          // 后端返回my_rank
        public List<ArenaPlayer> players; // 后端用players（非opponents）
    }

    [Serializable]
    public class ArenaPlayer
    {
        public long role_id;
        public string name;
        public int level;
        public int power;
        public int rank;
        public int win_count;
        public int fight_count;
    }

    [Serializable]
    public class ArenaRankingsResponse
    {
        public List<ArenaRankingData> rankings;
    }

    [Serializable]
    public class ArenaRankingData
    {
        public int rank;
        public long role_id;
        public string name;
        public int power;
    }

    #endregion
}