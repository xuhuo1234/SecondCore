using System.ComponentModel;

namespace SecondCore.Components
{
    #region 说明
    /*
     * 同样的操作的符，
     * 不同的输入对象值，对应的操作是不一样的。
     * double等相等和string的相等不同。
     * 内部通过对输入数字的判断进行自适应
     */

    #endregion
    /// <summary>
    /// 谓词操作
    /// </summary>
    public enum PredicateType
    {
        /// <summary>
        /// 相等
        /// </summary>
        [Description("相等")]
        Equal,
        /// <summary>
        /// 不等
        /// </summary>
        [Description("不等")]
        NotEqual,
        /// <summary>
        /// 大于
        /// </summary>
        [Description("大于")]
        GreaterThan,
        /// <summary>
        /// 大于等于
        /// </summary>
        [Description("大于等于")]
        GreaterThanOrEqual,
        /// <summary>
        /// 小于
        /// </summary>
        [Description("小于")]
        LessThan,
        /// <summary>
        /// 小于等于
        /// </summary>
        [Description("小于等于")]
        LessThanOrEqual,
        /// <summary>
        /// 包含
        /// </summary>
        [Description("包含")]
        Contains,
        /// <summary>
        /// 不包含
        /// </summary>
        [Description("不包含")]
        NotContains,
        /// <summary>
        /// 有值
        /// </summary>
        [Description("有值")]
        HasValue,
        /// <summary>
        /// 无值
        /// </summary>
        [Description("无值")]
        HasNoValue,
    }
}
