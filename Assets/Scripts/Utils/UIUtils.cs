using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

namespace UI
{
    /// <summary>
    /// UI工具类
    /// 提供常用的UI操作和辅助方法
    /// </summary>
    public static class UIUtils
    {
        #region UI查找方法
        
        /// <summary>
        /// 根据名称查找UI组件
        /// </summary>
        public static T FindUIComponent<T>(Transform parent, string name) where T : Component
        {
            if (parent == null) return null;
            
            Transform child = parent.Find(name);
            if (child != null)
            {
                return child.GetComponent<T>();
            }
            
            // 递归查找
            for (int i = 0; i < parent.childCount; i++)
            {
                T result = FindUIComponent<T>(parent.GetChild(i), name);
                if (result != null) return result;
            }
            
            return null;
        }
        
        /// <summary>
        /// 根据标签查找UI组件
        /// </summary>
        public static List<T> FindUIComponentsByTag<T>(Transform parent, string tag) where T : Component
        {
            List<T> components = new List<T>();
            FindUIComponentsByTagRecursive(parent, tag, components);
            return components;
        }
        
        private static void FindUIComponentsByTagRecursive<T>(Transform parent, string tag, List<T> components) where T : Component
        {
            if (parent == null) return;
            
            if (parent.CompareTag(tag))
            {
                T component = parent.GetComponent<T>();
                if (component != null)
                {
                    components.Add(component);
                }
            }
            
            for (int i = 0; i < parent.childCount; i++)
            {
                FindUIComponentsByTagRecursive(parent.GetChild(i), tag, components);
            }
        }
        
        #endregion
        
        #region UI布局方法
        
        /// <summary>
        /// 设置UI的锚点位置
        /// </summary>
        public static void SetAnchoredPosition(RectTransform rectTransform, Vector2 position)
        {
            if (rectTransform != null)
            {
                rectTransform.anchoredPosition = position;
            }
        }
        
        /// <summary>
        /// 设置UI的大小
        /// </summary>
        public static void SetSize(RectTransform rectTransform, Vector2 size)
        {
            if (rectTransform != null)
            {
                rectTransform.sizeDelta = size;
            }
        }
        
        /// <summary>
        /// 设置UI的锚点
        /// </summary>
        public static void SetAnchor(RectTransform rectTransform, Vector2 min, Vector2 max)
        {
            if (rectTransform != null)
            {
                rectTransform.anchorMin = min;
                rectTransform.anchorMax = max;
            }
        }
        
        /// <summary>
        /// 居中显示UI
        /// </summary>
        public static void CenterUI(RectTransform rectTransform)
        {
            if (rectTransform != null)
            {
                rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                rectTransform.anchoredPosition = Vector2.zero;
            }
        }
        
        /// <summary>
        /// 设置UI全屏显示
        /// </summary>
        public static void SetFullScreen(RectTransform rectTransform)
        {
            if (rectTransform != null)
            {
                rectTransform.anchorMin = Vector2.zero;
                rectTransform.anchorMax = Vector2.one;
                rectTransform.offsetMin = Vector2.zero;
                rectTransform.offsetMax = Vector2.zero;
            }
        }
        
        #endregion
        
        #region UI动画方法
        
        /// <summary>
        /// 创建淡入动画
        /// </summary>
        public static System.Collections.IEnumerator FadeIn(CanvasGroup canvasGroup, float duration = 0.3f)
        {
            if (canvasGroup == null) yield break;
            
            canvasGroup.alpha = 0f;
            float elapsedTime = 0f;
            
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsedTime / duration);
                yield return null;
            }
            
