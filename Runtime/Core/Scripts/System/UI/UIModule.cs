using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EmptyFrame.Core
{
    /// <summary>
    /// UI模块
    /// </summary>
    internal class UIModule : MonoBehaviour
    {
        [SerializeField, LabelText("层级列表")]
        private UILayer[] layers;

        private UIWindowManager windowManager;
        private UINavigationController navigationController;

        public void Init(UISystemSetting setting)
        {
            for (int i = 0; i < layers.Length; i++) layers[i].Init();

            windowManager = new UIWindowManager();
            windowManager.Init(setting, layers);

            navigationController = new UINavigationController();
            navigationController.Init(windowManager);
        }

        public T Get<T>() where T : UIWindowBase
        {
            return windowManager.Get<T>();
        }

        public bool Open<T>() where T : UIWindowBase
        {
            return windowManager.Open<T>();
        }

        public void OpenAsync<T>(Action<T> callback) where T : UIWindowBase
        {
            windowManager.OpenAsync(callback);
        }

        public void Close<T>() where T : UIWindowBase
        {
            windowManager.Close<T>();
        }
        
        public void CloseAll()
        {
            List<string> windowKeys = windowManager.GetOpenedWindowKeys();

            for (int i = 0; i < windowKeys.Count; i++)
            {
                windowManager.Close(windowKeys[i]);
            }

            navigationController.Clear();
        }

        public bool Push<T>() where T : UIWindowBase
        {
            return navigationController.Push<T>();
        }

        public void PushAsync<T>(Action<T> callback) where T : UIWindowBase
        {
            navigationController.PushAsync(callback);
        }

        public bool Pop()
        {
            return navigationController.Pop();
        }

        public void RegisterDefinition(UIWindowDefinition definition)
        {
            windowManager.RegisterDefinition(definition);
        }

        public void UnregisterDefinition(string windowKey)
        {
            windowManager.UnregisterDefinition(windowKey);
        }
    }
}
