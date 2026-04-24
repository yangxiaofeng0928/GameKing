using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;

namespace Game.UI
{
    /// <summary>
    /// 装备窗口 - 装备系统前端界面
    /// 
    /// PRD（P1）：装备系统 - 装备穿戴、强化、合成
    /// 
    /// 布局：
    /// - 装备背包列表（网格）
    /// - 装备详情（强化/合成/分解）
    /// - 武将装备穿戴界面
    /// </summary>
    public class EquipmentWindow : UIBase
    {
        [Header("顶部")]
        [SerializeField] private Button _backButton;
        [SerializeField] private TextMeshProUGUI _titleText;

        [Header("标签Tab")]
        [SerializeField] private TabButton[] _tabs;  // [背包/强化/合成]
        [SerializeField] private int _selectedTab = 0;

        [Header("背包标签页")]
        [SerializeField] private Transform _equipmentGrid;    // 装备网格容器
        [SerializeField] private GameObject _equipmentItemPrefab;
        [SerializeField] private TextMeshProUGUI _equipmentCountText;  // "装备：12/50"

        [Header("强化标签页")]
        [SerializeField] private Transform _strengthenSlot;   // 强化槽
        [SerializeField] private TextMeshProUGUI _currentEquipName;
        [SerializeField] private TextMeshProUGUI _currentLevelText;   // "+12"
        [SerializeField] private TextMeshProUGUI _materialCostText;   // "材料：5"
        [SerializeField] private TextMeshProUGUI _goldCostText;       // "金币：10000"
        [SerializeField] private Button _strengthenButton;
        [SerializeField] private Image _levelProgressFill;          // 等级进度条

        [Header("合成标签页")]
        [SerializeField] private Transform _合成Slot1;      // 材料槽1
        [SerializeField] private Transform _合成Slot2;      // 材料槽2
        [SerializeField] private TextMeshProUGUI _合成ResultName;
        [SerializeField] private TextMeshProUGUI _合成CostText;
        [SerializeField] private Button _composeButton;

        [Header("颜色")]
        private readonly Color _tabSelectedColor = new Color(0.486f, 0.239f, 0.929f);   // #7C3AED
        private readonly Color _tabUnselectedColor = new Color(0.42f, 0.45f, 0.50f);  // #6B7280
        private readonly Color _goldColor = new Color(0.988f, 0.827f, 0.302f);        // #FCD34D
        private readonly Color _successGreen = new Color(0.020f, 0.588f, 0.412f);    // #059669

        // 数据
        private List<EquipmentItem> _allEquipment = new List<EquipmentItem>();
        private EquipmentItem _selectedEquipment;
        private int _currentGold = 0;
        private int _currentMaterial = 0;

        #region 生命周期

        protected override void OnShow()
        {
            base.OnShow();
            RefreshDisplay();
        }

