using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    public class FlagCondition
    {
        public object Flag { get; set; }

        public List<Func<object, bool>> Filters { get; private set; } = new List<Func<object, bool>>();
        /// <summary>
        /// 配置基础过滤项
        /// </summary>
        /// <param name="filter"></param>
        public void ConfigBaseFilter(Func<object, bool> filter)
        {
            if (filter != null)
            {
                Filters.Add(filter);
            }
        }
        /// <summary>
        /// 配置基础过滤项
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filter"></param>
        /// <param name="typeNoCompatibleFlag">类型不兼容时返回的标志信息</param>
        public void ConfigBaseFilter<T>(Func<T, bool> filter, bool typeNoCompatibleFlag)
        {
            if (filter != null)
            {
                Func<object, bool> tempFun = (obj) =>
                {
                    if (obj is T t)
                    {
                        return filter.Invoke(t);
                    }
                    else
                    {
                        return typeNoCompatibleFlag;
                    }
                };
                Filters.Add(tempFun);
            }
        }
        public void ClearFilter()
        {
            this.Filters.Clear();
        }
    }
    /// <summary>
    /// 标记匹配
    /// </summary>
    public class FlagMatchManager
    {
        private Dictionary<object, FlagCondition> m_FlagFilters = new Dictionary<object, FlagCondition>();
        /// <summary>
        /// 配置基础过滤项
        /// </summary>
        /// <param name="filter"></param>
        public void ConfigBaseFilter(object flag, Func<object, bool> filter)
        {
            if (!m_FlagFilters.TryGetValue(flag, out FlagCondition condition))
            {
                m_FlagFilters[flag] = condition = new FlagCondition() { Flag = flag };
            }
            condition?.ConfigBaseFilter(filter);
        }
        /// <summary>
        /// 配置基础过滤项
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filter"></param>
        /// <param name="typeNoCompatibleFlag">类型不兼容时返回的标志信息</param>
        public void ConfigBaseFilter<T>(object flag, Func<T, bool> filter, bool typeNoCompatibleFlag)
        {
            if(!m_FlagFilters.TryGetValue(flag, out FlagCondition condition))
            {
                m_FlagFilters[flag] = condition= new FlagCondition() { Flag = flag };
            }
            condition?.ConfigBaseFilter<T>(filter, typeNoCompatibleFlag);
        }

        public object GetFlag(object input)
        {
            foreach (var flagConditon in m_FlagFilters.Values)
            {
                foreach (var condition in flagConditon.Filters)
                {
                    if (condition.Invoke(input))
                        return flagConditon.Flag;
                }
            }
            return null;
        }
    }
}
