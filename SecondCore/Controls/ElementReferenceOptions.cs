using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace SecondCore.Controls
{
    public interface IElementContainer
    {
        Visual Element { get; set; }
    }
    public class ElementReferenceOptions
    {
        #region 提示内容
        public static readonly DependencyProperty ElementContainerProperty =
        DependencyProperty.RegisterAttached("ElementContainer", typeof(object), typeof(ElementReferenceOptions), new PropertyMetadata(null, OnElementContainerChanged));

        /// <summary>
        /// 设置元素容器
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static object GetElementContainer(DependencyObject obj)
        {
            return obj.GetValue(ElementContainerProperty) as object;
        }
        /// <summary>
        /// 获取元素容器
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="value"></param>
        public static void SetElementContainer(DependencyObject obj, object value)
        {
            obj.SetValue(ElementContainerProperty, value);
        }
        public static void OnElementContainerChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            Visual visual = d as Visual;
            if (visual == null)
                return;
            var oldContainer = e.OldValue as IElementContainer;
            if(oldContainer!=null)
            {
                oldContainer.Element = null;
            }

            var newContainer = e.NewValue as IElementContainer;
            if (newContainer != null)
            {
                newContainer.Element = visual;
            }
        }
        #endregion
    }
}
