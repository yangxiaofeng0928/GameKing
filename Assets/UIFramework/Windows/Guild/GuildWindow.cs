using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;

namespace Game.UI
{
    /// <summary>
    /// 公会窗口 - 公会系统前端界面
    /// 
    /// 布局（来自Grace核心界面设计）：
    /// ┌────────────────────────────────────┐
    /// │ ← 返回      天下会              │  顶部栏
    /// ├────────────────────────────────────┤
    /// │  🏆 天下会                    │  公会信息卡
    /// │  Lv.15  成员：45/50          │
    /// │  会长：霸王别姬               │
    /// │  本周排名：第3名              │
    /// └────────────────────────────┘   │
    /// │  [📋 公会详情] [⚔️公会战] [🎁公会技能] │
    /// │  ─── 成员列表 ───              │
    /// │  👑 霸王别姬     Lv.80  战力:56万│  │
    /// │  ⚔️ 破军       Lv.75  战力:48万│  │
    /// │  ⚔️ 子龙       Lv.72  战力:42万│  │
    /// │  ...                         │  │
    /// │  [💬 公会聊天]  [👥 申请列表]   │
    /// └────────────────────────────────────┘
    /// </summary>
    public class GuildWindow : UIBase
    {
        [Header("顶部")]
        [SerializeField] private Button _backButton;
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private Button _settingsButton;

        [Header("公会信息卡")]
        [SerializeField] private TextMeshProUGUI _guildNameText;      // "天下会"
        [SerializeField] private TextMeshProUGUI _guildLevelText;     // "Lv.15"
        [SerializeField] private TextMeshProUGUI _memberCountText;    // "成员：45/50"
        [SerializeField] private TextMeshProUGUI _leaderNameText;     // "会长：霸王别姬"
        [SerializeField] private TextMeshProUGUI _rankText;           // "本周排名：第3名"

        [Header("功能按钮")]
        [SerializeField] private Button[] _tabButtons;               // [公会详情/公会战/公会技能]
        [SerializeField] private int _selectedTabIndex = 0;

        [Header("成员列表")]
        [SerializeField] private Transform _memberListContainer;     // 成员列表容器
        [SerializeField] private GameObject _memberItemPrefab;       // 成员项预制件

        [Header("底部按钮")]
        [SerializeField] private Button _chatButton;                 // [💬 公会聊天]
        [SerializeField] private Button _applyListButton;            // [👥 申请列表]

        // 颜色
        private readonly Color _selectedTabColor = new Color(0.486f, 0.239f, 0.929f);   // #7C3AED
        private readonly Color _unselectedTabColor = new Color(0.42f, 0.45f, 0.50f);    // #6B7280
        private readonly Color _leaderColor = new Color(0.988f, 0.827f, 0.302f);        // #FCD34D

        // 数据
        private GuildData _guildData;
        private List<GuildMember> _members = new List<GuildMember>();

        #region 生命周期

        protected override void OnShow()
        {
            base.OnShow();
            RefreshDisplay();
        }

        /// <summary>
        /// 显示公会界面
        /// </summary>
        public void ShowGuild(GuildData guildData)
        {
            _guildData = guildData;
            Show();
        }

        #endregion

        #region 显示更新

        private void RefreshDisplay()
        {
            if (_guildData == null) return;

            // 公会名
            if (_guildNameText != null)
                _guildNameText.text = _guildData.name;

            // 等级
            if (_guildLevelText != null)
                _guildLevelText.text = $"Lv.{_guildData.level}";

            // 成员数
            if (_memberCountText != null)
                _memberCountText.text = $"成员：{_guildData.memberCount}/{_guildData.maxMemberCount}";

            // 会长
            if (_leaderNameText != null)
                _leaderNameText.text = $"会长：{_guildData.leaderName}";

            // 排名
            if (_rankText != null)
                _rankText.text = _guildData.rank > 0 ? $"本周排名：第{_guildData.rank}名" : "本周排名：未上榜";

            // 成员列表
            RefreshMemberList();

            // 默认标签
            UpdateTabVisual(0);
        }

        private void RefreshMemberList()
        {
            if (_memberListContainer == null) return;

            // 清空现有
            foreach (Transform child in _memberListContainer)
            {
                Destroy(child.gameObject);
            }

            // 生成成员项
            foreach (var member in _members)
            {
                var item = Instantiate(_memberItemPrefab, _memberListContainer);
                SetupMemberItem(item, member);
            }
        }

        private void SetupMemberItem(GameObject item, GuildMember member)
        {
            var nameText = item.transform.Find("NameText")?.GetComponent<TextMeshProUGUI>();
            var levelText = item.transform.Find("LevelText")?.GetComponent<TextMeshProUGUI>();
            var powerText = item.transform.Find("PowerText")?.GetComponent<TextMeshProUGUI>();
            var roleIcon = item.transform.Find("RoleIcon")?.GetComponent<UnityEngine.UI.Image>();

            if (nameText != null)
            {
                nameText.text = member.name;
                nameText.color = member.role == GuildRole.Leader ? _leaderColor : Color.white;
            }

            if (levelText != null)
                levelText.text = $"Lv.{member.level}";

            if (powerText != null)
                powerText.text = $"战力:{FormatPower(member.power)}";

            // TODO: 设置角色图标（👑会长/⚔️成员）
        }

        private string FormatPower(int power)
        {
            if (power >= 10000)
                return (power / 10000f).ToString("F1") + "万";
            return power.ToString("N0");
        }

        #endregion

        #region Tab切换

        /// <summary>
        /// 功能标签点击
        /// </summary>
        public void OnTabClicked(int index)
        {
            if (index < 0 || index >= _tabButtons.Length) return;
            _selectedTabIndex = index;
            UpdateTabVisual(index);

            // 切换内容面板
            ShowTabContent(index);
        }

        private void UpdateTabVisual(int selectedIndex)
        {
            for (int i = 0; i < _tabButtons.Length; i++)
            {
                var button = _tabButtons[i];
                var colors = button.colors;
                colors.normalColor = i == selectedIndex ? _selectedTabColor : _unselectedTabColor;
                button.colors = colors;
            }
        }

        private void ShowTabContent(int index)
        {
            Debug.Log($"[GuildWindow] Tab switched to: {index}");
            // 切换显示内容（公会详情/公会战/公会技能）
        }

        #endregion

        #region 按钮回调

        public void OnBackClick()
        {
            Hide();
        }

        public void OnChatClick()
        {
            Debug.Log("[GuildWindow] Chat clicked");
            // TODO: 打开公会聊天界面
        }

        public void OnApplyListClick()
        {
            Debug.Log("[GuildWindow] Apply list clicked");
            // TODO: 打开申请列表
        }

        #endregion
    }

    #region 数据结构

    /// <summary>
    /// 公会数据
    /// </summary>
    [Serializable]
    public class GuildData
    {
        public int guildId;
        public string name;
        public int level;
        public string leaderName;
        public int memberCount;
        public int maxMemberCount;
        public int rank;                  // 本周排名，0=未上榜
        public string notice;             // 公会公告
    }

    /// <summary>
    /// 公会成员
    /// </summary>
    [Serializable]
    public class GuildMember
    {
        public int memberId;
        public string name;
        public int level;
        public int power;
        public GuildRole role;            // 职位
        public bool isOnline;
    }

    /// <summary>
    /// 公会职位
    /// </summary>
    public enum GuildRole
    {
        Leader = 0,       // 会长
        ViceLeader = 1,   // 副会长
        Elite = 2,        // 精英
        Member = 3,       // 普通成员
    }

    #endregion
}