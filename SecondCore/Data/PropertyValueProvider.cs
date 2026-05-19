using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    /// <summary>
    /// 属性值提供器
    /// </summary>
    public abstract class PropertyValueProvider
    {
        public abstract bool Contains(string propertyId);
        public abstract object GetValue(object item, string propertyId);
        public abstract bool TryGetValue(object item, string propertyId,out object value);
    }
    /// <summary>
    /// 属性值提供器
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class PropertyValueProvider<T> : PropertyValueProvider
    {
        #region 基类方法重写
        public override object GetValue(object item, string propertyId)
        {
            if (item is T t)
            {
                return GetValue(t, propertyId);
            }
            return null;
        }
        public override bool TryGetValue(object item, string propertyId, out object value)
        {
            if (item is T t)
            {
                return TryGetValue(t, propertyId, out value);
            }
            value = null;
            return false;
        }
        #endregion
        public abstract object GetValue(T item, string propertyId);

        public abstract bool TryGetValue(T item, string propertyId, out object value);
    }
}
