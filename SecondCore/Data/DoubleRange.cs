using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SecondCore.Utils;

namespace SecondCore.Data
{
    /// <summary>
    /// 数字区间类
    /// </summary>
    public class DoubleRange
    {
        private const double Epsilon = 0.0001;
        public DoubleRange()
        { }
        public DoubleRange(double min, double max)
        {
            Min = min;
            Max = max;
        }
        #region 固有属性
        public double Min { get; set; }
        public double Max { get; set; }
        public bool IsValid
        {
            get
            {
                //最小值
                return DoubleUtils.IsLessEq(Min, Max, 0.000001);
            }
        }

        public double Length
        {
            get
            {
                return Math.Abs(Max - Min);
            }
        }
        #endregion

        #region 静态方法
        /// <summary>
        /// 计算两个Range的差集
        /// </summary>
        /// <param name="baseRange"></param>
        /// <param name="refRange"></param>
        /// <returns></returns>
        public static List<DoubleRange> ExecuteDifference(DoubleRange baseRange, DoubleRange refRange)
        {
            //差集是，取到只含有baseRange的区域
            //可以组织数据结构排序处理，与下面合并多个Rnage类似，<Value,Id,IsMin>
            List<DoubleRange> result = new List<DoubleRange>();
            var intersect = ExecuteIntersect(baseRange, refRange);
            if (intersect == null)
            {
                result.Add(new DoubleRange(baseRange.Min, baseRange.Max));
                return result;
            }
            if (DoubleUtils.IsGreater(intersect.Min, baseRange.Min))
            {
                result.Add(new DoubleRange(baseRange.Min, intersect.Min));
            }
            if (DoubleUtils.IsGreater(baseRange.Max, intersect.Max))
            {
                result.Add(new DoubleRange(intersect.Max, baseRange.Max));
            }
            return result;
        }

        /// <summary>
        /// 计算两个区间相交部分；如果不存在相交部分则返回null
        /// </summary>
        /// <param name="baseRange"></param>
        /// <param name="refRange"></param>
        /// <returns></returns>
        public static DoubleRange ExecuteIntersect(DoubleRange range1, DoubleRange range2)
        {
            var min = Math.Max(range1.Min, range2.Min);
            var max = Math.Min(range1.Max, range2.Max);
            if (DoubleUtils.IsGreater(min, max, Epsilon))
            {
                return null;
            }
            return new DoubleRange(min, max);
        }
        /// <summary>
        /// 将两个区间合并，最大取最大，最小取最小
        /// </summary>
        /// <param name="baseRange"></param>
        /// <param name="refRange"></param>
        /// <returns></returns>
        public static DoubleRange ExecuteCombine(DoubleRange range1, DoubleRange range2)
        {
            var min = Math.Min(range1.Min, range2.Min);
            var max = Math.Max(range1.Max, range2.Max);
            if (DoubleUtils.IsGreater(min, max, Epsilon))
            {
                return null;
            }
            return new DoubleRange(min, max);
        }
        /// <summary>
        /// 合并所有区间
        /// </summary>
        /// <param name="ranges"></param>
        /// <returns></returns>
        public static List<DoubleRange> ExecuteUnion(List<DoubleRange> ranges)
        {
            // < Value,Id,IsMin >
            List<DoubleRange> result = new List<DoubleRange>();
            if (ranges == null || ranges.Count == 0)
                return result;
            #region 创建构造数据
            List<Tuple<double, int, int>> datas = new List<Tuple<double, int, int>>();
            for (int i = 0; i < ranges.Count; i++)
            {
                datas.Add(new Tuple<double, int, int>(ranges[i].Min, i, 1));
                datas.Add(new Tuple<double, int, int>(ranges[i].Max, i, 0));
            }

            datas.Sort((d1, d2) =>
            {
                if (DoubleUtils.IsEqual(d1.Item1, d2.Item1))
                    return d1.Item3.CompareTo(d2.Item3);
                else
                    return d1.Item1.CompareTo(d2.Item1);

            });
            #endregion

            HashSet<int> useIds = new HashSet<int>();
            double? start = null, end = null;
            for (int i = 0; i < datas.Count; i++)
            {
                #region 维护覆盖线识别区间
                if (useIds.Contains(datas[i].Item2))
                {
                    useIds.Remove(datas[i].Item2);
                    if (useIds.Count == 0)
                    {
                        end = datas[i].Item1;
                    }
                }
                else
                {
                    if (useIds.Count == 0)
                    {
                        start = datas[i].Item1;
                    }
                    useIds.Add(datas[i].Item2);
                }
                #endregion

                if (start != null && end != null && useIds.Count == 0)
                {
                    //如果相邻部分处理的不好，可以在这里继续处理。取到上一个range，看是否需要合并
                    result.Add(new DoubleRange(start.Value, end.Value));
                }
            }
            return result;
        }
        /// <summary>
        /// 获取两个区间的间隔部分
        /// </summary>
        /// <param name="range1"></param>
        /// <param name="range2"></param>
        /// <param name="gapRange"></param>
        /// <returns></returns>
        public static bool TryGetRangeGap(DoubleRange range1, DoubleRange range2, out DoubleRange gapRange)
        {
            var min = Math.Min(range1.Max, range2.Max);
            var max = Math.Max(range1.Min, range2.Min);
            if (DoubleUtils.IsGreater(min, max, Epsilon))
            {
                gapRange = null;
                return false;
            }
            gapRange = new DoubleRange(min, max);
            return true;
        }
        #endregion
    }
}
