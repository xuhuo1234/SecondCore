using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Utils
{
    /// <summary>
    /// 类型工具
    /// </summary>
    public static class TypeUtils
    {
        /// <summary>
        /// 判断类型是否存在泛型基类，或者直接就是泛型
        /// </summary>
        /// <param name="type"></param>
        /// <param name="generic"></param>
        /// <returns></returns>
        public static bool IsGenericType(this Type type, Type generic)
        {
            var matchType = generic;
            var objectType = typeof(object);
            for (Type tempType = type; tempType != null && tempType != objectType; tempType = tempType.BaseType)
            {
                if (tempType.IsGenericType && tempType.GetGenericTypeDefinition() == matchType)
                {
                    return true;
                }
            }
            return false;
        }
        /// <summary>
        /// 判断类型是否存在泛型基类，或者直接就是泛型
        /// </summary>
        /// <param name="type"></param>
        /// <param name="generic"></param>
        /// <param name="parameterTypes"></param>
        /// <returns></returns>
        public static bool TryIsGenericType(this Type type, Type generic, out Type[] parameterTypes)
        {
            var matchType = generic;
            var objectType = typeof(object);
            parameterTypes = null;
            for (Type tempType = type; tempType != null && tempType != objectType; tempType = tempType.BaseType)
            {
                if (tempType.IsGenericType && tempType.GetGenericTypeDefinition() == matchType)
                {
                    parameterTypes = tempType.GetGenericArguments();
                    return true;
                }
            }
            return false;
        }
    }
}
