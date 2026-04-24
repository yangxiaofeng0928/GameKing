using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;

namespace Game.UI
{
    /// <summary>
    /// 日常副本窗口 - 日常副本系统前端界面
    /// 
    /// PRD（P1）：作为活跃玩家，我希望有日常副本可刷，保持每日上线动力
    /// 
    /// 布局：
    /// - 经验副本 / 金币副本 / 装备副本（3列卡片）
    /// - 每个副本显示：剩余挑战次数 / 推荐战力 / 奖励预览
    /// - 点击进入队伍编成 → 战斗 → 结算
    /// </summary>
    public class DailyDungeonWindow : UIBase
    {
        [Header("顶部")]
        [SerializeField] private Button _backButton;
        [SerializeField] private TextMeshProUGUI _titleText;

        [Header("副本类型Tab")]
        [SerializeField] private TabButton[] _dungeonTabs;  // [经验/金币/装备]
        [SerializeField] private int _selectedDungeonType = 0;

        [Header("副本列表")]
        [SerializeField] private Transform _dungeonContainer;
        [SerializeField] private GameObject _dungeonCardPrefab;

        [Header("剩余次数")]
        [SerializeField] private TextMeshProUGUI _remainingCountText;  // "剩余挑战：5次"

        // 颜色
        private readonly Color _goldColor = new Color(0.988f, 0.827f, 0.302f);  // #FCD34D
        private readonly Color _expColor = new Color(0.486f, 0.239f, 0.929f);  // #7C3AED
        private readonly Color _equipColor = new Color(0.863f, 0.145f, 0.145f); // #DC2626

        // 数据
        private List<DailyDungeonData> _dungeons = new List<DailyDungeonData>();
        private int _remainingChallenges = 5;

        #region 生命周期

        protected override void OnShow()
        {
            base.OnShow();
            RefreshDisplay();
        }

        public void ShowDungeon(int remainingChallenges)
        {
            _remainingChallenges = remainingChallenges;
            Show();
        }

        #endregion

        #region 显示更新

        private void RefreshDisplay()
        {
            if (_remainingCountText != null)
                _remainingCountText.text = $"剩余挑战：{_remainingChallenges}次";

            RefreshDungeonList();
            UpdateTabVisual();
        }

        private void RefreshDungeonList()
        {
            if (_dungeonContainer == null) return;

            foreach (Transform child in _dungeonContainer)
            {
                Destroy(child.gameObject);
            }

            foreach (var dungeon in _dungeons)
            {
                var card = Instantiate(_dungeonCardPrefab, _dungeonContainer);
                SetupDungeonCard(card, dungeon);
            }
        }

        private void SetupDungeonCard(GameObject card, DailyDungeonData dungeon)
        {
            var nameText = card.transform.Find("Name")?.GetComponent<TextMeshProUGUI>();
            var recommendText = card.transform.Find("RecommendPower")?.GetComponent<TextMeshProUGUI>();
            var rewardPreviewText = card.transform.Find("RewardPreview")?.GetComponent<TextMeshProUGUI>();
            var difficultyStars = card.transform.Find("DifficultyStars")?.GetComponent<TextMeshProUGUI>();
            var enterButton = card.transform.Find("EnterButton")?.GetComponent<Button>();
            var sweepButton = card.transform.Find("SweepButton")?.GetComponent<Button>();

            if (nameText != null)
                nameText.text = dungeon.name;

            if (recommendText != null)
                recommendText.text = $"推荐战力：{FormatPower(dungeon.recommendedPower)}";

            if (rewardPreviewText != null)
            {
                rewardPreviewText.text = dungeon.rewardPreview;
                rewardPreviewText.color = dungeon.rewardType switch
                {
                    RewardType.Exp => _expColor,
                    RewardType.Gold => _goldColor,
                    RewardType.Equipment => _equipColor,
                    _ => Color.white
                };
            }

            if (difficultyStars != null)
                difficultyStars.text = new string('⭐', dungeon.difficulty);

            if (enterButton != null)
            {
                enterButton.onClick.RemoveAllListeners();
                enterButton.onClick.AddListener(() => OnEnterDungeon(dungeon));
            }

            if (sweepButton != null)
            {
                sweepButton.interactable = dungeon.canSweep && _remainingChallenges > 0;
                sweepButton.onClick.RemoveAllListeners();
                sweepButton.onClick.AddListener(() => OnSweepDungeon(dungeon));
            }
        }

        private string FormatPower(int power) => power >= 10000 ? (power / 10000f).ToString("F1") + "万" : power.ToString("N0");

        #endregion

        #region Tab切换

        public void OnTabClicked(int index)
        {
            _selectedDungeonType = index;
            UpdateTabVisual();
            FilterDungeons(index);
        }

        private void UpdateTabVisual()
        {
            for (int i = 0; i < _dungeonTabs.Length; i++)
            {
                var colors = _dungeonTabs[i].button.colors;
                colors.normalColor = i == _selectedDungeonType ? _expColor : new Color(0.42f, 0.45f, 0.50f);
                _dungeonTabs[i].button.colors = colors;
            }
        }

        private void FilterDungeons(int typeIndex)
        {
            // 根据类型过滤显示
            Debug.Log($"[DailyDungeonWindow] Filter dungeons: type={typeIndex}");
        }

        #endregion

        #region 行动

        private void OnEnterDungeon(DailyDungeonData dungeon)
        {
            if (_remainingChallenges <= 0) return;

            Debug.Log($"[DailyDungeonWindow] Enter dungeon: {dungeon.name}");
            // TODO: 进入队伍编成界面
        }

        private void OnSweepDungeon(DailyDungeonData dungeon)
        {
            if (!dungeon.canSweep || _remainingChallenges <= 0) return;

            _remainingChallenges--;
            Debug.Log($"[DailyDungeonWindow] Sweep dungeon: {dungeon.name}");

            // TODO: 请求后端扫荡结果，显示结算
            if (_remainingCountText != null)
                _remainingCountText.text = $"剩余挑战：{_remainingChallenges}次";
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

    public enum RewardType { Exp, Gold, Equipment }

    [Serializable]
    public class DailyDungeonData
    {
        public int dungeonId;
        public string name;
        public RewardType rewardType;
        public string rewardPreview;       // 显示用的奖励描述
        public int recommendedPower;        // 推荐战力
        public int difficulty;             // 难度星级（1-5）
        public bool canSweep;              // 是否可扫荡
        public int sweepCost;             // 扫荡消耗（如扫荡券）
    }

    [Serializable]
    public class TabButton
    {
        public Button button;
        public TextMeshProUGUI label;
    }

    #endregion
}