            canvasGroup.alpha = 1f;
        }
        
        /// <summary>
        /// 创建淡出动画
        /// </summary>
        public static System.Collections.IEnumerator FadeOut(CanvasGroup canvasGroup, float duration = 0.3f)
        {
            if (canvasGroup == null) yield break;
            
            float startAlpha = canvasGroup.alpha;
            float elapsedTime = 0f;
            
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, elapsedTime / duration);
                yield return null;
            }
            
            canvasGroup.alpha = 0f;
        }
        
        /// <summary>
        /// 创建缩放动画
        /// </summary>
        public static System.Collections.IEnumerator ScaleAnimation(Transform transform, Vector3 targetScale, float duration = 0.3f)
        {
            if (transform == null) yield break;
            
            Vector3 startScale = transform.localScale;
            float elapsedTime = 0f;
            
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                transform.localScale = Vector3.Lerp(startScale, targetScale, elapsedTime / duration);
                yield return null;
            }
            
            transform.localScale = targetScale;
        }
        
        #endregion
        
        #region UI交互方法
        
        /// <summary>
        /// 设置UI是否可交互
        /// </summary>
        public static void SetInteractable(Selectable selectable, bool interactable)
        {
            if (selectable != null)
            {
                selectable.interactable = interactable;
            }
        }
        
        /// <summary>
        /// 设置UI组是否可交互
        /// </summary>
        public static void SetGroupInteractable(Transform parent, bool interactable)
        {
            if (parent == null) return;
            
            Selectable[] selectables = parent.GetComponentsInChildren<Selectable>();
            foreach (var selectable in selectables)
            {
                selectable.interactable = interactable;
            }
        }
        
        /// <summary>
        /// 设置UI的透明度
        /// </summary>
        public static void SetAlpha(CanvasGroup canvasGroup, float alpha)
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = Mathf.Clamp01(alpha);
            }
        }
        
        #endregion
        
        #region UI文本方法
        
        /// <summary>
        /// 设置文本内容
        /// </summary>
        public static void SetText(Text text, string content)
        {
            if (text != null)
            {
                text.text = content;
            }
        }
        
        /// <summary>
        /// 设置文本颜色
        /// </summary>
        public static void SetTextColor(Text text, Color color)
        {
            if (text != null)
            {
                text.color = color;
            }
        }
        
        /// <summary>
        /// 设置文本字体大小
        /// </summary>
        public static void SetTextSize(Text text, int fontSize)
        {
            if (text != null)
            {
                text.fontSize = fontSize;
            }
        }
        
        #endregion
        
        #region UI图片方法
        
        /// <summary>
        /// 设置图片精灵
        /// </summary>
        public static void SetImageSprite(Image image, Sprite sprite)
        {
            if (image != null)
            {
                image.sprite = sprite;
            }
        }
        
        /// <summary>
        /// 设置图片颜色
        /// </summary>
        public static void SetImageColor(Image image, Color color)
        {
            if (image != null)
            {
                image.color = color;
            }
        }
        
        /// <summary>
        /// 设置图片填充量
        /// </summary>
        public static void SetImageFillAmount(Image image, float fillAmount)
        {
            if (image != null)
            {
                image.fillAmount = Mathf.Clamp01(fillAmount);
            }
        }
        
        #endregion
        
        #region UI列表方法
        
        /// <summary>
        /// 清空列表
        /// </summary>
        public static void ClearList(Transform listParent)
        {
            if (listParent == null) return;
            
            for (int i = listParent.childCount - 1; i >= 0; i--)
            {
                Object.Destroy(listParent.GetChild(i).gameObject);
            }
        }
        
        /// <summary>
        /// 获取列表项数量
        /// </summary>
        public static int GetListItemCount(Transform listParent)
        {
            return listParent != null ? listParent.childCount : 0;
        }
        
        /// <summary>
        /// 设置列表项可见性
        /// </summary>
        public static void SetListItemVisibility(Transform listParent, int index, bool visible)
        {
            if (listParent == null || index < 0 || index >= listParent.childCount) return;
            
            listParent.GetChild(index).gameObject.SetActive(visible);
        }
        
        #endregion
        
        #region UI调试方法
        
        /// <summary>
        /// 打印UI层级结构
        /// </summary>
        public static void PrintUIHierarchy(Transform parent, int depth = 0)
        {
            if (parent == null) return;
            
            string indent = new string(' ', depth * 2);
            Debug.Log($"{indent}{parent.name} ({parent.GetType().Name})");
            
            for (int i = 0; i < parent.childCount; i++)
            {
                PrintUIHierarchy(parent.GetChild(i), depth + 1);
            }
        }
        
        /// <summary>
        /// 获取UI组件信息
        /// </summary>
        public static string GetUIComponentInfo(GameObject uiObject)
        {
            if (uiObject == null) return "Object is null";
            
            var components = uiObject.GetComponents<Component>();
            var componentNames = components.Select(c => c.GetType().Name).ToArray();
            
            return $"GameObject: {uiObject.name}\nComponents: {string.Join(", ", componentNames)}";
        }
        
        #endregion
        
        #region UI数学方法
        
        /// <summary>
        /// 检查点是否在UI区域内
        /// </summary>
        public static bool IsPointInUI(RectTransform rectTransform, Vector2 screenPoint)
        {
            if (rectTransform == null) return false;
            
            return RectTransformUtility.RectangleContainsScreenPoint(rectTransform, screenPoint, null);
        }
        
        /// <summary>
        /// 将屏幕坐标转换为UI本地坐标
        /// </summary>
        public static Vector2 ScreenToLocalPoint(RectTransform rectTransform, Vector2 screenPoint)
        {
            if (rectTransform == null) return Vector2.zero;
            
            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, null, out localPoint);
            return localPoint;
        }
        
        /// <summary>
        /// 将UI本地坐标转换为屏幕坐标
        /// </summary>
        public static Vector2 LocalToScreenPoint(RectTransform rectTransform, Vector2 localPoint)
        {
            if (rectTransform == null) return Vector2.zero;
            
            return RectTransformUtility.WorldToScreenPoint(null, rectTransform.TransformPoint(localPoint));
        }
        
        #endregion
    }
}
