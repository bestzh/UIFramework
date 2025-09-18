using UnityEngine;
using UnityEngine.UI;
using UI;

namespace UI.Examples
{
    /// <summary>
    /// 游戏玩法UI示例
    /// 展示游戏中的UI逻辑和事件处理
    /// </summary>
    public class GameplayUI : UIBase
    {
        [Header("UI References")]
        [SerializeField] private Text scoreText;
        [SerializeField] private Text levelText;
        [SerializeField] private Slider healthSlider;
        [SerializeField] private Text healthText;
        [SerializeField] private Button pauseButton;
        [SerializeField] private Button menuButton;
        
        [Header("Game Data")]
        [SerializeField] private int currentScore = 0;
        [SerializeField] private int currentLevel = 1;
        [SerializeField] private float currentHealth = 100f;
        [SerializeField] private float maxHealth = 100f;
        
        protected override void OnInitialize()
        {
            // 初始化UI组件
            InitializeButtons();
            UpdateUI();
            
            Debug.Log("[GameplayUI] Initialized");
        }
        
        protected override void OnShow()
        {
            // 显示时的逻辑
            RegisterEvents();
            StartGame();
            
            Debug.Log("[GameplayUI] Shown");
        }
        
        protected override void OnHide()
        {
            // 隐藏时的逻辑
            UnregisterEvents();
            PauseGame();
            
            Debug.Log("[GameplayUI] Hidden");
        }
        
        private void InitializeButtons()
        {
            if (pauseButton != null)
            {
                pauseButton.onClick.AddListener(OnPauseButtonClicked);
            }
            
            if (menuButton != null)
            {
                menuButton.onClick.AddListener(OnMenuButtonClicked);
            }
        }
        
        private void RegisterEvents()
        {
            // 注册事件监听
            UIEventSystem.Instance.RegisterEvent(UIEventNames.SCORE_CHANGED, OnScoreChanged);
            UIEventSystem.Instance.RegisterEvent(UIEventNames.PLAYER_DEATH, OnPlayerDeath);
            UIEventSystem.Instance.RegisterEvent(UIEventNames.GAME_PAUSE, OnGamePause);
            UIEventSystem.Instance.RegisterEvent(UIEventNames.GAME_RESUME, OnGameResume);
        }
        
        private void UnregisterEvents()
        {
            // 注销事件监听
            UIEventSystem.Instance.UnregisterEvent(UIEventNames.SCORE_CHANGED, OnScoreChanged);
            UIEventSystem.Instance.UnregisterEvent(UIEventNames.PLAYER_DEATH, OnPlayerDeath);
            UIEventSystem.Instance.UnregisterEvent(UIEventNames.GAME_PAUSE, OnGamePause);
            UIEventSystem.Instance.UnregisterEvent(UIEventNames.GAME_RESUME, OnGameResume);
        }
        
        private void UpdateUI()
        {
            // 更新分数显示
            if (scoreText != null)
            {
                scoreText.text = $"Score: {currentScore}";
            }
            
            // 更新等级显示
            if (levelText != null)
            {
                levelText.text = $"Level: {currentLevel}";
            }
            
            // 更新血量显示
            if (healthSlider != null)
            {
                healthSlider.value = currentHealth / maxHealth;
            }
            
            if (healthText != null)
            {
                healthText.text = $"Health: {currentHealth:F0}/{maxHealth:F0}";
            }
        }
        
        #region Game Logic
        
        private void StartGame()
        {
            // 开始游戏逻辑
            Debug.Log("[GameplayUI] Game started");
            
            // 触发游戏开始事件
            UIEventSystem.Instance.TriggerEvent(UIEventNames.GAME_START);
        }
        
        private void PauseGame()
        {
            // 暂停游戏逻辑
            Debug.Log("[GameplayUI] Game paused");
            
            // 触发游戏暂停事件
            UIEventSystem.Instance.TriggerEvent(UIEventNames.GAME_PAUSE);
        }
        
        private void ResumeGame()
        {
            // 恢复游戏逻辑
            Debug.Log("[GameplayUI] Game resumed");
            
            // 触发游戏恢复事件
            UIEventSystem.Instance.TriggerEvent(UIEventNames.GAME_RESUME);
        }
        
        #endregion
        
        #region Button Events
        
        private void OnPauseButtonClicked()
        {
            Debug.Log("[GameplayUI] Pause button clicked");
        }
        
        private void OnMenuButtonClicked()
        {
            Debug.Log("[GameplayUI] Menu button clicked");
            
            // 显示确认对话框
            var dialog = UIManager.Instance.LoadUI<ConfirmDialogUI>("UI/ConfirmDialogUI", true);
            if (dialog != null)
            {
                dialog.SetContent("返回主菜单", "确定要返回主菜单吗？当前进度将丢失。", () => {
                    // 返回主菜单
                    UIManager.Instance.HideUI<GameplayUI>();
                    UIManager.Instance.ShowUI<MainMenuUI>();
                });
            }
        }
        
        #endregion
        
        #region Event Handlers
        
        private void OnScoreChanged()
        {
            Debug.Log("[GameplayUI] Score changed event received");
            UpdateUI();
        }
        
        private void OnPlayerDeath()
        {
            Debug.Log("[GameplayUI] Player death event received");
            
        }
        
        private void OnGamePause()
        {
            Debug.Log("[GameplayUI] Game pause event received");
            // 暂停游戏逻辑
        }
        
        private void OnGameResume()
        {
            Debug.Log("[GameplayUI] Game resume event received");
            // 恢复游戏逻辑
        }
        
        #endregion
        
        #region Public Methods
        
        /// <summary>
        /// 设置分数
        /// </summary>
        public void SetScore(int score)
        {
            currentScore = score;
            UpdateUI();
            
            // 触发分数变化事件
            UIEventSystem.Instance.TriggerEvent(UIEventNames.SCORE_CHANGED, score);
        }
        
        /// <summary>
        /// 增加分数
        /// </summary>
        public void AddScore(int points)
        {
            currentScore += points;
            UpdateUI();
            
            // 触发分数变化事件
            UIEventSystem.Instance.TriggerEvent(UIEventNames.SCORE_CHANGED, currentScore);
        }
        
        /// <summary>
        /// 设置等级
        /// </summary>
        public void SetLevel(int level)
        {
            currentLevel = level;
            UpdateUI();
        }
        
        /// <summary>
        /// 设置血量
        /// </summary>
        public void SetHealth(float health, float maxHealth)
        {
            currentHealth = health;
            this.maxHealth = maxHealth;
            UpdateUI();
        }
        
        /// <summary>
        /// 减少血量
        /// </summary>
        public void TakeDamage(float damage)
        {
            currentHealth -= damage;
            currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
            UpdateUI();
            
            if (currentHealth <= 0)
            {
                // 触发玩家死亡事件
                UIEventSystem.Instance.TriggerEvent(UIEventNames.PLAYER_DEATH);
            }
        }
        
        /// <summary>
        /// 恢复血量
        /// </summary>
        public void Heal(float amount)
        {
            currentHealth += amount;
            currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
            UpdateUI();
        }
        
        #endregion
    }
}
