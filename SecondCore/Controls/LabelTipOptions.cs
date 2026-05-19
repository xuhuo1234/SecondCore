using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SecondCore.Controls
{
    public class LabelTipOptions
    {
        #region 提示内容
        public static readonly DependencyProperty TipContentProperty =
        DependencyProperty.RegisterAttached("TipContent", typeof(object), typeof(LabelTipOptions), new FrameworkPropertyMetadata(null));

        /// <summary>
        /// 设置提示内容
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static object GetTipContent(DependencyObject obj)
        {
            return obj.GetValue(TipContentProperty) as object;
        }
        /// <summary>
        /// 获取提示内容
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="value"></param>
        public static void SetTipContent(DependencyObject obj, object value)
        {
            obj.SetValue(TipContentProperty, value);
        }
        #endregion

        public static readonly DependencyProperty TipTextProperty =
       DependencyProperty.RegisterAttached("TipText", typeof(string), typeof(LabelTipOptions), new FrameworkPropertyMetadata(string.Empty));

        /// <summary>
        /// 设置提示文本信息
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static string GetTipText(DependencyObject obj)
        {
            return obj.GetValue(TipTextProperty) as string;
        }
        /// <summary>
        /// 获取提示文本信息
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="value"></param>
        public static void SetTipText(DependencyObject obj, string value)
        {
            obj.SetValue(TipTextProperty, value);
        }
    }
}
