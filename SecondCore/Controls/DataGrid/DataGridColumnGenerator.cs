using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;
using SecondCore.Data;

namespace SecondCore.Controls
{
    /// <summary>
    /// DataGrid动态列生成器
    /// </summary>
    public class DataGridColumnGenerator
    {
        /// <summary>
        /// 创建动态列
        /// </summary>
        /// <param name="dataGrid"></param>
        /// <param name="definitions"></param>
        /// <param name="propertyCollectionName">参数集合名称</param>
        ///  <param name="templateSelector">模板解析方式</param>
        public static List<DataGridColumn> CreateColumns(DataGrid dataGrid,
            IEnumerable<PropertyDefinition> definitions, string propertyCollectionName, DataTemplateSelector templateSelector)
        {
            return CreateColumns(dataGrid, definitions, propertyCollectionName, templateSelector, null);
        }

        /// <summary>
        /// 创建动态列
        /// </summary>
        /// <param name="dataGrid"></param>
        /// <param name="definitions"></param>
        /// <param name="propertyCollectionName">参数集合名称</param>
        ///  <param name="templateSelector">模板解析方式</param>
        ///   <param name="callBack">回调模板信息</param>
        public static List<DataGridColumn> CreateColumns(DataGrid dataGrid,
            IEnumerable<PropertyDefinition> definitions, string propertyCollectionName,
            DataTemplateSelector templateSelector, Action<DataGridContentColumn, PropertyDefinition> callBack)
        {
            List<DataGridColumn> columns = new List<DataGridColumn>();
            if (definitions == null)
                return columns;
            foreach (var definition in definitions)
            {
                string bindingPath = string.Format("{0}[{1}]", propertyCollectionName, definition.Id);
                Binding binding = new Binding(bindingPath);
                binding.ValidatesOnDataErrors = true;
                binding.Mode = BindingMode.TwoWay;
                //binding.ValidationRules.Add(new CommonValidate(definition.ValiateValue));
                var dataColumn = new DataGridContentColumn { Binding = binding, Header = definition.Name };
                dataColumn.CellTemplateSelector = templateSelector;
                dataColumn.MinWidth = 80;
                callBack?.Invoke(dataColumn, definition);
                dataGrid.Columns.Add(dataColumn);
                columns.Add(dataColumn);
            }

            return columns;

        }
    }
}
