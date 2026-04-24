using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;

namespace Game.UI
{
    /// <summary>
    /// 首充礼包窗口 - 首充礼包系统前端界面
    /// 
    /// PRD（P1）：作为玩家，我希望获得首充礼包等付费内容，体验付费价值
    /// US-05
    /// 
    /// 功能：
    /// - 首充礼包展示（双档位：6元/30元）
    /// - 购买按钮（调起支付）
    /// - 已购买状态显示
    /// - 奖励内容展示
    /// </summary>
    public class FirstChargeWindow : UIBase
    {
        [Header("顶部")]
        [SerializeField] private Button _backButton;
        [SerializeField] private TextMeshProUGUI _titleText;

        [Header("礼包内容")]
        [SerializeField] private GameObject _bundleItemPrefab;      // 礼包项预制件
        [SerializeField] private Transform _bundleContainer;       // 礼包容器

        [Header("状态")]
        [SerializeField] private TextMeshProUGUI _statusText;      // "首充双倍仅限一次"
        [SerializeField] private GameObject _purchasedBadge;        // 已购买标记

        // 颜色
        private readonly Color _priceColor = new Color(0.863f, 0.145f, 0.145f);    // #DC2626 价格红色
        private readonly Color _originalPriceColor = new Color(0.42f, 0.45f, 0.50f); // #6B7280 划线价

        // 数据
        private List<ChargeBundle> _bundles = new List<ChargeBundle>();
        private bool _hasPurchased = false;

        #region 生命周期

        protected override void OnShow()
        {
            base.OnShow();
            RefreshDisplay();
        }

        public void ShowFirstCharge(bool hasPurchased, List<ChargeBundle> bundles)
        {
            _hasPurchased = hasPurchased;
            _bundles = bundles;
            Show();
        }

        #endregion

        #region 显示更新

        private void RefreshDisplay()
        {
            // 状态文字
            if (_statusText != null)
            {
                _statusText.text = _hasPurchased ? "首充礼包已购买" : "首充双倍仅限一次";
            }

            // 已购买标记
            if (_purchasedBadge != null)
                _purchasedBadge.SetActive(_hasPurchased);

            // 礼包列表
            RefreshBundleList();
        }

        private void RefreshBundleList()
        {
            if (_bundleContainer == null) return;

            foreach (Transform child in _bundleContainer)
            {
                Destroy(child.gameObject);
            }

            foreach (var bundle in _bundles)
            {
                var item = Instantiate(_bundleItemPrefab, _bundleContainer);
                SetupBundleItem(item, bundle);
            }
        }

        private void SetupBundleItem(GameObject item, ChargeBundle bundle)
        {
            var iconImage = item.transform.Find("Icon")?.GetComponent<UnityEngine.UI.Image>();
            var nameText = item.transform.Find("Name")?.GetComponent<TextMeshProUGUI>();
            var originalPriceText = item.transform.Find("OriginalPrice")?.GetComponent<TextMeshProUGUI>();
            var currentPriceText = item.transform.Find("CurrentPrice")?.GetComponent<TextMeshProUGUI>();
            var rewardPreviewText = item.transform.Find("RewardPreview")?.GetComponent<TextMeshProUGUI>();
            var buyButton = item.transform.Find("BuyButton")?.GetComponent<Button>();
            var boughtOverlay = item.transform.Find("BoughtOverlay")?.GetComponent<GameObject>();

            if (nameText != null)
                nameText.text = bundle.name;

            if (originalPriceText != null)
            {
                originalPriceText.text = $"原价：¥{bundle.originalPrice}";
                originalPriceText.color = _originalPriceColor;
            }

            if (currentPriceText != null)
            {
                currentPriceText.text = $"¥{bundle.currentPrice}";
                currentPriceText.color = _priceColor;
            }

            if (rewardPreviewText != null)
            {
                rewardPreviewText.text = bundle.rewardDescription;
            }

            if (buyButton != null)
            {
                buyButton.interactable = !_hasPurchased;
                buyButton.onClick.RemoveAllListeners();
                buyButton.onClick.AddListener(() => OnBuyClick(bundle));
            }

            if (boughtOverlay != null)
                boughtOverlay.SetActive(_hasPurchased);
        }

        #endregion

        #region 购买

        private void OnBuyClick(ChargeBundle bundle)
        {
            if (_hasPurchased) return;

            Debug.Log($"[FirstChargeWindow] Buy bundle: {bundle.name}, price: {bundle.currentPrice}");

            // TODO: 调用支付SDK（Google Play内购）
            // PaymentManager.Instance.Purchase(bundle.productId);
        }

        /// <summary>
        /// 购买成功回调（支付SDK回调）
        /// </summary>
        public void OnPurchaseSuccess(ChargeBundle bundle)
        {
            _hasPurchased = true;
            Debug.Log($"[FirstChargeWindow] Purchase success: {bundle.name}");
            RefreshDisplay();
        }

        /// <summary>
        /// 购买失败回调
        /// </summary>
        public void OnPurchaseFailed(string error)
        {
            Debug.LogError($"[FirstChargeWindow] Purchase failed: {error}");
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

    /// <summary>
    /// 充值礼包
    /// </summary>
    [Serializable]
    public class ChargeBundle
    {
        public string bundleId;
        public string name;                 // "首充礼包6元" / "首充礼包30元"
        public int originalPrice;          // 原价
        public int currentPrice;           // 现价
        public string productId;           // 支付产品ID
        public string rewardDescription;   // 奖励描述
        public List<RewardItem> rewards;   // 奖励内容
    }

    /// <summary>
    /// 奖励物品
    /// </summary>
    [Serializable]
    public class RewardItem
    {
        public string type;       // "hero" / "equipment" / "gold" / "diamond"
        public int id;            // 物品ID
        public int amount;        // 数量
    }

    #endregion
}