using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Utils
{
    /// <summary>
    /// 对象克隆工具
    /// </summary>
    public static class ObjectCloneUtils
    {
        static ObjectCloneUtils()
        {
            InitMemberwiseClone();
        }
        #region 克隆缓存
        /// <summary>
        /// 浅克隆
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static T Clone<T>(T obj)
        {
            return (T)m_MemberwiseClone?.Invoke(obj);
        }
        private static Func<object, object> m_MemberwiseClone;
        /// <summary>
        /// 初始化浅克隆方法
        /// </summary>
        private static void InitMemberwiseClone()
        {
            var type = typeof(Object);
            var memberwiseClone = type.GetMethod("MemberwiseClone",
           BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
            var source = Expression.Parameter(typeof(Object), "p");
            var body_objToType = Expression.Convert(source, memberwiseClone.DeclaringType);
            MethodCallExpression cloneMethod = Expression.Call(body_objToType, memberwiseClone);
            var useValue = Expression.Convert(cloneMethod, typeof(object));
            m_MemberwiseClone = Expression.Lambda<Func<object, object>>(useValue, source).Compile();
        }



        #endregion

        #region 深克隆
        /// <summary>
        /// 深克隆
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <param name="useDefaultClone"></param>
        /// <returns></returns>
        public static T DeepClone<T>(T obj, bool useDefaultClone = true)
        {
            var method = GetDeepCloneMethod(obj.GetType());
            if (method != null)
            {
                return (T)method?.Invoke(obj);
            }
            else if (useDefaultClone)
            {
                return (T)DeepCloneInner(obj);
            }
            return default(T);
        }
        /// <summary>
        /// 内部深克隆方法
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        private static object DeepCloneInner(object obj)
        {
            MemoryStream stream = new MemoryStream();
            BinaryFormatter formatter = new BinaryFormatter();
            formatter.Serialize(stream, obj);
            stream.Position = 0;
            return formatter.Deserialize(stream);
        }
        private static Dictionary<Type, Func<object, object>> m_DeepCloneMap = new Dictionary<Type, Func<object, object>>();
        /// <summary>
        /// 获取深克隆方法
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private static Func<object, object> GetDeepCloneMethod(Type type)
        {
            var flag = m_DeepCloneMap.TryGetValue(type, out Func<object, object> method);
            if (!flag)
            {
                var deepClone = type.GetMethod("DeepClone", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
                if (deepClone != null)
                {
                    var source = Expression.Parameter(typeof(Object), "p");
                    var body_objToType = Expression.Convert(source, deepClone.DeclaringType);
                    MethodCallExpression cloneMethod = Expression.Call(body_objToType, deepClone);
                    var useValue = Expression.Convert(cloneMethod, typeof(object));
                    var deep = Expression.Lambda<Func<object, object>>(useValue, source).Compile();
                    m_DeepCloneMap[type] = deep;
                    return deep;
                }
                else
                {
                    //如果没有DeepClone直接赋值null,为了下一次查询时容易读到结果
                    m_DeepCloneMap[type] = null;
                    return null;
                }

            }
            return method;
        }
        #endregion
    }
}
