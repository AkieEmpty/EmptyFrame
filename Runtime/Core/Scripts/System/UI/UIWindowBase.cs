using UnityEngine;

namespace EmptyFrame.Core
{
    /// <summary>
    /// UI 窗口基类
    /// </summary>
    public abstract class UIWindowBase : MonoBehaviour
    {
        #region 生命周期

        /// <summary>
        /// 窗口实例创建后调用一次
        /// </summary>
        public virtual void OnCreate() { }

        /// <summary>
        /// 窗口每次打开时调用
        /// </summary>
        public virtual void OnShow() { }

        /// <summary>
        /// 窗口每次关闭时调用
        /// </summary>
        public virtual void OnClose() { }

        /// <summary>
        /// 窗口实例销毁前调用一次
        /// </summary>
        public virtual void OnRelease() { }

        #endregion
    }
}
