using System.Collections.Generic;
using System.Linq;
using SecondCore.Utils;
namespace SecondCore.Components
{
    /// <summary>
    /// 字段过滤对象
    /// </summary>
    public class FieldFilterElement : FieldElement
    {
        public FieldFilterElement()
        {
            OperatorValue = string.Empty;
        }
        private PredicateType m_PredicateType;
        /// <summary>
        /// 谓词过滤类型
        /// </summary>
        public PredicateType PredicateType
        {
            get { return this.m_PredicateType; }
            set
            {
                this.m_PredicateType = value;
                RaisePropertyChanged(nameof(PredicateType));
            }
        }


        private object m_OperatorValue;
        /// <summary>
        /// 操作值信息
        /// </summary>
        public object OperatorValue
        {
            get { return this.m_OperatorValue; }
            set
            {
                this.m_OperatorValue = value;
                RaisePropertyChanged(nameof(OperatorValue));
            }
        }
    }
    /// <summary>
    /// 自定义过滤器
    /// </summary>
    public interface ICustomFilter
    {
        bool Filter(object element, FieldFilterElement filterElement, IFieldValueGenerator valueGenerator);
    }
    /// <summary>
    /// 字段过滤元素工具
    /// </summary>
    public static class FieldFilterElementUtils
    {
        #region 过滤操作对应功能
        public static Dictionary<object, FilterExpression> OperatorTypes { get; private set; } = new Dictionary<object, FilterExpression>();

        /// <summary>
        /// 初始化默认过滤器
        /// </summary>
        private static void InitDefaultFilters()
        {
            if (OperatorTypes.Count != 0)
                return;
            OperatorTypes[PredicateType.Equal] = new EqualFilterExpression();
            OperatorTypes[PredicateType.NotEqual] = new NotEqualFilterExpression();
            OperatorTypes[PredicateType.HasValue] = new HasValueFilterExpression();
            OperatorTypes[PredicateType.HasNoValue] = new HasNoValueFilterExpression();
            OperatorTypes[PredicateType.Contains] = new ContainsFilterExpression();
            OperatorTypes[PredicateType.NotContains] = new NotContainsFilterExpression();
            OperatorTypes[PredicateType.GreaterThan] = new DoubleRangeFilterExpression(PredicateType.GreaterThan);
            OperatorTypes[PredicateType.GreaterThanOrEqual] = new DoubleRangeFilterExpression(PredicateType.GreaterThanOrEqual);
            OperatorTypes[PredicateType.LessThan] = new DoubleRangeFilterExpression(PredicateType.LessThan);
            OperatorTypes[PredicateType.LessThanOrEqual] = new DoubleRangeFilterExpression(PredicateType.LessThanOrEqual);
        }
        #endregion
        /// <summary>
        /// 计算布尔类型值信息
        /// </summary>
        /// <param name="element"></param>
        /// <param name="filterElement"></param>
        /// <param name="valueGenerator"></param>
        /// <returns></returns>
        public static bool Filter(object element, FieldFilterElement filterElement, IFieldValueGenerator valueGenerator)
        {
            if (filterElement.Tag is ICustomFilter customFilter)
            {
                return customFilter.Filter(element, filterElement, valueGenerator);
            }
            InitDefaultFilters();
            OperatorTypes.TryGetValue(filterElement.PredicateType, out FilterExpression expression);
            if (expression == null)
                return false;
            List<object> listValues = new List<object>();
            listValues.Add(valueGenerator.GetValue(element, filterElement));
            listValues.Add(filterElement.OperatorValue);
            return expression.Calc(listValues, filterElement.Tag);
        }

        /// <summary>
        /// 计算布尔类型值信息
        /// </summary>
        /// <param name="element"></param>
        /// <param name="filterElements"></param>
        /// <param name="valueGenerator"></param>
        /// <returns></returns>
        public static bool Filter(object element, List<FieldFilterElement> filterElements, IFieldValueGenerator valueGenerator)
        {
            if (element == null || filterElements == null)
                return false;
            foreach (var filtereElement in filterElements)
            {
                if (!Filter(element, filtereElement, valueGenerator))
                {
                    return false;
                }
            }
            //如果没有过滤条件，或所有过滤条件都满足，则返回true;
            return true;
        }

        /// <summary>
        /// 是否有效
        /// </summary>
        /// <param name="fieldFilterElement"></param>
        /// <returns></returns>
        public static bool IsValid(FieldFilterElement fieldFilterElement)
        {
            //OperateValue为null或string.Empty的可以不参加过滤试试；
            if (fieldFilterElement == null)
                return false;
            if (fieldFilterElement.Field == "无")
                return false;
            if (fieldFilterElement.PredicateType == PredicateType.HasNoValue || fieldFilterElement.PredicateType == PredicateType.HasValue)
                return true;
            if (string.IsNullOrWhiteSpace(fieldFilterElement.OperatorValue?.ToString()))
            {
                //有值，无值有效
                return false;
            }
            return true;
        }
    }

