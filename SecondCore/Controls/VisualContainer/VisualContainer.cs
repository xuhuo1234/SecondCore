using System;
using System.Diagnostics;
using System.Threading;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;

namespace SecondCore.Controls
{
    [ContentProperty("Child")]
    public class VisualContainer : FrameworkElement
    {
        private Visual m_Child;
        public Visual Child
        {
            get
            {
                return m_Child;
            }
            set
            {
                if (m_Child != null)
                {
                    RemoveVisualChild(m_Child);
                }
                m_Child = value;
                if (m_Child != null)
              {

                    AddVisualChild(m_Child);
                }
            }
        }
        protected override Visual GetVisualChild(int index)
        {
            if (m_Child != null && index == 0)
            {
                return m_Child;
            }
            else
            {
                throw new ArgumentOutOfRangeException("index");
            }
        }
        protected override int VisualChildrenCount
        {
            get
            {
                return m_Child != null ? 1 : 0;
            }
        }
        #region 布局重写
        protected override Size MeasureOverride(Size constraint)
        {
            int visualChildrenCount = this.VisualChildrenCount;
            if (visualChildrenCount > 0)
            {
                HostVisual hostVisual = this.GetVisualChild(0) as HostVisual;
                if (hostVisual != null)
                {
                    try
                    {
                        VisualTargetPresentationSource ps = VisualTargetPresentationSourceOptions.GetRefVisualTargetPresentationSource(hostVisual);
                        var uiElement = ps.Dispatcher.Invoke(() => ps?.RootVisual as UIElement);
                        if (uiElement != null)
                        {
                            uiElement.Dispatcher.Invoke(() => uiElement.Measure(constraint));
                            return uiElement.Dispatcher.Invoke(() => uiElement.DesiredSize);
                            //return uiElement.DesiredSize;
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.Write(ex.Message);
                    }
                }
            }
            return new Size(0.0, 0.0);
        }
        protected override Size ArrangeOverride(Size arrangeBounds)
        {
            int visualChildrenCount = this.VisualChildrenCount;
            if (visualChildrenCount > 0)
            {
                HostVisual hostVisual = this.GetVisualChild(0) as HostVisual;
                if (hostVisual != null)
                {
                    try
                    {
                        VisualTargetPresentationSource ps = VisualTargetPresentationSourceOptions.GetRefVisualTargetPresentationSource(hostVisual);
                        var uiElement = ps.Dispatcher.Invoke(() => ps?.RootVisual as UIElement);
                        if (uiElement != null)
                        {
                            uiElement.Dispatcher.Invoke(() => uiElement.Arrange(new Rect(arrangeBounds)));
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.Write(ex.Message);
                    }

                }
            }
            return arrangeBounds;
        }
        #endregion


        #region 静态方法
        /// <summary>
        /// 创建跨线程UI下的HostVisual
        /// </summary>
        /// <param name="uiFactory"></param>
        /// <returns></returns>
        public static HostVisual CreateHostVisual(Func<HostVisual, Visual> uiFactory)
        {
            AutoResetEvent autoEvent = new AutoResetEvent(false);
            HostVisual hostVisual = new HostVisual();
            VisualTargetPresentationSource tempPs = null;
            //该拉姆达表达式，在必要式可以封装成一个类
            Action<object> action = (state) =>
            {
                HostVisual useHostVisual = (HostVisual)state;
                VisualTargetPresentationSource visualTargetPS = new VisualTargetPresentationSource(hostVisual);
                tempPs = visualTargetPS;
                autoEvent.Set();

                visualTargetPS.RootVisual = uiFactory?.Invoke(useHostVisual);
                System.Windows.Threading.Dispatcher.Run();
            };
            Thread thread = new Thread(new ParameterizedThreadStart(action));
            thread.SetApartmentState(ApartmentState.STA);
            thread.IsBackground = true;

            thread.Start(hostVisual);
            autoEvent.WaitOne();
            VisualTargetPresentationSourceOptions.SetIsRefVisualTargetPresentationSource(hostVisual, tempPs);
            return hostVisual;
        }
        #endregion
    }
}
