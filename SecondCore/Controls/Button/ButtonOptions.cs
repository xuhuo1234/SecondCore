using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using SecondCore.Utils;

namespace SecondCore.Controls
{
    /// <summary>
    /// Button功能选项
    /// </summary>
    public class ButtonOptions
    {
        #region 子对象CheckBox控制
        public static readonly DependencyProperty SelectTypeProperty =
          DependencyProperty.RegisterAttached("SelectType", typeof(SelectType), typeof(ButtonOptions), new PropertyMetadata(SelectType.UnDefine, OnSelectTypeChanged));
        [AttachedPropertyBrowsableForType(typeof(Button))]
        public static SelectType GetSelectType(DependencyObject dp)
        {
            return (SelectType)dp.GetValue(SelectTypeProperty);
        }
        [AttachedPropertyBrowsableForType(typeof(Button))]
        public static void SetSelectType(DependencyObject dp, SelectType value)
        {
            dp.SetValue(SelectTypeProperty, value);
        }
        public static readonly DependencyProperty CheckBoxContainerProperty =
         DependencyProperty.RegisterAttached("CheckBoxContainer", typeof(UIElement), typeof(ButtonOptions), new PropertyMetadata(null));
        [AttachedPropertyBrowsableForType(typeof(Button))]
        public static UIElement GetCheckBoxContainer(DependencyObject dp)
        {
            return (UIElement)dp.GetValue(CheckBoxContainerProperty);
        }
        [AttachedPropertyBrowsableForType(typeof(Button))]
        public static void SetCheckBoxContainer(DependencyObject dp, UIElement value)
        {
            dp.SetValue(CheckBoxContainerProperty, value);
        }

        public static void OnSelectTypeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            Button button = d as Button;
            if (button == null)
                return;
            var selectType = (SelectType)e.NewValue;
            button.Click -= Button_Click;
            if (selectType != SelectType.UnDefine)
            {
                button.Click += Button_Click;
            }
        }

        private static void Button_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button == null)
                return;
            try
            {
              
                SetCheckChangeProceed(button, true);
                var container = GetCheckBoxContainer(button);
                if (container == null)
                    return;
                var checkBoxes =VisualUtils.FindVisualChildren< CheckBox >(container);
                var selectType = GetSelectType(button);
                if (selectType == SelectType.UnDefine)
                    return;
                Func<CheckBox, bool> calcValue = (c) => false;
                if (selectType == SelectType.All)
                {
                    calcValue = (c) => true;
                }
                else if (selectType == SelectType.Inverse)
                {
                    calcValue = (c) => c.IsChecked != true;
                }
                foreach (var checkBox in checkBoxes)
                {
                    if (selectType == SelectType.Inverse && !GetCanInverse(checkBox))
                        continue;
                    checkBox.IsChecked = calcValue(checkBox);
                }
            }
            finally
            {
                SetCheckChangeProceed(button, false);
            }
        }

        public static readonly DependencyProperty CanInverseProperty =
        DependencyProperty.RegisterAttached("CanInverse", typeof(bool), typeof(ButtonOptions), new PropertyMetadata(true));
        public static bool GetCanInverse(DependencyObject dp)
        {
            return (bool)dp.GetValue(CanInverseProperty);
        }
        public static void SetCanInverse(DependencyObject dp, bool value)
        {
            dp.SetValue(CanInverseProperty, value);
        }

        /// <summary>
        /// 选择变化是否在进行中
        /// </summary>
        public static readonly DependencyProperty CheckChangeProceedProperty =
      DependencyProperty.RegisterAttached("CheckChangeProceed", typeof(bool), typeof(ButtonOptions), new PropertyMetadata(false));
        public static bool GetCheckChangeProceed(DependencyObject dp)
        {
            return (bool)dp.GetValue(CheckChangeProceedProperty);
        }
        public static void SetCheckChangeProceed(DependencyObject dp, bool value)
        {
            dp.SetValue(CheckChangeProceedProperty, value);
        }
        #endregion

        #region Icon相关信息
        public static readonly DependencyProperty IconProperty =
   DependencyProperty.RegisterAttached("Icon", typeof(object), typeof(ButtonOptions), new FrameworkPropertyMetadata(null));

        /// <summary>
        /// 设置图标
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static object GetIcon(DependencyObject obj)
        {
            return obj.GetValue(IconProperty) as object;
        }
        /// <summary>
        /// 获取图标
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="value"></param>
        public static void SetIcon(DependencyObject obj, object value)
        {
            obj.SetValue(IconProperty, value);
        }
        public static readonly DependencyProperty IconFontSizeProperty =
  DependencyProperty.RegisterAttached("IconFontSize", typeof(double), typeof(ButtonOptions), new FrameworkPropertyMetadata(13d));

        /// <summary>
        /// 设置图标字体大小
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static double GetIconFontSize(DependencyObject obj)
        {
            WaterTextBox dd = new WaterTextBox();
            return (double)obj.GetValue(IconFontSizeProperty);
        }
        /// <summary>
        /// 获取图标字体大小
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="value"></param>
        public static void SetIconFontSize(DependencyObject obj, double value)
        {
            obj.SetValue(IconFontSizeProperty, value);
        }
        public static readonly DependencyProperty IconWidthProperty =
  DependencyProperty.RegisterAttached("IconWidth", typeof(double), typeof(ButtonOptions), new FrameworkPropertyMetadata(20d));

        /// <summary>
        /// 设置图标宽度
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static double GetIconWidth(DependencyObject obj)
        {
            return (double)obj.GetValue(IconWidthProperty);
        }
        /// <summary>
        /// 获取图标宽度
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="value"></param>
        public static void SetIconWidth(DependencyObject obj, double value)
        {
            obj.SetValue(IconWidthProperty, value);
        }
        #endregion

        #region 是否选中
        public static readonly DependencyProperty IsSelectedProperty =
     DependencyProperty.RegisterAttached("IsSelected", typeof(bool), typeof(ButtonOptions), new PropertyMetadata(false));
        public static bool GetIsSelected(DependencyObject dp)
        {
            return (bool)dp.GetValue(IsSelectedProperty);
        }
        public static void SetIsSelected(DependencyObject dp, bool value)
        {
            dp.SetValue(IsSelectedProperty, value);
        }
        #endregion

        #region 点击清空
        public static readonly DependencyProperty ClearContainerProperty =
       DependencyProperty.RegisterAttached("ClearContainer", typeof(UIElement), typeof(ButtonOptions), new PropertyMetadata(null, OnClearContainerChanged));
        [AttachedPropertyBrowsableForType(typeof(TextBox))]
        public static UIElement GetClearContainer(DependencyObject dp)
        {
            return (UIElement)dp.GetValue(ClearContainerProperty);
        }
        [AttachedPropertyBrowsableForType(typeof(TextBox))]
        public static void SetClearContainer(DependencyObject dp, UIElement value)
        {
            dp.SetValue(ClearContainerProperty, value);
        }
        public static void OnClearContainerChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            Button button = d as Button;
            if (button == null)
                return;
            button.Click -= Clear_Click;
            if (e.NewValue != null)
            {
                button.Click += Clear_Click;
            }
        }
        private static void Clear_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button == null)
                return;
            try
            {
                var useTextBox = GetClearContainer(button) as TextBox;
                if (useTextBox != null)
                {
                    useTextBox.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                Debug.Write(ex.Message);
            }
        }
        #endregion
    }
    /// <summary>
    /// 选择类型
    /// </summary>
    public enum SelectType
    {
        UnDefine,
        All,
        None,
        Inverse
    }
}
