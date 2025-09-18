using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

namespace UI
{
    /// <summary>
    /// UI管理器 - 核心UI管理类
    /// 负责UI的加载、显示、隐藏、卸载等核心功能
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("UI Manager Settings")]
        [SerializeField] private Transform uiRoot;
        [SerializeField] private Canvas mainCanvas;
        [SerializeField] private int maxPoolSize = 10;
        [SerializeField] private bool enableUILogging = true;
        
        private static UIManager instance;
        public static UIManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindObjectOfType<UIManager>();
                    if (instance == null)
                    {
                        GameObject go = new GameObject("UIManager");
                        instance = go.AddComponent<UIManager>();
                        DontDestroyOnLoad(go);
                    }
                }
                return instance;
            }
        }
        
        // UI缓存字典
        private Dictionary<string, UIBase> uiCache = new Dictionary<string, UIBase>();
        private Dictionary<string, GameObject> uiPrefabCache = new Dictionary<string, GameObject>();
        private Dictionary<string, Queue<UIBase>> uiPools = new Dictionary<string, Queue<UIBase>>();
        
        // UI栈管理
        private Stack<UIBase> uiStack = new Stack<UIBase>();
        private List<UIBase> activeUIs = new List<UIBase>();
        
        // 事件系统
        public event Action<string> OnUILoaded;
        public event Action<string> OnUIUnloaded;
        public event Action<string> OnUIShown;
        public event Action<string> OnUIHidden;
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
                Initialize();
            }
            else if (instance != this)
            {
                Destroy(gameObject);
            }
        }
        
        private void Initialize()
        {
            InitializeUIRoot();
            InitializeMainCanvas();
            
            if (enableUILogging)
            {
                Debug.Log("[UIManager] Initialized successfully");
            }
        }
        
        private void InitializeUIRoot()
        {
            if (uiRoot == null)
            {
                GameObject root = new GameObject("UI Root");
                root.transform.SetParent(transform);
                uiRoot = root.transform;
            }
        }
        
        private void InitializeMainCanvas()
        {
            if (mainCanvas == null)
            {
                GameObject canvasObj = new GameObject("Main Canvas");
                canvasObj.transform.SetParent(uiRoot);
                mainCanvas = canvasObj.AddComponent<Canvas>();
                mainCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                mainCanvas.sortingOrder = 0;
                
                CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
                scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                scaler.matchWidthOrHeight = 0.5f;
                
                canvasObj.AddComponent<GraphicRaycaster>();
            }
        }
        
        #endregion
        
        #region UI Loading Methods
        
        /// <summary>
        /// 加载UI（从Resources文件夹）
        /// </summary>
        public T LoadUI<T>(string uiPath, bool showImmediately = false) where T : UIBase
        {
            string uiName = typeof(T).Name;
            
            // 检查缓存
            if (uiCache.ContainsKey(uiName))
            {
                T cachedUI = uiCache[uiName] as T;
                if (showImmediately) cachedUI.Show();
                return cachedUI;
            }
            
            // 从Resources加载
            GameObject prefab = Resources.Load<GameObject>(uiPath);
            if (prefab == null)
            {
                Debug.LogError($"[UIManager] Failed to load UI prefab from path: {uiPath}");
                return null;
            }
            
            return CreateUI<T>(prefab, uiName, showImmediately);
        }
        
        /// <summary>
        /// 加载UI（从预制体）
        /// </summary>
        public T LoadUI<T>(GameObject prefab, bool showImmediately = false) where T : UIBase
        {
            string uiName = typeof(T).Name;
            
            // 检查缓存
            if (uiCache.ContainsKey(uiName))
            {
                T cachedUI = uiCache[uiName] as T;
                if (showImmediately) cachedUI.Show();
                return cachedUI;
            }
            
            return CreateUI<T>(prefab, uiName, showImmediately);
        }
        
        /// <summary>
        /// 异步加载UI
        /// </summary>
        public IEnumerator LoadUIAsync<T>(string uiPath, Action<T> onComplete = null, bool showImmediately = false) where T : UIBase
        {
            string uiName = typeof(T).Name;
            
            // 检查缓存
            if (uiCache.ContainsKey(uiName))
            {
                T cachedUI = uiCache[uiName] as T;
                if (showImmediately) cachedUI.Show();
                onComplete?.Invoke(cachedUI);
                yield break;
            }
            
            // 异步加载
            ResourceRequest request = Resources.LoadAsync<GameObject>(uiPath);
            yield return request;
            
            if (request.asset == null)
            {
                Debug.LogError($"[UIManager] Failed to load UI prefab from path: {uiPath}");
                onComplete?.Invoke(null);
                yield break;
            }
            
            GameObject prefab = request.asset as GameObject;
            T ui = CreateUI<T>(prefab, uiName, showImmediately);
            onComplete?.Invoke(ui);
        }
        
        private T CreateUI<T>(GameObject prefab, string uiName, bool showImmediately) where T : UIBase
        {
            GameObject uiObject = Instantiate(prefab, uiRoot);
            T uiComponent = uiObject.GetComponent<T>();
            
            if (uiComponent == null)
            {
                Debug.LogError($"[UIManager] UI component {typeof(T).Name} not found on prefab");
                Destroy(uiObject);
                return null;
            }
            
            // 缓存UI
            uiCache[uiName] = uiComponent;
            uiPrefabCache[uiName] = prefab;
            
            // 初始化
            uiComponent.Initialize();
            
            if (showImmediately)
            {
                uiComponent.Show();
                activeUIs.Add(uiComponent);
                uiStack.Push(uiComponent);
            }
            else
            {
                uiComponent.HideImmediate();
            }
            
            OnUILoaded?.Invoke(uiName);
            
            if (enableUILogging)
            {
                Debug.Log($"[UIManager] UI {uiName} loaded successfully");
            }
            
            return uiComponent;
        }
        
        #endregion
        
        #region UI Pool Methods
        
        /// <summary>
        /// 从对象池获取UI
        /// </summary>
        public T GetUIFromPool<T>(string uiPath) where T : UIBase
        {
            string uiName = typeof(T).Name;
            
            // 检查对象池
            if (uiPools.ContainsKey(uiName) && uiPools[uiName].Count > 0)
            {
                T pooledUI = uiPools[uiName].Dequeue() as T;
                pooledUI.gameObject.SetActive(true);
                return pooledUI;
            }
            
            // 创建新的UI
            return LoadUI<T>(uiPath, false);
        }
        
        /// <summary>
        /// 将UI放回对象池
        /// </summary>
        public void ReturnUIToPool<T>(T ui) where T : UIBase
        {
            string uiName = typeof(T).Name;
            
            if (!uiPools.ContainsKey(uiName))
            {
                uiPools[uiName] = new Queue<UIBase>();
            }
            
            if (uiPools[uiName].Count < maxPoolSize)
            {
                ui.HideImmediate();
                uiPools[uiName].Enqueue(ui);
            }
            else
            {
                Destroy(ui.gameObject);
            }
        }
        
        #endregion
        
        #region UI Show/Hide Methods
        
        /// <summary>
        /// 显示UI
        /// </summary>
        public void ShowUI<T>() where T : UIBase
        {
            string uiName = typeof(T).Name;
            
            if (uiCache.ContainsKey(uiName))
            {
                UIBase ui = uiCache[uiName];
                ui.Show();
                activeUIs.Add(ui);
                uiStack.Push(ui);
                OnUIShown?.Invoke(uiName);
                
                if (enableUILogging)
                {
                    Debug.Log($"[UIManager] UI {uiName} shown");
                }
            }
            else
            {
                Debug.LogWarning($"[UIManager] UI {uiName} not loaded. Use LoadUI first.");
            }
        }
        
        /// <summary>
        /// 隐藏UI
        /// </summary>
        public void HideUI<T>() where T : UIBase
        {
            string uiName = typeof(T).Name;
            
            if (uiCache.ContainsKey(uiName))
            {
                UIBase ui = uiCache[uiName];
                ui.Hide();
                activeUIs.Remove(ui);
                
                // 从栈中移除
                if (uiStack.Count > 0 && uiStack.Peek() == ui)
                {
                    uiStack.Pop();
                }
                
                OnUIHidden?.Invoke(uiName);
                
                if (enableUILogging)
                {
                    Debug.Log($"[UIManager] UI {uiName} hidden");
                }
            }
        }
        
        /// <summary>
        /// 隐藏所有UI
        /// </summary>
        public void HideAllUI()
        {
            foreach (var ui in activeUIs.ToArray())
            {
                ui.Hide();
            }
            activeUIs.Clear();
            uiStack.Clear();
            
            if (enableUILogging)
            {
                Debug.Log("[UIManager] All UIs hidden");
            }
        }
        
        /// <summary>
        /// 隐藏最顶层的UI
        /// </summary>
        public void HideTopUI()
        {
            if (uiStack.Count > 0)
            {
                UIBase topUI = uiStack.Pop();
                topUI.Hide();
                activeUIs.Remove(topUI);
                OnUIHidden?.Invoke(topUI.GetType().Name);
                
                if (enableUILogging)
                {
                    Debug.Log($"[UIManager] Top UI {topUI.GetType().Name} hidden");
                }
            }
        }
        
        #endregion
        
        #region UI Unload Methods
        
        /// <summary>
        /// 卸载UI
        /// </summary>
        public void UnloadUI<T>() where T : UIBase
        {
            string uiName = typeof(T).Name;
            
            if (uiCache.ContainsKey(uiName))
            {
                UIBase ui = uiCache[uiName];
                
                // 从活动列表中移除
                activeUIs.Remove(ui);
                
                // 从栈中移除
                if (uiStack.Count > 0 && uiStack.Peek() == ui)
                {
                    uiStack.Pop();
                }
                
                // 销毁UI
                Destroy(ui.gameObject);
                uiCache.Remove(uiName);
                uiPrefabCache.Remove(uiName);
                
                OnUIUnloaded?.Invoke(uiName);
                
                if (enableUILogging)
                {
                    Debug.Log($"[UIManager] UI {uiName} unloaded");
                }
            }
        }
        
        /// <summary>
        /// 卸载所有UI
        /// </summary>
        public void UnloadAllUI()
        {
            foreach (var kvp in uiCache)
            {
                if (kvp.Value != null)
                {
                    Destroy(kvp.Value.gameObject);
                }
            }
            
            uiCache.Clear();
            uiPrefabCache.Clear();
            activeUIs.Clear();
            uiStack.Clear();
            
            if (enableUILogging)
            {
                Debug.Log("[UIManager] All UIs unloaded");
            }
        }
        
        #endregion
        
        #region Utility Methods
        
        /// <summary>
        /// 获取UI实例
        /// </summary>
        public T GetUI<T>() where T : UIBase
        {
            string uiName = typeof(T).Name;
            
            if (uiCache.ContainsKey(uiName))
            {
                return uiCache[uiName] as T;
            }
            
            return null;
        }
        
        /// <summary>
        /// 检查UI是否已加载
        /// </summary>
        public bool IsUILoaded<T>() where T : UIBase
        {
            string uiName = typeof(T).Name;
            return uiCache.ContainsKey(uiName);
        }
        
        /// <summary>
        /// 检查UI是否可见
        /// </summary>
        public bool IsUIVisible<T>() where T : UIBase
        {
            T ui = GetUI<T>();
            return ui != null && ui.IsVisible;
        }
        
        /// <summary>
        /// 获取当前活动的UI数量
        /// </summary>
        public int GetActiveUICount()
        {
            return activeUIs.Count;
        }
        
        /// <summary>
        /// 获取UI栈深度
        /// </summary>
        public int GetUIStackDepth()
        {
            return uiStack.Count;
        }
        
        /// <summary>
        /// 获取UI缓存数量
        /// </summary>
        public int GetUICacheCount()
        {
            return uiCache.Count;
        }
        
        /// <summary>
        /// 清理UI缓存
        /// </summary>
        public void ClearUICache()
        {
            uiCache.Clear();
            uiPrefabCache.Clear();
            
            if (enableUILogging)
            {
                Debug.Log("[UIManager] UI cache cleared");
            }
        }
        
        #endregion
        
        private void OnDestroy()
        {
            if (instance == this)
            {
                UnloadAllUI();
            }
        }
    }
}
