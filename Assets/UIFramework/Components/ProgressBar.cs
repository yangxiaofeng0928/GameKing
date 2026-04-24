using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Game.UI
{
    /// <summary>
    /// 进度条组件 - 支持多种类型
    /// 
    /// 设计规范：
    /// - 生命值：8dp高，4dp圆角，背景 #1F1D2B，填充 #059669（低血量变红）
    /// - 经验值：6dp高，3dp圆角，背景 #1F1D2B，填充 #7C3AED
    /// - 武将经验条：4dp高，2dp圆角，背景 #131126，填充 #F59E0B
    /// - 冷却遮罩：50%黑色遮罩，从右向左减少
    /// </summary>
    public class ProgressBar : MonoBehaviour
    {
        public enum ProgressType
        {
            HP,         // 生命值（绿→红低血量）
            Energy,     // 能量（金色）
            EXP,        // 经验（紫色）
            HeroEXP,    // 武将经验（金色）
            CD,         // 冷却遮罩（蓝色反向）
        }

        [Header("类型")]
        [SerializeField] private ProgressType _type = ProgressType.HP;

        [Header("填充")]
        [SerializeField] private Image _fillImage;
        [SerializeField] private RectTransform _fillRect;

        [Header("文字（可选）")]
        [SerializeField] private TextMeshProUGUI _valueText;
        [SerializeField] private TextMeshProUGUI _labelText;

        [Header("颜色配置")]
        [SerializeField] private Color _hpHighColor = new Color(0.020f, 0.588f, 0.412f);  // #059669
        [SerializeField] private Color _hpLowColor = new Color(0.863f, 0.145f, 0.145f);  // #DC2626
        [SerializeField] private Color _energyColor = new Color(0.96f, 0.62f, 0.04f);   // #F59E0B
        [SerializeField] private Color _expColor = new Color(0.486f, 0.239f, 0.929f);   // #7C3AED
        [SerializeField] private Color _heroExpColor = new Color(0.96f, 0.62f, 0.04f);  // #F59E0B

        [Header("尺寸（设计规范）")]
        [SerializeField] private float _hpHeight = 8f;
        [SerializeField] private float _energyHeight = 4f;
        [SerializeField] private float _expHeight = 6f;

        // 当前值
        private float _currentValue = 0f;
        private float _maxValue = 100f;

        #region 初始化

        private void Awake()
        {
            ApplyTypeConfig();
        }

        /// <summary>
        /// 根据类型应用配置
        /// </summary>
        private void ApplyTypeConfig()
        {
            switch (_type)
            {
                case ProgressType.HP:
                    SetSize(_hpHeight);
                    _fillImage.color = _hpHighColor;
                    break;
                case ProgressType.Energy:
                    SetSize(_energyHeight);
                    _fillImage.color = _energyColor;
                    break;
                case ProgressType.EXP:
                    SetSize(_expHeight);
                    _fillImage.color = _expColor;
                    break;
                case ProgressType.HeroEXP:
                    SetSize(4f);
                    _fillImage.color = _heroExpColor;
                    break;
                case ProgressType.CD:
                    SetSize(4f);
                    _fillImage.color = new Color(0.145f, 0.388f, 0.922f, 0.7f); // #2563EB
                    break;
            }
        }

        private void SetSize(float height)
        {
            if (_fillRect != null)
            {
                _fillRect.sizeDelta = new Vector2(_fillRect.sizeDelta.x, height);
            }
        }

        #endregion

        #region 数值设置

        /// <summary>
        /// 设置进度值
        /// </summary>
        public void SetValue(float current, float max, bool animate = true)
        {
            _currentValue = Mathf.Clamp(current, 0f, max);
            _maxValue = max > 0 ? max : 1f;

            float ratio = _currentValue / _maxValue;

            if (_fillImage != null)
            {
                if (animate)
                {
                    // 实际项目使用DOTween
                    _fillImage.fillAmount = ratio;
                }
                else
                {
                    _fillImage.fillAmount = ratio;
                }

                // HP类型：低血量变色
                if (_type == ProgressType.HP)
                {
                    _fillImage.color = ratio > 0.3f ? _hpHighColor : _hpLowColor;
                }
            }

            // 文字更新
            UpdateText();

            // CD类型反向填充
            if (_type == ProgressType.CD && _fillImage != null)
            {
                _fillImage.fillAmount = 1f - ratio; // 从右向左减少
            }
        }

        /// <summary>
        /// 直接设置百分比（0-1）
        /// </summary>
        public void SetPercent(float percent, bool animate = true)
        {
            SetValue(percent, 1f, animate);
        }

        /// <summary>
        /// 增量增加（用于经验值动画）
        /// </summary>
        public void AddValue(float delta, bool animate = true)
        {
            SetValue(_currentValue + delta, _maxValue, animate);
        }

        #endregion

        #region 动画

        /// <summary>
        /// 数值增长动画（800ms linear，数字滚动）
        /// </summary>
        public void PlayIncreaseAnimation(float targetValue, float duration = 0.8f)
        {
            // 实际项目使用DOTween
            Debug.Log($"[ProgressBar] Increase: {_currentValue} → {targetValue}, duration: {duration}s");
            _currentValue = targetValue;
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            float ratio = _maxValue > 0 ? _currentValue / _maxValue : 0f;
            if (_fillImage != null)
            {
                _fillImage.fillAmount = ratio;
            }
            UpdateText();
        }

        private void UpdateText()
        {
            if (_valueText != null)
            {
                _valueText.text = $"{_currentValue:F0}/{_maxValue:F0}";
            }
        }

        #endregion

        #region 外部配置

        /// <summary>
        /// 设置类型（运行时切换）
        /// </summary>
        public void SetType(ProgressType type)
        {
            _type = type;
            ApplyTypeConfig();
        }

        /// <summary>
        /// 设置标签文字
        /// </summary>
        public void SetLabel(string label)
        {
            if (_labelText != null)
            {
                _labelText.text = label;
            }
        }

        #endregion
    }
}