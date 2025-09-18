using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    /// <summary>
    /// UI框架配置文件
    /// 用于统一管理框架的各种设置和参数
    /// </summary>
    [CreateAssetMenu(fileName = "UIFrameworkConfig", menuName = "UI Framework/Config")]
    public class UIFrameworkConfig : ScriptableObject
    {
        [Header("UI Manager Settings")]
        [Tooltip("最大对象池大小")]
        public int maxPoolSize = 10;
        
        [Tooltip("是否启用UI日志")]
        public bool enableUILogging = true;
        
        [Tooltip("UI根节点名称")]
        public string uiRootName = "UI Root";
        
        [Tooltip("主画布名称")]
        public string mainCanvasName = "Main Canvas";
        
        [Header("Canvas Settings")]
        [Tooltip("参考分辨率")]
        public Vector2 referenceResolution = new Vector2(1920, 1080);
        
        [Tooltip("屏幕匹配模式")]
        public CanvasScaler.ScreenMatchMode screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        
        [Tooltip("宽高匹配比例")]
        [Range(0f, 1f)]
        public float matchWidthOrHeight = 0.5f;
        
        [Header("UILoader Settings")]
        [Tooltip("最大预加载数量")]
        public int maxPreloadCount = 5;
        
        [Tooltip("预加载延迟时间")]
        public float preloadDelay = 0.1f;
        
        [Tooltip("是否启用加载日志")]
        public bool enableLoadingLogging = true;
        
        [Header("Event System Settings")]
        [Tooltip("是否启用事件日志")]
        public bool enableEventLogging = true;
        
        [Tooltip("最大事件监听器数量")]
        public int maxEventListeners = 1000;
        
        [Header("Animation Settings")]
        [Tooltip("默认显示动画时长")]
        public float defaultShowDuration = 0.3f;
        
        [Tooltip("默认隐藏动画时长")]
        public float defaultHideDuration = 0.2f;
        
        [Tooltip("默认显示动画曲线")]
        public AnimationCurve defaultShowCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        
        [Tooltip("默认隐藏动画曲线")]
        public AnimationCurve defaultHideCurve = AnimationCurve.EaseInOut(0, 1, 1, 0);
        
        [Header("Performance Settings")]
        [Tooltip("是否启用UI缓存")]
        public bool enableUICache = true;
        
        [Tooltip("UI缓存最大数量")]
        public int maxUICacheCount = 50;
        
        [Tooltip("是否启用自动清理")]
        public bool enableAutoCleanup = true;
        
        [Tooltip("自动清理间隔时间（秒）")]
        public float autoCleanupInterval = 60f;
        
        [Header("Debug Settings")]
        [Tooltip("是否显示调试信息")]
        public bool showDebugInfo = false;
        
        [Tooltip("是否启用性能监控")]
        public bool enablePerformanceMonitoring = false;
        
        [Tooltip("性能监控采样间隔")]
        public float performanceSamplingInterval = 1f;
        
        /// <summary>
        /// 获取默认配置
        /// </summary>
        public static UIFrameworkConfig GetDefaultConfig()
        {
            UIFrameworkConfig config = CreateInstance<UIFrameworkConfig>();
            return config;
        }
        
        /// <summary>
        /// 验证配置有效性
        /// </summary>
        public bool ValidateConfig()
        {
            if (maxPoolSize <= 0)
            {
                Debug.LogError("[UIFrameworkConfig] maxPoolSize must be greater than 0");
                return false;
            }
            
            if (maxPreloadCount <= 0)
            {
                Debug.LogError("[UIFrameworkConfig] maxPreloadCount must be greater than 0");
                return false;
            }
            
            if (preloadDelay < 0)
            {
                Debug.LogError("[UIFrameworkConfig] preloadDelay must be greater than or equal to 0");
                return false;
            }
            
            if (maxEventListeners <= 0)
            {
                Debug.LogError("[UIFrameworkConfig] maxEventListeners must be greater than 0");
                return false;
            }
            
            if (defaultShowDuration < 0)
            {
                Debug.LogError("[UIFrameworkConfig] defaultShowDuration must be greater than or equal to 0");
                return false;
            }
            
            if (defaultHideDuration < 0)
            {
                Debug.LogError("[UIFrameworkConfig] defaultHideDuration must be greater than or equal to 0");
                return false;
            }
            
            if (maxUICacheCount <= 0)
            {
                Debug.LogError("[UIFrameworkConfig] maxUICacheCount must be greater than 0");
                return false;
            }
            
            if (autoCleanupInterval <= 0)
            {
                Debug.LogError("[UIFrameworkConfig] autoCleanupInterval must be greater than 0");
                return false;
            }
            
            if (performanceSamplingInterval <= 0)
            {
                Debug.LogError("[UIFrameworkConfig] performanceSamplingInterval must be greater than 0");
                return false;
            }
            
            return true;
        }
        
        /// <summary>
        /// 重置为默认值
        /// </summary>
        [ContextMenu("Reset to Default")]
        public void ResetToDefault()
        {
            maxPoolSize = 10;
            enableUILogging = true;
            uiRootName = "UI Root";
            mainCanvasName = "Main Canvas";
            referenceResolution = new Vector2(1920, 1080);
            screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            matchWidthOrHeight = 0.5f;
            maxPreloadCount = 5;
            preloadDelay = 0.1f;
            enableLoadingLogging = true;
            enableEventLogging = true;
            maxEventListeners = 1000;
            defaultShowDuration = 0.3f;
            defaultHideDuration = 0.2f;
            defaultShowCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
            defaultHideCurve = AnimationCurve.EaseInOut(0, 1, 1, 0);
            enableUICache = true;
            maxUICacheCount = 50;
            enableAutoCleanup = true;
            autoCleanupInterval = 60f;
            showDebugInfo = false;
            enablePerformanceMonitoring = false;
            performanceSamplingInterval = 1f;
        }
    }
}
