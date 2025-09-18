using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UI;

namespace UI.Examples
{
    /// <summary>
    /// UI框架使用示例
    /// 展示如何使用UI框架的各种功能
    /// </summary>
    public class UIUsageExample : MonoBehaviour
    {
        [Header("Example Settings")]
        [SerializeField] private bool autoStartExample = true;
        [SerializeField] private float exampleDelay = 2f;
        
        private void Start()
        {
            if (autoStartExample)
            {
                StartCoroutine(RunExample());
            }
        }
        
        private IEnumerator RunExample()
        {
            Debug.Log("=== UI Framework Usage Example ===");
            
            // 等待一帧确保所有系统初始化完成
            yield return null;
            
            // 示例1：基本UI加载和显示
            yield return StartCoroutine(Example1_BasicUILoading());
            
            yield return new WaitForSeconds(exampleDelay);
            
            // 示例2：异步加载和进度回调
            yield return StartCoroutine(Example2_AsyncLoading());
            
            yield return new WaitForSeconds(exampleDelay);
            
            // 示例3：UI事件系统
            yield return StartCoroutine(Example3_EventSystem());
            
            yield return new WaitForSeconds(exampleDelay);
            
            // 示例4：预加载和对象池
            yield return StartCoroutine(Example4_PreloadingAndPooling());
            
            yield return new WaitForSeconds(exampleDelay);
            
            // 示例5：批量操作
            yield return StartCoroutine(Example5_BatchOperations());
            
            Debug.Log("=== UI Framework Example Complete ===");
        }
        
        #region Example 1: Basic UI Loading
        
        private IEnumerator Example1_BasicUILoading()
        {
            Debug.Log("Example 1: Basic UI Loading");
            
            // 1. 加载UI（立即显示）
            MainMenuUI mainMenu = UIManager.Instance.LoadUI<MainMenuUI>("UI/MainMenuUI", true);
            
            if (mainMenu != null)
            {
                Debug.Log("MainMenu loaded and shown successfully");
            }
            
            yield return new WaitForSeconds(1f);
            
            // 2. 隐藏UI
            UIManager.Instance.HideUI<MainMenuUI>();
            Debug.Log("MainMenu hidden");
            
            yield return new WaitForSeconds(0.5f);
            
            // 3. 再次显示UI
            UIManager.Instance.ShowUI<MainMenuUI>();
            Debug.Log("MainMenu shown again");
            
            yield return new WaitForSeconds(1f);
            
            // 4. 卸载UI
            UIManager.Instance.UnloadUI<MainMenuUI>();
            Debug.Log("MainMenu unloaded");
        }
        
        #endregion
        
        #region Example 2: Async Loading
        
        private IEnumerator Example2_AsyncLoading()
        {
            Debug.Log("Example 2: Async Loading with Progress");
            
            // 1. 带进度回调的异步加载
            yield return StartCoroutine(UILoader.Instance.LoadUIWithProgress<GameplayUI>(
                "UI/GameplayUI",
                (ui) => {
                    if (ui != null)
                    {
                        Debug.Log("GameplayUI loaded successfully");
                        ui.SetScore(1000);
                        ui.SetLevel(5);
                        ui.SetHealth(75f, 100f);
                    }
                },
                (progress) => {
                    Debug.Log($"Loading progress: {progress:P0}");
                }
            ));
            
            yield return new WaitForSeconds(1f);
            
            // 2. 延迟加载
            yield return StartCoroutine(UILoader.Instance.LoadUIWithDelay<ConfirmDialogUI>(
                "UI/ConfirmDialogUI",
                0.5f,
                (ui) => {
                    if (ui != null)
                    {
                        Debug.Log("ConfirmDialog loaded with delay");
                        ui.SetContent("测试", "这是一个延迟加载的对话框", () => {
                            Debug.Log("Confirmed!");
                            UIManager.Instance.HideUI<ConfirmDialogUI>();
                        });
                    }
                },
                true
            ));
            
            yield return new WaitForSeconds(2f);
            
            // 清理
            UIManager.Instance.UnloadUI<GameplayUI>();
            UIManager.Instance.UnloadUI<ConfirmDialogUI>();
        }
        
        #endregion
        
        #region Example 3: Event System
        
        private IEnumerator Example3_EventSystem()
        {
            Debug.Log("Example 3: Event System");
            
            // 1. 注册事件监听
            UIEventSystem.Instance.RegisterEvent(UIEventNames.GAME_START, OnGameStartEvent);
            UIEventSystem.Instance.RegisterEvent<int>(UIEventNames.SCORE_CHANGED, OnScoreChangedEvent);
            
            // 2. 加载游戏UI（会触发事件）
            yield return StartCoroutine(UIManager.Instance.LoadUIAsync<GameplayUI>("UI/GameplayUI", (ui) => {
                if (ui != null)
                {
                    ui.Show();
                    // 修改分数会触发事件
                    ui.AddScore(500);
                }
            }, true));
            
            yield return new WaitForSeconds(2f);
            
            // 3. 手动触发事件
            UIEventSystem.Instance.TriggerEvent(UIEventNames.GAME_PAUSE);
            UIEventSystem.Instance.TriggerEvent(UIEventNames.PLAYER_DEATH);
            
            yield return new WaitForSeconds(1f);
            
            // 4. 注销事件监听
            UIEventSystem.Instance.UnregisterEvent(UIEventNames.GAME_START, OnGameStartEvent);
            UIEventSystem.Instance.UnregisterEvent<int>(UIEventNames.SCORE_CHANGED, OnScoreChangedEvent);
            
            // 清理
            UIManager.Instance.UnloadUI<GameplayUI>();
        }
        
