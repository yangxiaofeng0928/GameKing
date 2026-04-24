using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;

namespace Game.UI
{
    /// <summary>
    /// 好友系统窗口 - 好友系统前端界面
    /// 
    /// PRD（P1）：作为社交玩家，我希望有好友系统，能与朋友互动
    /// 
    /// 功能：
    /// - 好友列表（显示在线状态/等级/战力）
    /// - 友情点赠送（每日一次）
    /// - 好友申请管理
    /// </summary>
    public class FriendWindow : UIBase
    {
        [Header("顶部")]
        [SerializeField] private Button _backButton;
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private Button _addFriendButton;

        [Header("标签Tab")]
        [SerializeField] private TabButton[] _tabs;  // [好友/申请/搜索]
        [SerializeField] private int _selectedTab = 0;

        [Header("好友列表")]
        [SerializeField] private Transform _friendContainer;
        [SerializeField] private GameObject _friendItemPrefab;
        [SerializeField] private TextMeshProUGUI _friendCountText;  // "好友：25/50"

        [Header("友情点")]
        [SerializeField] private TextMeshProUGUI _friendshipPointsText;  // "友情点：120"
        [SerializeField] private Button _sendAllButton;  // [一键赠送]
        [SerializeField] private TextMeshProUGUI _sendAllStatusText;  // "已赠送/未赠送"

        // 颜色
        private readonly Color _onlineGreen = new Color(0.020f, 0.588f, 0.412f);  // #059669
        private readonly Color _offlineGray = new Color(0.42f, 0.45f, 0.50f);     // #6B7280

        // 数据
        private List<FriendData> _friends = new List<FriendData>();
        private List<FriendApply> _applies = new List<FriendApply>();
        private int _friendshipPoints = 0;
        private bool _hasSentToday = false;

        #region 生命周期

        protected override void OnShow()
        {
            base.OnShow();
            RefreshDisplay();
        }

        public void ShowFriend(int friendshipPoints, bool hasSentToday)
        {
            _friendshipPoints = friendshipPoints;
            _hasSentToday = hasSentToday;
            Show();
        }

        #endregion

        #region 显示更新

        private void RefreshDisplay()
        {
            // 友情点
            if (_friendshipPointsText != null)
                _friendshipPointsText.text = $"友情点：{_friendshipPoints}";

            // 一键赠送状态
            if (_sendAllStatusText != null)
            {
                _sendAllStatusText.text = _hasSentToday ? "今日已赠送" : "今日未赠送";
                _sendAllButton.interactable = !_hasSentToday;
            }

            // 好友数量
            if (_friendCountText != null)
                _friendCountText.text = $"好友：{_friends.Count}/50";

            RefreshFriendList();
            UpdateTabVisual();
        }

        private void RefreshFriendList()
        {
            if (_friendContainer == null) return;

            foreach (Transform child in _friendContainer)
            {
                Destroy(child.gameObject);
            }

            foreach (var friend in _friends)
            {
                var item = Instantiate(_friendItemPrefab, _friendContainer);
                SetupFriendItem(item, friend);
            }
        }

        private void SetupFriendItem(GameObject item, FriendData friend)
        {
            var avatarImage = item.transform.Find("Avatar")?.GetComponent<UnityEngine.UI.Image>();
            var nameText = item.transform.Find("Name")?.GetComponent<TextMeshProUGUI>();
            var levelText = item.transform.Find("Level")?.GetComponent<TextMeshProUGUI>();
            var powerText = item.transform.Find("Power")?.GetComponent<TextMeshProUGUI>();
            var onlineIndicator = item.transform.Find("OnlineIndicator")?.GetComponent<UnityEngine.UI.Image>();
            var sendGiftButton = item.transform.Find("SendGiftButton")?.GetComponent<Button>();
            var deleteButton = item.transform.Find("DeleteButton")?.GetComponent<Button>();

            if (nameText != null)
                nameText.text = friend.nickname;

            if (levelText != null)
                levelText.text = $"Lv.{friend.level}";

            if (powerText != null)
                powerText.text = $"战力：{FormatPower(friend.power)}";

            if (onlineIndicator != null)
                onlineIndicator.color = friend.isOnline ? _onlineGreen : _offlineGray;

            if (sendGiftButton != null)
            {
                sendGiftButton.interactable = !friend.giftSentToday;
                sendGiftButton.onClick.RemoveAllListeners();
                sendGiftButton.onClick.AddListener(() => OnSendGift(friend));
            }

            if (deleteButton != null)
            {
                deleteButton.onClick.RemoveAllListeners();
                deleteButton.onClick.AddListener(() => OnDeleteFriend(friend));
            }
        }

        private string FormatPower(int power) => power >= 10000 ? (power / 10000f).ToString("F1") + "万" : power.ToString("N0");

        #endregion

        #region Tab切换

        public void OnTabClicked(int index)
        {
            _selectedTab = index;
            UpdateTabVisual();
            ShowTabContent(index);
        }

        private void UpdateTabVisual()
        {
            for (int i = 0; i < _tabs.Length; i++)
            {
                var colors = _tabs[i].button.colors;
                colors.normalColor = i == _selectedTab
                    ? new Color(0.486f, 0.239f, 0.929f)  // #7C3AED
                    : new Color(0.42f, 0.45f, 0.50f);   // #6B7280
                _tabs[i].button.colors = colors;
            }
        }

        private void ShowTabContent(int index)
        {
            Debug.Log($"[FriendWindow] Tab switched to: {index}");
        }

        #endregion

        #region 好友操作

        private void OnSendGift(FriendData friend)
        {
            Debug.Log($"[FriendWindow] Send gift to: {friend.nickname}");
            friend.giftSentToday = true;
            _hasSentToday = true;
            // TODO: 调用后端API发送友情点
            RefreshDisplay();
        }

        public void OnSendAllGifts()
        {
            if (_hasSentToday) return;

            foreach (var friend in _friends)
            {
                if (!friend.giftSentToday)
                {
                    friend.giftSentToday = true;
                }
            }
            _hasSentToday = true;
            Debug.Log("[FriendWindow] Send all gifts");
            // TODO: 调用后端API
            RefreshDisplay();
        }

        private void OnDeleteFriend(FriendData friend)
        {
            Debug.Log($"[FriendWindow] Delete friend: {friend.nickname}");
            // TODO: 确认弹窗后删除
        }

        #endregion

        #region 申请管理

        public void OnAddFriendClick()
        {
            Debug.Log("[FriendWindow] Add friend clicked");
            // 打开搜索界面
        }

        public void OnApplyAccepted(FriendApply apply)
        {
            Debug.Log($"[FriendWindow] Accept apply: {apply.nickname}");
            // TODO: 调用后端API
        }

        public void OnApplyRejected(FriendApply apply)
        {
            Debug.Log($"[FriendWindow] Reject apply: {apply.nickname}");
            // TODO: 调用后端API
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
    public class FriendData
    {
        public int friendId;
        public string nickname;
        public int level;
        public int power;
        public bool isOnline;
        public bool giftSentToday;    // 今日是否已赠送
    }

    [Serializable]
    public class FriendApply
    {
        public int applyId;
        public string nickname;
        public int level;
        public int power;
        public long applyTime;        // 申请时间戳
    }

    [Serializable]
    public class TabButton
    {
        public Button button;
        public TextMeshProUGUI label;
    }

    #endregion
}