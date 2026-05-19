using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SecondCore.Controls
{
    public class AdvanceOptions
    {
        #region 附加内容
        public static readonly DependencyProperty AttachContentProperty =
        DependencyProperty.RegisterAttached("AttachContent", typeof(object), typeof(AdvanceOptions), new FrameworkPropertyMetadata(null));
      
        /// <summary>
        /// 设置附加内容
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static object GetAttachContent(DependencyObject obj)
        {
            return obj.GetValue(AttachContentProperty) as object;
        }
        /// <summary>
        /// 获取附加内容
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="value"></param>
        public static void SetAttachContent(DependencyObject obj, object value)
        {
            obj.SetValue(AttachContentProperty, value);
        }
        #endregion

        #region 附加内容
        public static readonly DependencyProperty IsLoadingProperty =
        DependencyProperty.RegisterAttached("IsLoading", typeof(bool), typeof(AdvanceOptions), new FrameworkPropertyMetadata(false));

        /// <summary>
        /// 设置附加内容
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static bool GetIsLoading(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsLoadingProperty);
        }
        /// <summary>
        /// 获取附加内容
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="value"></param>
        public static void SetIsLoading(DependencyObject obj, bool value)
        {
            obj.SetValue(IsLoadingProperty, value);
        }
        #endregion
        #region 变化接受
        public static readonly DependencyProperty ChangeTokenProperty =
        DependencyProperty.RegisterAttached("ChangeToken", typeof(object), typeof(AdvanceOptions), new FrameworkPropertyMetadata(null));

        /// <summary>
        /// 设置token
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static object GetChangeToken(DependencyObject obj)
        {
            return obj.GetValue(ChangeTokenProperty);
        }
        /// <summary>
        /// 获取token
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="value"></param>
        public static void SetChangeToken(DependencyObject obj, object value)
        {
            obj.SetValue(ChangeTokenProperty, value);
        }
        #endregion
    }
}
