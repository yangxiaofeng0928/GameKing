using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

namespace Game.UI
{
    /// <summary>
    /// 稀有度枚举 - 对应UI规范中的5级稀有度色彩系统
    /// </summary>
    public enum HeroRarity
    {
        N = 0,      // 普通 #6B7280
        R = 1,      // 稀有 #3B82F6
        SR = 2,     // 超稀有 #8B5CF6
        SSR = 3,    // 超SSR #F59E0B
        UR = 4,     // 终极稀有 #EF4444
    }

    /// <summary>
    /// 武将卡牌组件 - 核心展示单元
    /// 
    /// 设计规范：
    /// - 卡牌比例 3:4（宽:高）
    /// - 最小触控尺寸 80dp × 106dp
    /// - 立绘区域占卡片高度60%
    /// - 边框2dp，稀有度对应色
    /// - 星级5颗小星，亮/暗区分
    /// 
    /// 布局：
    /// ┌────────────────────┐
    /// │ ⭐⭐⭐⭐⭐         │  稀有度星级
    /// │  ┌──────────────┐  │
    /// │  │              │  │
    /// │  │   武将立绘    │  │  核心视觉区域
    /// │  │              │  │
    /// │  └──────────────┘  │
    /// │  ══════════════   │  底框装饰线
    /// │  武将名称          │
    /// │  等级 80  战力 12,450│
    /// └────────────────────┘
    /// </summary>
    public class HeroCard : MonoBehaviour
    {
        [Header("稀有度颜色（对应设计规范）")]
        [SerializeField] private Color[] _rarityBorderColors = new Color[5]
        {
            new Color(0.42f, 0.45f, 0.50f),   // N: #6B7280
            new Color(0.23f, 0.51f, 0.96f),   // R: #3B82F6
            new Color(0.55f, 0.36f, 0.96f),   // SR: #8B5CF6
            new Color(0.96f, 0.62f, 0.04f),   // SSR: #F59E0B
            new Color(0.93f, 0.27f, 0.27f),   // UR: #EF4444
        };

        [Header("稀有度背景色")]
        [SerializeField] private Color[] _rarityBgColors = new Color[5]
        {
            new Color(0.12f, 0.11f, 0.17f),   // N: #1F1D2B
            new Color(0.11f, 0.17f, 0.29f),   // R: #1D2B4B
            new Color(0.18f, 0.11f, 0.41f),    // SR: #2D1B69
            new Color(0.29f, 0.18f, 0.00f),   // SSR: #4A2E00
            new Color(0.29f, 0.05f, 0.05f),    // UR: #4A0D0D
        };

        [Header("稀有度文字色")]
        [SerializeField] private Color[] _rarityTextColors = new Color[5]
        {
            new Color(0.61f, 0.64f, 0.69f),    // N: #9CA3AF
            new Color(0.376f, 0.647f, 0.98f),  // R: #60A5FA
            new Color(0.655f, 0.545f, 0.98f),  // SR: #A78BFA
            new Color(0.988f, 0.827f, 0.302f), // SSR: #FCD34D
            new Color(0.988f, 0.647f, 0.647f), // UR: #FCA5A5
        };

        [Header("UI引用")]
        [SerializeField] private Image _borderImage;        // 边框
        [SerializeField] private Image _bgImage;             // 背景
        [SerializeField] private RawImage _portraitImage;    // 立绘（可用Image替代）
        [SerializeField] private TextMeshProUGUI _nameText;  // 武将名
        [SerializeField] private TextMeshProUGUI _levelText; // 等级
        [SerializeField] private TextMeshProUGUI _powerText; // 战力
        [SerializeField] private Transform _starContainer;  // 星级容器
        [SerializeField] private GameObject _starPrefab;     // 星星预制件

        [Header("立绘区域遮罩（稀有度对应）")]
        [SerializeField] private Image _portraitMask;       // 立绘遮罩

        // 卡牌数据
        private int _heroId;
        private string _heroName;
        private int _level;
        private int _power;
        private HeroRarity _rarity;
        private int _starCount;
        private Sprite _portraitSprite;

        // 是否可交互
        private bool _interactable = true;

        #region 初始化

        private void Awake()
        {
            // 默认状态
            ClearStars();
        }

        /// <summary>
        /// 设置卡牌数据
        /// </summary>
        public void SetHeroData(HeroCardData data)
        {
            _heroId = data.heroId;
            _heroName = data.name;
            _level = data.level;
            _power = data.power;
            _rarity = data.rarity;
            _starCount = data.starCount;
            _portraitSprite = data.portraitSprite;

            RefreshDisplay();
        }

