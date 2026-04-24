using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;
using Game.Battle;

namespace Game.UI
{
    /// <summary>
    /// 战斗HUD - 战斗演出时的界面叠加层
    /// 
    /// 设计规范：
    /// - 顶部状态栏：章节名 + 波次 + 暂停按钮 + 计时器
    /// - 中部：双方阵容（占35%屏幕高度）
    /// - 底部操作栏：[自动] [技能1] [技能2] [攻击]
    /// - 伤害数字层叠加在最上层
    /// 
    /// 战斗演出HUD布局：
    /// ┌────────────────────────────────────┐
    /// │ ⚔️ 第3波 虎牢关之战    [⏸️]  ⏱️ 02:35│  顶部状态栏
    /// ├────────────────────────────────────┤
    /// │  ┌─────┐ ┌─────┐ ┌─────┐          │  敌方阵容 35%
    /// │  │敌方1│ │敌方2│ │敌方3│          │
    /// │  │HP █│ │HP █│ │HP █│          │
    /// │  └─────┘ └─────┘ └─────┘          │
    /// │  ══════════════════════════════   │  VS 分割线
    /// │  ┌─────┐ ┌─────┐ ┌─────┐          │  我方阵容 35%
    /// │  │我方1│ │我方2│ │我方3│          │
    /// │  │HP █│ │HP █│ │HP █│          │
    /// │  └─────┘ └─────┘ └─────┘          │
    /// ├────────────────────────────────────┤
    /// │ [🔄自动] [⚡技能1] [⚡技能2] [⚔️攻击] │  底部操作栏
    /// └────────────────────────────────────┘
    ///              伤害飘字层
    /// </summary>
    public class BattleHUD : UIBase
    {
        [Header("顶部状态栏")]
        [SerializeField] private TextMeshProUGUI _chapterText;     // "第3波 虎牢关之战"
        [SerializeField] private TextMeshProUGUI _timerText;       // 战斗计时 "02:35"
        [SerializeField] private Button _pauseButton;             // 暂停按钮

        [Header("我方阵容")]
        [SerializeField] private HeroUnit[] _alliedUnits;         // 3个武将单元
        [SerializeField] private Transform _alliedFormationRoot;    // 排列容器

        [Header("敌方阵容")]
        [SerializeField] private HeroUnit[] _enemyUnits;           // 3个武将单元
        [SerializeField] private Transform _enemyFormationRoot;

        [Header("VS分割线")]
        [SerializeField] private Image _vsDivider;                 // 分隔线

        [Header("底部操作栏")]
        [SerializeField] private Button _autoToggleButton;         // 自动战斗开关
        [SerializeField] private Image _autoToggleIcon;            // 自动图标
        [SerializeField] private SkillButton[] _skillButtons;       // 技能按钮
        [SerializeField] private Button _attackButton;              // 普攻按钮

        [Header("状态颜色")]
        private readonly Color _autoOnColor = new Color(0.486f, 0.239f, 0.929f);   // #7C3AED
        private readonly Color _autoOffColor = new Color(0.42f, 0.45f, 0.50f);     // #6B7280

        // 战斗管理器引用
        private BattleManager _battleManager;

        // 计时
        private float _battleTime = 0f;
        private bool _isPaused = false;

        #region 生命周期

        protected override void Awake()
        {
            base.Awake();
            _layer = UILayer.Battle; // 最高层级
        }

        protected override void OnShow()
        {
            base.OnShow();

            // 初始化
            _isPaused = false;
            _battleTime = 0f;

            // 监听战斗事件
            if (BattleManager.Instance != null)
            {
                _battleManager = BattleManager.Instance;
                _battleManager.OnStateChanged += OnBattleStateChanged;
                _battleManager.OnDamageDealt += OnDamageDealt;
                _battleManager.OnBattleEnded += OnBattleEnded;
            }

            UpdateAutoToggleVisual();
        }

        public override void ForceClose()
        {
            if (_battleManager != null)
            {
                _battleManager.OnStateChanged -= OnBattleStateChanged;
                _battleManager.OnDamageDealt -= OnDamageDealt;
                _battleManager.OnBattleEnded -= OnBattleEnded;
            }
            base.ForceClose();
        }

        private void Update()
        {
            if (_isPaused) return;

            // 更新计时器
            _battleTime += Time.deltaTime;
            UpdateTimerDisplay();

            // 更新武将状态（HP条、能量条）
            UpdateUnitsDisplay();
        }

        #endregion

        #region 状态回调

        private void OnBattleStateChanged(BattleState state)
        {
            switch (state)
            {
                case BattleState.Paused:
                    _isPaused = true;
                    break;
                case BattleState.BattleLoop:
                    _isPaused = false;
                    break;
                case BattleState.Result:
                    // 结算阶段，HUD保持显示
                    break;
            }
        }

        private void OnDamageDealt(BattleUnit unit, int damage)
        {
            // 显示伤害飘字
            // 查找unit对应的HeroUnit组件
            var heroUnit = FindHeroUnit(unit);
            if (heroUnit != null)
            {
                DamageNumber.Show(damage, DamageNumber.DamageType.Normal, heroUnit.transform.position);
            }
        }

