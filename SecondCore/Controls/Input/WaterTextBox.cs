using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SecondCore.Controls
{
    /// <summary>
    /// 水印输入框
    /// </summary>
    public class WaterTextBox : TextBox
    {
        static WaterTextBox()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(WaterTextBox), new FrameworkPropertyMetadata(typeof(WaterTextBox)));

        }
        public static readonly DependencyProperty WaterTextProperty = DependencyProperty.Register("WaterText",
           typeof(string), typeof(WaterTextBox), new PropertyMetadata(string.Empty));
        /// <summary>
        /// 水印信息
        /// </summary>
        public string WaterText
        {
            set { SetValue(WaterTextProperty, value); }
            get { return (string)GetValue(WaterTextProperty); }
        }
        public static readonly DependencyProperty DescriptionProperty = DependencyProperty.Register("Description",
        typeof(object), typeof(WaterTextBox), new PropertyMetadata(null));
        /// <summary>
        /// 描述性信息
        /// </summary>
        public object Description
        {
            set { SetValue(DescriptionProperty, value); }
            get { return (string)GetValue(DescriptionProperty); }
        }

        public static readonly DependencyProperty DescriptionForegroundProperty = DependencyProperty.Register("DescriptionForeground",
      typeof(Brush), typeof(WaterTextBox), new PropertyMetadata(TextBox.ForegroundProperty.DefaultMetadata.DefaultValue));
        /// <summary>
        /// 描述信息前景色
        /// </summary>
        public Brush DescriptionForeground
        {
            set { SetValue(DescriptionForegroundProperty, value); }
            get { return (Brush)GetValue(DescriptionForegroundProperty); }
        }
        public static readonly DependencyProperty DescriptionBackgroundProperty = DependencyProperty.Register("DescriptionBackground",
      typeof(Brush), typeof(WaterTextBox), new PropertyMetadata(Brushes.Transparent));
        /// <summary>
        /// 描述信息背景色
        /// </summary>
        public Brush DescriptionBackground
        {
            set { SetValue(DescriptionBackgroundProperty, value); }
            get { return (Brush)GetValue(DescriptionBackgroundProperty); }
        }
        public static readonly DependencyProperty ShowDivisionProperty = DependencyProperty.Register("ShowDivision",
 typeof(bool), typeof(WaterTextBox), new PropertyMetadata(false));
        /// <summary>
        /// 是否显示分割线
        /// </summary>
        public bool ShowDivision
        {
            set { SetValue(ShowDivisionProperty, value); }
            get { return (bool)GetValue(ShowDivisionProperty); }
        }
        public static readonly DependencyProperty DescriptionWidthProperty = DependencyProperty.Register("DescriptionWidth",
typeof(double), typeof(WaterTextBox), new PropertyMetadata(double.NaN));
        /// <summary>
        /// 描述模块宽度
        /// </summary>
        public double DescriptionWidth
        {
            set { SetValue(DescriptionWidthProperty, value); }
            get { return (double)GetValue(DescriptionWidthProperty); }
        }

        public static readonly DependencyProperty DescriptionVerticalAlignmentProperty = DependencyProperty.Register("DescriptionVerticalAlignment",
typeof(VerticalAlignment), typeof(WaterTextBox), new PropertyMetadata(VerticalAlignment.Center));
        /// <summary>
        /// 描述模块垂直对齐
        /// </summary>
        public VerticalAlignment DescriptionVerticalAlignment
        {
            set { SetValue(ShowDivisionProperty, value); }
            get { return (VerticalAlignment)GetValue(ShowDivisionProperty); }
        }
    }
}