        /// <summary>
        /// 刷新显示
        /// </summary>
        private void RefreshDisplay()
        {
            int rarityIndex = (int)_rarity;

            // 边框颜色
            if (_borderImage != null)
            {
                _borderImage.color = _rarityBorderColors[rarityIndex];
            }

            // 背景色
            if (_bgImage != null)
            {
                _bgImage.color = _rarityBgColors[rarityIndex];
            }

            // 文字颜色
            Color textColor = _rarityTextColors[rarityIndex];

            // 立绘
            if (_portraitImage != null && _portraitSprite != null)
            {
                _portraitImage.texture = _portraitSprite.texture;
            }

            // 名字
            if (_nameText != null)
            {
                _nameText.text = _heroName;
                _nameText.color = Color.white; // 白色标题
            }

            // 等级
            if (_levelText != null)
            {
                _levelText.text = $"Lv.{_level}";
                _levelText.color = new Color(0.61f, 0.64f, 0.69f); // #9CA3AF
            }

            // 战力
            if (_powerText != null)
            {
                _powerText.text = $"战力 {_power:N0}";
                _powerText.color = new Color(0.94f, 0.27f, 0.27f); // #EF4444 战力数值
            }

            // 星级
            RefreshStars();
        }

        #endregion

        #region 星级

        private void ClearStars()
        {
            if (_starContainer != null)
            {
                foreach (Transform child in _starContainer)
                {
                    Destroy(child.gameObject);
                }
            }
        }

        private void RefreshStars()
        {
            ClearStars();

            if (_starContainer == null || _starPrefab == null) return;

            for (int i = 0; i < 5; i++)
            {
                GameObject star = Instantiate(_starPrefab, _starContainer);
                star.SetActive(true);

                // 亮星/暗星
                var starImage = star.GetComponent<UnityEngine.UI.Image>();
                if (starImage != null)
                {
                    // TODO: 替换为实际的亮星/暗星图
                    starImage.color = i < _starCount
                        ? _rarityTextColors[(int)_rarity]  // 亮星
                        : new Color(0.3f, 0.3f, 0.3f, 0.5f); // 暗星
                }
            }
        }

        #endregion

        #region 交互

        /// <summary>
        /// 设置是否可点击
        /// </summary>
        public void SetInteractable(bool interactable)
        {
            _interactable = interactable;
            GetComponent<Button>().interactable = interactable;
        }

        /// <summary>
        /// 点击回调
        /// </summary>
        public void OnCardClick()
        {
            if (!_interactable) return;

            // 按钮点击反馈动效（缩放0.95→1，80ms）
            // 实际项目使用DOTween
            Debug.Log($"[HeroCard] Clicked: {_heroName}");

            // 通知上层
            OnHeroSelected?.Invoke(_heroId);
        }

        /// <summary>
        /// 选中态
        /// </summary>
        public void SetSelected(bool selected)
        {
            // L2抬起效果：阴影 + 轻微上浮
            // 实际项目使用DOTween
            transform.localScale = selected ? Vector3.one * 1.05f : Vector3.one;
        }

        /// <summary>
        /// 获取武将数据
        /// </summary>
        public HeroCardData GetHeroData()
        {
            return new HeroCardData
            {
                heroId = _heroId,
                name = _heroName,
                level = _level,
                power = _power,
                rarity = _rarity,
                starCount = _starCount,
                portraitSprite = _portraitSprite
            };
        }

        #endregion

        #region 动画

        /// <summary>
        /// 获取动画（武将立绘入场，400ms ease-out）
        /// scale 0.8→1 + opacity 0→1 + translateY 20→0
        /// </summary>
        public void PlayEnterAnimation()
        {
            // 实际项目使用DOTween
            transform.localScale = Vector3.one * 0.8f;
        }

        /// <summary>
        /// 武将卡翻转动画（500ms）
        /// </summary>
        public void PlayFlipAnimation(System.Action onComplete)
        {
            // 实际项目使用DOTween: RotateY 0→180°
            StartCoroutine(FlipCoroutine(onComplete));
        }

        private System.Collections.IEnumerator FlipCoroutine(System.Action onComplete)
        {
            // 简化处理
            yield return new WaitForSeconds(0.5f);
            onComplete?.Invoke();
        }

        #endregion

        // 点击事件回调
        public event System.Action<int> OnHeroSelected;
    }

    /// <summary>
    /// 武将卡牌数据结构
    /// </summary>
    public class HeroCardData
    {
        public int heroId;
        public string name;
        public int level;
        public int power;
        public HeroRarity rarity;
        public int starCount;
        public Sprite portraitSprite;
    }
}