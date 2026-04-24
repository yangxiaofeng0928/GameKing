using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

namespace Game.UI
{
    /// <summary>
    /// 资源栏组件 - 显示钻石/金币/体力/玩家等级
    /// 对应设计规范：资源货币显示组件
    /// 
    /// 布局示例：
    /// ┌──────────────────────────────────────────┐
    /// │ 💎 1,250  🪙 98,600  ⚡ 80/100  👑 Lv.45  │
    /// └──────────────────────────────────────────┘
    /// </summary>
    public class ResourceBar : MonoBehaviour
    {
        [Header("图标资源（对应设计规范）")]
        [SerializeField] private Sprite _diamondIcon;    // 💎 蓝色 #60A5FA
        [SerializeField] private Sprite _goldIcon;       // 🪙 金色 #FCD34D
        [SerializeField] private Sprite _energyIcon;     // ⚡ 绿色 #34D399
        [SerializeField] private Sprite _levelIcon;       // 👑 紫色

        [Header("文字颜色（对应设计规范）")]
        [SerializeField] private Color _diamondColor = new Color(0.376f, 0.647f, 0.98f);   // #60A5FA
        [SerializeField] private Color _goldColor = new Color(0.988f, 0.827f, 0.302f);     // #FCD34D
        [SerializeField] private Color _energyColor = new Color(0.204f, 0.827f, 0.600f);   // #34D399
        [SerializeField] private Color _levelColor = Color.white;                           // #FFFFFF

        [Header("预设参考")]
        [SerializeField] private TextMeshProUGUI _diamondText;
        [SerializeField] private TextMeshProUGUI _goldText;
        [SerializeField] private TextMeshProUGUI _energyText;
        [SerializeField] private TextMeshProUGUI _levelText;

        [Header("间距（设计规范 md=16dp）")]
        [SerializeField] private float _itemSpacing = 16f;

        // 当前资源值
        private int _diamond = 0;
        private int _gold = 0;
        private int _energy = 0;
        private int _energyMax = 100;
        private int _level = 1;

        private void Start()
        {
            // 监听UIManager的资源变化事件
            if (UIManager.Instance != null)
            {
                UIManager.Instance.OnResourceChanged += OnResourceChanged;
            }

            // 初始显示（测试数据）
            UpdateDisplay();
        }

        private void OnDestroy()
        {
            if (UIManager.Instance != null)
            {
                UIManager.Instance.OnResourceChanged -= OnResourceChanged;
            }
        }

        /// <summary>
        /// 外部调用：设置所有资源值
        /// </summary>
        public void SetResources(int diamond, int gold, int energy, int energyMax, int level)
        {
            _diamond = diamond;
            _gold = gold;
            _energy = energy;
            _energyMax = energyMax;
            _level = level;
            UpdateDisplay();
        }

        /// <summary>
        /// 外部调用：设置单种资源
        /// </summary>
        public void SetDiamond(int value) { _diamond = value; UpdateDisplay(); }
        public void SetGold(int value) { _gold = value; UpdateDisplay(); }
        public void SetEnergy(int current, int max) { _energy = current; _energyMax = max; UpdateDisplay(); }
        public void SetLevel(int value) { _level = value; UpdateDisplay(); }

        private void OnResourceChanged(string resourceType, int newValue)
        {
            switch (resourceType)
            {
                case "diamond": _diamond = newValue; break;
                case "gold": _gold = newValue; break;
                case "energy": _energy = newValue; break;
                case "level": _level = newValue; break;
            }
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            // 钻石：每3位分隔
            if (_diamondText != null)
                _diamondText.text = FormatNumber(_diamond);

            // 金币：缩写（98,600→9.8万）
            if (_goldText != null)
                _goldText.text = FormatAbbreviated(_gold);

            // 体力：当前/上限
            if (_energyText != null)
                _energyText.text = $"{_energy}/{_energyMax}";

            // 等级
            if (_levelText != null)
                _levelText.text = $"Lv.{_level}";
        }

        /// <summary>
        /// 格式化数字（每3位分隔）
        /// </summary>
        private string FormatNumber(int value)
        {
            return value.ToString("N0");
        }

        /// <summary>
        /// 格式化缩写（超过1万时显示X.X万）
        /// </summary>
        private string FormatAbbreviated(int value)
        {
            if (value >= 10000)
            {
                float w = value / 10000f;
                return w.ToString("F1") + "万";
            }
            return value.ToString("N0");
        }

        #region 动画

        /// <summary>
        /// 资源增加时的动画（数值滚动 + 金光闪烁）
        /// </summary>
        public void PlayIncreaseAnimation(string resourceType, int oldValue, int newValue)
        {
            // 简化处理，正式项目使用DOTween
            Debug.Log($"[ResourceBar] {resourceType}: {oldValue} → {newValue}");
            UpdateDisplay();
        }

        /// <summary>
        /// 资源减少时的动画
        /// </summary>
        public void PlayDecreaseAnimation(string resourceType, int oldValue, int newValue)
        {
            Debug.Log($"[ResourceBar] {resourceType}: {oldValue} → {newValue}");
            UpdateDisplay();
        }

        #endregion
    }
}