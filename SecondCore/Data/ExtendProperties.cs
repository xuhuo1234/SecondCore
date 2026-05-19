using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    /// <summary>
    /// 扩展对象
    /// </summary>
    public class ExtendProperties:Dictionary<object,object>
    {
     
        /// <summary>
        /// 数据转换类
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <returns></returns>
        private static T ConvertValue<T>(object value)
        {
            if (value == null)
                return default(T);
            if (value is T tValue)
            {
                return tValue;
            }
            if (value is ValueType && typeof(ValueType).IsAssignableFrom(typeof(T)))
            {
                return (T)Convert.ChangeType(value, typeof(T));
            }
            else if (typeof(ValueType).IsInstanceOfType(value) && typeof(string) == typeof(T))
            {
                return (T)(object)value?.ToString();
            }
            return default(T);
        }
        /// <summary>
        /// 获取指定参数对应值
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public object GetValue(object key)
        {
            if (key == null)
                return null;
            this.TryGetValue(key, out object value);
            return value;
        }
        /// <summary>
        /// 获取指定参数值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        public T GetValue<T>(object key)
        {
            var value = GetValue(key);
            return ConvertValue<T>(value);
        }
        /// <summary>
        /// 更新指定Id的数据
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void PutValue(object key, object value)
        {
            if (key == null)
                return;
            this[key] = value;
        }
    }
}