        private void OnBattleEnded(BattleResult result)
        {
            // 战斗结束，延迟关闭HUD
            // 实际项目等待结算动画完成后
        }

        #endregion

        #region 显示更新

        private void UpdateTimerDisplay()
        {
            if (_timerText == null) return;

            int minutes = Mathf.FloorToInt(_battleTime / 60f);
            int seconds = Mathf.FloorToInt(_battleTime % 60f);
            _timerText.text = $"{minutes:D2}:{seconds:D2}";
        }

        private void UpdateUnitsDisplay()
        {
            if (_battleManager == null) return;

            // 更新我方单位显示
            // 实际项目从battleManager获取unit数据并刷新HeroUnit组件
        }

        /// <summary>
        /// 设置章节信息
        /// </summary>
        public void SetChapter(int wave, string chapterName)
        {
            if (_chapterText != null)
            {
                _chapterText.text = $"⚔️ 第{wave}波 {chapterName}";
            }
        }

        #endregion

        #region 操作按钮

        /// <summary>
        /// 暂停按钮点击
        /// </summary>
        public void OnPauseClick()
        {
            if (_battleManager == null) return;

            if (_isPaused)
            {
                _battleManager.Resume();
                _isPaused = false;
            }
            else
            {
                _battleManager.Pause();
                _isPaused = true;
            }

            Debug.Log($"[BattleHUD] Pause clicked, isPaused={_isPaused}");
        }

        /// <summary>
        /// 自动战斗开关
        /// </summary>
        public void OnAutoToggleClick()
        {
            if (_battleManager == null) return;

            _battleManager.ToggleAutoBattle();
            UpdateAutoToggleVisual();
        }

        private void UpdateAutoToggleVisual()
        {
            if (_battleManager == null || _autoToggleIcon == null) return;

            _autoToggleIcon.color = _battleManager.autoBattle ? _autoOnColor : _autoOffColor;
        }

        /// <summary>
        /// 普攻按钮点击
        /// </summary>
        public void OnAttackClick()
        {
            Debug.Log("[BattleHUD] Attack clicked");
            // 普攻由服务端自动执行，前端仅做表现
            // 客户端收到frame后播放普攻动画
        }

        /// <summary>
        /// 技能按钮点击
        /// </summary>
        public void OnSkillClick(int skillIndex)
        {
            if (skillIndex >= 0 && skillIndex < _skillButtons.Length)
            {
                _skillButtons[skillIndex].OnSkillClick();
            }
        }

        #endregion

        #region 辅助

        private HeroUnit FindHeroUnit(BattleUnit unit)
        {
            // 简化处理
            // 实际项目维护unit到HeroUnit的映射
            return null;
        }

        #endregion
    }

    /// <summary>
    /// 武将单元组件 - 显示单个武将的立绘、HP条、能量条
    /// 布局：
    /// ┌─────────┐
    /// │  立绘   │  核心视觉区域
    /// │  HP █  │  HP条（低血量变红）
    /// │  ⚡██  │  能量条
    /// └─────────┘
    /// </summary>
    public class HeroUnit : MonoBehaviour
    {
        [Header("立绘")]
        [SerializeField] private RawImage _portraitImage;
        [SerializeField] private GameObject _portraitContainer;

        [Header("HP条")]
        [SerializeField] private Image _hpBarFill;
        [SerializeField] private TextMeshProUGUI _hpText;

        [Header("能量条")]
        [SerializeField] private Image _energyBarFill;

        [Header("状态指示")]
        [SerializeField] private GameObject _deadOverlay;      // 死亡遮罩
        [SerializeField] private GameObject _actionIndicator;  // 行动中指示

        [Header("颜色")]
        private readonly Color _hpHighColor = new Color(0.020f, 0.588f, 0.412f); // #059669
        private readonly Color _hpLowColor = new Color(0.863f, 0.145f, 0.145f); // #DC2626

        /// <summary>
        /// 更新HP显示
        /// </summary>
        public void UpdateHP(int current, int max)
        {
            float ratio = max > 0 ? (float)current / max : 0f;

            if (_hpBarFill != null)
            {
                _hpBarFill.fillAmount = ratio;
                _hpBarFill.color = ratio > 0.3f ? _hpHighColor : _hpLowColor;
            }

            if (_hpText != null)
            {
                _hpText.text = $"{current}/{max}";
            }
        }

        /// <summary>
        /// 更新能量显示
        /// </summary>
        public void UpdateEnergy(int current, int max)
        {
            float ratio = max > 0 ? (float)current / max : 0f;
            if (_energyBarFill != null)
            {
                _energyBarFill.fillAmount = ratio;
            }
        }

        /// <summary>
        /// 设置死亡状态
        /// </summary>
        public void SetDead(bool isDead)
        {
            if (_deadOverlay != null)
            {
                _deadOverlay.SetActive(isDead);
            }
        }

        /// <summary>
        /// 播放受击动画
        /// </summary>
        public void PlayHitAnimation()
        {
            // 实际项目使用DOTween
            StartCoroutine(HitCoroutine());
        }

        private System.Collections.IEnumerator HitCoroutine()
        {
            var originalColor = _portraitImage.color;
            _portraitImage.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            _portraitImage.color = originalColor;
        }
    }
}