        /// <summary>
        /// 显示装备窗口
        /// </summary>
        public void ShowEquipment(int gold, int material)
        {
            _currentGold = gold;
            _currentMaterial = material;
            Show();
        }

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
                colors.normalColor = i == _selectedTab ? _tabSelectedColor : _tabUnselectedColor;
                _tabs[i].button.colors = colors;
            }
        }

        private void ShowTabContent(int index)
        {
            // 切换内容面板
            Debug.Log($"[EquipmentWindow] Tab switched to: {index}");
        }

        #endregion

        #region 背包

        /// <summary>
        /// 刷新背包列表
        /// </summary>
        private void RefreshEquipmentGrid()
        {
            if (_equipmentGrid == null) return;

            foreach (Transform child in _equipmentGrid)
            {
                Destroy(child.gameObject);
            }

            foreach (var equip in _allEquipment)
            {
                var item = Instantiate(_equipmentItemPrefab, _equipmentGrid);
                SetupEquipmentItem(item, equip);
            }

            if (_equipmentCountText != null)
            {
                _equipmentCountText.text = $"装备：{_allEquipment.Count}/50";
            }
        }

        private void SetupEquipmentItem(GameObject item, EquipmentItem equip)
        {
            var iconImage = item.transform.Find("Icon")?.GetComponent<UnityEngine.UI.Image>();
            var nameText = item.transform.Find("Name")?.GetComponent<TextMeshProUGUI>();
            var levelText = item.transform.Find("Level")?.GetComponent<TextMeshProUGUI>();
            var rarityBorder = item.transform.Find("RarityBorder")?.GetComponent<UnityEngine.UI.Image>();

            if (nameText != null)
                nameText.text = equip.name;

            if (levelText != null)
                levelText.text = equip.strengthLevel > 0 ? $"+{equip.strengthLevel}" : "";

            if (rarityBorder != null)
                rarityBorder.color = GetRarityColor(equip.rarity);

            var button = item.GetComponent<Button>();
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => OnEquipmentSelected(equip));
        }

        private Color GetRarityColor(EquipmentRarity rarity)
        {
            switch (rarity)
            {
                case EquipmentRarity.N: return new Color(0.42f, 0.45f, 0.50f);
                case EquipmentRarity.R: return new Color(0.23f, 0.51f, 0.96f);
                case EquipmentRarity.SR: return new Color(0.55f, 0.36f, 0.96f);
                case EquipmentRarity.SSR: return new Color(0.96f, 0.62f, 0.04f);
                case EquipmentRarity.UR: return new Color(0.93f, 0.27f, 0.27f);
                default: return Color.white;
            }
        }

        #endregion

        #region 强化

        /// <summary>
        /// 选中装备进行强化
        /// </summary>
        public void OnEquipmentSelected(EquipmentItem equip)
        {
            _selectedEquipment = equip;
            UpdateStrengthenPanel();
        }

        private void UpdateStrengthenPanel()
        {
            if (_selectedEquipment == null) return;

            if (_currentEquipName != null)
                _currentEquipName.text = _selectedEquipment.name;

            if (_currentLevelText != null)
                _currentLevelText.text = $"+{_selectedEquipment.strengthLevel}";

            // 计算强化消耗
            int cost = CalculateStrengthenCost(_selectedEquipment);
            if (_goldCostText != null)
            {
                _goldCostText.text = $"金币：{FormatNumber(cost)}";
                _goldCostText.color = cost <= _currentGold ? _goldColor : Color.red;
            }

            if (_strengthenButton != null)
            {
                _strengthenButton.interactable = cost <= _currentGold && _currentMaterial > 0;
            }
        }

        private int CalculateStrengthenCost(EquipmentItem equip)
        {
            // 简化：基础1000 * (等级+1)
            return 1000 * (equip.strengthLevel + 1);
        }

        public void OnStrengthenClick()
        {
            if (_selectedEquipment == null) return;

            int cost = CalculateStrengthenCost(_selectedEquipment);
            if (cost > _currentGold) return;

            Debug.Log($"[EquipmentWindow] Strengthening: {_selectedEquipment.name}");

            // 通知后端/数据层
            // 成功后更新显示
            _selectedEquipment.strengthLevel++;
            _currentGold -= cost;
            _currentMaterial--;

            UpdateStrengthenPanel();
        }

        #endregion

        #region 合成

        /// <summary>
        /// 放置材料到合成槽
        /// </summary>
        public void OnMaterialSlotClicked(int slotIndex)
        {
            Debug.Log($"[EquipmentWindow] Material slot {slotIndex} clicked");
            // 打开选择界面选择材料
        }

        public void OnComposeClick()
        {
            Debug.Log($"[EquipmentWindow] Compose clicked");
            // 检查两个材料槽是否有足够的材料
            // 发送合成请求到后端
        }

        #endregion

        #region 辅助

        private void RefreshDisplay()
        {
            RefreshEquipmentGrid();
        }

        private string FormatNumber(int value)
        {
            return value.ToString("N0");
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
    /// 装备稀有度
    /// </summary>
    public enum EquipmentRarity
    {
        N = 0,
        R = 1,
        SR = 2,
        SSR = 3,
        UR = 4,
    }

    /// <summary>
    /// 装备类型（对应slot位置）
    /// </summary>
    public enum EquipmentSlotType
    {
        Weapon = 0,    // 武器
        Armor = 1,     // 衣服
        Shoes = 2,     // 鞋子
        Ring = 3,      // 戒指
        Necklace = 4,  // 项链
    }

    /// <summary>
    /// 装备物品
    /// </summary>
    [Serializable]
    public class EquipmentItem
    {
        public int equipmentId;
        public string name;
        public EquipmentRarity rarity;
        public EquipmentSlotType slotType;
        public int templateId;           // 模板ID
        public int strengthLevel;        // 强化等级
        public int baseAtk;             // 基础攻击力
        public int baseDef;             // 基础防御力
        public int baseHp;              // 基础生命值
    }

    [Serializable]
    public class TabButton
    {
        public Button button;
        public TextMeshProUGUI label;
    }

    #endregion
}