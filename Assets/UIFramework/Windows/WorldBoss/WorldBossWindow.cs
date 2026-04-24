using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;

namespace Game.UI
{
    /// <summary>
    /// 世界BOSS窗口 - 世界BOSS系统前端界面
    /// 
    /// PRD（P1）：作为公会成员，我希望参与世界BOSS战，获得稀有奖励
    /// US-08
    /// 
    /// 设计规范（帝王紫+胜利金主题）：
    /// - BOSS信息展示（名称/血量/伤害排行）
    /// - 挑战按钮（消耗体力/有冷却）
    /// - 伤害排行（公会内/全服）
    /// - 奖励展示
    /// - 阶段切换（3阶段递进）
    /// - 天气增益（全伤害+X%）
    /// </summary>
    public class WorldBossWindow : UIBase
    {
        [Header("顶部")]
        [SerializeField] private Button _backButton;
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private TextMeshProUGUI _bossNameText;    // "炎魔·利维坦"
        [SerializeField] private Image _bossPortrait;              // BOSS立绘

        [Header("血量条")]
        [SerializeField] private Image _hpBarFill;
        [SerializeField] private TextMeshProUGUI _hpText;        // "1.2亿 / 5亿"
        [SerializeField] private TextMeshProUGUI _hpPercentText; // "24%"

        [Header("阶段切换")]
        [SerializeField] private TextMeshProUGUI _phaseText;           // "第2阶段 / 3阶段"
        [SerializeField] private Image[] _phaseIndicators;            // 阶段指示器（3个圆点）
        [SerializeField] private TextMeshProUGUI _phaseBossHpText;    // "BOSS血量：第2阶段专属"

        [Header("天气增益")]
        [SerializeField] private GameObject _weatherBuffPanel;     // 天气增益面板
        [SerializeField] private TextMeshProUGUI _weatherNameText;  // "烈日炎炎"
        [SerializeField] private TextMeshProUGUI _weatherBonusText; // "全伤害+15%"
        [SerializeField] private Image _weatherIcon;              // 天气图标

        [Header("挑战区域")]
        [SerializeField] private TextMeshProUGUI _damageDealtText; // "本次伤害：12,450"
        [SerializeField] private TextMeshProUGUI _challengeCountText; // "挑战次数：3/5"
        [SerializeField] private Button _challengeButton;
        [SerializeField] private TextMeshProUGUI _challengeCdText;  // 冷却倒计时

        [Header("奖励展示")]
        [SerializeField] private TextMeshProUGUI _rewardPreviewText;  // "击杀奖励：SSR武将碎片×10"
        [SerializeField] private Transform _rewardContainer;         // 奖励物品列表

        [Header("伤害排行")]
        [SerializeField] private TabButton[] _rankTabs;            // [公会排行/全服排行]
        [SerializeField] private int _selectedRankTab = 0;
        [SerializeField] private Transform _rankingContainer;
        [SerializeField] private GameObject _rankingItemPrefab;
        [SerializeField] private TextMeshProUGUI _myRankText;       // "我的排名：第15名"

        // 颜色
        private readonly Color _bossHpColor = new Color(0.863f, 0.145f, 0.145f);    // #DC2626 战火红
        private readonly Color _goldColor = new Color(0.988f, 0.827f, 0.302f);    // #FCD34D
        private readonly Color _phaseActiveColor = new Color(0.986f, 0.827f, 0.302f); // 阶段激活金色
        private readonly Color _phaseInactiveColor = new Color(0.42f, 0.45f, 0.50f, 0.5f); // 阶段未激活灰色

        // 数据
        private WorldBossData _bossData;
        private List<DamageEntry> _rankings = new List<DamageEntry>();
        private int _challengeCount = 0;
        private int _maxChallenge = 5;
        private float _cdRemaining = 0f;

        #region 生命周期

        protected override void OnShow()
        {
            base.OnShow();
            RefreshDisplay();
        }

        public void ShowWorldBoss(WorldBossData data)
        {
            _bossData = data;
            Show();
        }

        #endregion

        #region 显示更新

        private void RefreshDisplay()
        {
            if (_bossData == null) return;

            // BOSS名
            if (_bossNameText != null)
                _bossNameText.text = _bossData.bossName;

            // 血量
            UpdateHpBar();

            // 阶段显示
            UpdatePhaseDisplay();

            // 天气增益
            UpdateWeatherDisplay();

            // 挑战次数
            if (_challengeCountText != null)
                _challengeCountText.text = $"挑战次数：{_challengeCount}/{_maxChallenge}";

            // 奖励预览
            if (_rewardPreviewText != null)
                _rewardPreviewText.text = $"击杀奖励：{_bossData.killRewardPreview}";

            // 我的排名
            if (_myRankText != null)
                _myRankText.text = $"我的排名：第{_bossData.myRank}名";

            // 排行列表
            RefreshRankings();
        }

        private void UpdateHpBar()
        {
            if (_bossData == null) return;

            float percent = _bossData.currentHp > 0 ? (float)_bossData.currentHp / _bossData.maxHp : 0f;

            if (_hpBarFill != null)
            {
                _hpBarFill.fillAmount = percent;
                _hpBarFill.color = percent > 0.3f ? _bossHpColor : new Color(0.5f, 0f, 0f);
            }

            if (_hpText != null)
                _hpText.text = $"{FormatLargeNumber(_bossData.currentHp)} / {FormatLargeNumber(_bossData.maxHp)}";

            if (_hpPercentText != null)
                _hpPercentText.text = $"{percent * 100:F1}%";
        }

