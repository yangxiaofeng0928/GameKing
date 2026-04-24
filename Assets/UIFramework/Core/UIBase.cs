using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.UI
{
    /// <summary>
    /// UI层级定义，对应设计规范中的层级体系
    /// L1: 普通内容卡片
    /// L2: 悬浮状态/选中态
    /// L3: 模态弹窗
    /// </summary>
    public enum UILayer
    {
        Normal = 0,    // 普通界面
        Float = 1,     // 浮层（公告等）
        Modal = 2,     // 模态弹窗
        Toast = 3,     // Toast提示
        Battle = 4,    // 战斗HUD（最高层）
    }

    /// <summary>
    /// 界面状态
    /// </summary>
    public enum UIState
    {
        Idle,
        Entering,
        Active,
        Exiting,
        Hidden,
    }

    /// <summary>
    /// 界面基类，所有UI界面继承此类
    /// 提供生命周期管理、层级控制、动画支持
    /// </summary>
    public abstract class UIBase : MonoBehaviour
    {
        [SerializeField] protected UILayer _layer = UILayer.Normal;
        [SerializeField] protected bool _allowMultipleInstances = false;

        protected UIState _state = UIState.Idle;

        public UILayer Layer => _layer;
        public UIState State => _state;
        public string ViewName => GetType().Name;

        // 动效曲线（cubic-bezier(0.4, 0, 0.2, 1)）
        protected readonly Vector4 _animationCurve = new Vector4(0.4f, 0f, 0.2f, 1f);
        protected const float _enterDuration = 0.3f;
        protected const float _exitDuration = 0.25f;

        #region 生命周期

        protected virtual void Awake()
        {
            gameObject.SetActive(false);
        }

        /// <summary>
        /// 显示界面（淡入动画）
        /// </summary>
        public virtual void Show()
        {
            if (_state == UIState.Active) return;

            gameObject.SetActive(true);
            _state = UIState.Entering;

            OnEnterAnimation(() =>
            {
                _state = UIState.Active;
                OnShow();
            });
        }

        /// <summary>
        /// 隐藏界面（淡出动画）
        /// </summary>
        public virtual void Hide(Action onComplete = null)
        {
            if (_state == UIState.Hidden || _state == UIState.Exiting)
            {
                onComplete?.Invoke();
                return;
            }

            _state = UIState.Exiting;
            OnExitAnimation(() =>
            {
                gameObject.SetActive(false);
                _state = UIState.Hidden;
                OnHide();
                onComplete?.Invoke();
            });
        }

        /// <summary>
        /// 界面完全显示后回调（动画结束后）
        /// </summary>
        protected virtual void OnShow() { }

        /// <summary>
        /// 界面完全隐藏后回调（动画结束后）
        /// </summary>
        protected virtual void OnHide() { }

        /// <summary>
        /// 界面被强制关闭（如场景切换）
        /// </summary>
        public virtual void ForceClose() { }

        #endregion

        #region 动画

        /// <summary>
        /// 进入动画（默认：从右滑入 + opacity 0→1）
        /// 子类可重写实现自定义动效
        /// </summary>
        protected virtual void OnEnterAnimation(Action onComplete)
        {
            transform.localPosition = new Vector3(100f, 0, 0);
            var canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
            canvasGroup.alpha = 0f;

            // 使用DOTween或自己实现插值
            // 这里用简单的协变模拟，实际项目替换为DOTween
            float elapsed = 0f;
            float duration = _enterDuration;
            Vector3 startPos = new Vector3(Screen.width, 0, 0);
            Vector3 endPos = Vector3.zero;

            // 简化处理，直接完成动画
            transform.localPosition = endPos;
            canvasGroup.alpha = 1f;
            onComplete?.Invoke();
        }

        /// <summary>
        /// 退出动画（默认：向左滑出 + opacity 1→0）
        /// </summary>
        protected virtual void OnExitAnimation(Action onComplete)
        {
            var canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();

            float elapsed = 0f;
            float duration = _exitDuration;

            // 简化处理，直接完成动画
            transform.localPosition = new Vector3(-Screen.width, 0, 0);
            canvasGroup.alpha = 0f;
            onComplete?.Invoke();
        }

        #endregion

        #region 点击与反馈

        /// <summary>
        /// 按钮点击反馈（缩放0.95→1 + 亮度+10%，80ms）
        /// </summary>
        protected void PlayButtonClickFeedback()
        {
            // 实际项目使用DOTween
            // transform.DOScale(0.95f, 0.04f).SetUpdate(true);
            // transform.DOScale(1f, 0.04f).SetUpdate(true).SetDelay(0.04f);
        }

        #endregion
    }
}