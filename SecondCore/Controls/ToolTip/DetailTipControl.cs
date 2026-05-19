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
    /// 详情显示控件
    /// </summary>
    public class DetailTipControl : Control
    {
        static DetailTipControl()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(DetailTipControl), new FrameworkPropertyMetadata(typeof(DetailTipControl)));
        }

        public static readonly DependencyProperty TipProperty = DependencyProperty.Register("Tip",
          typeof(string), typeof(DetailTipControl), new PropertyMetadata(string.Empty));
        /// <summary>
        /// Tip信息
        /// </summary>
        public string Tip
        {
            set { SetValue(TipProperty, value); }
            get { return (string)GetValue(TipProperty); }
        }
    }
}
