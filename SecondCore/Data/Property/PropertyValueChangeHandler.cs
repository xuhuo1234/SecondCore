using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    /// <summary>
    /// 属性值改变委托
    /// </summary>
    /// <param name="property"></param>
    /// <param name="args"></param>
    public delegate void PropertyValueChangeHandler<T>(Property<T> property, PropertyValueChangeArgs args) where T: PropertyDefinition;
    /// <summary>
    /// 属性改变参数
    /// </summary>
    public class PropertyValueChangeArgs : EventArgs
    {
        public PropertyValueChangeArgs(string propertyId)
        {
            PropertyId = propertyId;
        }
        public PropertyValueChangeArgs(string propertyId,object oldValue,object newValue):this(propertyId)
        {
            OldValue = oldValue;
            NewValue = newValue;
        }
        /// <summary>
        /// 是否处理完成
        /// </summary>
        public bool Handled { get; set; }
        /// <summary>
        /// 属性Id
        /// </summary>
        public string PropertyId { get;private set; }
        /// <summary>
        /// 旧值
        /// </summary>
        public object OldValue { get; set; }
        /// <summary>
        /// 新值
        /// </summary>
        public object NewValue { get; set; }

    }
}