        private void OnGameStartEvent()
        {
            Debug.Log("Event received: Game Start");
        }
        
        private void OnScoreChangedEvent(int newScore)
        {
            Debug.Log($"Event received: Score changed to {newScore}");
        }
        
        #endregion
        
        #region Example 4: Preloading and Pooling
        
        private IEnumerator Example4_PreloadingAndPooling()
        {
            Debug.Log("Example 4: Preloading and Pooling");
            
            // 1. 预加载UI
            UILoader.Instance.PreloadUI<ConfirmDialogUI>("UI/ConfirmDialogUI", (success) => {
                Debug.Log($"Preload result: {success}");
            });
            
            yield return new WaitForSeconds(0.5f);
            
            // 2. 检查预加载状态
            bool isPreloaded = UILoader.Instance.IsUIPreloaded<ConfirmDialogUI>();
            Debug.Log($"Is ConfirmDialog preloaded: {isPreloaded}");
            
            // 3. 从对象池获取UI
            ConfirmDialogUI dialog1 = UIManager.Instance.GetUIFromPool<ConfirmDialogUI>("UI/ConfirmDialogUI");
            if (dialog1 != null)
            {
                dialog1.SetContent("对象池测试", "这是从对象池获取的UI");
                dialog1.Show();
                Debug.Log("Dialog1 shown from pool");
            }
            
            yield return new WaitForSeconds(1f);
            
            // 4. 将UI放回对象池
            UIManager.Instance.ReturnUIToPool(dialog1);
            Debug.Log("Dialog1 returned to pool");
            
            yield return new WaitForSeconds(0.5f);
            
            // 5. 再次从对象池获取（应该是同一个实例）
            ConfirmDialogUI dialog2 = UIManager.Instance.GetUIFromPool<ConfirmDialogUI>("UI/ConfirmDialogUI");
            if (dialog2 != null)
            {
                dialog2.SetContent("对象池测试2", "这是再次从对象池获取的UI");
                dialog2.Show();
                Debug.Log("Dialog2 shown from pool");
            }
            
            yield return new WaitForSeconds(1f);
            
            // 清理
            UIManager.Instance.ReturnUIToPool(dialog2);
        }
        
        #endregion
        
        #region Example 5: Batch Operations
        
        private IEnumerator Example5_BatchOperations()
        {
            Debug.Log("Example 5: Batch Operations");
            
            // 1. 批量预加载
            var preloadRequests = new List<PreloadRequest>
            {
                new PreloadRequest { uiPath = "UI/MainMenuUI", uiName = "MainMenuUI" },
                new PreloadRequest { uiPath = "UI/GameplayUI", uiName = "GameplayUI" },
                new PreloadRequest { uiPath = "UI/ConfirmDialogUI", uiName = "ConfirmDialogUI" }
            };
            
            UILoader.Instance.PreloadUIs(preloadRequests, () => {
                Debug.Log("All UIs preloaded successfully");
            });
            
            yield return new WaitForSeconds(1f);
            
            // 2. 批量加载
            var uiPaths = new List<string>
            {
                "UI/MainMenuUI",
                "UI/GameplayUI",
                "UI/ConfirmDialogUI"
            };
            
            yield return StartCoroutine(UILoader.Instance.LoadUIsBatch<UIBase>(uiPaths, (loadedUIs) => {
                Debug.Log($"Batch loaded {loadedUIs.Count} UIs");
                
                // 显示所有UI
                foreach (var ui in loadedUIs)
                {
                    ui.Show();
                }
            }, true));
            
            yield return new WaitForSeconds(2f);
            
            // 3. 隐藏所有UI
            UIManager.Instance.HideAllUI();
            Debug.Log("All UIs hidden");
            
            yield return new WaitForSeconds(1f);
            
            // 4. 卸载所有UI
            UIManager.Instance.UnloadAllUI();
            Debug.Log("All UIs unloaded");
        }
        
        #endregion
        
        #region Manual Control Methods
        
        [ContextMenu("Load Main Menu")]
        public void LoadMainMenu()
        {
            UIManager.Instance.LoadUI<MainMenuUI>("UI/MainMenuUI", true);
        }
        
        [ContextMenu("Load Gameplay UI")]
        public void LoadGameplayUI()
        {
            UIManager.Instance.LoadUI<GameplayUI>("UI/GameplayUI", true);
        }
        
        [ContextMenu("Show Confirm Dialog")]
        public void ShowConfirmDialog()
        {
            UIManager.Instance.LoadUI<ConfirmDialogUI>("UI/ConfirmDialogUI", true);
            var dialog = UIManager.Instance.GetUI<ConfirmDialogUI>();
            if (dialog != null)
            {
                dialog.SetContent("手动测试", "这是通过Context Menu显示的对话框");
            }
        }
        
        [ContextMenu("Hide All UI")]
        public void HideAllUI()
        {
            UIManager.Instance.HideAllUI();
        }
        
        [ContextMenu("Unload All UI")]
        public void UnloadAllUI()
        {
            UIManager.Instance.UnloadAllUI();
        }
        
        #endregion
    }
}
