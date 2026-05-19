using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace SecondCore.Controls
{
    /// <summary>
    /// 开头的列定义
    /// </summary>
    public class TreeGridFoldingControl : ContentControl
    {
        static TreeGridFoldingControl()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TreeGridFoldingControl), new FrameworkPropertyMetadata(typeof(TreeGridFoldingControl)));
        }
        public static readonly DependencyProperty ArrowStyleProperty = DependencyProperty.Register("ArrowStyle",
      typeof(Style),
      typeof(TreeGridFoldingControl), new PropertyMetadata(null));
        /// <summary>
        /// 箭头样式
        /// </summary>
        public Style ArrowStyle
        {
            get { return (Style)GetValue(ArrowStyleProperty); }
            set { SetValue(ArrowStyleProperty, value); }
        }

    }
}
