using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;

namespace Game.UI
{
    /// <summary>
    /// 排行榜浮层组件 - 可复用于竞技场/好友/公会
    /// 
    /// 设计规范：
    /// - 排名颜色：#1金/#2银/#3铜/普通白色
    /// - 显示：排名/名字/战力（战力超过1万显示X万）
    /// - 支持玩家自己高亮显示
    /// </summary>
    public class RankingsPanel : MonoBehaviour
    {
        [Header("顶部")]
        [SerializeField] private Button _closeButton;
        [SerializeField] private TextMeshProUGUI _titleText;  // "战力排行"

        [Header("排行类型Tab")]
        [SerializeField] private TabButton[] _typeTabs;  // [战力/公会/竞技场]
        [SerializeField] private int _selectedType = 0;

        [Header("排行列表")]
        [SerializeField] private Transform _rankingsContainer;
        [SerializeField] private GameObject _rankingItemPrefab;
        [SerializeField] private TextMeshProUGUI _emptyText;  // 无数据时显示

        [Header("玩家自己信息")]
        [SerializeField] private GameObject _playerInfoPanel;
        [SerializeField] private TextMeshProUGUI _playerRankText;
        [SerializeField] private TextMeshProUGUI _playerNameText;
        [SerializeField] private TextMeshProUGUI _playerPowerText;

        // 颜色
        private readonly Color _goldColor = new Color(0.988f, 0.827f, 0.302f);    // #FCD34D
        private readonly Color _silverColor = new Color(0.745f, 0.745f, 0.745f); // #BEBEBE
        private readonly Color _bronzeColor = new Color(0.824f, 0.498f, 0.196f); // #D27F32
        private readonly Color _playerHighlight = new Color(0.486f, 0.239f, 0.929f); // #7C3AED

        // 数据
        private List<RankingEntry> _rankings = new List<RankingEntry>();
        private RankingEntry _playerInfo;
        private Action<int> _onTabChanged;  // Tab切换回调

        #region 初始化

        public void Initialize()
        {
            if (_closeButton != null)
                _closeButton.onClick.AddListener(() => gameObject.SetActive(false));
        }

        #endregion

        #region 显示

        /// <summary>
        /// 显示排行榜
        /// </summary>
        public void ShowRankings(string title, List<RankingEntry> rankings, RankingEntry playerInfo)
        {
            _rankings = rankings;
            _playerInfo = playerInfo;

            if (_titleText != null)
                _titleText.text = title;

            RefreshDisplay();
            gameObject.SetActive(true);
        }

        private void RefreshDisplay()
        {
            RefreshRankingList();
            UpdatePlayerInfo();
            UpdateTabVisual();
        }

        private void RefreshRankingList()
        {
            if (_rankingsContainer == null) return;

            foreach (Transform child in _rankingsContainer)
            {
                Destroy(child.gameObject);
            }

            if (_rankings.Count == 0)
            {
                if (_emptyText != null)
                    _emptyText.gameObject.SetActive(true);
                return;
            }

            if (_emptyText != null)
                _emptyText.gameObject.SetActive(false);

            foreach (var entry in _rankings)
            {
                var item = Instantiate(_rankingItemPrefab, _rankingsContainer);
                SetupRankingItem(item, entry);
            }
        }

        private void SetupRankingItem(GameObject item, RankingEntry entry)
        {
            var rankText = item.transform.Find("RankText")?.GetComponent<TextMeshProUGUI>();
            var nameText = item.transform.Find("NameText")?.GetComponent<TextMeshProUGUI>();
            var powerText = item.transform.Find("PowerText")?.GetComponent<TextMeshProUGUI>();
            var guildText = item.transform.Find("GuildText")?.GetComponent<TextMeshProUGUI>();

            // 排名
            if (rankText != null)
            {
                rankText.text = GetRankDisplay(entry.rank);
                rankText.color = GetRankColor(entry.rank);
            }

            // 名字
            if (nameText != null)
            {
                nameText.text = entry.name;
                nameText.color = entry.isPlayer ? _playerHighlight : Color.white;
            }

            // 战力
            if (powerText != null)
            {
                powerText.text = FormatPower(entry.power);
                powerText.color = entry.isPlayer ? _playerHighlight : new Color(0.61f, 0.64f, 0.69f);
            }

            // 公会（可选）
            if (guildText != null && !string.IsNullOrEmpty(entry.guildName))
            {
                guildText.gameObject.SetActive(true);
                guildText.text = entry.guildName;
            }
            else if (guildText != null)
            {
                guildText.gameObject.SetActive(false);
            }

            // 自己高亮背景
            if (entry.isPlayer)
            {
                var bg = item.transform.Find("BG")?.GetComponent<Image>();
                if (bg != null)
                    bg.color = new Color(0.486f, 0.239f, 0.929f, 0.2f);
            }
        }

        private void UpdatePlayerInfo()
        {
            if (_playerInfo == null || _playerInfoPanel == null) return;

            _playerInfoPanel.SetActive(true);

            if (_playerRankText != null)
            {
                _playerRankText.text = $"第{_playerInfo.rank}名";
                _playerRankText.color = GetRankColor(_playerInfo.rank);
            }

            if (_playerNameText != null)
                _playerNameText.text = _playerInfo.name;

            if (_playerPowerText != null)
                _playerPowerText.text = FormatPower(_playerInfo.power);
        }

        private string GetRankDisplay(int rank)
        {
            return rank switch
            {
                1 => "🥇",
                2 => "🥈",
                3 => "🥉",
                _ => rank.ToString()
            };
        }

        private Color GetRankColor(int rank)
        {
            return rank switch
            {
                1 => _goldColor,
                2 => _silverColor,
                3 => _bronzeColor,
                _ => Color.white
            };
        }

        private string FormatPower(int power) => power >= 10000 ? (power / 10000f).ToString("F1") + "万" : power.ToString("N0");

        #endregion

        #region Tab

        public void OnTabClicked(int index)
        {
            _selectedType = index;
            UpdateTabVisual();
            _onTabChanged?.Invoke(index);
        }

        private void UpdateTabVisual()
        {
            for (int i = 0; i < _typeTabs.Length; i++)
            {
                var colors = _typeTabs[i].button.colors;
                colors.normalColor = i == _selectedType
                    ? new Color(0.486f, 0.239f, 0.929f)
                    : new Color(0.42f, 0.45f, 0.50f);
                _typeTabs[i].button.colors = colors;
            }
        }

        public void SetOnTabChanged(Action<int> callback)
        {
            _onTabChanged = callback;
        }

        #endregion
    }

    #region 数据结构

    [Serializable]
    public class RankingEntry
    {
        public int rank;
        public string name;
        public int power;
        public string guildName;    // 可选
        public bool isPlayer;       // 是否是当前玩家
    }

    [Serializable]
    public class TabButton
    {
        public Button button;
        public TextMeshProUGUI label;
    }

    #endregion
}