using System;
using System.Collections.Generic;
using System.Globalization;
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
    public sealed class MaskAdorner:Adorner
    {
        private Control m_Child;
      
        public MaskAdorner(UIElement uiElement,ControlTemplate template) : base(uiElement)
        {
            this.m_Child = new Control
            {
                DataContext = uiElement,
                IsTabStop = false,
                Template = template,
                //IsHitTestVisible = false,
			};
			base.AddVisualChild(this.m_Child);
          
        }
        protected override Visual GetVisualChild(int index)
        {
            return m_Child??null;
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
           // return AdornedElement.DesiredSize;
            return base.MeasureOverride(availableSize);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            this.m_Child.Arrange(new Rect(new Point(0, 0), finalSize));
            return base.ArrangeOverride(finalSize);
        }
        
    }
}
