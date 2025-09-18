using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    /// <summary>
    /// UI基类，所有UI必须继承此类
    /// 提供基础的显示/隐藏、动画、生命周期管理功能
    /// </summary>
    public abstract class UIBase : MonoBehaviour
    {
        [Header("UI Base Settings")]
        [SerializeField] protected Canvas canvas;
        [SerializeField] protected CanvasGroup canvasGroup;
        [SerializeField] protected RectTransform rectTransform;
        
        [Header("Animation Settings")]
        [SerializeField] protected float showAnimationDuration = 0.3f;
        [SerializeField] protected float hideAnimationDuration = 0.2f;
        [SerializeField] protected AnimationCurve showCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        [SerializeField] protected AnimationCurve hideCurve = AnimationCurve.EaseInOut(0, 1, 1, 0);
        
        [Header("UI Info")]
        [SerializeField] protected string uiName;
        [SerializeField] protected int uiPriority = 0;
        
        protected bool isInitialized = false;
        protected bool isVisible = false;
        protected Coroutine animationCoroutine;
        
        // 公共属性
        public bool IsVisible => isVisible;
        public bool IsInitialized => isInitialized;
        public string UIName => string.IsNullOrEmpty(uiName) ? GetType().Name : uiName;
        public int UIPriority => uiPriority;
        
        #region Unity Lifecycle
        
        protected virtual void Awake()
        {
            InitializeComponents();
        }
        
        protected virtual void Start()
        {
            Initialize();
        }
        
        protected virtual void OnDestroy()
        {
            if (animationCoroutine != null)
                StopCoroutine(animationCoroutine);
                
            OnUIDestroy();
        }
        
        #endregion
        
        #region Initialization
        
        /// <summary>
        /// 初始化组件引用
        /// </summary>
        protected virtual void InitializeComponents()
        {
            if (canvas == null) canvas = GetComponent<Canvas>();
            if (canvasGroup == null) canvasGroup = GetComponent<CanvasGroup>();
            if (rectTransform == null) rectTransform = GetComponent<RectTransform>();
            
            // 自动设置UI名称
            if (string.IsNullOrEmpty(uiName))
            {
                uiName = GetType().Name;
            }
        }
        
        /// <summary>
        /// 初始化UI
        /// </summary>
        public virtual void Initialize()
        {
            if (isInitialized) return;
            
            OnInitialize();
            isInitialized = true;
        }
        
        #endregion
        
        #region Show/Hide Methods
        
        /// <summary>
        /// 显示UI（带动画）
        /// </summary>
        public virtual void Show()
        {
            if (!isInitialized) Initialize();
            
            gameObject.SetActive(true);
            OnShow();
            
            if (animationCoroutine != null)
                StopCoroutine(animationCoroutine);
                
            animationCoroutine = StartCoroutine(ShowAnimation());
        }
        
        /// <summary>
        /// 隐藏UI（带动画）
        /// </summary>
        public virtual void Hide()
        {
            if (animationCoroutine != null)
                StopCoroutine(animationCoroutine);
                
            animationCoroutine = StartCoroutine(HideAnimation());
        }
        
        /// <summary>
        /// 立即显示UI（无动画）
        /// </summary>
        public virtual void ShowImmediate()
        {
            if (!isInitialized) Initialize();
            
            gameObject.SetActive(true);
            canvasGroup.alpha = 1f;
            isVisible = true;
            OnShow();
        }
        
        /// <summary>
        /// 立即隐藏UI（无动画）
        /// </summary>
        public virtual void HideImmediate()
        {
            gameObject.SetActive(false);
            canvasGroup.alpha = 0f;
            isVisible = false;
            OnHide();
        }
        
        #endregion
        
        #region Animation Methods
        
        /// <summary>
        /// 显示动画协程
        /// </summary>
        protected virtual IEnumerator ShowAnimation()
        {
            canvasGroup.alpha = 0f;
            isVisible = true;
            
            float elapsedTime = 0f;
            while (elapsedTime < showAnimationDuration)
            {
                elapsedTime += Time.deltaTime;
                float progress = elapsedTime / showAnimationDuration;
                canvasGroup.alpha = showCurve.Evaluate(progress);
                yield return null;
            }
            
            canvasGroup.alpha = 1f;
            animationCoroutine = null;
        }
        
        /// <summary>
        /// 隐藏动画协程
        /// </summary>
        protected virtual IEnumerator HideAnimation()
        {
            float elapsedTime = 0f;
            while (elapsedTime < hideAnimationDuration)
            {
                elapsedTime += Time.deltaTime;
                float progress = elapsedTime / hideAnimationDuration;
                canvasGroup.alpha = hideCurve.Evaluate(progress);
                yield return null;
            }
            
            canvasGroup.alpha = 0f;
            isVisible = false;
            gameObject.SetActive(false);
            OnHide();
            animationCoroutine = null;
        }
        
        #endregion
        
        #region Virtual Methods (Override in derived classes)
        
        /// <summary>
        /// UI初始化时调用（子类重写）
        /// </summary>
        protected virtual void OnInitialize() { }
        
        /// <summary>
        /// UI显示时调用（子类重写）
        /// </summary>
        protected virtual void OnShow() { }
        
        /// <summary>
        /// UI隐藏时调用（子类重写）
        /// </summary>
        protected virtual void OnHide() { }
        
        /// <summary>
        /// UI销毁时调用（子类重写）
        /// </summary>
        protected virtual void OnUIDestroy() { }
        
        #endregion
        
        #region Utility Methods
        
        /// <summary>
        /// 设置UI优先级
        /// </summary>
        public virtual void SetUIPriority(int priority)
        {
            uiPriority = priority;
            if (canvas != null)
            {
                canvas.sortingOrder = priority;
            }
        }
        
        /// <summary>
        /// 设置UI名称
        /// </summary>
        public virtual void SetUIName(string name)
        {
            uiName = name;
        }
        
        /// <summary>
        /// 检查UI是否正在播放动画
        /// </summary>
        public bool IsAnimating()
        {
            return animationCoroutine != null;
        }
        
        #endregion
    }
}
