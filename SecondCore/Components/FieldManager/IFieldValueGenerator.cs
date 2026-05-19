using System;

namespace SecondCore.Components
{
    /// <summary>
    /// 字段值生成器
    /// </summary>
    public interface IFieldValueGenerator
    {
        object GetValue(object element, FieldElement orderElement);
    }
    /// <summary>
    /// 字段值生成器
    /// </summary>
    public class FieldValueGenerator : IFieldValueGenerator
    {
        public virtual object GetValue(object element, FieldElement orderElement)
        {
            return element;
        }
    }
    /// <summary>
    /// 字段值转换器
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class FieldValueGenerator<T> : IFieldValueGenerator
    {
        protected Func<T, FieldElement, object> m_Func;
        public FieldValueGenerator(Func<T, FieldElement, object> func)
        {
            m_Func = func;
        }
        public FieldValueGenerator()
        {
        }
        public object GetValue(object element, FieldElement fieldElement)
        {
            if (element is T)
                return GetValueImpl((T)element, fieldElement);
            return element;
        }
        protected virtual object GetValueImpl(T element, FieldElement fieldElement)
        {
            return m_Func?.Invoke(element, fieldElement);
        }
    }
    /// <summary>
    /// 字段值转换器
    /// </summary>
    public class AutoFieldValueGenerator : IFieldValueGenerator
    {
        public AutoFieldValueGenerator()
        {
        }
        public object GetValue(object element, FieldElement fieldElement)
        {
            return GetValueImpl(element, fieldElement);
        }

        protected virtual object GetValueImpl(object element, FieldElement fieldElement)
        {
            //默认空字符串
            object defaultValue = string.Empty;
            if (element == null)
                return defaultValue;
            var itemMap = FieldItemMapCache.GetField(element.GetType(), fieldElement.Field);
            if (itemMap == null)
                return defaultValue;
            var value = itemMap.GetValue(element);
            if (value == null)
                return defaultValue;
            if(itemMap.ValueConverter!=null)
            {
               return itemMap.ValueConverter.Convert(itemMap.PropertyInfo,value);
            }
            return value;
        }
    }
}