        private void UpdatePhaseDisplay()
        {
            if (_bossData == null) return;

            // 阶段文字
            if (_phaseText != null)
                _phaseText.text = $"第{_bossData.phase}阶段 / {_bossData.totalPhases}阶段";

            // 阶段指示器圆点
            if (_phaseIndicators != null)
            {
                for (int i = 0; i < _phaseIndicators.Length; i++)
                {
                    if (i < _bossData.totalPhases)
                    {
                        _phaseIndicators[i].gameObject.SetActive(true);
                        _phaseIndicators[i].color = i < _bossData.phase
                            ? _phaseActiveColor   // 已完成阶段金色
                            : _phaseInactiveColor; // 未完成灰色
                    }
                    else
                    {
                        _phaseIndicators[i].gameObject.SetActive(false);
                    }
                }
            }

            // BOSS血量阶段说明
            if (_phaseBossHpText != null)
                _phaseBossHpText.text = $"BOSS血量：第{_bossData.phase}阶段专属";
        }

        private void UpdateWeatherDisplay()
        {
            if (_bossData == null) return;

            if (_weatherBuffPanel != null)
                _weatherBuffPanel.SetActive(!string.IsNullOrEmpty(_bossData.weatherName));

            if (_weatherNameText != null && !string.IsNullOrEmpty(_bossData.weatherName))
                _weatherNameText.text = _bossData.weatherName;

            if (_weatherBonusText != null)
                _weatherBonusText.text = $"全伤害+{(_bossData.weatherBonus * 100):F0}%";
        }

        private void RefreshRankings()
        {
            if (_rankingContainer == null) return;

            foreach (Transform child in _rankingContainer)
            {
                Destroy(child.gameObject);
            }

            foreach (var entry in _rankings)
            {
                var item = Instantiate(_rankingItemPrefab, _rankingContainer);
                SetupRankingItem(item, entry);
            }
        }

        private void SetupRankingItem(GameObject item, DamageEntry entry)
        {
            var rankText = item.transform.Find("Rank")?.GetComponent<TextMeshProUGUI>();
            var nameText = item.transform.Find("Name")?.GetComponent<TextMeshProUGUI>();
            var damageText = item.transform.Find("Damage")?.GetComponent<TextMeshProUGUI>();

            if (rankText != null)
            {
                rankText.text = entry.rank.ToString();
                rankText.color = entry.rank <= 3 ? _goldColor : Color.white;
            }

            if (nameText != null)
                nameText.text = entry.name;

            if (damageText != null)
                damageText.text = FormatLargeNumber(entry.damage);
        }

        private string FormatLargeNumber(int value)
        {
            if (value >= 100000000)
                return (value / 100000000f).ToString("F1") + "亿";
            if (value >= 10000)
                return (value / 10000f).ToString("F1") + "万";
            return value.ToString("N0");
        }

        #endregion

        #region 挑战

        public void OnChallengeClick()
        {
            if (_challengeCount >= _maxChallenge)
            {
                Debug.Log("[WorldBossWindow] No challenge count left");
                return;
            }

            if (_cdRemaining > 0)
            {
                Debug.Log($"[WorldBossWindow] In cooldown: {_cdRemaining}s");
                return;
            }

            _challengeCount++;
            _cdRemaining = 30f; // 30秒冷却

            Debug.Log($"[WorldBossWindow] Challenge started, count: {_challengeCount}/{_maxChallenge}");

            // TODO: 通知战斗系统开始BOSS战
            // 战斗结束后更新伤害数据
        }

        private void Update()
        {
            if (_cdRemaining > 0)
            {
                _cdRemaining -= Time.deltaTime;
                UpdateCdDisplay();
            }
        }

        private void UpdateCdDisplay()
        {
            if (_challengeCdText == null) return;

            if (_cdRemaining > 0)
            {
                _challengeCdText.gameObject.SetActive(true);
                _challengeCdText.text = $"冷却：{Mathf.CeilToInt(_cdRemaining)}秒";
                _challengeButton.interactable = false;
            }
            else
            {
                _challengeCdText.gameObject.SetActive(false);
                _challengeButton.interactable = _challengeCount < _maxChallenge;
            }
        }

        #endregion

        #region Tab

        public void OnRankTabClicked(int index)
        {
            _selectedRankTab = index;
            Debug.Log($"[WorldBossWindow] Rank tab: {index}");
            // TODO: 切换排行类型（公会/全服）
        }

        #endregion

        #region 按钮回调

        public void OnBackClick()
        {
            Hide();
        }

        #endregion
    }

    #region 数据结构

    [Serializable]
    public class WorldBossData
    {
        public int bossId;
        public string bossName;
        public int maxHp;
        public int currentHp;
        public int phase;                   // 当前阶段（1-3）
        public int totalPhases;            // 总阶段数
        public string killRewardPreview;    // "击杀奖励：SSR武将碎片×10"
        public int myRank;
        public int myDamage;
        public string weatherName;          // "烈日炎炎"
        public float weatherBonus;          // 天气增益（如 0.15f = +15%）
    }

    [Serializable]
    public class DamageEntry
    {
        public int rank;
        public string name;
        public int damage;
    }

    [Serializable]
    public class TabButton
    {
        public Button button;
        public TextMeshProUGUI label;
    }

    #endregion
}