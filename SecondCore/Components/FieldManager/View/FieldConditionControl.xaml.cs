using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using SecondCore.Utils;

namespace SecondCore.Components
{
    /// <summary>
    /// FieldConditionControl.xaml 的交互逻辑
    /// </summary>
    public partial class FieldConditionControl : FieldBaseControl
    {
        public FieldConditionControl()
        {
            InitializeComponent();
        }



        #region 事件封装

        private void ComOperateValue_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            ComboBox combox = sender as ComboBox;
            if (combox == null) return;

            if (e.Key == System.Windows.Input.Key.Enter)
            {
                BindingExpression bindingExpression = combox.GetBindingExpression(ComboBox.TextProperty);
                if (bindingExpression == null) return;

                bindingExpression.UpdateSource();
            }
        }

        private void ComOperateValue_LostFocus(object sender, RoutedEventArgs e)
        {
            ComboBox combox = sender as ComboBox;
            if (combox == null) return;

            BindingExpression bindingExpression = combox.GetBindingExpression(ComboBox.TextProperty);
            if (bindingExpression == null) return;
            if (bindingExpression.IsDirty)
            {
                //||!string.IsNullOrWhiteSpace(combox.Text)
                bindingExpression.UpdateSource();
            }
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox combox = sender as ComboBox;
            if (combox == null) return;
            var listBoxItem = VisualUtils.FindVisualParent<ListBoxItem>(combox);
            if (listBoxItem == null)
                return;
            FiledValueChanged?.FieldChanged(listBoxItem);
        }
        private void ListBoxItem_Loaded(object sender, RoutedEventArgs e)
        {
            ListBoxItem listBoxItem = sender as ListBoxItem;
            if (listBoxItem == null)
                return;
            FiledValueChanged?.FieldChanged(listBoxItem);
        }
        #endregion


    }
}
