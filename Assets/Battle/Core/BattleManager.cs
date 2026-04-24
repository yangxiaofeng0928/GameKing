using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

namespace Game.Battle
{
    /// <summary>
    /// 战斗流程状态机
    /// 对应设计规范：副本选择 → 队伍编成 → 战斗演出 → 结算
    /// </summary>
    public enum BattleState
    {
        Idle = 0,           // 空闲
        Selecting = 1,       // 副本选择中
        TeamConfirm = 2,    // 队伍确认中
        BattleLoop = 3,     // 战斗中
        Paused = 4,         // 暂停
        Result = 5,         // 结算
    }

    /// <summary>
    /// 战斗单元数据
    /// </summary>
    [Serializable]
    public class BattleUnit
    {
        public int unitId;
        public string playerId;          // 对应BattleFrame中的player_id
        public string name;
        public int hp;
        public int maxHp;
        public int energy;               // 当前能量
        public int maxEnergy = 100;      // 最大能量
        public bool isPlayerSide;        // 是否为我方
        public HeroRarity rarity;

        // 位置信息
        public Vector2 position;
        public int slotIndex;            // 站位索引（0-2前排，3-5后排）

        // 状态
        public bool isDead => hp <= 0;
        public float hpRatio => maxHp > 0 ? (float)hp / maxHp : 0f;
        public float energyRatio => maxEnergy > 0 ? (float)energy / maxEnergy : 0f;
    }

    /// <summary>
    /// 战斗配置
    /// </summary>
    [Serializable]
    public class BattleConfig
    {
        public int chapterId;            // 章节ID
        public int stageId;              // 关卡ID
        public int[] alliedHeroIds;      // 我方武将ID列表
        public int[] enemyHeroIds;       // 敌方武将ID列表
        public float battleSpeed = 1f;   // 战斗速度（1x/2x/4x）
        public bool autoBattle = true;   // 是否自动战斗
    }

    /// <summary>
    /// 战斗核心管理器
    /// 
    /// 数据流：
    /// 服务端：Battle服 → BattleFrame（帧数据）
    ///   ↓
    /// 前端：解析frame → 播放攻击动画 → 计算位置 → 飘字
    /// 
    /// BattleFrame protobuf定义（Charlie提供）:
    /// message BattleFrame {
    ///     int32 frame_id = 1;
    ///     int64 timestamp = 2;
    ///     repeated Command commands = 3;
    /// }
    /// message Command {
    ///     string player_id = 1;
    ///     int32 skill_id = 2;
    ///     int32 target_id = 3;
    ///     int32 action_type = 4;  // 1=普攻 2=技能 3=道具
    ///     int32 damage = 5;
    ///     int32 heal = 6;
    ///     repeated int32 effect_ids = 7;
    /// }
    /// </summary>
    public class BattleManager : MonoBehaviour
    {
        private static BattleManager _instance;
        public static BattleManager Instance => _instance;

        [Header("战斗状态")]
        [SerializeField] private BattleState _state = BattleState.Idle;
        [SerializeField] private BattleConfig _currentConfig;

        [Header("战斗单元")]
        [SerializeField] private BattleUnit[] _alliedUnits;   // 我方
        [SerializeField] private BattleUnit[] _enemyUnits;     // 敌方

        [Header("战斗速度")]
        [SerializeField] private float _battleSpeed = 1f;      // 1x/2x/4x

        [Header("自动战斗")]
        [SerializeField] private bool _autoBattle = true;

        [Header("扫荡")]
        [SerializeField] private bool _sweepMode = false;        // 是否扫荡模式
        [SerializeField] private int _sweepCount = 0;            // 剩余扫荡次数

        // 当前帧
        private int _currentFrameId = 0;
        private float _frameAccumulator = 0f;
        private const float _frameInterval = 1f / 30f; // 30fps

        // 事件
        public event Action<BattleState> OnStateChanged;
        public event Action<BattleFrame> OnBattleFrameReceived;
        public event Action<BattleResult> OnBattleEnded;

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

        #region 战斗流程控制

