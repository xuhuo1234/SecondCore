using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Components
{
    public interface IInfoChangeFilter
    {
        /// <summary>
        /// 过滤变化上下文数据
        /// </summary>
        /// <param name="context"></param>
        /// <returns>ture,表示可以继续触发事件。false，表示退出</returns>
        bool Filter(InfoChangeFilterContext context);
    }

    public class InfoChangeFilterContext
    {
        public FieldElement FieldElement { get; set; }
        public ConditionShowItem ConditionItem { get; set; }
        public string ChangeProperty { get; set; }
    }

    /// <summary>
    /// 默认信息过滤
    /// </summary>
    public class DefaultInfoChangeFilter : IInfoChangeFilter
    {
        private bool m_SkipFieldChanged;
        public DefaultInfoChangeFilter():this(true)
        {
        }
        public DefaultInfoChangeFilter(bool skipFieldChanged)
        {
            m_SkipFieldChanged = skipFieldChanged;
        }
        public bool Filter(InfoChangeFilterContext context)
        {
            var result = true;
            if (m_SkipFieldChanged && context.ChangeProperty == nameof(FieldElement.Field))
            {
                return false;
            }
            if (context.FieldElement is FieldFilterElement ffe)
            {
                if (ffe.PredicateType == PredicateType.HasNoValue || ffe.PredicateType == PredicateType.HasValue)
                    return true;
                if(string.IsNullOrWhiteSpace(ffe.OperatorValue?.ToString())&&context.ChangeProperty != nameof(FieldFilterElement.OperatorValue))
                {
                    return false;
                }
            }
           
            return result;
        }
    }
}
