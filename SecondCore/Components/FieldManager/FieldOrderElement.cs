using System.Collections.Generic;
using System.Linq;

namespace SecondCore.Components
{
    /// <summary>
    /// 字段排序对象
    /// </summary>
    public class FieldOrderElement : FieldElement
    {
        private bool m_IsAsc;
        /// <summary>
        /// 是否是升序
        /// </summary>
        public bool IsAsc
        {
            get { return this.m_IsAsc; }
            set
            {
                this.m_IsAsc = value;
                RaisePropertyChanged(nameof(IsAsc));
            }
        }
    }

    /// <summary>
    /// 字段排序工具
    /// </summary>
    public class FieldOrderUtils
    {
        #region 排序工具
        /// <summary>
        /// 创建排序信息
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="items"></param>
        /// <param name="orderElement"></param>
        /// <param name="valueGenerator"></param>
        /// <returns></returns>
        public static IEnumerable<T> BuildOrder<T>(IEnumerable<T> items, FieldOrderElement orderElement, IFieldValueGenerator valueGenerator)
        {
            if (orderElement.IsAsc)
            {
                return items.OrderBy(c => valueGenerator.GetValue(c, orderElement));
            }
            else
            {
                return items.OrderByDescending(c => valueGenerator.GetValue(c, orderElement));
            }
        }
        /// <summary>
        /// 创建排序信息
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="items"></param>
        /// <param name="orderElements"></param>
        /// <param name="valueGenerator"></param>
        /// <returns></returns>
        public static IEnumerable<T> BuildOrder<T>(IEnumerable<T> items, List<FieldOrderElement> orderElements, IFieldValueGenerator valueGenerator)
        {
            var source = items;
            if (orderElements.Count == 0)
                return source;
            IOrderedEnumerable<T> firstResult = null;
            if (orderElements[0].IsAsc)
            {
                firstResult = items.OrderBy(c => valueGenerator.GetValue(c, orderElements[0]));
            }
            else
            {
                firstResult = items.OrderByDescending(c => valueGenerator.GetValue(c, orderElements[0]));
            }
            for (int i = 1; i < orderElements.Count; i++)
            {
                var current = orderElements[i];
                if (current.IsAsc)
                {
                    firstResult = firstResult.ThenBy(c => valueGenerator.GetValue(c, current));
                }
                else
                {
                    firstResult = firstResult.ThenByDescending(c => valueGenerator.GetValue(c, current));
                }
            }
            if (firstResult == null)
                return new List<T>();
            return firstResult;
        }
        #endregion


    }


}
