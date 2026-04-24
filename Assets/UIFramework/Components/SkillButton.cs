using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

namespace Game.UI
{
    /// <summary>
    /// 技能按钮组件 - 支持主动技能CD遮罩显示
    /// 
    /// 设计规范：
    /// - 技能图标 32dp
    /// - CD遮罩从服务端同步（回合数倒计时）
    /// - 能量满时技能发光
    /// - 冰霜蓝 #2563EB 用于冷却遮罩
    /// 
    /// 用于战斗HUD中的技能操作区
    /// </summary>
    public class SkillButton : MonoBehaviour
    {
        [Header("技能图标")]
        [SerializeField] private Image _skillIcon;
        [SerializeField] private Image _skillFrame;   // 边框

        [Header("CD遮罩")]
        [SerializeField] private Image _cdMask;       // 圆形CD遮罩
        [SerializeField] private TextMeshProUGUI _cdText;  // CD倒计时文字

        [Header("能量条")]
        [SerializeField] private Image _energyFill;   // 能量填充
        [SerializeField] private TextMeshProUGUI _energyCostText; // 能量消耗

        [Header("状态指示")]
        [SerializeField] private Image _stateIndicator; // 就绪/冷却中/能量不足

        // 技能数据
        private SkillData _skillData;
        private int _currentCD;        // 当前剩余CD回合
        private int _currentEnergy;    // 当前能量
        private bool _isReady;        // 是否就绪

        // 颜色定义
        private readonly Color _cdMaskColor = new Color(0.145f, 0.388f, 0.922f, 0.7f);  // 冰霜蓝 #2563EB
        private readonly Color _readyGlowColor = new Color(0.486f, 0.239f, 0.929f, 1f); // #7C3AED
        private readonly Color _energyNotEnoughColor = new Color(0.42f, 0.45f, 0.50f, 0.5f); // #6B7280 半透明

        #region 初始化

        /// <summary>
        /// 设置技能数据
        /// </summary>
        public void SetSkillData(SkillData data)
        {
            _skillData = data;
            RefreshDisplay();
        }

        /// <summary>
        /// 刷新显示
        /// </summary>
        private void RefreshDisplay()
        {
            if (_skillData == null) return;

            // 图标
            if (_skillIcon != null && _skillData.icon != null)
            {
                _skillIcon.sprite = _skillData.icon;
            }

            // 能量消耗文字
            if (_energyCostText != null)
            {
                _energyCostText.text = _skillData.energyCost.ToString();
            }

            // 更新状态
            UpdateCDDisplay();
            UpdateEnergyDisplay();
            UpdateReadyState();
        }

        #endregion

        #region CD管理

        /// <summary>
        /// 更新CD显示（服务端同步）
        /// </summary>
        /// <param name="cdLeft">剩余CD回合数</param>
        public void UpdateCD(int cdLeft)
        {
            _currentCD = cdLeft;
            UpdateCDDisplay();
            UpdateReadyState();
        }

