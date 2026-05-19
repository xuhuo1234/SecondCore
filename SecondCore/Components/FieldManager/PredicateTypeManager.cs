
using System;
using System.Collections.Generic;
using SecondCore.Data;
using SecondCore.Utils;

namespace SecondCore.Components
{
    /// <summary>
    /// 谓词操作管理类
    /// </summary>
    public class PredicateTypeManager
    {
        private static List<DisplayItem<PredicateType>> m_ValueItems;
        /// <summary>
        /// 获取值类型比较方法
        /// </summary>
        /// <returns></returns>
        public static List<DisplayItem<PredicateType>> GetValueTypeOperators()
        {
            if (m_ValueItems != null)
                return m_ValueItems;
            List<DisplayItem<PredicateType>> items = new List<DisplayItem<PredicateType>>();
            items.Add(ConvertDisplayItem(PredicateType.Equal));
            items.Add(ConvertDisplayItem(PredicateType.NotEqual));
            items.Add(ConvertDisplayItem(PredicateType.GreaterThan));
            items.Add(ConvertDisplayItem(PredicateType.GreaterThanOrEqual));
            items.Add(ConvertDisplayItem(PredicateType.LessThan));
            items.Add(ConvertDisplayItem(PredicateType.LessThanOrEqual));
            items.Add(ConvertDisplayItem(PredicateType.HasValue));
            items.Add(ConvertDisplayItem(PredicateType.HasNoValue));
            return m_ValueItems=items;
        }
        private static List<DisplayItem<PredicateType>> m_StringItems;
        /// <summary>
        /// 获取字符串操作类
        /// </summary>
        /// <returns></returns>
        public static List<DisplayItem<PredicateType>> GetStringOperators()
        {
            if (m_StringItems != null)
                return m_StringItems;
            List<DisplayItem<PredicateType>> items = new List<DisplayItem<PredicateType>>();
            items.Add(ConvertDisplayItem(PredicateType.Equal));
            items.Add(ConvertDisplayItem(PredicateType.NotEqual));
            items.Add(ConvertDisplayItem(PredicateType.Contains));
            items.Add(ConvertDisplayItem(PredicateType.NotContains));
            items.Add(ConvertDisplayItem(PredicateType.HasValue));
            items.Add(ConvertDisplayItem(PredicateType.HasNoValue));
            return m_StringItems=items;
        }
        /// <summary>
        /// 转换为此美剧到显示项
        /// </summary>
        /// <param name="predicateType"></param>
        /// <returns></returns>
        private static DisplayItem<PredicateType> ConvertDisplayItem(PredicateType predicateType)
        {
            return new DisplayItem<PredicateType>(predicateType, predicateType.GetDescription());
        }
    }
}
