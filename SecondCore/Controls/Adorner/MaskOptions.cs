using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Threading;

namespace SecondCore.Controls
{
    public class MaskOptions
    {
        /*
         * 1、Show的时候判断显示模板，给控件添加装饰层
         * 2、通过数据模板去控制具体模板的显示
        */
        #region 附加属性
        /// <summary>
        /// 是否显示遮罩层
        /// </summary>
        public static readonly DependencyProperty IsShowProperty = DependencyProperty.RegisterAttached("IsShow",
          typeof(bool), typeof(MaskOptions), new PropertyMetadata(false, PropertyChanged));
        public static bool GetIsShow(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsShowProperty);
        }
        public static void SetIsShow(DependencyObject obj, object value)
        {
            obj.SetValue(IsShowProperty, value);
        }
        /// <summary>
        /// 手动控制蒙版隐藏
        /// </summary>
        public static readonly DependencyProperty  IsManualHideProperty = DependencyProperty.RegisterAttached("IsManualHide",
          typeof(bool), typeof(MaskOptions), new PropertyMetadata(false, PropertyChanged));
        public static bool GetIsManualHide(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsManualHideProperty);
        }
        public static void SetIsManualHide(DependencyObject obj, object value)
        {
            obj.SetValue(IsManualHideProperty, value);
        }
        /// <summary>
        /// 遮罩模板
        /// </summary>
        public static readonly DependencyProperty MaskTemplateProperty = DependencyProperty.RegisterAttached("MaskTemplate",
          typeof(ControlTemplate), typeof(MaskOptions), new PropertyMetadata(null, null));
        public static ControlTemplate GetMaskTemplate(DependencyObject obj)
        {
            return obj.GetValue(MaskTemplateProperty) as ControlTemplate;
        }
        public static void SetMaskTemplate(DependencyObject obj, ControlTemplate value)
        {
            obj.SetValue(MaskTemplateProperty, value);
        }

        /// <summary>
        /// 默认Adorner
        /// </summary>
        public static readonly DependencyProperty MaskAdornerProperty = DependencyProperty.RegisterAttached("MaskAdorner",
          typeof(MaskAdorner), typeof(MaskOptions), new PropertyMetadata(null, null));
        public static MaskAdorner GetMaskAdorner(DependencyObject obj)
        {
            return obj.GetValue(MaskAdornerProperty) as MaskAdorner;
        }
        public static void SetMaskAdorner(DependencyObject obj, MaskAdorner value)
        {
            obj.SetValue(MaskAdornerProperty, value);
        }
        #endregion

        private static void PropertyChanged(DependencyObject sender,DependencyPropertyChangedEventArgs args )
        {
            UIElement uiElement = sender as UIElement;
            if (uiElement == null)
                return;
            if (args.Property != IsShowProperty)
                return;
            AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(uiElement);
            if (adornerLayer == null)
            {
                uiElement.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() => {
                    adornerLayer = AdornerLayer.GetAdornerLayer(uiElement);
                    ControlAdorner(adornerLayer, uiElement, (bool)args.NewValue);
                }));
                return;
            }
            else
            {
                ControlAdorner(adornerLayer, uiElement, (bool)args.NewValue);
            }
        }

        private static void ControlAdorner(AdornerLayer adornerLayer, UIElement uiElement,bool show)
        {
            if (adornerLayer == null)
                return;
            MaskAdorner adorner = uiElement.ReadLocalValue(MaskAdornerProperty) as MaskAdorner;
            if (show)
            {
                if (adorner == null)
                {
                    ControlTemplate maskTemplate = MaskOptions.GetMaskTemplate(uiElement);
                    if (maskTemplate == null)
                        return;

                    adorner = new MaskAdorner(uiElement, maskTemplate);
                    SetMaskAdorner(uiElement, adorner);
                    adorner.MouseLeave += Adorner_MouseLeave;
                    adornerLayer.Add(adorner);
                }
                else
                {
                    adornerLayer.Add(adorner);
                }
            }
            else if (!show && adorner != null)
            {
                adorner.MouseLeave -= Adorner_MouseLeave;
                adornerLayer.Remove(adorner);
                SetMaskAdorner(uiElement, null);
            }
        }
        private static void Adorner_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            MaskAdorner adorner = sender as MaskAdorner;
            if (adorner == null)
                return;
            if (MaskOptions.GetIsManualHide(adorner.AdornedElement))
            {
                //如果是手动隐藏，则不自动配置
                return;
            }

            MaskOptions.SetIsShow(adorner.AdornedElement, false);
        }

    
    }
}
