using System;
using System.Collections.Generic;
using UnityEngine;

namespace EmptyFrame.Core
{
    /// <summary>
    /// UI窗口管理器
    /// </summary>
    internal class UIWindowManager
    {
        private UILayer[] layers;
        private Dictionary<string, UIWindowDefinition> definitionDic;
        private Dictionary<string, UIWindowBase> windowDic = new Dictionary<string, UIWindowBase>();

        public void Init(UISystemSetting setting, UILayer[] layers)
        {
            this.layers = layers;
            definitionDic = new Dictionary<string, UIWindowDefinition>(setting.WindowDefinitionDic);
        }

        public T Get<T>() where T : UIWindowBase
        {
            return GetWindow(typeof(T).Name) as T;
        }

        public bool Open(string windowKey)
        {
            UIWindowDefinition definition = GetDefinition(windowKey);
            if (definition == null)
            {
                LogSystem.Warning($"找不到的UI窗口数据 {windowKey}");
                return false;
            }

            UIWindowBase window = GetWindow(windowKey);
            if (window == null)
            {
                window = CreateWindowSync(definition);
                if (window == null)
                {
                    LogSystem.Warning($"UI窗口创建失败 {windowKey}");
                    return false;
                }

                windowDic[windowKey] = window;
                window.OnCreate();
            }

            OpenWindow(definition, window);
            return true;
        }

        public bool Open<T>() where T : UIWindowBase => Open(typeof(T).Name);

        public void OpenAsync<T>(string windowKey, Action<T> callback) where T : UIWindowBase
        {
            UIWindowDefinition definition = GetDefinition(windowKey);
            if (definition == null)
            {
                LogSystem.Warning($"找不到的窗口数据 {windowKey}");
                callback?.Invoke(null);
                return;
            }

            UIWindowBase window = GetWindow(windowKey);
            if (window != null)
            {
                OpenWindow(definition, window);
                callback?.Invoke(window as T);
                return;
            }

            CreateWindowAsync(definition, GetLayer(definition.Layer).Root, createdWindow =>
            {
                if (createdWindow == null)
                {
                    LogSystem.Warning($"UI窗口创建失败 {windowKey}");
                    callback?.Invoke(null);
                    return;
                }

                windowDic[windowKey] = createdWindow;
                createdWindow.OnCreate();

                OpenWindow(definition, createdWindow);
                callback?.Invoke(createdWindow as T);
            });
        }

        public void OpenAsync<T>(Action<T> callback) where T : UIWindowBase
        {
            OpenAsync(typeof(T).Name, callback);
        }

        public void Close(string windowKey)
        {
            UIWindowBase window = GetWindow(windowKey);
            if (window == null)
            {
                LogSystem.Warning($"窗口数据不存在 {windowKey}");
                return;
            }

            UIWindowDefinition definition = GetDefinition(windowKey);
            if (definition == null)
            {
                LogSystem.Warning($"找不到的窗口数据 {windowKey}");
                return;
            }

            CloseWindow(definition, window, windowKey);
        }

        public void Close<T>() where T : UIWindowBase => Close(typeof(T).Name);

        public List<string> GetOpenedWindowKeys()
        {
            List<string> windowKeys = new List<string>();
            foreach (var item in windowDic)
            {
                if (item.Value.gameObject.activeSelf) windowKeys.Add(item.Key);
            }

            return windowKeys;
        }

        public void RegisterDefinition(UIWindowDefinition definition)
        {
            if (!definitionDic.TryAdd(definition.WindowKey, definition))
            {
                LogSystem.Warning($"窗口注册失败，窗口已存在：{definition.WindowKey}");
            }
        }

        public void UnregisterDefinition(string windowKey)
        {
            if (windowDic.ContainsKey(windowKey))
            {
                LogSystem.Warning($"窗口注销失败，窗口存在运行实例：{windowKey}");
                return;
            }

            if (!definitionDic.Remove(windowKey))
            {
                LogSystem.Warning($"窗口注销失败，窗口不存在：{windowKey}");
            }
        }

        private UIWindowBase GetWindow(string windowKey)
        {
            windowDic.TryGetValue(windowKey, out UIWindowBase window);
            return window;
        }

        private UIWindowDefinition GetDefinition(string windowKey)
        {
            definitionDic.TryGetValue(windowKey, out UIWindowDefinition definition);
            return definition;
        }

        private UIWindowBase CreateWindowSync(UIWindowDefinition definition)
        {
            Transform parent = GetLayer(definition.Layer).Root;
            return ResSystem.InstantiateSync<UIWindowBase>(definition.WindowKey, parent);
        }

        private void CreateWindowAsync(UIWindowDefinition definition, Transform parent, Action<UIWindowBase> callback)
        {
            ResSystem.InstantiateAsync<UIWindowBase>(definition.WindowKey, parent, window =>
            {
                if (window != null) window.gameObject.name = definition.WindowKey;
                callback?.Invoke(window);
            });
        }

        private void ReleaseWindow(UIWindowBase window)
        {
            window.OnRelease();
            UnityEngine.Object.Destroy(window.gameObject);
        }

        private void OpenWindow(UIWindowDefinition definition, UIWindowBase window)
        {
            AddWindowToLayer(definition.Layer, window);
            window.gameObject.SetActive(true);
            window.OnShow();
        }

        private void CloseWindow(UIWindowDefinition definition, UIWindowBase window, string windowKey)
        {
            window.OnClose();
            window.gameObject.SetActive(false);
            RemoveWindowFromLayer(definition.Layer, window);

            if (definition.IsCached) return;

            ReleaseWindow(window);
            windowDic.Remove(windowKey);
        }

        private UILayer GetLayer(int layerIndex)
        {
            if (layerIndex >= 0 && layerIndex < layers.Length) return layers[layerIndex];
            LogSystem.Error($"UI层级索引无效：{layerIndex}");
            return null;
        }

        private void AddWindowToLayer(int layerIndex, UIWindowBase window)
        {
            if (window == null)
            {
                LogSystem.Warning($"添加UI窗口失败：窗口实例为空，层级索引: {layerIndex}");
                return;
            }

            UILayer layer = GetLayer(layerIndex);
            if (layer == null) return;

            layer.AddWindow(window);
        }

        private void RemoveWindowFromLayer(int layerIndex, UIWindowBase window)
        {
            if (window == null)
            {
                LogSystem.Warning($"移除UI窗口失败：窗口实例为空，层级索引: {layerIndex}");
                return;
            }

            UILayer layer = GetLayer(layerIndex);
            if (layer == null) return;

            layer.RemoveWindow(window);
        }
    }
}
