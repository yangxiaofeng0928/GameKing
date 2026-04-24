using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System;

namespace Game.UI
{
    /// <summary>
    /// 伤害飘字组件
    /// 
    /// 设计规范：
    /// - 伤害数字弹出：600ms ease-out
    /// - translateY -30→0 + scale 1.2→1 + opacity 1→0
    /// - 战火红 #DC2626 用于伤害
    /// - 生命绿 #059669 用于治疗
    /// 
    /// 用于战斗HUD的伤害数字层
    /// </summary>
    public class DamageNumber : MonoBehaviour
    {
        [Header("文字配置")]
        [SerializeField] private TextMeshProUGUI _numberText;
        [SerializeField] private Image _iconImage;          // 伤害图标（暴击/治疗等）

        [Header("颜色配置")]
        private readonly Color _damageColor = new Color(0.863f, 0.145f, 0.145f);  // #DC2626 战火红
        private readonly Color _healColor = new Color(0.020f, 0.588f, 0.412f);    // #059669 生命绿
        private readonly Color _critColor = new Color(0.96f, 0.62f, 0.04f);       // #F59E0B 胜利金（暴击）
        private readonly Color _shieldColor = new Color(0.145f, 0.388f, 0.922f); // #2563EB 冰霜蓝（护盾）

        [Header("动画配置")]
        [SerializeField] private float _duration = 0.6f;           // 总时长 600ms
        [SerializeField] private float _translateY = 30f;           // Y轴位移
        [SerializeField] private float _startScale = 1.2f;          // 初始缩放
        [SerializeField] private float _endScale = 1.0f;            // 结束缩放

        // 对象池
        private static readonly Queue<DamageNumber> _pool = new Queue<DamageNumber>();
        private static Transform _poolParent;

        private float _elapsed;
        private Vector3 _startPos;
        private bool _isAnimating;

        public enum DamageType
        {
            Normal,  // 普通伤害（红色）
            Crit,    // 暴击（金色）
            Heal,    // 治疗（绿色）
            Shield,  // 护盾（蓝色）
        }

        private void Awake()
        {
            // 初始化对象池父对象
            if (_poolParent == null)
            {
                var go = new GameObject("DamageNumberPool");
                _poolParent = go.transform;
            }
        }

        /// <summary>
        /// 显示伤害数字
        /// </summary>
        /// <param name="value">数值</param>
        /// <param name="type">伤害类型</param>
        /// <param name="position">世界坐标</param>
        public void Show(int value, DamageType type, Vector3 position)
        {
            // 检查对象池
            if (_pool.Count > 0)
            {
                var instance = _pool.Dequeue();
                instance.gameObject.SetActive(true);
                instance.Init(value, type, position);
                return;
            }

            // 创建新实例
            var go = Instantiate(gameObject, _poolParent);
            var component = go.GetComponent<DamageNumber>();
            component.Init(value, type, position);
        }

        /// <summary>
        /// 初始化并开始动画
        /// </summary>
        private void Init(int value, DamageType type, Vector3 position)
        {
            transform.position = position;
            _startPos = position;
            _elapsed = 0f;
            _isAnimating = true;

            // 设置文字
            string prefix = "";
            if (type == DamageType.Crit) prefix = "暴! ";
            else if (type == DamageType.Heal) prefix = "+";
            else if (type == DamageType.Shield) prefix = "盾 ";

            _numberText.text = $"{prefix}{value}";

            // 设置颜色
            switch (type)
            {
                case DamageType.Normal:
                    _numberText.color = _damageColor;
                    break;
                case DamageType.Crit:
                    _numberText.color = _critColor;
                    _numberText.fontSize = _numberText.fontSize * 1.5f; // 暴击放大
                    break;
                case DamageType.Heal:
                    _numberText.color = _healColor;
                    break;
                case DamageType.Shield:
                    _numberText.color = _shieldColor;
                    break;
            }

            // 重置transform
            transform.localScale = Vector3.one * _startScale;
            var canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null) canvasGroup = AddComponent<CanvasGroup>();
            canvasGroup.alpha = 1f;

            StartCoroutine(AnimationCoroutine());
        }

        private System.Collections.IEnumerator AnimationCoroutine()
        {
            // 简化动画处理
            // 实际项目使用DOTween实现：
            // transform.DOMoveY(startPos.y + translateY, duration)
            // transform.DOScale(endScale, duration)
            // canvasGroup.DOFade(0, duration).SetDelay(duration * 0.5f)

            yield return new WaitForSeconds(_duration);

            Recycle();
        }

        /// <summary>
        /// 回收到对象池
        /// </summary>
        private void Recycle()
        {
            _isAnimating = false;
            gameObject.SetActive(false);
            transform.SetParent(_poolParent);
            _pool.Enqueue(this);
        }

        /// <summary>
        /// 静态方法：从对象池获取
        /// </summary>
        public static void Pop(int value, DamageType type, Vector3 position)
        {
            if (_instance != null)
            {
                _instance.Show(value, type, position);
            }
        }

        private static DamageNumber _instance;

        private void OnEnable()
        {
            _instance = this;
        }
    }
}