        /// <summary>
        /// 开始战斗（从副本选择进入）
        /// </summary>
        public void StartBattle(BattleConfig config)
        {
            _currentConfig = config;
            _state = BattleState.TeamConfirm;
            _currentFrameId = 0;
            _battleSpeed = config.battleSpeed;
            _autoBattle = config.autoBattle;

            Debug.Log($"[BattleManager] StartBattle: Chapter {config.chapterId}, Stage {config.stageId}");

            // TODO: 加载战斗场景、初始化战斗单元
            // 初始化战斗单元（从配置读取武将数据）

            // 进入战斗循环
            EnterBattleLoop();
        }

        /// <summary>
        /// 进入战斗循环
        /// </summary>
        private void EnterBattleLoop()
        {
            _state = BattleState.BattleLoop;
            OnStateChanged?.Invoke(_state);
        }

        /// <summary>
        /// 退出战斗
        /// </summary>
        public void ExitBattle()
        {
            _state = BattleState.Idle;
            _currentConfig = null;
            Debug.Log("[BattleManager] ExitBattle");
        }

        #endregion

        #region 帧处理（核心循环）

        /// <summary>
        /// 处理服务端下发的BattleFrame
        /// </summary>
        public void OnBattleFrame(BattleFrame frame)
        {
            if (_state != BattleState.BattleLoop) return;

            _currentFrameId = frame.frame_id;

            // 解析commands并应用表现
            foreach (var cmd in frame.commands)
            {
                ApplyCommand(cmd);
            }

            OnBattleFrameReceived?.Invoke(frame);

            // 检查战斗结束
            if (IsBattleEnded())
            {
                EndBattle();
            }
        }

        /// <summary>
        /// 应用Command到表现层
        /// </summary>
        private void ApplyCommand(Command cmd)
        {
            Debug.Log($"[BattleManager] Frame {_currentFrameId}: " +
                $"player={cmd.player_id}, action={cmd.action_type}, skill={cmd.skill_id}, " +
                $"target={cmd.target_id}, damage={cmd.damage}, heal={cmd.heal}");

            // 查找目标unit
            var targetUnit = FindUnit(cmd.target_id);
            if (targetUnit == null) return;

            // 应用伤害/治疗
            if (cmd.damage > 0)
            {
                targetUnit.hp = Mathf.Max(0, targetUnit.hp - cmd.damage);
                // 播放受击动画
                OnDamageDealt?.Invoke(targetUnit, cmd.damage);
            }

            if (cmd.heal > 0)
            {
                targetUnit.hp = Mathf.Min(targetUnit.maxHp, targetUnit.hp + cmd.heal);
                OnHealDealt?.Invoke(targetUnit, cmd.heal);
            }

            // 更新技能CD
            if (cmd.action_type == 2) // 技能
            {
                OnSkillExecuted?.Invoke(cmd.player_id, cmd.skill_id);
            }
        }

        /// <summary>
        /// 查找战斗单元
        /// </summary>
        private BattleUnit FindUnit(string playerId)
        {
            foreach (var unit in _alliedUnits)
            {
                if (unit != null && unit.playerId == playerId) return unit;
            }
            foreach (var unit in _enemyUnits)
            {
                if (unit != null && unit.playerId == playerId) return unit;
            }
            return null;
        }

        #endregion

        #region 战斗结束判断

        /// <summary>
        /// 检查战斗是否结束
        /// </summary>
        private bool IsBattleEnded()
        {
            bool alliedAllDead = true;
            bool enemyAllDead = true;

            foreach (var unit in _alliedUnits)
            {
                if (unit != null && !unit.isDead)
                {
                    alliedAllDead = false;
                    break;
                }
            }

            foreach (var unit in _enemyUnits)
            {
                if (unit != null && !unit.isDead)
                {
                    enemyAllDead = false;
                    break;
                }
            }

            return alliedAllDead || enemyAllDead;
        }

