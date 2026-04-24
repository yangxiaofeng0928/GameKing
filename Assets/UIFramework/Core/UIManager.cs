using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.UI
{
    /// <summary>
    /// UI管理器 - 负责所有界面的栈式管理、层级控制、显示/隐藏调度
    /// 遵循设计规范：
    /// - L1（底层）: 普通内容卡片
    /// - L2（抬起）: 悬浮状态/选中态
    /// - L3（弹窗）: 模态弹窗
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        private static UIManager _instance;
        public static UIManager Instance => _instance;

        // 层级根节点
        private readonly Dictionary<UILayer, Transform> _layerRoots = new Dictionary<UILayer, Transform>();

        // 界面栈（用于多级弹窗管理）
        private readonly Stack<string> _uiStack = new Stack<string>();

        // 已打开的界面缓存
        private readonly Dictionary<string, UIBase> _openUIs = new Dictionary<string, UIBase>();

        // Canvas根节点
        private Canvas _rootCanvas;
        private const int _baseSortingOrder = 100;

        #region 单例初始化

        private void Awake()
        {
            if (_instance != null)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeLayers();
        }

        private void InitializeLayers()
        {
            // 创建层级结构
            GameObject canvasObj = new GameObject("UICanvas");
            _rootCanvas = canvasObj.AddComponent<Canvas>();
            _rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _rootCanvas.sortingOrder = 0;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            foreach (UILayer layer in Enum.GetValues(typeof(UILayer)))
            {
                GameObject layerObj = new GameObject($"Layer_{layer}");
                layerObj.transform.SetParent(canvasObj.transform);

                RectTransform rect = layerObj.AddComponent<RectTransform>();
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.sizeDelta = Vector2.zero;
                rect.anchoredPosition = Vector2.zero;

                _layerRoots[layer] = layerObj.transform;
            }
        }

        #endregion

        #region 界面管理

        /// <summary>
        /// 打开指定界面
        /// </summary>
        /// <typeparam name="T">界面类型</typeparam>
        /// <param name="layer">层级（默认Normal）</param>
        /// <param name="data">传递给界面的数据</param>
        public void Open<T>(UILayer layer = UILayer.Normal, object data = null) where T : UIBase
        {
            string viewName = typeof(T).Name;

            // 检查是否允许重复实例
            if (_openUIs.ContainsKey(viewName))
            {
                var existingUI = _openUIs[viewName];
                if (existingUI != null && existingUI.gameObject.activeSelf)
                {
                    BringToFront(viewName);
                    return;
                }
            }

            // 实例化界面
            T ui = CreateUI<T>(viewName, layer);
            if (ui == null) return;

            // 压入栈
            if (layer == UILayer.Modal || layer == UILayer.Float)
            {
                _uiStack.Push(viewName);
            }

            _openUIs[viewName] = ui;
            ui.Show();

            Debug.Log($"[UIManager] Open: {viewName}, Layer: {layer}");
        }

        /// <summary>
        /// 关闭指定界面
        /// </summary>
        public void Close(string viewName)
        {
            if (!_openUIs.ContainsKey(viewName)) return;

            var ui = _openUIs[viewName];
            ui.Hide(() =>
            {
                _openUIs.Remove(viewName);
                Destroy(ui.gameObject);

                // 弹出栈
                if (_uiStack.Count > 0 && _uiStack.Peek() == viewName)
                {
                    _uiStack.Pop();
                }
            });
        }

        /// <summary>
        /// 关闭当前最顶层界面
        /// </summary>
        public void CloseTop()
        {
            if (_uiStack.Count > 0)
            {
                string topView = _uiStack.Pop();
                Close(topView);
            }
        }

        /// <summary>
        /// 关闭所有界面
        /// </summary>
        public void CloseAll()
        {
            foreach (var kvp in _openUIs)
            {
                kvp.Value.ForceClose();
                Destroy(kvp.Value.gameObject);
            }
            _openUIs.Clear();
            _uiStack.Clear();
        }

        /// <summary>
        /// 将界面置于最前
        /// </summary>
        public void BringToFront(string viewName)
        {
            if (!_openUIs.ContainsKey(viewName)) return;

            var ui = _openUIs[viewName];
            ui.transform.SetAsLastSibling();
        }

        /// <summary>
        /// 获取已打开的界面实例
        /// </summary>
        public T Get<T>() where T : UIBase
        {
            string viewName = typeof(T).Name;
            if (_openUIs.TryGetValue(viewName, out var ui))
            {
                return ui as T;
            }
            return null;
        }

        /// <summary>
        /// 判断界面是否已打开
        /// </summary>
        public bool IsOpen<T>() where T : UIBase
        {
            string viewName = typeof(T).Name;
            return _openUIs.ContainsKey(viewName) && _openUIs[viewName] != null && _openUIs[viewName].gameObject.activeSelf;
        }

        #endregion

        #region 实例化

        private T CreateUI<T>(string viewName, UILayer layer) where T : UIBase
        {
            // 优先从缓存加载，正式项目从AssetBundle/Addressables加载
            // 这里使用代码生成UI的简单方式
            GameObject prefab = Resources.Load<GameObject>($"Prefabs/UI/{viewName}");
            if (prefab == null)
            {
                // 如果没有预制件，创建一个默认的Canvas容器
                return CreateDefaultUI<T>(viewName, layer);
            }

            GameObject instance = Instantiate(prefab, _layerRoots[layer]);
            T component = instance.GetComponent<T>();
            if (component == null)
            {
                component = instance.AddComponent<T>();
            }
            return component;
        }

        private T CreateDefaultUI<T>(string viewName, UILayer layer) where T : UIBase
        {
            GameObject go = new GameObject(viewName);
            go.transform.SetParent(_layerRoots[layer]);

            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;
            rect.anchoredPosition = Vector2.zero;

            // 添加CanvasGroup用于动画
            go.AddComponent<CanvasGroup>();

            // 添加背景遮罩（仅Modal层）
            if (layer == UILayer.Modal)
            {
                AddModalBackground(go.transform);
            }

            T component = go.AddComponent<T>();
            return component;
        }

        private void AddModalBackground(Transform parent)
        {
            GameObject bg = new GameObject("ModalBg");
            bg.transform.SetParent(parent);

            RectTransform rect = bg.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;

            bg.AddComponent<CanvasGroup>().blocksRaycasts = true;

            // 深紫色半透明背景
            var image = bg.AddComponent<UnityEngine.UI.Image>();
            image.color = new Color(0.12f, 0.10f, 0.21f, 0.7f); // #1F1A35 with alpha
        }

        #endregion

        #region 资源条更新通知

        // 资源改变事件（用于通知UI刷新）
        public event Action<string, int> OnResourceChanged;

        /// <summary>
        /// 通知资源变化（由后端数据驱动层调用）
        /// </summary>
        public void NotifyResourceChange(string resourceType, int newValue)
        {
            OnResourceChanged?.Invoke(resourceType, newValue);
        }

        #endregion
    }
}