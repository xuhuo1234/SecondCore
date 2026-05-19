using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace SecondCore.Components
{
    /// <summary>
    /// 抖动处理类比
    /// </summary>
    public class DebounceHanlder
    {
        private DispatcherTimer m_DispatcherTimer;
        private Action m_Handler;
        public DebounceHanlder(Dispatcher dispatcher)
        {
            m_DispatcherTimer = new DispatcherTimer(DispatcherPriority.Normal, dispatcher);
            m_DispatcherTimer.Interval = TimeSpan.FromMilliseconds(100);
            m_DispatcherTimer.Tick += DispatcherTimer_Tick;
        }
        public DebounceHanlder(Dispatcher dispatcher, Action action, int timeout) : this(dispatcher)
        {
            Timeout = timeout;
            m_Handler = action;
        }
        public void Handle(Action action, int timeout)
        {
            Timeout = timeout;
            m_Handler = action;
            UpdateStartDateTime();
            if (!m_DispatcherTimer.IsEnabled)
            {
                m_DispatcherTimer.Start();
            }
        }
        public void Handle()
        {
            Handle(m_Handler, Timeout);
        }
        /// <summary>
        /// 过期时间
        /// </summary>
        public int Timeout { get; private set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartDateTime { get; private set; }
        /// <summary>
        /// 更新开始时间
        /// </summary>
        public void UpdateStartDateTime()
        {
            StartDateTime = DateTime.Now;
        }
        private void DispatcherTimer_Tick(object sender, EventArgs e)
        {
            var useTime = DateTime.Now - StartDateTime;
            var interval = Timeout - useTime.TotalMilliseconds;
            if (interval <= 0)
            {
                this.m_DispatcherTimer.Dispatcher.Invoke(m_Handler);
                m_DispatcherTimer.Stop();
            }
        }
        #region 静态方法处理
        private static DebounceHanlder DefaultDebounceHanlder = new DebounceHanlder(Dispatcher.CurrentDispatcher);
        public static void HandleCurrent(Action action, int timeout)
        {
            if (DefaultDebounceHanlder != null)
            {
                DefaultDebounceHanlder.m_DispatcherTimer.Stop();
            }
            DefaultDebounceHanlder = new DebounceHanlder(Dispatcher.CurrentDispatcher);
            DefaultDebounceHanlder.Handle(() => {
                action?.Invoke();
                DefaultDebounceHanlder = null;
            }, timeout);
        }
        #endregion
    }
}