        private void UpdateCDDisplay()
        {
            if (_cdMask == null || _cdText == null) return;

            if (_currentCD > 0)
            {
                // 有冷却中
                _cdMask.gameObject.SetActive(true);
                _cdMask.fillAmount = (float)_currentCD / _skillData.cdMax;
                _cdText.text = _currentCD.ToString();
                _cdText.gameObject.SetActive(true);
                _cdMask.color = _cdMaskColor;
            }
            else
            {
                // CD转好
                _cdMask.gameObject.SetActive(false);
                _cdText.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// 技能CD转好时触发（从服务端收到 skill_cd_ready 标识）
        /// 播放特效：边框金光闪烁
        /// </summary>
        public void OnCDReady()
        {
            // 边框金光特效
            // 实际项目使用DOTween播放闪光动画
            Debug.Log($"[SkillButton] CD Ready: {_skillData?.name}");
            _isReady = true;
            UpdateReadyState();
        }

        #endregion

        #region 能量管理

        /// <summary>
        /// 更新能量（服务端驱动）
        /// </summary>
        /// <param name="currentEnergy">当前能量</param>
        public void UpdateEnergy(int currentEnergy)
        {
            _currentEnergy = currentEnergy;
            UpdateEnergyDisplay();
            UpdateReadyState();
        }

        private void UpdateEnergyDisplay()
        {
            if (_energyFill == null) return;

            // 能量条填充
            float fillRatio = (float)_currentEnergy / _skillData.energyCost;
            _energyFill.fillAmount = Mathf.Min(fillRatio, 1f);

            // 颜色：满能量金色，不满灰色
            _energyFill.color = fillRatio >= 1f
                ? new Color(0.96f, 0.62f, 0.04f) // 胜利金 #F59E0B
                : _energyNotEnoughColor;
        }

        private void UpdateReadyState()
        {
            // 就绪条件：CD=0 且 能量足够
            bool canUse = (_currentCD <= 0) && (_currentEnergy >= _skillData.energyCost);

            if (_skillFrame != null)
            {
                _skillFrame.color = canUse ? _readyGlowColor : _energyNotEnoughColor;
            }

            // 能量不足时降低透明度
            var colors = GetComponent<Button>().colors;
            colors.disabledColor = new Color(0.42f, 0.45f, 0.50f, 0.5f);
            GetComponent<Button>().colors = colors;

            GetComponent<Button>().interactable = canUse;
        }

        #endregion

        #region 被动技能触发

        /// <summary>
        /// 被动技能触发时播放特效
        /// </summary>
        /// <param name="effectType">效果类型：shield/heal/reflection/...</param>
        public void PlayPassiveEffect(string effectType)
        {
            // 图标闪烁特效
            Debug.Log($"[SkillButton] Passive triggered: {effectType} - {_skillData?.name}");

            // 根据效果类型播放不同视觉反馈
            switch (effectType)
            {
                case "shield":
                    // 护盾：蓝色闪烁
                    StartCoroutine(FlashCoroutine(new Color(0.145f, 0.388f, 0.922f, 0.8f)));
                    break;
                case "heal":
                    // 治疗：绿色闪烁
                    StartCoroutine(FlashCoroutine(new Color(0.020f, 0.588f, 0.412f, 0.8f)));
                    break;
                case "reflection":
                    // 反弹：红色闪烁
                    StartCoroutine(FlashCoroutine(new Color(0.863f, 0.145f, 0.145f, 0.8f)));
                    break;
            }
        }

        private System.Collections.IEnumerator FlashCoroutine(Color flashColor)
        {
            if (_skillIcon == null) yield break;

            Color originalColor = _skillIcon.color;
            float duration = 0.3f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                _skillIcon.color = Color.Lerp(originalColor, flashColor, Mathf.Sin(t * Mathf.PI));
                yield return null;
            }

            _skillIcon.color = originalColor;
        }

        #endregion

        #region 点击

        /// <summary>
        /// 技能按钮点击（服务端决策释放）
        /// 前端仅做表现，不直接触发战斗逻辑
        /// </summary>
        public void OnSkillClick()
        {
            if (!GetComponent<Button>().interactable) return;

            Debug.Log($"[SkillButton] Skill clicked: {_skillData?.name}");
            PlayButtonClickFeedback();

            // 通知上层（由BattleWindow处理）
            OnSkillUsed?.Invoke(_skillData.skillId);
        }

        public event Action<int> OnSkillUsed;  // skillId

        #endregion
    }

    /// <summary>
    /// 技能数据结构（客户端缓存）
    /// </summary>
    [Serializable]
    public class SkillData
    {
        public int skillId;
        public string name;
        public string type;           // "active" | "passive"
        public int cdMax;             // 冷却回合数（主动）
        public int energyCost;        // 能量消耗（主动）
        public string effectType;     // damage/heal/buff
        public string targetType;     // enemy_one/enemy_all/self
        public string animation;      // 动画资源key
        public Sprite icon;           // 图标资源
    }
}