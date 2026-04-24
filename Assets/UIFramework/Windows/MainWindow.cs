using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;

namespace Game.UI
{
    /// <summary>
    /// 主界面窗口 - TabBar 5Tab结构
    /// 
    /// 设计规范：
    /// - TabBar 高度 56dp
    /// - 图标 32dp（标准）/ 40dp（战斗Tab）
    /// - 文字 10sp
    /// - 选中态 #7C3AED（紫色），未选中 #6B7280
    /// - 战斗Tab特殊样式：40dp + 发光效果
    /// 
    /// 布局：
    /// [首页] [武将] [⚔️战斗] [社交] [我的]
    /// </summary>
    public class MainWindow : UIBase
    {
        [Header("TabBar配置")]
        [SerializeField] private TabButton[] _tabButtons;
        [SerializeField] private int _selectedTabIndex = 0;

        [Header("内容面板（对应5个Tab）")]
        [SerializeField] private GameObject[] _contentPanels;

        [Header("顶部资源栏")]
        [SerializeField] private ResourceBar _resourceBar;

        [Header("战斗Tab特殊样式")]
        [SerializeField] private GameObject _battleTabGlow;  // 发光效果
        [SerializeField] private float _battleTabGlowIntensity = 1.2f;

        private readonly Color _selectedColor = new Color(0.486f, 0.239f, 0.929f);   // #7C3AED
        private readonly Color _unselectedColor = new Color(0.42f, 0.45f, 0.50f);   // #6B7280

        // Tab索引常量
        public const int TAB_HOME = 0;
        public const int TAB_HERO = 1;
        public const int TAB_BATTLE = 2;
        public const int TAB_SOCIAL = 3;
        public const int TAB_PROFILE = 4;

        // Tab切换事件
        public event Action<int> OnTabChanged;

        #region 生命周期

        protected override void OnShow()
        {
            base.OnShow();
            RefreshResourceBar();

            // 默认显示第一个Tab
            if (_tabButtons != null && _tabButtons.Length > 0)
            {
                OnTabClicked(_selectedTabIndex);
            }
        }

        #endregion

        #region Tab切换

        /// <summary>
        /// Tab按钮点击
        /// </summary>
        public void OnTabClicked(int index)
        {
            if (index < 0 || index >= _tabButtons.Length) return;
            if (index == _selectedTabIndex) return;

            // 按钮点击反馈
            PlayButtonClickFeedback();

            // 更新选中态
            UpdateTabVisual(index);

            // 切换内容面板
            ShowContentPanel(index);

            _selectedTabIndex = index;
            OnTabChanged?.Invoke(index);

            Debug.Log($"[MainWindow] Tab switched to: {index}");
        }

        /// <summary>
        /// 更新Tab视觉状态
        /// </summary>
        private void UpdateTabVisual(int selectedIndex)
        {
            for (int i = 0; i < _tabButtons.Length; i++)
            {
                bool isSelected = (i == selectedIndex);
                var button = _tabButtons[i];

                // 图标颜色
                if (button.iconImage != null)
                {
                    button.iconImage.color = isSelected ? _selectedColor : _unselectedColor;
                }

                // 文字颜色
                if (button.labelText != null)
                {
                    button.labelText.color = isSelected ? _selectedColor : _unselectedColor;
                }

                // 战斗Tab特殊处理
                if (i == TAB_BATTLE)
                {
                    if (_battleTabGlow != null)
                    {
                        _battleTabGlow.SetActive(isSelected);
                    }
                }
            }
        }

        /// <summary>
        /// 显示指定内容面板
        /// </summary>
        private void ShowContentPanel(int index)
        {
            if (_contentPanels == null || index >= _contentPanels.Length) return;

            for (int i = 0; i < _contentPanels.Length; i++)
            {
                if (_contentPanels[i] != null)
                {
                    _contentPanels[i].SetActive(i == index);
                }
            }
        }

        #endregion

        #region 资源栏

        /// <summary>
        /// 刷新资源栏（从玩家数据管理器读取）
        /// </summary>
        private void RefreshResourceBar()
        {
            if (_resourceBar == null) return;

            // TODO: 从玩家数据管理器获取实际数据
            // 临时使用测试数据
            _resourceBar.SetResources(
                diamond: 1250,
                gold: 98600,
                energy: 80,
                energyMax: 100,
                level: 45
            );
        }

        #endregion

        #region 外部调用

        /// <summary>
        /// 更新资源显示（外部数据驱动层调用）
        /// </summary>
        public void UpdateResources(int diamond, int gold, int energy, int energyMax)
        {
            if (_resourceBar != null)
            {
                _resourceBar.SetResources(diamond, gold, energy, energyMax, _resourceBar.transform.GetSiblingIndex());
            }
        }

        /// <summary>
        /// 切换到指定Tab（外部调用）
        /// </summary>
        public void SwitchToTab(int index)
        {
            OnTabClicked(index);
        }

        #endregion
    }

    /// <summary>
    /// Tab按钮数据结构
    /// </summary>
    [Serializable]
    public class TabButton
    {
        public Image iconImage;
        public TextMeshProUGUI labelText;
        public GameObject highlightEffect;

        // Tab索引
        public int tabIndex;
    }
}