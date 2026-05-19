using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Components
{
    /// <summary>
    /// 项目过滤工具
    /// </summary>
    public class ItemFilterUtils
    {
        /// <summary>
        /// 计算布尔类型值信息
        /// </summary>
        /// <param name="element"></param>
        /// <param name="itemFilter"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public static bool Filter(object element, IItemFilter itemFilter, object context = null)
        {

            return itemFilter.Filter(element, context);
        }

        /// <summary>
        /// 计算布尔类型值信息
        /// </summary>
        /// <param name="element"></param>
        /// <param name="itemFilters"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public static bool Filter(object element, IEnumerable<IItemFilter> itemFilters, object context = null)
        {
            if (element == null)
                return false;
            //过滤条件未空，返回true
            if (itemFilters == null)
                return true;
            foreach (var itemFilter in itemFilters)
            {
                if (itemFilter.Enabled&&!Filter(element, itemFilter, context))
                {
                    return false;
                }
            }
            //如果没有过滤条件，或所有过滤条件都满足，则返回true;
            return true;
        }
    }
}
