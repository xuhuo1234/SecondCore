using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Components
{
    [AttributeUsage(AttributeTargets.Property,AllowMultiple =false)]
    public class FieldValueGetterAttribute:Attribute
    {
        public FieldValueGetterAttribute()
        {
        }
        /// <summary>
        /// 字段名称
        /// </summary>
        public string FieldName { get; set; }
        /// <summary>
        /// 值转换器
        /// </summary>
        public Type ValueConverterType { get; set; }
        /// <summary>
        /// 获取属性对应字段名称
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        internal string GetFieldName(PropertyInfo info)
        {
            if (string.IsNullOrWhiteSpace(FieldName))
                return info.Name;
            return FieldName;
        }
    }
    /// <summary>
    /// FieldValueConverter字段值转换
    /// </summary>
    public interface IFieldValueConverter
    {
        object Convert(PropertyInfo pinfo, object value);
    }

    /// <summary>
    /// 可枚举类型转换成字符串信息相关
    /// </summary>
    public class EnumerableFieldValueConverter : IFieldValueConverter
    {
        public object Convert(PropertyInfo pinfo, object value)
        {
            if (value == null)
                return string.Empty;
            if(value is IEnumerable enumerable)
            {
               return string.Join(",", enumerable.OfType<object>());
            }
            return value;
        }
    }
    /// <summary>
    /// 值转换器工厂
    /// </summary>
    internal static class FieldValueConverterFactory
    {
        private readonly static Dictionary<int, IFieldValueConverter> m_DicData = new Dictionary<int, IFieldValueConverter>();
        public static IFieldValueConverter  Create(Type type)
        {
            if (type == null)
                return null;
            if(m_DicData.TryGetValue(type.GetHashCode(), out IFieldValueConverter converter))
            {
                return converter;
            }
            converter = Activator.CreateInstance(type) as IFieldValueConverter;
            m_DicData[type.GetHashCode()] = converter;
            return converter;
        }
    }
    #region 解析规则
    /*
     * 1、默认的所有公开属性均可以解析
     * 2、每个类型对应一个映射列表
     */
    #endregion
   

    /// <summary>
    /// 属性映射
    /// </summary>
    public class FieldItemMap
    {
        /// <summary>
        /// 关联属性源数据
        /// </summary>
        public PropertyInfo PropertyInfo { get; private set; }
        /// <summary>
        /// 表字段信息
        /// </summary>
        public string FieldName { get; set; }

        /// <summary>
        /// 字段值转换对象
        /// </summary>
        public IFieldValueConverter ValueConverter { get; set; }
        /// <summary>
        /// 创建属性映射
        /// </summary>
        /// <param name="pInfo"></param>
        /// <returns></returns>
        public static FieldItemMap CreateMap(PropertyInfo pInfo)
        {
            if (pInfo.GetMethod != null && pInfo.GetMethod.GetParameters().Length > 0)
                return null;
            FieldItemMap propertyMap = new FieldItemMap();
            var fieldAttributeInfo = pInfo.GetCustomAttribute<FieldValueGetterAttribute>(true);
            if (fieldAttributeInfo == null)
            {
                propertyMap.FieldName = pInfo.Name;
            }
            else
            {
                propertyMap.FieldName = fieldAttributeInfo.GetFieldName(pInfo) ?? pInfo.Name;
                propertyMap.ValueConverter = FieldValueConverterFactory.Create(fieldAttributeInfo.ValueConverterType);
            }
            propertyMap.PropertyInfo = pInfo;

            propertyMap.InitDelegateProperty(pInfo);
            return propertyMap;
        }
      

        #region 委托取值相关
        private Func<object, object> m_Getter;
        public void InitDelegateProperty(PropertyInfo propertyInfo)
        {
            m_Getter = CreateGetter(propertyInfo);
        }
        /// <summary>
        /// 获取实例的值
        /// </summary>
        /// <param name="instance"></param>
        /// <returns></returns>
        public object GetValue(object instance)
        {
            return m_Getter?.Invoke(instance);
        }
        #endregion

        #region 转换反射属性对象
        /// <summary>
        /// 生成Get方法委托
        /// </summary>
        /// <param name="propertyInfo"></param>
        /// <returns></returns>
        public static Func<object, object> CreateGetter(PropertyInfo propertyInfo)
        {
            if (!propertyInfo.CanRead)
                return null;
            var source = Expression.Parameter(typeof(Object), "p");
            var body_objToType = Expression.Convert(source, propertyInfo.DeclaringType);
            MethodInfo getMethodInfo = propertyInfo.GetGetMethod(false);
            MethodCallExpression getPropertyValue = Expression.Call(body_objToType, getMethodInfo);
            var useValue = Expression.Convert(getPropertyValue, typeof(object));
            return Expression.Lambda<Func<object, object>>(useValue, source).Compile();
        }
        #endregion
    }

    /// <summary>
    /// 对象映射缓存
    /// </summary>
    public class FieldItemMapCache
    {
        private readonly static Dictionary<int, FieldItemMap> m_FieldMap = new Dictionary<int, FieldItemMap>();
        private readonly static Dictionary<int, List<FieldItemMap>> m_TypeFieldsMap = new Dictionary<int, List<FieldItemMap>>();
        private readonly static Dictionary<int, Dictionary<string,FieldItemMap>> m_TypeFieldsNameMap = new Dictionary<int, Dictionary<string, FieldItemMap>>();
        /// <summary>
        /// 初始化类型的属性字典
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private static List<FieldItemMap> InitFields(Type type)
        {
            var properties = new List<FieldItemMap>();
            var dicProperties = new Dictionary<string,FieldItemMap>();
            var pInfos = type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            foreach (var propertyInfo in pInfos)
            {
                FieldItemMap propertyMap = FieldItemMap.CreateMap(propertyInfo);
                if (propertyMap != null)
                {
                    properties.Add(propertyMap);
                    dicProperties[propertyMap.FieldName] = propertyMap;
                    m_FieldMap[propertyInfo.GetHashCode()] = propertyMap;
                }
            }
            m_TypeFieldsMap[type.GetHashCode()] = properties;
            m_TypeFieldsNameMap[type.GetHashCode()] = dicProperties;
            return properties;
        }

        /// <summary>
        /// 获取类型可关联的字段信息
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static List<FieldItemMap> GetFields(Type type)
        {
            var hashCode = type.GetHashCode();
            if (m_TypeFieldsMap.TryGetValue(hashCode, out List<FieldItemMap> properties))
            {
                return properties ?? new List<FieldItemMap>();
            }
            else
            {
                properties = InitFields(type);
                return properties;
            }
        }
        /// <summary>
        /// 获取字段名称(如果没打标记，则返回属性本身名称)
        /// </summary>
        /// <param name="propertyInfo"></param>
        /// <returns></returns>
        public static FieldItemMap GetField(PropertyInfo propertyInfo)
        {
            if (m_FieldMap.TryGetValue(propertyInfo.GetHashCode(), out FieldItemMap fieldName))
            {
                return fieldName;
            }
            var typeCode = propertyInfo.DeclaringType?.GetHashCode();
            if (typeCode == null)
                return null;
            if (!m_TypeFieldsMap.ContainsKey(typeCode.Value))
            {
                InitFields(propertyInfo.DeclaringType);
            }
            m_FieldMap.TryGetValue(propertyInfo.GetHashCode(), out fieldName);
            return fieldName;
        }

        /// <summary>
        /// 获取字段名称
        /// </summary>
        ///  <typeparam name="I"></typeparam>
        /// <typeparam name="T"></typeparam>
        /// <param name="propertyExpression"></param>
        /// <returns></returns>
        public static FieldItemMap GetField<I, T>(Expression<Func<I, T>> propertyExpression)
        {
            var memberExpression = (propertyExpression.Body) as MemberExpression;
            if (memberExpression == null)
                return null;
            var member = memberExpression.Member as PropertyInfo;
            return GetField(member);
        }

        /// <summary>
        /// 获取字段映射信息
        /// </summary>
        /// <param name="type"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public static FieldItemMap GetField(Type type,string fieldName)
        {
            if (type == null || string.IsNullOrWhiteSpace(fieldName))
                return null;
            if (!m_TypeFieldsNameMap.ContainsKey(type.GetHashCode()))
            {
                InitFields(type);
            }
            m_TypeFieldsNameMap.TryGetValue(type.GetHashCode(), out Dictionary<string, FieldItemMap> dicData);
            if(dicData!=null)
            {
                dicData.TryGetValue(fieldName, out FieldItemMap itemMap);
                return itemMap;
            }
            return null;
        }
    }
}
