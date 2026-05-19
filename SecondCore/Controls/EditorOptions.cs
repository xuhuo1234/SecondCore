using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SecondCore.Controls
{
    public  class EditorOptions
    {
        /// <summary>
        /// 是否处于编辑状态
        /// </summary>
        public static readonly DependencyProperty IsEditingProperty = DependencyProperty.RegisterAttached("IsEditing", typeof(bool),
            typeof(EditorOptions), new PropertyMetadata(false, null));
        /// <summary>
        /// 获取是否编辑
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static bool GetIsEditing(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsEditingProperty);
        }
        /// <summary>
        /// 设置是否编辑
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="value"></param>
        public static void SetIsEditing(DependencyObject obj, object value)
        {
            obj.SetValue(IsEditingProperty, value);
        }

        /// <summary>
        /// 是否监视编辑
        /// </summary>
        public static readonly DependencyProperty WatchEditingProperty = DependencyProperty.RegisterAttached("WatchEditing", typeof(bool),
            typeof(EditorOptions), new PropertyMetadata(false, OnWatchEditingChanged));
        /// <summary>
        /// 是否监视编辑状态
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static bool GetWatchEditing(DependencyObject obj)
        {
            return (bool)obj.GetValue(WatchEditingProperty);
        }
        /// <summary>
        /// 是否监视编辑状态
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="value"></param>
        public static void SetWatchEditing(DependencyObject obj, object value)
        {
            obj.SetValue(WatchEditingProperty, value);
        }
        public static void OnWatchEditingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            UIElement uiElement = d as UIElement;
            if (uiElement == null)
                return;
            var currentFlag = (bool)e.NewValue;
            //如果鼠标划入就进入编辑状态，有点儿语义上说不过取。暂时先这么定义。鼠标滑动称为预编辑状态比较合适
            uiElement.GotFocus -= UiElement_GotFocus;
            uiElement.LostFocus -= UiElement_LostFocus;
            uiElement.MouseEnter -= UiElement_MouseEnter;
            uiElement.MouseLeave -= UiElement_MouseLeave;
            if (currentFlag)
            {
                uiElement.GotFocus += UiElement_GotFocus;
                uiElement.LostFocus += UiElement_LostFocus;
                uiElement.MouseEnter += UiElement_MouseEnter;
                uiElement.MouseLeave += UiElement_MouseLeave;
                SetIsEditing(uiElement, uiElement.IsFocused);
            }
            else
            {
                SetIsEditing(uiElement, false);
            }
           
        }

        private static void UiElement_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            UIElement uiElement = sender as UIElement;
            if (uiElement == null)
                return;
            if(!uiElement.IsFocused)
            {
                SetIsEditing(uiElement, false);
            }
        }

        private static void UiElement_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {
            UIElement uiElement = sender as UIElement;
            if (uiElement == null)
                return;
            SetIsEditing(uiElement, true);
        }

        private static void UiElement_LostFocus(object sender, RoutedEventArgs e)
        {
            UIElement uiElement = sender as UIElement;
            if (uiElement == null)
                return;
            
            SetIsEditing(uiElement, false);

            //var dis = uiElement.Dispatcher;
            //dis.BeginInvoke(System.Windows.Threading.DispatcherPriority.Input,
            //    new Action(() =>
            //    {
            //        SetIsEditing(uiElement, false);

            //    }));
        }

        private static void UiElement_GotFocus(object sender, RoutedEventArgs e)
        {
            UIElement uiElement = sender as UIElement;
            if (uiElement == null)
                return;
            SetIsEditing(uiElement, true);
            var dis = uiElement.Dispatcher;
            //dis.BeginInvoke(System.Windows.Threading.DispatcherPriority.Input,
            //    new Action(() =>
            //    {
            //        SetIsEditing(uiElement, true);

            //    }));
        }
    }
}
