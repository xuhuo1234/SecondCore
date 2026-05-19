using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace SecondCore.Controls
{
    public class ExpandButton:ToggleButton
    {
        static ExpandButton()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ExpandButton), new FrameworkPropertyMetadata(typeof(ExpandButton)));

        }
        #region 附加属性
        public static readonly DependencyProperty ExpandDirectionProperty =
    DependencyProperty.Register("ExpandDirection", typeof(ExpandDirection), typeof(ExpandButton), new PropertyMetadata(ExpandDirection.Down, ExpandDirectionChangedCallback));
        /// <summary>
        /// 延展方向
        /// </summary>
        public ExpandDirection ExpandDirection
        {
            get { return (ExpandDirection)GetValue(ExpandDirectionProperty); }
            set { SetValue(ExpandDirectionProperty, value); }
        }
        /// <summary>
        /// 方向变化回调函数
        /// </summary>
        /// <param name="d"></param>
        /// <param name="e"></param>
        private static void ExpandDirectionChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var element = d as FrameworkElement;
            if (element == null)
                return;
            //var oldD = (int)(ExpandDirection)e.OldValue;
            var newDirection = (ExpandDirection)e.NewValue;
            if (newDirection == ExpandDirection.Right)
            {
                element.LayoutTransform = new RotateTransform();
            }
            else if (newDirection == ExpandDirection.Left)
            {
                element.LayoutTransform = new RotateTransform() { Angle = 180 };
            }
            else if (newDirection == ExpandDirection.Down)
            {
                element.LayoutTransform = new RotateTransform() { Angle = 90 };
            }
            else if (newDirection == ExpandDirection.Up)
            {
                element.LayoutTransform = new RotateTransform() { Angle = -90 };
            }
        } 
        #endregion
    }
}
