using System.Collections.Generic;
using System.Linq;

namespace SecondCore.Components
{
    /// <summary>
    /// 字段分组工具
    /// </summary>
    public static class FieldGroupUtils
    {
        #region 分组
        /// <summary>
        /// 创建分组对象集合
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="items"></param>
        /// <param name="orderElements"></param>
        /// <param name="valueGenerator"></param>
        /// <returns></returns>
        public static IEnumerable<IGrouping<T, T>> BuildGroup<T>(IEnumerable<T> items, List<FieldOrderElement> orderElements, IFieldValueGenerator valueGenerator)
        {
            var source = items;
            if (orderElements.Count == 0)
                return new List<IGrouping<T, T>>();
            GroupKeyEqualComparer<T> comparer = new GroupKeyEqualComparer<T>(orderElements, valueGenerator);
            return items.GroupBy(t => t, comparer).ToList();
        }
        #endregion

    }

    /// <summary>
    /// Key值分组比较器
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class GroupKeyEqualComparer<T> : IEqualityComparer<T>
    {
        public GroupKeyEqualComparer(IEnumerable<FieldElement> fields, IFieldValueGenerator valueGenerator)
        {
            Fields = fields?.ToList() ?? new List<FieldElement>();
            ValueGenerator = valueGenerator;
        }
        public IFieldValueGenerator ValueGenerator { get; private set; }
        public List<FieldElement> Fields { get; private set; }
        public bool Equals(T x, T y)
        {
            foreach (var field in Fields)
            {
                var xValue = ValueGenerator.GetValue(x, field);
                var yValue = ValueGenerator.GetValue(y, field);
                bool tempFlag = false;
                if (xValue == null)
                {
                    tempFlag = yValue == null;
                }
                else
                {
                    tempFlag = xValue.Equals(yValue);
                }
                if (!tempFlag)
                {
                    return false;
                }
            }
            return true;
        }

        public int GetHashCode(T obj)
        {
            return typeof(T).GetHashCode();
        }
    }
}
