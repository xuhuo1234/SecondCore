using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace SecondCore.Controls
{
    /// <summary>
    /// 自解析多值下拉选项
    /// </summary>
    public class SelfResolveMultiCombobox : ListBox
    {
        static SelfResolveMultiCombobox()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(SelfResolveMultiCombobox),
              new FrameworkPropertyMetadata(typeof(SelfResolveMultiCombobox)));
        }
        #region 正式属性值相关
        /// <summary>
        /// 显示文本信息
        /// </summary>
        public static readonly DependencyProperty DisplayTextProperty =
            DependencyProperty.Register("DisplayText", typeof(string), typeof(SelfResolveMultiCombobox));
        /// <summary>
        /// 显示文本信息
        /// </summary>
        public string DisplayText
        {
            get { return (string)GetValue(DisplayTextProperty); }
            set { SetValue(DisplayTextProperty, value); }
        }
        /// <summary>
        /// 是否下拉打开
        /// </summary>
        public static readonly DependencyProperty IsDropDownOpenProperty =
            DependencyProperty.Register("IsDropDownOpen", typeof(bool), typeof(SelfResolveMultiCombobox));
        /// <summary>
        /// 是否下拉打开
        /// </summary>
        public bool IsDropDownOpen
        {
            get { return (bool)GetValue(IsDropDownOpenProperty); }
            set { SetValue(IsDropDownOpenProperty, value); }
        }
        public static readonly DependencyProperty DataItemProperty =
DependencyProperty.Register("DataItem", typeof(object), typeof(SelfResolveMultiCombobox), new FrameworkPropertyMetadata(null, DataItemChangedCallback));
        
        /// <summary>
        /// 数据源信息
        /// </summary>
        public object DataItem
        {
            get
            {
                return GetValue(DataItemProperty);
            }
            set
            {
                SetValue(DataItemProperty, value);
            }
        }
        /// <summary>
        /// 数据源信息控制
        /// </summary>
        /// <param name="d"></param>
        /// <param name="e"></param>
        private static void DataItemChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                var uc = d as SelfResolveMultiCombobox;
                if (uc == null|| uc.DataItemParser==null)
                    return;
                uc.DataItemParser?.OldDataItemRemoved(uc, e.OldValue);
                MultiComboboxSource comboboxSource = new MultiComboboxSource();
                uc.DataItemParser?.SourceDataItemChanged(uc, e.NewValue, comboboxSource);
                uc.ItemsSource = comboboxSource;
                comboboxSource.CheckItemChanged = uc.ChangeAction;
                uc.DisplayText = comboboxSource.CheckedDisplay;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.Write(ex.Message);
            }
        }
        /// <summary>
        /// 选择变化触发
        /// </summary>
        private void ChangeAction()
        {
            try
            {
                var innerSource = ItemsSource as MultiComboboxSource;
                if (innerSource == null)
                    return;
                DataItemParser?.SourceCheckedChanged(this, DataItem, innerSource);
                this.DisplayText = innerSource?.CheckedDisplay;
               
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.Write(ex.Message);
            }
        }

        public static readonly DependencyProperty DataItemParserProperty =
DependencyProperty.Register("DataItemParser", typeof(IMultiComboboxParse), typeof(SelfResolveMultiCombobox), new FrameworkPropertyMetadata(null, DataItemParserChangedCallback));
        /// <summary>
        /// 必要解析结构
        /// </summary>
        public IMultiComboboxParse DataItemParser 
        {
            get
            {
                return GetValue(DataItemParserProperty) as IMultiComboboxParse;
            }
            set
            {
                SetValue(DataItemParserProperty, value);
            }
        }
        /// <summary>
        /// 数据解析器方法变化触发
        /// </summary>
        /// <param name="d"></param>
        /// <param name="e"></param>
        private static void DataItemParserChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                var uc = d as SelfResolveMultiCombobox;
                if (uc == null)
                    return;
                uc.RefreshDataItem();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.Write(ex.Message);
            }
        }
        #region 刷新联动
        /// <summary>
        /// 刷新属性项信息
        /// </summary>
        public void RefreshDataItem()
        {
            if (DataItemParser == null)
                return;
            MultiComboboxSource comboboxSource = ItemsSource as MultiComboboxSource;
            if (comboboxSource == null)
            {
                comboboxSource = new MultiComboboxSource();
                ItemsSource = comboboxSource;
            }
            comboboxSource.Clear();
            DataItemParser?.SourceDataItemChanged(this, DataItem, comboboxSource);
            comboboxSource.CheckItemChanged = ChangeAction;
            DisplayText = comboboxSource.CheckedDisplay;
        }
        public static readonly DependencyProperty RefreshTokenProperty =
