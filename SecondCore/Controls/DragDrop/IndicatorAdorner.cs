using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace SecondCore.Controls
{
    public sealed class IndicatorAdorner : Adorner
    {
        private Control m_Child;
        private bool m_IsTop;
        public IndicatorAdorner(UIElement uiElement,bool isTop) : base(uiElement)
        {
            this.SnapsToDevicePixels = true;
            this.m_IsTop = isTop;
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
            Pen renderPen = new Pen(new SolidColorBrush(Colors.Black), 2);
            double height = 0d;
            if(!m_IsTop)
            {
                height = AdornedElement.RenderSize.Height;
            }
            Point start = new Point(0, height);
            Point end = new Point(AdornedElement.RenderSize.Width, height);
            drawingContext.DrawLine(renderPen, start, end);
            base.OnRender(drawingContext);
        }
    }
}
