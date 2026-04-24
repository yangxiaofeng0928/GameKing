using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using Game.Battle;

namespace Game.UI
{
    /// <summary>
    /// 战斗结算界面 - 战斗结束后显示
    /// 
    /// 设计规范（来自Grace核心界面设计）：
    /// - 金色大字标题 "✨ 战 斗 获 胜 ✨"
    /// - 评价星级 ⭐⭐⭐（最多3星）
    /// - 通关时间显示
    /// - 奖励展示：金币/经验/装备
    /// - [再次挑战] 次按钮 + [领取奖励] 主按钮
    /// </summary>
    public class BattleResultPanel : UIBase
    {
        [Header("标题")]
        [SerializeField] private TextMeshProUGUI _titleText;          // "✨ 战 斗 获 胜 ✨"
        [SerializeField] private GameObject _victoryEffect;            // 胜利光效
        [SerializeField] private GameObject _defeatEffect;             // 失败光效

        [Header("评价")]
        [SerializeField] private Image[] _starImages;                  // 3颗星级图片
        [SerializeField] private TextMeshProUGUI _timeText;             // "通关时间：01:45"

        [Header("奖励")]
        [SerializeField] private TextMeshProUGUI _goldRewardText;      // 金币 +500
        [SerializeField] private TextMeshProUGUI _expRewardText;      // 经验 +30
        [SerializeField] private TextMeshProUGUI _equipRewardText;    // 装备 +1
        [SerializeField] private GameObject _equipRewardIcon;         // 装备图标（无则显示问号）

        [Header("按钮")]
        [SerializeField] private Button _retryButton;                  // [再次挑战]
        [SerializeField] private Button _claimButton;                 // [领取奖励]
        [SerializeField] private TextMeshProUGUI _retryButtonText;
        [SerializeField] private TextMeshProUGUI _claimButtonText;

        [Header("动画配置")]
        [SerializeField] private float _titleAnimDuration = 0.5f;
        [SerializeField] private float _starsAnimDelay = 0.3f;
        [SerializeField] private float _rewardsAnimDelay = 0.6f;

        // 颜色定义
        private readonly Color _goldColor = new Color(0.988f, 0.827f, 0.302f);     // #FCD34D
        private readonly Color _expColor = new Color(0.486f, 0.239f, 0.929f);      // #7C3AED
        private readonly Color _victoryTitleColor = new Color(0.988f, 0.827f, 0.302f); // 胜利金
        private readonly Color _defeatTitleColor = new Color(0.863f, 0.145f, 0.145f); // 失败红

        private BattleResult _result;
        private Action _onRetry;
        private Action _onClaim;

        #region 生命周期

        protected override void OnShow()
        {
            base.OnShow();

            // 初始化显示（动画延迟）
            UpdateDisplay();
        }

        /// <summary>
        /// 显示结算界面
        /// </summary>
        public void ShowResult(BattleResult result, Action onRetry, Action onClaim)
        {
            _result = result;
            _onRetry = onRetry;
            _onClaim = onClaim;

            Show();
        }

        #endregion

        #region 显示更新

        private void UpdateDisplay()
        {
            if (_result == null) return;

            // 标题
            bool isVictory = _result.isVictory;
            if (_titleText != null)
            {
                _titleText.text = isVictory ? "✨ 战 斗 获 胜 ✨" : "✗ 战 斗 失 败 ✗";
                _titleText.color = isVictory ? _victoryTitleColor : _defeatTitleColor;
            }

            // 光效
            if (_victoryEffect != null) _victoryEffect.SetActive(isVictory);
            if (_defeatEffect != null) _defeatEffect.SetActive(!isVictory);

            // 星级（胜利显示1-3星，失败显示1星灰）
            UpdateStars(isVictory ? _result.starRating : 0);

            // 通关时间
            if (_timeText != null)
            {
                int minutes = Mathf.FloorToInt(_result.battleTime / 60f);
                int seconds = Mathf.FloorToInt(_result.battleTime % 60f);
                _timeText.text = $"通关时间：{minutes:D2}:{seconds:D2}";
            }

            // 奖励
            if (isVictory)
            {
                UpdateRewards();
            }
            else
            {
                // 失败不显示奖励
                if (_goldRewardText != null) _goldRewardText.gameObject.SetActive(false);
                if (_expRewardText != null) _expRewardText.gameObject.SetActive(false);
                if (_equipRewardText != null) _equipRewardText.gameObject.SetActive(false);
            }

            // 按钮文字
            if (_retryButtonText != null) _retryButtonText.text = isVictory ? "再次挑战" : "重新挑战";
            if (_claimButtonText != null)
            {
                _claimButtonText.text = isVictory ? "领取奖励" : "确定";
                _claimButton.GetComponent<Image>().color = isVictory
                    ? new Color(0.486f, 0.239f, 0.929f)  // 主按钮紫色
                    : new Color(0.29f, 0.11f, 0.41f);     // 次按钮深紫
            }
        }

        private void UpdateStars(int rating)
        {
            for (int i = 0; i < _starImages.Length; i++)
            {
                if (_starImages[i] == null) continue;

                bool filled = i < rating;
                _starImages[i].gameObject.SetActive(true);
                // TODO: 替换为亮星/暗星sprite
                // _starImages[i].sprite = filled ? brightStar : dimStar;
                _starImages[i].color = filled
                    ? _goldColor
                    : new Color(0.3f, 0.3f, 0.3f, 0.5f); // 暗星
            }
        }

        private void UpdateRewards()
        {
            if (_result.rewardItems == null || _result.rewardAmounts == null) return;

            // 金币
            if (_goldRewardText != null)
            {
                _goldRewardText.gameObject.SetActive(true);
                _goldRewardText.text = $"🪙 +{FormatNumber(_result.rewardAmounts[0])}";
                _goldRewardText.color = _goldColor;
            }

            // 经验
            if (_expRewardText != null)
            {
                _expRewardText.gameObject.SetActive(true);
                _expRewardText.text = $"⚡ +{_result.rewardAmounts[1]}";
                _expRewardText.color = _expColor;
            }

            // 装备
            if (_equipRewardText != null && _result.rewardItems.Length > 2)
            {
                _equipRewardText.gameObject.SetActive(true);
                _equipRewardText.text = $"📦 +{_result.rewardAmounts[2]}";
            }
        }

        private string FormatNumber(int value)
        {
            if (value >= 10000)
            {
                return (value / 10000f).ToString("F1") + "万";
            }
            return value.ToString("N0");
        }

        #endregion

        #region 按钮回调

        /// <summary>
        /// 再次挑战/重新挑战
        /// </summary>
        public void OnRetryClick()
        {
            Debug.Log("[BattleResultPanel] Retry clicked");
            Hide(() => _onRetry?.Invoke());
        }

        /// <summary>
        /// 领取奖励/确定
        /// </summary>
        public void OnClaimClick()
        {
            Debug.Log("[BattleResultPanel] Claim clicked");
            Hide(() => _onClaim?.Invoke());
        }

        #endregion

        #region 动画（简化版）

        /// <summary>
        /// 标题入场动画
        /// </summary>
        protected override void OnEnterAnimation(Action onComplete)
        {
            if (_titleText != null)
            {
                _titleText.transform.localScale = Vector3.zero;
            }
            onComplete?.Invoke();
        }

        #endregion
    }
}