using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SecondCore.Controls
{
    public class VisualTargetPresentationSourceOptions
    {
        #region 附加参数
        /// <summary>
        /// 关联VisualTarget
        /// </summary>
        public static readonly DependencyProperty RefVisualTargetPresentationSourceProperty = DependencyProperty.RegisterAttached("RefVisualTargetPresentationSource", typeof(VisualTargetPresentationSource),
            typeof(VisualTargetPresentationSourceOptions), new PropertyMetadata(null, null));
        /// <summary>
        /// 获取关联VisualTarget
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static VisualTargetPresentationSource GetRefVisualTargetPresentationSource(DependencyObject obj)
        {
            return (VisualTargetPresentationSource)obj.GetValue(RefVisualTargetPresentationSourceProperty);
        }
        /// <summary>
        /// 设置关联VisualTarget
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="value"></param>
        public static void SetIsRefVisualTargetPresentationSource(DependencyObject obj, VisualTargetPresentationSource value)
        {
            obj.SetValue(RefVisualTargetPresentationSourceProperty, value);
        }
        #endregion
    }
}
