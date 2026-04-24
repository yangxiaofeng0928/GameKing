using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Skills
{
    /// <summary>
    /// 技能管理器 - 负责技能数据管理、CD追踪、被动触发
    /// 
    /// 设计规范：
    /// - 主动技能：cdMax（回合冷却），energyCost（能量消耗），服务端决策释放
    /// - 被动技能：无CD，由服务端判断触发条件后直接应用效果
    /// - CD由服务端驱动，前端仅展示CD遮罩动画
    /// - 能量随回合增长，服务端驱动
    /// </summary>
    public class SkillManager : MonoBehaviour
    {
        private static SkillManager _instance;
        public static SkillManager Instance => _instance;

        // 技能数据缓存（客户端缓存）
        private readonly Dictionary<int, SkillData> _skillDataCache = new Dictionary<int, SkillData>();

        // 武将技能状态（战斗中）
        private readonly Dictionary<string, HeroSkillState> _heroSkillStates = new Dictionary<string, HeroSkillState>();

        #region 单例

        private void Awake()
        {
            if (_instance != null)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
        }

        #endregion

        #region 技能数据管理

        /// <summary>
        /// 初始化技能数据（从配置表加载）
        /// </summary>
        public void InitializeSkillData(List<SkillData> skills)
        {
            _skillDataCache.Clear();
            foreach (var skill in skills)
            {
                _skillDataCache[skill.skillId] = skill;
            }
            Debug.Log($"[SkillManager] Initialized {_skillDataCache.Count} skills");
        }

        /// <summary>
        /// 获取技能数据
        /// </summary>
        public SkillData GetSkillData(int skillId)
        {
            if (_skillDataCache.TryGetValue(skillId, out var data))
            {
                return data;
            }
            return null;
        }

        #endregion

        #region 战斗中的技能状态管理

        /// <summary>
        /// 初始化武将技能状态（进入战斗时调用）
        /// </summary>
        public void InitializeHeroSkills(string playerId, List<SkillData> skills)
        {
            var state = new HeroSkillState
            {
                playerId = playerId,
                skills = new List<SkillData>(skills),
                currentCDs = new Dictionary<int, int>(),    // skillId -> cdLeft
                currentEnergy = 0,
            };

            // 初始化所有主动技能CD为0（可立即释放）
            foreach (var skill in skills)
            {
                if (skill.type == "active")
                {
                    state.currentCDs[skill.skillId] = 0;
                }
            }

            _heroSkillStates[playerId] = state;
        }

        /// <summary>
        /// 更新CD（服务端同步）
        /// </summary>
        public void UpdateCD(string playerId, int skillId, int cdLeft)
        {
            if (_heroSkillStates.TryGetValue(playerId, out var state))
            {
                state.currentCDs[skillId] = cdLeft;

                // CD转好时触发事件
                if (cdLeft == 0)
                {
                    OnSkillCDReady?.Invoke(playerId, skillId);
                }
            }
        }

        /// <summary>
        /// 更新能量（服务端驱动）
        /// </summary>
        public void UpdateEnergy(string playerId, int energy)
        {
            if (_heroSkillStates.TryGetValue(playerId, out var state))
            {
                state.currentEnergy = energy;
            }
        }

        /// <summary>
        /// 获取技能CD剩余回合
        /// </summary>
        public int GetCDLeft(string playerId, int skillId)
        {
            if (_heroSkillStates.TryGetValue(playerId, out var state))
            {
                if (state.currentCDs.TryGetValue(skillId, out var cd))
                {
                    return cd;
                }
            }
            return 0;
        }

        /// <summary>
        /// 获取当前能量
        /// </summary>
        public int GetCurrentEnergy(string playerId)
        {
            if (_heroSkillStates.TryGetValue(playerId, out var state))
            {
                return state.currentEnergy;
            }
            return 0;
        }

        /// <summary>
        /// 判断技能是否可用
        /// </summary>
        public bool IsSkillUsable(string playerId, int skillId)
        {
            if (!_heroSkillStates.TryGetValue(playerId, out var state))
                return false;

            if (!state.currentCDs.TryGetValue(skillId, out var cd))
                return false;

            var skillData = GetSkillData(skillId);
            if (skillData == null) return false;

            // CD=0 且 能量足够
            return cd == 0 && state.currentEnergy >= skillData.energyCost;
        }

        #endregion

        #region 被动技能触发

        /// <summary>
        /// 被动技能触发（服务端判断后通知前端）
        /// </summary>
        public void OnPassiveTriggered(string playerId, int skillId, string effectType)
        {
            Debug.Log($"[SkillManager] Passive triggered: player={playerId}, skill={skillId}, effect={effectType}");

            // 触发事件，通知UI播放特效
            OnPassiveSkillTriggered?.Invoke(playerId, skillId, effectType);
        }

        /// <summary>
        /// 被动技能触发事件
        /// 参数：playerId, skillId, effectType
        /// </summary>
        public event Action<string, int, string> OnPassiveSkillTriggered;

        #endregion

        #region 技能执行

        /// <summary>
        /// 技能CD转好事件（用于UI显示特效）
        /// </summary>
        public event Action<string, int> OnSkillCDReady;

        /// <summary>
        /// 技能执行事件（服务端通知）
        /// </summary>
        public void OnSkillExecuted(string playerId, int skillId)
        {
            Debug.Log($"[SkillManager] Skill executed: player={playerId}, skill={skillId}");

            // 如果是主动技能，设置CD
            var skillData = GetSkillData(skillId);
            if (skillData != null && skillData.type == "active")
            {
                // 使用配置中的cdMax作为初始CD
                UpdateCD(playerId, skillId, skillData.cdMax);
            }
        }

        #endregion

        #region 战斗结束清理

        /// <summary>
        /// 清理战斗数据
        /// </summary>
        public void ClearBattleData()
        {
            _heroSkillStates.Clear();
        }

        #endregion
    }

    /// <summary>
    /// 武将技能状态
    /// </summary>
    public class HeroSkillState
    {
        public string playerId;
        public List<SkillData> skills;
        public Dictionary<int, int> currentCDs;    // skillId -> cdLeft
        public int currentEnergy;
    }
}