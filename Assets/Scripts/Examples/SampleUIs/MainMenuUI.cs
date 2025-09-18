using UnityEngine;
using UnityEngine.UI;
using UI;
using static UnityEditor.CameraEditor;

namespace UI.Examples
{
    /// <summary>
    /// 主菜单UI示例
    /// 展示如何继承UIBase并实现具体的UI逻辑
    /// </summary>
    public class MainMenuUI : UIBase
    {
        [Header("UI References")]
        [SerializeField] private Button startButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button exitButton;
        [SerializeField] private Text titleText;
        [SerializeField] private Text versionText;
        
        [Header("Settings")]
        [SerializeField] private string gameTitle = "My Game";
        [SerializeField] private string gameVersion = "1.0.0";
        
        protected override void OnInitialize()
        {
            // 初始化UI组件
            InitializeButtons();
            InitializeTexts();
            
            Debug.Log("[MainMenuUI] Initialized");
        }
        
        protected override void OnShow()
        {
            // 显示时的逻辑
            UpdateUI();
            RegisterEvents();
            
            Debug.Log("[MainMenuUI] Shown");
        }
        
        protected override void OnHide()
        {
            // 隐藏时的逻辑
            UnregisterEvents();
            
            Debug.Log("[MainMenuUI] Hidden");
        }
        
        private void InitializeButtons()
        {
            if (startButton != null)
            {
                startButton.onClick.AddListener(OnStartButtonClicked);
            }
            
            if (settingsButton != null)
            {
                settingsButton.onClick.AddListener(OnSettingsButtonClicked);
            }
            
            if (exitButton != null)
            {
                exitButton.onClick.AddListener(OnExitButtonClicked);
            }
        }
        
        private void InitializeTexts()
        {
            if (titleText != null)
            {
                titleText.text = gameTitle;
            }
            
            if (versionText != null)
            {
                versionText.text = $"Version: {gameVersion}";
            }
        }
        
        private void RegisterEvents()
        {
            // 注册事件监听
            UIEventSystem.Instance.RegisterEvent(UIEventNames.GAME_START, OnGameStart);
            UIEventSystem.Instance.RegisterEvent(UIEventNames.SETTINGS_CHANGED, OnSettingsChanged);
        }
        
        private void UnregisterEvents()
        {
            // 注销事件监听
            UIEventSystem.Instance.UnregisterEvent(UIEventNames.GAME_START, OnGameStart);
            UIEventSystem.Instance.UnregisterEvent(UIEventNames.SETTINGS_CHANGED, OnSettingsChanged);
        }
        
        private void UpdateUI()
        {
            // 更新UI显示
            if (titleText != null)
            {
                titleText.text = gameTitle;
            }
        }
        
        #region Button Events
        
        private void OnStartButtonClicked()
        {
            Debug.Log("[MainMenuUI] Start button clicked");
            
            // 触发游戏开始事件
            UIEventSystem.Instance.TriggerEvent(UIEventNames.GAME_START);
            
            // 加载游戏UI
            UIManager.Instance.LoadUI<GameplayUI>("UI/GameplayUI", true);
            
            // 隐藏主菜单
            Hide();
        }
        
        private void OnSettingsButtonClicked()
        {
            Debug.Log("[MainMenuUI] Settings button clicked");
        }
        
        private void OnExitButtonClicked()
        {
            Debug.Log("[MainMenuUI] Exit button clicked");
            
            // 显示确认对话框
            var dialog = UIManager.Instance.LoadUI<ConfirmDialogUI>("UI/ConfirmDialogUI", true);
            if (dialog != null)
            {
                dialog.SetContent("退出游戏", "确定要退出游戏吗？", () => {
                    Debug.Log("Game exited");
                    Application.Quit();
                });
            }
        }
        
        #endregion
        
        #region Event Handlers
        
        private void OnGameStart()
        {
            Debug.Log("[MainMenuUI] Game start event received");
        }
        
        private void OnSettingsChanged()
        {
            Debug.Log("[MainMenuUI] Settings changed event received");
            UpdateUI();
        }
        
        #endregion
        
        #region Public Methods
        
        /// <summary>
        /// 设置游戏标题
        /// </summary>
        public void SetGameTitle(string title)
        {
            gameTitle = title;
            if (titleText != null)
            {
                titleText.text = gameTitle;
            }
        }
        
        /// <summary>
        /// 设置游戏版本
        /// </summary>
        public void SetGameVersion(string version)
        {
            gameVersion = version;
            if (versionText != null)
            {
                versionText.text = $"Version: {gameVersion}";
            }
        }
        
        /// <summary>
        /// 设置按钮状态
        /// </summary>
        public void SetButtonInteractable(bool interactable)
        {
            if (startButton != null) startButton.interactable = interactable;
            if (settingsButton != null) settingsButton.interactable = interactable;
            if (exitButton != null) exitButton.interactable = interactable;
        }
        
        #endregion
    }
}
