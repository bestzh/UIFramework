using UnityEngine;
using UnityEngine.UI;
using UI;

namespace UI.Examples
{
    /// <summary>
    /// 确认对话框UI示例
    /// 展示如何创建可重用的对话框UI
    /// </summary>
    public class ConfirmDialogUI : UIBase
    {
        [Header("UI References")]
        [SerializeField] private Text titleText;
        [SerializeField] private Text contentText;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button cancelButton;
        [SerializeField] private Text confirmButtonText;
        [SerializeField] private Text cancelButtonText;
        
        [Header("Settings")]
        [SerializeField] private string defaultTitle = "确认";
        [SerializeField] private string defaultContent = "确定要执行此操作吗？";
        [SerializeField] private string defaultConfirmText = "确定";
        [SerializeField] private string defaultCancelText = "取消";
        
        // 回调函数
        private System.Action onConfirm;
        private System.Action onCancel;
        
        protected override void OnInitialize()
        {
            // 初始化UI组件
            InitializeButtons();
            SetDefaultContent();
            
            Debug.Log("[ConfirmDialogUI] Initialized");
        }
        
        protected override void OnShow()
        {
            // 显示时的逻辑
            RegisterEvents();
            
            Debug.Log("[ConfirmDialogUI] Shown");
        }
        
        protected override void OnHide()
        {
            // 隐藏时的逻辑
            UnregisterEvents();
            
            Debug.Log("[ConfirmDialogUI] Hidden");
        }
        
        private void InitializeButtons()
        {
            if (confirmButton != null)
            {
                confirmButton.onClick.AddListener(OnConfirmButtonClicked);
            }
            
            if (cancelButton != null)
            {
                cancelButton.onClick.AddListener(OnCancelButtonClicked);
            }
        }
        
        private void RegisterEvents()
        {
            // 注册事件监听
            UIEventSystem.Instance.RegisterEvent(UIEventNames.UI_HIDE, OnUIHide);
        }
        
        private void UnregisterEvents()
        {
            // 注销事件监听
            UIEventSystem.Instance.UnregisterEvent(UIEventNames.UI_HIDE, OnUIHide);
        }
        
        private void SetDefaultContent()
        {
            if (titleText != null)
            {
                titleText.text = defaultTitle;
            }
            
            if (contentText != null)
            {
                contentText.text = defaultContent;
            }
            
            if (confirmButtonText != null)
            {
                confirmButtonText.text = defaultConfirmText;
            }
            
            if (cancelButtonText != null)
            {
                cancelButtonText.text = defaultCancelText;
            }
        }
        
        #region Button Events
        
        private void OnConfirmButtonClicked()
        {
            Debug.Log("[ConfirmDialogUI] Confirm button clicked");
            
            // 执行确认回调
            onConfirm?.Invoke();
            
            // 隐藏对话框
            Hide();
        }
        
        private void OnCancelButtonClicked()
        {
            Debug.Log("[ConfirmDialogUI] Cancel button clicked");
            
            // 执行取消回调
            onCancel?.Invoke();
            
            // 隐藏对话框
            Hide();
        }
        
        #endregion
        
        #region Event Handlers
        
        private void OnUIHide()
        {
            Debug.Log("[ConfirmDialogUI] UI hide event received");
            // 可以在这里处理UI隐藏时的逻辑
        }
        
        #endregion
        
        #region Public Methods
        
        /// <summary>
        /// 设置对话框内容
        /// </summary>
        public void SetContent(string title, string content, System.Action onConfirm = null, System.Action onCancel = null)
        {
            SetTitle(title);
            SetContentText(content);
            SetOnConfirm(onConfirm);
            SetOnCancel(onCancel);
        }
        
        /// <summary>
        /// 设置标题
        /// </summary>
        public void SetTitle(string title)
        {
            if (titleText != null)
            {
                titleText.text = title;
            }
        }
        
        /// <summary>
        /// 设置内容文本
        /// </summary>
        public void SetContentText(string content)
        {
            if (contentText != null)
            {
                contentText.text = content;
            }
        }
        
        /// <summary>
        /// 设置确认按钮文本
        /// </summary>
        public void SetConfirmButtonText(string text)
        {
            if (confirmButtonText != null)
            {
                confirmButtonText.text = text;
            }
        }
        
        /// <summary>
        /// 设置取消按钮文本
        /// </summary>
        public void SetCancelButtonText(string text)
        {
            if (cancelButtonText != null)
            {
                cancelButtonText.text = text;
            }
        }
        
        /// <summary>
        /// 设置确认回调
        /// </summary>
        public void SetOnConfirm(System.Action callback)
        {
            onConfirm = callback;
        }
        
        /// <summary>
        /// 设置取消回调
        /// </summary>
        public void SetOnCancel(System.Action callback)
        {
            onCancel = callback;
        }
        
        /// <summary>
        /// 设置按钮状态
        /// </summary>
        public void SetButtonInteractable(bool confirmInteractable, bool cancelInteractable)
        {
            if (confirmButton != null)
            {
                confirmButton.interactable = confirmInteractable;
            }
            
            if (cancelButton != null)
            {
                cancelButton.interactable = cancelInteractable;
            }
        }
        
        /// <summary>
        /// 只显示确认按钮
        /// </summary>
        public void ShowConfirmOnly()
        {
            if (cancelButton != null)
            {
                cancelButton.gameObject.SetActive(false);
            }
        }
        
        /// <summary>
        /// 只显示取消按钮
        /// </summary>
        public void ShowCancelOnly()
        {
            if (confirmButton != null)
            {
                confirmButton.gameObject.SetActive(false);
            }
        }
        
        /// <summary>
        /// 显示所有按钮
        /// </summary>
        public void ShowAllButtons()
        {
            if (confirmButton != null)
            {
                confirmButton.gameObject.SetActive(true);
            }
            
            if (cancelButton != null)
            {
                cancelButton.gameObject.SetActive(true);
            }
        }
        
        #endregion
    }
}
