using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Threading;

namespace SecondCore.Controls
{

    public sealed class DeleteLineAdorner : Adorner
    {
        private Control m_Child;

        public DeleteLineAdorner(UIElement uiElement) : base(uiElement)
        {
            this.SnapsToDevicePixels = true;
        }
        protected override Visual GetVisualChild(int index)
        {
            return m_Child ?? null;
        }
        protected override int VisualChildrenCount
        {
            get
            {
                if (m_Child == null)
                    return 0;
                return 1;
            }
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            return base.MeasureOverride(availableSize);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            this.m_Child?.Arrange(new Rect(new Point(0, 0), finalSize));
            return base.ArrangeOverride(finalSize);
        }
        protected override void OnRender(DrawingContext drawingContext)
        {
            Pen renderPen = new Pen(new SolidColorBrush(Colors.Black),0.5);
            Point start = new Point(0, AdornedElement.RenderSize.Height / 2);
            Point end = new Point(AdornedElement.RenderSize.Width, AdornedElement.RenderSize.Height / 2);
            drawingContext.DrawLine(renderPen, start, end);
            base.OnRender(drawingContext);
        }

        #region 是否显示通知装饰器

        public static readonly DependencyPropertyKey AdornerPropertyKey = DependencyProperty.RegisterAttachedReadOnly("Adorner",
            typeof(Adorner), typeof(DeleteLineAdorner), new PropertyMetadata(null, null));
        public static readonly DependencyProperty IsShowProperty = DependencyProperty.RegisterAttached("IsShow",
      typeof(bool), typeof(DeleteLineAdorner), new PropertyMetadata(false, PropertyChanged));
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
            bool show = isShow;
            var adorner = uiElement.ReadLocalValue(AdornerPropertyKey.DependencyProperty) as Adorner; 
            if (show)
            {
                if (adorner == null)
                {
                    adorner = new DeleteLineAdorner(uiElement);
                }
                //先移除再添加
                layer.Remove(adorner);
                layer.Add(adorner);
            }
            else if (!show && adorner != null)
            {
                layer.Remove(adorner);
            }
            //增加移除操作，看看后续能否继续封装；传入AdornerType。或者传入构造类信息；
        }
        #endregion
    }
}