    /// <summary>
    /// 过滤表达式
    /// </summary>
    public abstract class FilterExpression
    {
        public abstract bool Calc(List<object> constValues, object context);
        /// <summary>
        /// 尝试转换成double
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public static bool TryConvertToDouble(object obj, out double result)
        {
            result = 0;
            if (obj is double)
            {
                result = (double)obj;
                return true;
            }
            else if (obj != null && double.TryParse(obj?.ToString(), out double useD))
            {
                result = useD;
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    #region 具体操作类
    #region 具体思路
    /*
     * 1、适配器将取值主要弄成两种：double,string ,未来可扩展list<double> list<string>
     * 2、比较器中，将操作值，转换成基准值的的类型，然后在进行比较
     * 
     * 3、本质上说，这是在做适配
     */
    #endregion
    public class EqualFilterExpression : FilterExpression
    {
        public override bool Calc(List<object> constValues, object context)
        {
            if (constValues.Count != 2)
                return false;
            if (constValues[0] == null)
            {
                return constValues[1] == null;
            }
            else if (constValues[0] is double)
            {
                var flag = TryConvertToDouble(constValues[1], out double par2);
                if (!flag)
                    return false;
                return ((double)constValues[0]).IsEqual(par2);
            }
            else
            {
                return constValues[0]?.ToString().Equals(constValues[1]?.ToString()) == true;
            }
        }
    }
    public class NotEqualFilterExpression : FilterExpression
    {
        public override bool Calc(List<object> constValues, object context)
        {
            if (constValues.Count != 2)
                return false;
            bool result = false;
            if (constValues[0] == null)
            {
                result = constValues[1] == null;
            }
            else if (constValues[0] is double)
            {
                var flag = TryConvertToDouble(constValues[1], out double par2);
                if (!flag)
                    return false;
                result = ((double)constValues[0]).IsEqual(par2);
            }
            else
            {
                result = constValues[0]?.ToString().Equals(constValues[1]?.ToString()) == true;
            }
            return !result;
        }
    }


    public class HasValueFilterExpression : FilterExpression
    {
        public override bool Calc(List<object> constValues, object context)
        {
            return constValues.Count > 0 && constValues[0] != null &&!string.IsNullOrWhiteSpace(constValues[0]?.ToString());
        }
    }
    public class HasNoValueFilterExpression : FilterExpression
    {
        public override bool Calc(List<object> constValues, object context)
        {
            return constValues.Count == 0 || constValues[0] == null||string.IsNullOrWhiteSpace(constValues[0]?.ToString());
        }
    }

    public class ContainsFilterExpression : FilterExpression
    {
        public override bool Calc(List<object> constValues, object context)
        {
            if (constValues.Count != 2)
                return false;
            if (constValues[0] == null || constValues[1] == null)
                return false;
            return constValues[0].ToString().Contains(constValues[1].ToString());
        }
    }

    public class NotContainsFilterExpression : FilterExpression
    {
        public override bool Calc(List<object> constValues, object context)
        {
            if (constValues.Count != 2)
                return false;
            if (constValues[0] == null || constValues[1] == null)
                return false;
            return !constValues[0].ToString().Contains(constValues[1].ToString());
        }
    }

    public class DoubleRangeFilterExpression : FilterExpression
    {
        public DoubleRangeFilterExpression(PredicateType predicateType)
        {
            PredicateType = predicateType;
        }
        /// <summary>
        /// 谓词类型
        /// </summary>
        public PredicateType PredicateType { get; private set; }
        public override bool Calc(List<object> constValues, object context)
        {
            if (constValues.Count != 2)
                return false;
            if (constValues[0] == null || constValues[1] == null)
                return false;
            var flag1 = TryConvertToDouble(constValues[0], out double par1);
            var flag2 = TryConvertToDouble(constValues[1], out double par2);
            if (!flag1 || !flag2)
                return false;
            PredicateType predicateType = PredicateType;
            bool result = false;
            switch (predicateType)
            {
                case PredicateType.GreaterThan:
                    result = par1.IsGreater(par2);
                    break;
                case PredicateType.GreaterThanOrEqual:
                    result = par1.IsGreaterEq(par2);
                    break;
                case PredicateType.LessThan:
                    result = par1.IsLess(par2);
                    break;
                case PredicateType.LessThanOrEqual:
                    result = par1.IsLessEq(par2);
                    break;
                default:
                    break;
            }
            return result;
        }
    }
    #endregion
}
