using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Utils
{
    public static class DoubleUtils
    {
        #region 常量区
        /// <summary>
        /// 精度控制
        /// </summary>
        public const double Epsilon = 0.0001;
        #endregion
        #region 基本数值比较
        /// <summary>
        /// 相等
        /// </summary>
        /// <param name="d1"></param>
        /// <param name="d2"></param>
        /// <param name="tolerance"></param>
        /// <returns></returns>
        public static bool IsEqual(this double d1, double d2, double tolerance = Epsilon)
        {
            return Math.Abs(d1 - d2) <= tolerance;
        }

        /// <summary>
        /// 小于
        /// </summary>
        /// <param name="d1"></param>
        /// <param name="d2"></param>
        /// <param name="tolerance"></param>
        /// <returns></returns>
        public static bool IsLess(this double d1, double d2, double tolerance = Epsilon)
        {
            return (d2 - d1) > tolerance;
        }

        /// <summary>
        /// 小于等于
        /// </summary>
        /// <param name="d1"></param>
        /// <param name="d2"></param>
        /// <returns></returns>
        public static bool IsLessEq(this double d1, double d2, double tolerance = Epsilon)
        {
            //【小于等于】是【大于】的取反
            return (d1 - d2) <= tolerance;
        }

        /// <summary>
        /// 大于
        /// </summary>
        /// <param name="d1"></param>
        /// <param name="d2"></param>
        /// <param name="tolerance"></param>
        /// <returns></returns>
        public static bool IsGreater(this double d1, double d2, double tolerance = Epsilon)
        {
            return (d1 - d2) > tolerance;
        }

        /// <summary>
        /// 大于等于
        /// </summary>
        /// <param name="d1"></param>
        /// <param name="d2"></param>
        /// <returns></returns>
        public static bool IsGreaterEq(this double d1, double d2, double tolerance = Epsilon)
        {
            //【大于等于】是【小于】的取反
            return (d2 - d1) <= tolerance;
        }

        /// <summary>
        /// 介于之间
        /// </summary>
        /// <param name="d"></param>
        /// <param name="d1"></param>
        /// <param name="d2"></param>
        /// <returns></returns>
        public static bool IsBetween(this double d, double d1, double d2, double tolerance = Epsilon)
        {
            if (IsEqual(d, d1, tolerance) || IsEqual(d, d2, tolerance))
            {
                return true;
            }
            double dMin = Math.Min(d1, d2);
            double dMax = Math.Max(d1, d2);
            if (IsGreaterEq(d, dMin, tolerance) && IsLessEq(d, dMax, tolerance))
            {
                return true;
            }
            return false;
        }
        /// <summary>
        /// 是否为零
        /// </summary>
        /// <param name="value"></param>
        /// <param name="tolerance"></param>
        /// <returns></returns>
        public static bool IsZero(this double value, double tolerance = Epsilon)
        {
            return IsEqual(value, 0d, tolerance);
        }
        /// <summary>
        /// 不等于0
        /// </summary>
        /// <param name="value"></param>
        /// <param name="tolerance"></param>
        /// <returns></returns>
        public static bool IsNotZero(this double value, double tolerance = Epsilon)
        {
            return !IsZero(value, tolerance);
        }
        #endregion
    }
}