DependencyProperty.Register("RefreshToken", typeof(object), typeof(SelfResolveMultiCombobox), new FrameworkPropertyMetadata(null, RefreshTokenChangedCallback));

        /// <summary>
        /// 刷新标记,可手动控制刷新解析源
        /// </summary>
        public object RefreshToken
        {
            get
            {
                return GetValue(RefreshTokenProperty);
            }
            set
            {
                SetValue(RefreshTokenProperty, value);
            }
        }
        /// <summary>
        /// 刷新标记控制
        /// </summary>
        /// <param name="d"></param>
        /// <param name="e"></param>
        private static void RefreshTokenChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                var uc = d as SelfResolveMultiCombobox;
                if (uc == null)
                    return;
                uc.RefreshDataItem();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.Write(ex.Message);
            }
        } 
        #endregion
        #endregion
    }
    #region 内部对象
    /// <summary>
    /// 多值Combobox数据源
    /// </summary>
    public class MultiComboboxSource : ObservableCollection<MultiCheckDataItem>
    {
        public MultiComboboxSource()
        {
            #region 初始化相关信息
            this.CollectionChanged += (sender, e) =>
            {
                if (e.OldItems != null)
                {
                    foreach (INotifyPropertyChanged propertyObject in e.OldItems.OfType<INotifyPropertyChanged>())
                    {
                        propertyObject.PropertyChanged -= ItemPropertyChanged;
                    }
                }

                if (e.NewItems != null)
                {
                    foreach (INotifyPropertyChanged propertyObject in e.NewItems.OfType<INotifyPropertyChanged>())
                    {
                        propertyObject.PropertyChanged += ItemPropertyChanged;
                    }
                }
            };
            #endregion
        }
        private void ItemPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MultiCheckDataItem.IsChecked))
            {
                MultiCheckDataItem innerDataItem = sender as MultiCheckDataItem;

                if (innerDataItem != null && !m_InnerEdit)
                {
                    ManualItemChanged();
                }
            }
        }
        #region 内部编辑控制
        private bool m_InnerEdit = false;
        private void BeginInnerEdit()
        {
            m_InnerEdit = true;
        }
        private void EndInnerEdit()
        {
            m_InnerEdit = false;
        }
        #endregion

        /// <summary>
        /// 手动触发变化
        /// </summary>
        private void ManualItemChanged()
        {
            var checkedItems = this.Where(b => b.IsChecked == true).ToList();

            StringBuilder builder = new StringBuilder();
            var separation= GetSeparationChar();
            for (int i = 0; i < checkedItems.Count; i++)
            {
                builder.Append(checkedItems[i].Display);
                if (i< checkedItems.Count-1)
                {
                    builder.Append(separation);
                }
            }
            CheckedDisplay = builder == null ? string.Empty : builder.ToString();
            CheckItemChanged?.Invoke();
        }
        /// <summary>
        /// 选中项变化
        /// </summary>
        public Action CheckItemChanged { get; set; }



        private string m_CheckedDisplay;
        /// <summary>
        /// 选中项目显示
        /// </summary>
        public string CheckedDisplay
        {
            get { return this.m_CheckedDisplay; }
            set
            {
                this.m_CheckedDisplay = value;
                OnPropertyChanged(new PropertyChangedEventArgs(nameof(CheckedDisplay)));
            }
        }
        /// <summary>
        /// 更新选中项
        /// </summary>
        /// <param name="values"></param>
        public void UpdateCheckedItems(IEnumerable<object> values)
        {
            try
            {
                BeginInnerEdit();
                if (values == null)
                {
                    values = new List<object>();
                }
                StringBuilder builder = new StringBuilder();
                foreach (MultiCheckDataItem item in this)
                {
                    item.IsChecked = values.Contains(item.Display);
                }
                ManualItemChanged();
            }
            catch (Exception)
            {

            }
            finally
            {
                EndInnerEdit();
            }
        }
        /// <summary>
        /// 分割符信息
        /// </summary>
        public string SeparationChar { get; set; }

        private string GetSeparationChar()
        {
            if (string.IsNullOrWhiteSpace(SeparationChar))
                return ";";
            return SeparationChar;
        }
    }
    /// <summary>
    /// 内部元素对象
    /// </summary>
    public class MultiCheckDataItem : INotifyPropertyChanged
    {
        #region 实现接口
        public event PropertyChangedEventHandler PropertyChanged;
        /// <summary>
        /// 提交变更
        /// </summary>
        /// <param name="propertyName">变更属性名称</param>
        protected void RaisePropertyChanged(String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
        #endregion


        private bool m_IsChecked;
        /// <summary>
        /// 是否选中
        /// </summary>
        public bool IsChecked
        {
            get { return this.m_IsChecked; }
            set
            {
                this.m_IsChecked = value;
                RaisePropertyChanged(nameof(IsChecked));
            }
        }


        private string m_Display;
        /// <summary>
        /// 显示信息
        /// </summary>
        public string Display
        {
            get { return this.m_Display; }
            set
            {
                this.m_Display = value;
                RaisePropertyChanged(nameof(Display));
            }
        }
        /// <summary>
        /// 关联对象
        /// </summary>
        public object RefElement { get; set; }
    }
    #endregion

    /// <summary>
    /// 对象解析接口
    /// </summary>
    public interface IMultiComboboxParse
    {
        /// <summary>
        /// 绑定源数据发生变化触发
        /// </summary>
        /// <param name="multiCombobox"></param>
        /// <param name="dataItem"></param>
        /// <param name="source"></param>
        void SourceDataItemChanged(SelfResolveMultiCombobox multiCombobox,object dataItem, MultiComboboxSource source);
        /// <summary>
        /// 绑定源选项发生变化触发
        /// </summary>
        /// <param name="multiCombobox"></param>
        /// <param name="dataItem"></param>
        /// <param name="source"></param>
        void SourceCheckedChanged(SelfResolveMultiCombobox multiCombobox, object dataItem, MultiComboboxSource source);

        /// <summary>
        /// 旧数据移除触发发作
        /// </summary>
        /// <param name="multiCombobox"></param>
        /// <param name="oldDataItem"></param>
        /// <param name="source"></param>
        void OldDataItemRemoved(SelfResolveMultiCombobox multiCombobox, object oldDataItem);
    }
  
}
