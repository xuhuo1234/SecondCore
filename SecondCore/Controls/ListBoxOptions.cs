using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SecondCore.Controls
{
    /// <summary>
    /// ListBox操作选项
    /// </summary>
    public class ListBoxOptions
    {
        #region DataGrid 空数据设置
        public static readonly DependencyProperty EmptyContentProperty =
       DependencyProperty.RegisterAttached("EmptyContent", typeof(object), typeof(ListBoxOptions), new PropertyMetadata(string.Empty));
        [AttachedPropertyBrowsableForType(typeof(ListBox))]
        public static object GetEmptyContent(DependencyObject dp)
        {
            return (object)dp.GetValue(EmptyContentProperty);
        }
        [AttachedPropertyBrowsableForType(typeof(ListBox))]
        public static void SetEmptyContent(DependencyObject dp, object value)
        {
            dp.SetValue(EmptyContentProperty, value);
        }
        #endregion
    }
}
