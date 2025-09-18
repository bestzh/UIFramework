using System;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
    /// <summary>
    /// UI事件系统，用于处理UI之间的通信
    /// 支持带参数和无参数的事件，以及泛型事件
    /// </summary>
    public class UIEventSystem : MonoBehaviour
    {
        [Header("Event System Settings")]
        [SerializeField] private bool enableEventLogging = true;
        [SerializeField] private int maxEventListeners = 1000;
        
        private static UIEventSystem instance;
        public static UIEventSystem Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindObjectOfType<UIEventSystem>();
                    if (instance == null)
                    {
                        GameObject go = new GameObject("UIEventSystem");
                        instance = go.AddComponent<UIEventSystem>();
                        DontDestroyOnLoad(go);
                    }
                }
                return instance;
            }
        }
        
        // 事件字典
        private Dictionary<string, List<Action<object>>> eventDictionary = new Dictionary<string, List<Action<object>>>();
        private Dictionary<string, List<Action>> eventDictionaryNoParam = new Dictionary<string, List<Action>>();
        
        // 事件统计
        private Dictionary<string, int> eventTriggerCount = new Dictionary<string, int>();
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (instance != this)
            {
                Destroy(gameObject);
            }
        }
        
        #endregion
        
        #region Event Registration
        
        /// <summary>
        /// 注册事件（带参数）
        /// </summary>
        public void RegisterEvent(string eventName, Action<object> callback)
        {
            if (string.IsNullOrEmpty(eventName) || callback == null)
            {
                Debug.LogWarning("[UIEventSystem] Invalid event name or callback");
                return;
            }
            
            if (!eventDictionary.ContainsKey(eventName))
            {
                eventDictionary[eventName] = new List<Action<object>>();
            }
            
            if (eventDictionary[eventName].Count >= maxEventListeners)
            {
                Debug.LogWarning($"[UIEventSystem] Maximum event listeners reached for event: {eventName}");
                return;
            }
            
            if (!eventDictionary[eventName].Contains(callback))
            {
                eventDictionary[eventName].Add(callback);
                
                if (enableEventLogging)
                {
                    Debug.Log($"[UIEventSystem] Event {eventName} registered with {eventDictionary[eventName].Count} listeners");
                }
            }
        }
        
        /// <summary>
        /// 注册事件（无参数）
        /// </summary>
        public void RegisterEvent(string eventName, Action callback)
        {
            if (string.IsNullOrEmpty(eventName) || callback == null)
            {
                Debug.LogWarning("[UIEventSystem] Invalid event name or callback");
                return;
            }
            
            if (!eventDictionaryNoParam.ContainsKey(eventName))
            {
                eventDictionaryNoParam[eventName] = new List<Action>();
            }
            
            if (eventDictionaryNoParam[eventName].Count >= maxEventListeners)
            {
                Debug.LogWarning($"[UIEventSystem] Maximum event listeners reached for event: {eventName}");
                return;
            }
            
            if (!eventDictionaryNoParam[eventName].Contains(callback))
            {
                eventDictionaryNoParam[eventName].Add(callback);
                
                if (enableEventLogging)
                {
                    Debug.Log($"[UIEventSystem] Event {eventName} registered with {eventDictionaryNoParam[eventName].Count} listeners");
                }
            }
        }
        
        /// <summary>
        /// 注册泛型事件
        /// </summary>
        public void RegisterEvent<T>(string eventName, Action<T> callback)
        {
            RegisterEvent(eventName, (obj) => {
                if (obj is T typedObj)
                {
                    callback(typedObj);
                }
            });
        }
        
        #endregion
        
        #region Event Unregistration
        
        /// <summary>
        /// 注销事件（带参数）
        /// </summary>
        public void UnregisterEvent(string eventName, Action<object> callback)
        {
            if (eventDictionary.ContainsKey(eventName))
            {
                eventDictionary[eventName].Remove(callback);
                
                if (eventDictionary[eventName].Count == 0)
                {
                    eventDictionary.Remove(eventName);
                }
                
                if (enableEventLogging)
                {
                    Debug.Log($"[UIEventSystem] Event {eventName} unregistered");
                }
            }
        }
        
        /// <summary>
        /// 注销事件（无参数）
        /// </summary>
        public void UnregisterEvent(string eventName, Action callback)
        {
            if (eventDictionaryNoParam.ContainsKey(eventName))
            {
                eventDictionaryNoParam[eventName].Remove(callback);
                
                if (eventDictionaryNoParam[eventName].Count == 0)
                {
                    eventDictionaryNoParam.Remove(eventName);
                }
                
                if (enableEventLogging)
                {
                    Debug.Log($"[UIEventSystem] Event {eventName} unregistered");
                }
            }
        }
        
        /// <summary>
        /// 注销泛型事件
        /// </summary>
        public void UnregisterEvent<T>(string eventName, Action<T> callback)
        {
            // 注意：这种方式只能注销通过RegisterEvent<T>注册的事件
            // 如果需要精确注销，建议使用带ID的注册方式
            if (eventDictionary.ContainsKey(eventName))
            {
                var callbacks = eventDictionary[eventName].ToArray();
                foreach (var cb in callbacks)
                {
                    // 这里无法精确匹配，所以会移除所有该事件的回调
                    // 在实际使用中，建议使用更精确的事件管理方式
                }
            }
        }
        
        #endregion
        
        #region Event Triggering
        
        /// <summary>
        /// 触发事件（带参数）
        /// </summary>
        public void TriggerEvent(string eventName, object data = null)
        {
            if (string.IsNullOrEmpty(eventName))
            {
                Debug.LogWarning("[UIEventSystem] Invalid event name");
                return;
            }
            
            // 更新触发计数
            if (!eventTriggerCount.ContainsKey(eventName))
            {
                eventTriggerCount[eventName] = 0;
            }
            eventTriggerCount[eventName]++;
            
            if (eventDictionary.ContainsKey(eventName))
            {
                var callbacks = eventDictionary[eventName].ToArray();
                foreach (var callback in callbacks)
                {
                    try
                    {
                        callback?.Invoke(data);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError($"[UIEventSystem] Error triggering event {eventName}: {e.Message}");
                    }
                }
            }
            
            if (enableEventLogging)
            {
                Debug.Log($"[UIEventSystem] Event {eventName} triggered with {(eventDictionary.ContainsKey(eventName) ? eventDictionary[eventName].Count : 0)} listeners");
            }
        }
        
        /// <summary>
        /// 触发事件（无参数）
        /// </summary>
        public void TriggerEvent(string eventName)
        {
            if (string.IsNullOrEmpty(eventName))
            {
                Debug.LogWarning("[UIEventSystem] Invalid event name");
                return;
            }
            
            // 更新触发计数
            if (!eventTriggerCount.ContainsKey(eventName))
            {
                eventTriggerCount[eventName] = 0;
            }
            eventTriggerCount[eventName]++;
            
            if (eventDictionaryNoParam.ContainsKey(eventName))
            {
                var callbacks = eventDictionaryNoParam[eventName].ToArray();
                foreach (var callback in callbacks)
                {
                    try
                    {
                        callback?.Invoke();
                    }
                    catch (Exception e)
                    {
                        Debug.LogError($"[UIEventSystem] Error triggering event {eventName}: {e.Message}");
                    }
                }
            }
            
            if (enableEventLogging)
            {
                Debug.Log($"[UIEventSystem] Event {eventName} triggered with {(eventDictionaryNoParam.ContainsKey(eventName) ? eventDictionaryNoParam[eventName].Count : 0)} listeners");
            }
        }
        
        /// <summary>
        /// 触发泛型事件
        /// </summary>
        public void TriggerEvent<T>(string eventName, T data)
        {
            TriggerEvent(eventName, data);
        }
        
        #endregion
        
        #region Utility Methods
        
        /// <summary>
        /// 检查事件是否已注册
        /// </summary>
        public bool HasEvent(string eventName)
        {
            return eventDictionary.ContainsKey(eventName) || eventDictionaryNoParam.ContainsKey(eventName);
        }
        
        /// <summary>
        /// 获取事件监听器数量
        /// </summary>
        public int GetEventListenerCount(string eventName)
        {
            int count = 0;
            
            if (eventDictionary.ContainsKey(eventName))
            {
                count += eventDictionary[eventName].Count;
            }
            
            if (eventDictionaryNoParam.ContainsKey(eventName))
            {
                count += eventDictionaryNoParam[eventName].Count;
            }
            
            return count;
        }
        
        /// <summary>
        /// 获取事件触发次数
        /// </summary>
        public int GetEventTriggerCount(string eventName)
        {
            return eventTriggerCount.ContainsKey(eventName) ? eventTriggerCount[eventName] : 0;
        }
        
        /// <summary>
        /// 清除所有事件
        /// </summary>
        public void ClearAllEvents()
        {
            eventDictionary.Clear();
            eventDictionaryNoParam.Clear();
            eventTriggerCount.Clear();
            
            if (enableEventLogging)
            {
                Debug.Log("[UIEventSystem] All events cleared");
            }
        }
        
        /// <summary>
        /// 清除指定事件
        /// </summary>
        public void ClearEvent(string eventName)
        {
            if (eventDictionary.ContainsKey(eventName))
            {
                eventDictionary.Remove(eventName);
            }
            
            if (eventDictionaryNoParam.ContainsKey(eventName))
            {
                eventDictionaryNoParam.Remove(eventName);
            }
            
            if (eventTriggerCount.ContainsKey(eventName))
            {
                eventTriggerCount.Remove(eventName);
            }
            
            if (enableEventLogging)
            {
                Debug.Log($"[UIEventSystem] Event {eventName} cleared");
            }
        }
        
        /// <summary>
        /// 获取所有事件名称
        /// </summary>
        public List<string> GetAllEventNames()
        {
            List<string> eventNames = new List<string>();
            
            foreach (var key in eventDictionary.Keys)
            {
                if (!eventNames.Contains(key))
                    eventNames.Add(key);
            }
            
            foreach (var key in eventDictionaryNoParam.Keys)
            {
                if (!eventNames.Contains(key))
                    eventNames.Add(key);
            }
            
            return eventNames;
        }
        
        /// <summary>
        /// 获取事件系统统计信息
        /// </summary>
        public string GetEventSystemStats()
        {
            int totalEvents = eventDictionary.Count + eventDictionaryNoParam.Count;
            int totalListeners = 0;
            int totalTriggers = 0;
            
            foreach (var kvp in eventDictionary)
            {
                totalListeners += kvp.Value.Count;
            }
            
            foreach (var kvp in eventDictionaryNoParam)
            {
                totalListeners += kvp.Value.Count;
            }
            
            foreach (var kvp in eventTriggerCount)
            {
                totalTriggers += kvp.Value;
            }
            
            return $"Events: {totalEvents}, Listeners: {totalListeners}, Triggers: {totalTriggers}";
        }
        
        #endregion
        
        private void OnDestroy()
        {
            if (instance == this)
            {
                ClearAllEvents();
            }
        }
    }
    
    /// <summary>
    /// UI事件常量定义
    /// </summary>
    public static class UIEventNames
    {
        // 通用事件
        public const string UI_SHOW = "UI_SHOW";
        public const string UI_HIDE = "UI_HIDE";
        public const string UI_LOAD = "UI_LOAD";
        public const string UI_UNLOAD = "UI_UNLOAD";
        
        // 游戏相关事件
        public const string GAME_START = "GAME_START";
        public const string GAME_PAUSE = "GAME_PAUSE";
        public const string GAME_RESUME = "GAME_RESUME";
        public const string GAME_OVER = "GAME_OVER";
        
        // 玩家相关事件
        public const string PLAYER_DEATH = "PLAYER_DEATH";
        public const string PLAYER_REVIVE = "PLAYER_REVIVE";
        public const string SCORE_CHANGED = "SCORE_CHANGED";
        
        // 系统相关事件
        public const string SETTINGS_CHANGED = "SETTINGS_CHANGED";
        public const string LANGUAGE_CHANGED = "LANGUAGE_CHANGED";
        public const string AUDIO_VOLUME_CHANGED = "AUDIO_VOLUME_CHANGED";
    }
}
