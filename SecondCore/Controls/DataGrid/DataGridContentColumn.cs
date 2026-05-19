using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SecondCore.Controls
{
    /// <summary>
    /// 内容管理列
    /// </summary>
    public class DataGridContentColumn : DataGridTemplateColumn
    {
        public DataGridContentColumn()
        {
            this.CellTemplate = GetDefaultTemplate();
        }
        /// <summary>
        /// 绑定相关
        /// </summary>
        public virtual BindingBase Binding { get; set; }

        #region 重写方法
        protected override FrameworkElement GenerateElement(DataGridCell cell, object dataItem)
        {
            if (CellTemplate != null)
            {
                return GetCurrentElement();
            }
            return base.GenerateElement(cell, dataItem);
        }

        protected override FrameworkElement GenerateEditingElement(DataGridCell cell, object dataItem)
        {
            if (CellTemplate != null)
            {
                return GetCurrentElement();
            }
            return base.GenerateEditingElement(cell, dataItem);
        }
        /// <summary>
        /// 获取默认的当前元素
        /// </summary>
        /// <returns></returns>
        private FrameworkElement GetCurrentElement()
        {
            if (CellTemplate != null)
            {
                var el = CellTemplate.LoadContent() as FrameworkElement;
                var contentControl = el as ContentControl;
                if (contentControl != null)
                {
                    contentControl.Height = double.NaN;
                    contentControl.VerticalAlignment = VerticalAlignment.Stretch;
                    contentControl.HorizontalAlignment = HorizontalAlignment.Stretch;
                    contentControl.VerticalContentAlignment = VerticalAlignment.Stretch;
                    contentControl.HorizontalContentAlignment = HorizontalAlignment.Stretch;
                    contentControl.Padding = new Thickness(0);
                    contentControl.SetBinding(ContentControl.ContentProperty, Binding);
                    contentControl.SetValue(ContentControl.ContentTemplateSelectorProperty, this.CellTemplateSelector);
                    Binding binding = new Binding("Content.TemplateRefresh") { Mode = BindingMode.OneWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged, Source = contentControl };
                    contentControl.SetBinding(DataTemplateOptions.OnTemplateSelectorRefreshProperty, binding);

                }
                return el;
            }
            return null;
        }
        #endregion
        /// <summary>
        /// 获取默认模板
        /// </summary>
        /// <returns></returns>
        protected virtual DataTemplate GetDefaultTemplate()
        {
            DataTemplate temp = new DataTemplate();
            FrameworkElementFactory root = new FrameworkElementFactory(typeof(ContentControl));
            root.Name = "Part_Content";
            if (Binding != null)
            {
                root.SetBinding(ContentControl.ContentProperty, Binding);
            }
            temp.VisualTree = root;
            //对模板进行密封
            temp.Seal();
            return temp;
        }
    }
}