        /// <summary>
        /// 结束战斗
        /// </summary>
        private void EndBattle()
        {
            _state = BattleState.Result;

            // 判断胜负
            bool alliedAllDead = true;
            foreach (var unit in _alliedUnits)
            {
                if (unit != null && !unit.isDead)
                {
                    alliedAllDead = false;
                    break;
                }
            }

            var result = new BattleResult
            {
                isVictory = !alliedAllDead,
                frameId = _currentFrameId,
                // TODO: 填充奖励数据
            };

            Debug.Log($"[BattleManager] Battle ended: {(result.isVictory ? "Victory" : "Defeat")}");
            OnBattleEnded?.Invoke(result);
            OnStateChanged?.Invoke(_state);
        }

        #endregion

        #region 自动战斗与加速

        /// <summary>
        /// 切换自动战斗
        /// </summary>
        public void ToggleAutoBattle()
        {
            _autoBattle = !_autoBattle;
            Debug.Log($"[BattleManager] AutoBattle: {_autoBattle}");
        }

        /// <summary>
        /// 设置战斗速度
        /// </summary>
        public void SetBattleSpeed(float speed)
        {
            _battleSpeed = Mathf.Clamp(speed, 1f, 4f);
            Debug.Log($"[BattleManager] BattleSpeed: {_battleSpeed}x");
        }

        #endregion

        #region 扫荡

        /// <summary>
        /// 检查关卡是否支持扫荡
        /// 扫荡条件：通关一次且战力达标
        /// </summary>
        public bool CanSweep(int chapterId, int stageId, int playerPower)
        {
            // TODO: 从后端或本地存储读取通关记录
            // 暂时返回false，需要通关数据就绪
            return false;
        }

        /// <summary>
        /// 执行扫荡
        /// 扫荡：不进入战斗演出，直接显示结算
        /// </summary>
        public void StartSweep(BattleConfig config)
        {
            _sweepMode = true;
            _sweepCount = 1; // 暂时单次扫荡

            // 暂时用普通战斗模拟
            // TODO: 后端直接返回扫荡结果（不用战斗服）
            Debug.Log($"[BattleManager] Sweep started: Chapter {config.chapterId}, Stage {config.stageId}");
            StartBattle(config);
        }

        /// <summary>
        /// 执行扫荡（使用历史最优结果）
        /// </summary>
        public void StartSweepWithResult(BattleConfig config, BattleResult historicalResult)
        {
            _sweepMode = true;
            Debug.Log($"[BattleManager] Sweep with historical result: {historicalResult.starRating} stars");

            // 直接显示结算，跳过战斗演出
            // 前端需要跳过BattleWindow的显示
            _state = BattleState.Result;

            // 构造扫荡结果
            var sweepResult = new BattleResult
            {
                isVictory = historicalResult.isVictory,
                starRating = historicalResult.starRating,
                rewardItems = historicalResult.rewardItems,
                rewardAmounts = historicalResult.rewardAmounts,
                battleTime = 0f // 扫荡不计时
            };

            OnBattleEnded?.Invoke(sweepResult);
            OnStateChanged?.Invoke(_state);
        }

        #endregion

        #region 暂停/恢复

        /// <summary>
        /// 暂停战斗
        /// </summary>
        public void Pause()
        {
            if (_state == BattleState.BattleLoop)
            {
                _state = BattleState.Paused;
                OnStateChanged?.Invoke(_state);
            }
        }

        /// <summary>
        /// 恢复战斗
        /// </summary>
        public void Resume()
        {
            if (_state == BattleState.Paused)
            {
                _state = BattleState.BattleLoop;
                OnStateChanged?.Invoke(_state);
            }
        }

        #endregion

        // 战斗事件
        public event Action<BattleUnit, int> OnDamageDealt;   // 伤害事件
        public event Action<BattleUnit, int> OnHealDealt;     // 治疗事件
        public event Action<string, int> OnSkillExecuted;     // 技能执行事件
    }

    /// <summary>
    /// 战斗结果
    /// </summary>
    [Serializable]
    public class BattleResult
    {
        public bool isVictory;
        public int frameId;
        public int[] rewardItems;        // 奖励物品ID列表
        public int[] rewardAmounts;      // 奖励数量列表
        public int starRating;           // 评价星级（1-3）
        public float battleTime;         // 战斗耗时
    }
}