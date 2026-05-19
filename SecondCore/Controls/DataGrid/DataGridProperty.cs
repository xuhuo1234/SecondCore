using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SecondCore.Data;
namespace SecondCore.Controls
{
    // <summary>
    /// 单元格定义
    /// </summary>
    public class CellDefinition : PropertyDefinition
    {
        public override string ToString()
        {
            return Name?.ToString() ?? string.Empty;
        }
    }
    /// <summary>
    /// 单元格属性
    /// </summary>
    public class CellProperty : Property<CellDefinition>
    {
        public CellProperty(string propertyId) : base(propertyId)
        {

        }
        #region 模板选择器刷新控制

        private object m_TemplateRefresh;
        /// <summary>
        /// 控制刷新
        /// </summary>
        public object TemplateRefresh
        {
            get { return this.m_TemplateRefresh; }
            set
            {
                this.m_TemplateRefresh = value;
                RaisePropertyChanged(nameof(TemplateRefresh));
            }
        }
        /// <summary>
        /// 刷新控件模板
        /// </summary>
        public void RefreshTemplate()
        {
            TemplateRefresh = new object();
        }
        #endregion
        /// <summary>
        /// 显示控制
        /// </summary>
        public CellShowControl ShowControl { get; set; }
    }

    /// <summary>
    /// 单元格属性集合
    /// </summary>
    public class CellPropertySet : PropertySet<CellProperty, CellDefinition>
    {
        public CellPropertySet(object owner)
        {
            Owner = owner;
        }
        public object Owner { get; private set; }

        /// <summary>
        /// 根据定义信息初始化属性集合
        /// </summary>
        /// <param name="definitions"></param>
        public void InitSet(List<CellDefinition> definitions, Action<CellProperty, CellDefinition> callBack)
        {
            foreach (var definition in definitions)
            {
                var property = Put(definition.Id, null);
                property.InitDefinition(s => definition);
                if (property == null)
                    continue;
                callBack?.Invoke(property, definition);
                property.PropertyValueChanged -= OnPropertyValueChanged;
                property.PropertyValueChanged += OnPropertyValueChanged;
            }
        }

        protected virtual void OnPropertyValueChanged(Property<CellDefinition> property, PropertyValueChangeArgs args)
        {
            PropertyValueChanged?.Invoke(property, args);
        }

        /// <summary>
        /// 属性值发生变化
        /// </summary>
        public event PropertyValueChangeHandler<CellDefinition> PropertyValueChanged;
        /// <summary>
        /// 绑定属性值changed事件
        /// </summary>
        /// <param name="id"></param>
        public void BindingPropertyValueChanged(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return;
            var property = this[id];
            if (property == null)
                return;
            property.PropertyValueChanged -= OnPropertyValueChanged;
            property.PropertyValueChanged += OnPropertyValueChanged;
        }
    }
}
