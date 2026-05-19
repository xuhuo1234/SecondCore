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
    /// 数据模板选项
    /// </summary>
    public class DataTemplateOptions
    {
        #region 数据模板选择器刷新
        public static readonly DependencyProperty OnTemplateSelectorRefreshProperty =
      DependencyProperty.RegisterAttached("OnTemplateSelectorRefresh", typeof(object), typeof(DataTemplateOptions), new PropertyMetadata(null, OnRefreshChanged));
        [AttachedPropertyBrowsableForType(typeof(ContentControl))]
        public static object GetOnTemplateSelectorRefresh(DependencyObject dp)
        {
            return (object)dp.GetValue(OnTemplateSelectorRefreshProperty);
        }
        [AttachedPropertyBrowsableForType(typeof(ContentControl))]
        public static void SetOnTemplateSelectorRefresh(DependencyObject dp, object value)
        {
            dp.SetValue(OnTemplateSelectorRefreshProperty, value);
        }
        /// <summary>
        /// 刷新操作
        /// </summary>
        /// <param name="d"></param>
        /// <param name="e"></param>
        public static void OnRefreshChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ContentControl cControl = d as ContentControl;
            if (cControl == null)
                return;
            var selector = cControl.ContentTemplateSelector;
            if (selector == null)
                return;
            cControl.ContentTemplateSelector = null;
            cControl.ContentTemplateSelector = selector;
            //cControl.ClearValue(ContentControl.ContentTemplateSelectorProperty);
            //cControl.InvalidateProperty(ContentControl.ContentTemplateSelectorProperty);
        }
        #endregion
    }
}
