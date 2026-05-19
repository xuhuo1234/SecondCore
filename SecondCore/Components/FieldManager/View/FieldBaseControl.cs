using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace SecondCore.Components
{
    public  class FieldBaseControl:UserControl
    {
        #region 属性封装
        public static readonly DependencyProperty ConditionShowItemProperty =
DependencyProperty.Register("ConditionShowItem", typeof(ConditionShowItem), typeof(FieldBaseControl), new FrameworkPropertyMetadata(null, null));
        /// <summary>
        ///条件显示项
        /// </summary>
        public ConditionShowItem ConditionShowItem
        {
            get
            {
                return (ConditionShowItem)GetValue(ConditionShowItemProperty);
            }
            set
            {
                SetValue(ConditionShowItemProperty, value);
            }
        }
        public static readonly DependencyProperty FieldValuePathProperty =
DependencyProperty.Register("FieldValuePath", typeof(string), typeof(FieldBaseControl), new FrameworkPropertyMetadata(null, null));

        /// <summary>
        ///字段值路径
        /// </summary>
        public string FieldValuePath
        {
            get
            {
                return (string)GetValue(FieldValuePathProperty);
            }
            set
            {
                SetValue(FieldValuePathProperty, value);
            }
        }

        public static readonly DependencyProperty FieldsSourceProperty =
DependencyProperty.Register("FieldsSource", typeof(IEnumerable<object>), typeof(FieldBaseControl), new FrameworkPropertyMetadata(null, null));

        /// <summary>
        ///字段集合信息
        /// </summary>
        public IEnumerable<object> FieldsSource
        {
            get
            {
                return (IEnumerable<object>)GetValue(FieldsSourceProperty);
            }
            set
            {
                SetValue(FieldsSourceProperty, value);
            }
        }


        public static readonly DependencyProperty FiledValueChangedProperty =
DependencyProperty.Register("FiledValueChanged", typeof(IFieldValueChanged), typeof(FieldBaseControl), new FrameworkPropertyMetadata(null, null));

        /// <summary>
        ///字段值选项变化
        /// </summary>
        public IFieldValueChanged FiledValueChanged
        {
            get
            {
                return (IFieldValueChanged)GetValue(FiledValueChangedProperty);
            }
            set
            {
                SetValue(FiledValueChangedProperty, value);
            }
        }
        #endregion
    }
}
