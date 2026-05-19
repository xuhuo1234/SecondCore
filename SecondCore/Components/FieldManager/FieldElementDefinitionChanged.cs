using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;
using SecondCore.Controls;
using SecondCore.Data;
using SecondCore.Utils;

namespace SecondCore.Components
{
    /// <summary>
    /// 字段定义过滤模块转换
    /// </summary>
    public class FieldElementDefinitionChanged: IFieldValueChanged
    {
        public void FieldChanged(ListBoxItem listBoxItem)
        {
            FieldFilterElement item = listBoxItem?.DataContext as FieldFilterElement;
            if (item == null)
                return;
            ConditionShowItem csi =VisualUtils.FindVisualParent< FieldBaseControl >(listBoxItem,true)?.ConditionShowItem;
            csi?.BeginInEdit();
            try
            {
                var enable = item.Field != null && item.Field != "无";
                if (item != null)
                {
                    var fieldDescription = (item.FieldDescription as FieldElementDefinition)?.ValueType ?? string.Empty;
                    #region 处理操作下拉框
                    var operateCombox = listBoxItem.Template?.FindName("ComOperate", listBoxItem) as ComboBox;
                    if (operateCombox != null)
                    {
                        if (enable)
                        {
                            List<DisplayItem<PredicateType>> itemsSource = new List<DisplayItem<PredicateType>>();
                            if (fieldDescription == "数值")
                            {
                                itemsSource = PredicateTypeManager.GetValueTypeOperators();
                            }
                            else if (fieldDescription == "非数值")
                            {
                                itemsSource = PredicateTypeManager.GetStringOperators();
                            }
                            operateCombox.ItemsSource = itemsSource;
                            if (itemsSource.Count != 0)
                            {
                                operateCombox.SelectedValue = (itemsSource.FirstOrDefault(d => d.Value == item.PredicateType)
                                    ?? itemsSource.FirstOrDefault())?.Value;
                            }
                            else
                            {
                                operateCombox.SelectedValue = PredicateType.Equal;
                            }
                            operateCombox.IsEnabled = enable;
                        }
                        else
                        {
                            operateCombox.ItemsSource = null;
                            operateCombox.SelectedValue = PredicateType.Equal;
                            operateCombox.IsEnabled = enable;
                        }
                    }
                    #endregion
                    var valueCombox = listBoxItem.Template?.FindName("ComOperateValue", listBoxItem) as ComboBox;
                    if (valueCombox != null)
                    {
                        if (enable)
                        {
                            //控制控件输入
                            if (fieldDescription == "数值")
                            {
                                valueCombox.SetValue(TextInputControl.TextInputModeProperty, TextInputMode.Decimal);
                            }
                            else if (fieldDescription == "非数值")
                            {
                                valueCombox.SetValue(TextInputControl.TextInputModeProperty, TextInputMode.None);
                            }
                            valueCombox.Text = item.OperatorValue?.ToString() ?? string.Empty;
                        }
                        else
                        {
                            valueCombox.Text = string.Empty;
                        }
                        BindingExpression bindingExpression = valueCombox.GetBindingExpression(ComboBox.TextProperty);
                        if (bindingExpression != null && bindingExpression.IsDirty)
                        {
                            bindingExpression.UpdateSource();
                        }
                        valueCombox.IsEnabled = enable;
                    }
                }
            }
            finally
            {
                csi?.EndInEdit();
            }
            if(item.Field=="无")
            {
                csi.RaiseInfoChanged();
            }
        }
    }
}
