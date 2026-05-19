using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SecondCore.Controls
{
    public class WindowOptions
    {
        /// <summary>
        /// 是否中断关闭功能
        /// </summary>
        public static readonly DependencyProperty InterruptClosingProperty =
        DependencyProperty.RegisterAttached("InterruptClosing", typeof(bool), typeof(WindowOptions), new PropertyMetadata(false
            ));
        [AttachedPropertyBrowsableForType(typeof(Window))]
        public static bool GetInterruptClosing(DependencyObject dp)
        {
            return (bool)dp.GetValue(InterruptClosingProperty);
        }
        [AttachedPropertyBrowsableForType(typeof(Window))]
        public static void SetInterruptClosing(DependencyObject dp, bool value)
        {
            dp.SetValue(InterruptClosingProperty, value);
        }
    }
}
