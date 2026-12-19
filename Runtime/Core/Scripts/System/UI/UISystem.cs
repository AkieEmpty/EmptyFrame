using System;
using UnityEngine;

namespace EmptyFrame.Core
{
    /// <summary>
    /// UI 系统
    /// </summary>
    public static class UISystem
    {
        private static UIModule module;

        #region 初始化

        public static void Init()
        {
            module = EmptyFrameRoot.RootTransform.GetComponentInChildren<UIModule>();
            if (module == null)
            {
                LogSystem.Error($"未找到 {nameof(UIModule)} 组件");
                return;
            }

            UISystemSetting setting = Resources.Load<UISystemSetting>("UISystemSetting");
            if (setting == null)
            {
                LogSystem.Error("找不到 UISystemSetting 配置文件，请确保 Resources 文件夹中存在该资源");
                return;
            }

            module.Init(setting);
        }

        #endregion

        #region UI窗口操作

        /// <summary>
        /// 获取指定类型的UI窗口实例
        /// </summary>
        /// <returns>窗口实例；不存在时返回 null</returns>
        public static T Get<T>() where T : UIWindowBase
        {
            return module.Get<T>();
        }
        /// <summary>
        /// 同步打开窗口
        /// </summary>
        public static bool Open<T>() where T : UIWindowBase
        {
            return module.Open<T>();
        }
        /// <summary>
        /// 异步打开窗口
        /// </summary>
        /// <param name="callback">窗口打开完成后的回调，参数为窗口实例；打开失败时为 null</param>
        public static void OpenAsync<T>(Action<T> callback) where T : UIWindowBase
        {
            module.OpenAsync(callback);
        }
        /// <summary>
        /// 关闭窗口
        /// </summary>
        public static void Close<T>() where T : UIWindowBase
        {
            module.Close<T>();
        }
        /// <summary>
        /// 关闭所有当前打开的窗口并清空导航历史
        /// </summary>
        public static void CloseAll()
        {
            module.CloseAll();
        }
        /// <summary>
        /// 打开目标导航窗口，成功后关闭当前窗口并入栈
        /// </summary>
        public static bool Push<T>() where T : UIWindowBase
        {
            return module.Push<T>();
        }
        /// <summary>
        /// 异步打开目标导航窗口，成功后关闭当前窗口并入栈
        /// </summary>
        /// <param name="callback">目标窗口打开成功后回调，打开失败时参数为 null</param>
        public static void PushAsync<T>(Action<T> callback) where T : UIWindowBase
        {
            module.PushAsync(callback);
        }
        /// <summary>
        /// 返回上一个导航窗口
        /// </summary>
        public static bool Pop()
        {
            return module.Pop();
        }
        #endregion
        
        #region UI窗口注册
        
        /// <summary>
        /// 注册UI窗口定义
        /// </summary>
        public static void RegisterDefinition(string windowKey,int layer, bool isCached) 
        {
            UIWindowDefinition definition = new UIWindowDefinition(windowKey, layer, isCached);
            module.RegisterDefinition(definition);
        }
        public static void RegisterDefinition<T>(int layer, bool isCached) where T : UIWindowBase
        {
            string windowKey = typeof(T).Name;
            RegisterDefinition(windowKey, layer, isCached);
        }

        
        /// <summary>
        /// 注销UI窗口定义
        /// </summary>
         public static void UnregisterDefinition(string windowKey) 
        {
            module.UnregisterDefinition(windowKey);
        }
        public static void UnregisterDefinition<T>() where T : UIWindowBase
        {
            string windowKey = typeof(T).Name;
            UnregisterDefinition(windowKey);
        }
        
        #endregion

        #region 工具
        
        /// <summary>
        /// 将屏幕坐标转换为 UI 根节点的局部坐标
        /// </summary>
        /// <param name="uiCamera">
        /// 非覆盖模式下该参数由 Canvas 提供,无需传入
        /// </param>
        public static bool TryScreenPointToLocalPoint(Vector2 screenPosition, out Vector2 localPosition, Camera uiCamera = null)
        {
            return module.TryScreenPointToLocalPoint(screenPosition,out localPosition,uiCamera);
        }
        
        #endregion
    }
}
