using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace SecondCore.Controls
{
    /// <summary>
    /// 装饰层信息
    /// </summary>
    public class NotifyAdorner : BaseAdorner
    {
        public NotifyAdorner(UIElement uiElement,object notifyContent) : base(uiElement)
        {
            Container = new ContentControl
            {
                //使uiElement成为NotifyAdorner的上下文，
                DataContext = uiElement,
                IsTabStop = false,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                VerticalContentAlignment = VerticalAlignment.Stretch,
                //IsHitTestVisible = false,
                Content = notifyContent,
            };
            m_Children.Add(Container);

        }
        protected override Size ArrangeOverride(Size finalSize)
        {
            if(CustomArranger!=null)
            {
                CustomArranger.Arrange(this);
            }
            return finalSize;
        }
        /// <summary>
        /// 自定义布局信息
        /// </summary>
        public INotifyAdornerArrange CustomArranger { get; set; }
        /// <summary>
        /// 当前承载信息对象
        /// </summary>
        public ContentControl Container { get; internal set; }

        /// <summary>
        /// 内容元素
        /// </summary>
        public object NotifyContent
        {
            get
            {
                return Container.Content;
            }
            internal set
            {
                Container.Content = value;
            }
        }
    }

    /// <summary>
    /// 通知模板信息
    /// </summary>
    public interface INotifyAdornerArrange
    {
        void Arrange(NotifyAdorner adorner);
    }
    /// <summary>
    /// 定位类信息
    /// </summary>
    public class NotifyAdornerArrange : INotifyAdornerArrange
    {
        public void Arrange(NotifyAdorner adorner)
        {
            var adornedElement = adorner.AdornedElement;
            var useElement = adorner.Container;
            if (useElement == null || adornedElement == null)
                return;
            double offset = Size / 2;
            Size sz = new Size(Size, Size);
            Point use = new Point(-offset, -offset);
            #region 计算定位点
            switch (NotifyLocation)
            {
                case 1:
                    {
                        use = new Point(adornedElement.RenderSize.Width/2- offset, -offset);
                        break;
                    }
                case 2:
                    {
                        use = new Point(adornedElement.RenderSize.Width - offset, -offset);
                        break;
                    }
                case 3:
                    {
                        use = new Point(- offset, adornedElement.RenderSize.Height/2- offset);
                        break;
                    }
                case 4:
                    {
                        use = new Point(adornedElement.RenderSize.Width/2- offset, adornedElement.RenderSize.Height / 2 - offset);
                        break;
                    }
                case 5:
                    {
                        use = new Point(adornedElement.RenderSize.Width - offset, adornedElement.RenderSize.Height / 2 - offset);
                        break;
                    }
                case 6:
                    {
                        use = new Point(-offset, adornedElement.RenderSize.Height - offset);
                        break;
                    }
                case 7:
                    {
                        use = new Point(adornedElement.RenderSize.Width / 2 - offset, adornedElement.RenderSize.Height- offset);
                        break;
                    }
                case 8:
                    {
                        use = new Point(adornedElement.RenderSize.Width - offset, adornedElement.RenderSize.Height - offset);
                        break;
                    }
                case 10:
                    {
                        use = new Point(0, 0);
                        break;
                    }
                case 11:
                    {
                        use = new Point(adornedElement.RenderSize.Width / 2 - offset, 0);
                        break;
                    }
                case 12:
                    {
                        use = new Point(adornedElement.RenderSize.Width - Size, 0);
                        break;
                    }
                case 13:
                    {
                        use = new Point(0, adornedElement.RenderSize.Height / 2 - offset);
                        break;
                    }
                case 14:
                    {
                        use = new Point(adornedElement.RenderSize.Width / 2 - offset, adornedElement.RenderSize.Height / 2 - offset);
                        break;
                    }
                case 15:
                    {
                        use = new Point(adornedElement.RenderSize.Width - Size, adornedElement.RenderSize.Height / 2 - offset);
                        break;
                    }
                case 16:
                    {
                        use = new Point(0, adornedElement.RenderSize.Height - Size);
                        break;
                    }
                case 17:
                    {
                        use = new Point(adornedElement.RenderSize.Width / 2 - offset, adornedElement.RenderSize.Height - Size);
                        break;
                    }
                case 18:
                    {
                        use = new Point(adornedElement.RenderSize.Width - Size, adornedElement.RenderSize.Height - Size);
                        break;
                    }
                default:
                    break;
            }

            #endregion
            useElement.Arrange(new Rect(use, sz));
        }
        /// <summary>
        /// 消息模板大小
        /// </summary>
        public double Size { get; set; } = 23;
        /// <summary>
        /// 通知消息位置
        /// /*
        /// 0---1---2
        /// 3---4---5
        /// 6---7---8
        /// */
        /// </summary>
        public int NotifyLocation { get; set; }
    }
    public class NotifyOptions
    {

        #region 通知装饰器信息
        /// <summary>
        /// 默认Adorner
        /// </summary>
        public static readonly DependencyProperty NotifyAdornerProperty = DependencyProperty.RegisterAttached("NotifyAdorner",
          typeof(NotifyAdorner), typeof(NotifyOptions), new PropertyMetadata(null, null));
        public static NotifyAdorner GetNotifyAdorner(DependencyObject obj)
        {
            return obj.GetValue(NotifyAdornerProperty) as NotifyAdorner;
        }
        public static void SetNotifyAdorner(DependencyObject obj, NotifyAdorner value)
        {
            obj.SetValue(NotifyAdornerProperty, value);
        }
        #endregion

        #region 是否显示通知装饰器
        public static readonly DependencyProperty IsShowProperty = DependencyProperty.RegisterAttached("IsShow",
      typeof(bool), typeof(NotifyOptions), new PropertyMetadata(false, PropertyChanged));
        public static bool GetIsShow(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsShowProperty);
        }
        public static void SetIsShow(DependencyObject obj, object value)
        {
            obj.SetValue(IsShowProperty, value);
        }

        private static void PropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
        {
            UIElement uiElement = sender as UIElement;
            if (uiElement == null)
                return;
            if (args.Property != IsShowProperty)
                return;
            bool show = (bool)args.NewValue;
            AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(uiElement);
            if (adornerLayer == null)
            {
                uiElement.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() =>
                {
                    adornerLayer = AdornerLayer.GetAdornerLayer(uiElement);
                    ControlAdorner(adornerLayer, uiElement, show);
                }));
                return;
            }

            ControlAdorner(adornerLayer, uiElement, show);
        }
        /// <summary>
        /// 控制装饰器信息
        /// </summary>
        /// <param name="layer"></param>
        /// <param name="uiElement"></param>
        /// <param name="isShow"></param>
        private static void ControlAdorner(AdornerLayer layer, UIElement uiElement, bool isShow)
        {
            NotifyAdorner adorner = uiElement.ReadLocalValue(NotifyAdornerProperty) as NotifyAdorner;
            INotifyAdornerArrange arranger = GetNotifyAdornerArrange(uiElement);
            bool show = isShow;
            if (show)
            {
                if (adorner == null)
                {
                    object maskTemplate = GetNotifyContent(uiElement);
                    if (maskTemplate == null)
                    {
                        adorner = new NotifyAdorner(uiElement,"");
                    }
                    else
                    {
                        adorner = new NotifyAdorner(uiElement, maskTemplate);
                    }
                    SetNotifyAdorner(uiElement, adorner);
                }
                adorner.CustomArranger = arranger;
                //先移除再添加
                layer.Remove(adorner);
                layer.Add(adorner);
            }
            else if (!show && adorner != null)
            {
                layer.Remove(adorner);
                SetNotifyAdorner(uiElement, null);
            }
        }

        #endregion

        #region 通知消息模板
        /// <summary>
        /// 通知内容属性
        /// </summary>
        public static readonly DependencyProperty NotifyContentProperty = DependencyProperty.RegisterAttached("NotifyContent",
          typeof(object), typeof(NotifyOptions), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsArrange, NotifyContentPropertyChanged));
        /// <summary>
        /// 获取通知内容
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static object GetNotifyContent(DependencyObject obj)
        {
            return obj.GetValue(NotifyContentProperty);
        }
        /// <summary>
        /// 设置通知内容
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="value"></param>
        public static void SetNotifyContent(DependencyObject obj, object value)
        {
            obj.SetValue(NotifyContentProperty, value);
        }
        private static void NotifyContentPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
        {
            UIElement uiElement = sender as UIElement;
            if (uiElement == null)
                return;
            NotifyAdorner adorner = uiElement.ReadLocalValue(NotifyAdornerProperty) as NotifyAdorner;
            if (adorner != null)
            {
                adorner.NotifyContent = args.NewValue;
            }
        }
        #endregion

        #region 布局控制
        /// <summary>
        /// 通知消息模板
        /// </summary>
        public static readonly DependencyProperty NotifyAdornerArrangeProperty = DependencyProperty.RegisterAttached("NotifyAdornerArrange",
          typeof(INotifyAdornerArrange), typeof(NotifyOptions), new PropertyMetadata(new NotifyAdornerArrange() { NotifyLocation = 3 }, NotifyAdornerArrangePropertyChanged));
        public static INotifyAdornerArrange GetNotifyAdornerArrange(DependencyObject obj)
        {
            return obj.GetValue(NotifyAdornerArrangeProperty) as INotifyAdornerArrange;
        }
        public static void SetNotifyAdornerArrange(DependencyObject obj, INotifyAdornerArrange value)
        {
            obj.SetValue(NotifyAdornerArrangeProperty, value);
        }
        private static void NotifyAdornerArrangePropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
        {
            UIElement uiElement = sender as UIElement;
            if (uiElement == null)
                return;
            NotifyAdorner adorner = uiElement.ReadLocalValue(NotifyAdornerProperty) as NotifyAdorner;
            if(adorner!=null)
            {
                adorner.CustomArranger = args.NewValue as INotifyAdornerArrange;
            }
        }
        #endregion
    }
}
