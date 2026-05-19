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

namespace SecondCore.Controls
{
    /// <summary>
    /// 基础修饰框
    /// </summary>
    public class BaseAdorner : Adorner
    {
        protected VisualCollection m_Children;

        public BaseAdorner(UIElement uiElement) : base(uiElement)
        {
            m_Children = new VisualCollection(this);
          
        }

        protected override Visual GetVisualChild(int index)
        {
            return m_Children[index];
        }
        protected override int VisualChildrenCount
        {
            get
            {
                return m_Children.Count;
            }
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            return base.MeasureOverride(availableSize);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            //this.m_Child.Arrange(new Rect(new Point(0, 0), finalSize));
            return base.ArrangeOverride(finalSize);
        }
    }
}
