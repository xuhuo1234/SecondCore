using System;
using System.ComponentModel;
using System.Reflection;

namespace SecondCore.Utils
{
    public static class EnumUtils
    {
        /// <summary>
        /// 获取枚举描述特性值
        /// </summary>
        /// <param name="enumName"></param>
        /// <returns></returns>
        public static string GetDescription(this Enum enumName)
        {
            string description;
            FieldInfo fieldInfo = enumName.GetType().GetField(enumName.ToString());
            DescriptionAttribute[] attributes = GetDescriptionAttribute(fieldInfo);
            if (attributes != null && attributes.Length > 0)
                description = attributes[0].Description;
            else
                return null;
            return description;
        }

        /// <summary>
        /// 获取枚举描述属性
        /// </summary>
        /// <param name="fieldInfo"></param>
        /// <returns></returns>
        private static DescriptionAttribute[] GetDescriptionAttribute(FieldInfo fieldInfo)
        {
            return (DescriptionAttribute[])fieldInfo?.GetCustomAttributes(typeof(DescriptionAttribute), false);
        }
    }
}
