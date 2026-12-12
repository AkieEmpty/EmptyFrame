using System;
using System.Collections.Generic;

namespace EmptyFrame.Core
{
    /// <summary>
    /// UI导航窗口控制器
    /// </summary>
    internal class UINavigationController
    {
        private UIWindowManager windowManager;
        private List<string> navigationStack = new List<string>();


        public void Init(UIWindowManager windowManager)
        {
            this.windowManager = windowManager;
        }

        /// <summary>
        /// 目标窗口是否已在导航栈中
        /// </summary>
        public bool IsInNavigation(string windowKey)
        {
            return navigationStack.Contains(windowKey);
        }

        public void Clear()
        {
            navigationStack.Clear();
        }

        public bool Push<T>() where T : UIWindowBase
        {
            string windowKey = typeof(T).Name;
            if (IsInNavigation(windowKey))
            {
                LogSystem.Warning($"导航窗口已在栈中 {windowKey}");
                return false;
            }

            string previousKey = navigationStack.Count > 0
                ? navigationStack[navigationStack.Count - 1]
                : null;

            if (!windowManager.Open(windowKey)) return false;

            if (previousKey != null) windowManager.Close(previousKey);

            navigationStack.Add(windowKey);
            return true;
        }

        public void PushAsync<T>(Action<T> callback) where T : UIWindowBase
        {
            string windowKey = typeof(T).Name;

            if (IsInNavigation(windowKey))
            {
                LogSystem.Warning($"导航窗口已在栈中 {windowKey}");
                callback?.Invoke(null);
                return;
            }

            string previousKey = navigationStack.Count > 0
                ? navigationStack[navigationStack.Count - 1]
                : null;

            windowManager.OpenAsync<T>(windowKey, window =>
            {
                if (window == null)
                {
                    callback?.Invoke(null);
                    return;
                }

                if (previousKey != null) windowManager.Close(previousKey);

                navigationStack.Add(windowKey);
                callback?.Invoke(window);
            });
        }

        public bool Pop()
        {
            if (navigationStack.Count == 0) return false;

            int currentIndex = navigationStack.Count - 1;
            string currentKey = navigationStack[currentIndex];

            if (currentIndex == 0)
            {
                windowManager.Close(currentKey);
                navigationStack.RemoveAt(currentIndex);
                return true;
            }

            string previousKey = navigationStack[currentIndex - 1];
            if (!windowManager.Open(previousKey)) return false;

            windowManager.Close(currentKey);
            navigationStack.RemoveAt(currentIndex);
            return true;
        }


    }
}
