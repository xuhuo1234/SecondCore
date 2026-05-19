using System;
using System.Globalization;
using System.Windows.Data;

namespace SecondCore.Converters
{
    // <summary>
    /// double 值加减converter,参数必须传
    /// </summary>
    public class DoubleAddittionConverter : IValueConverter
    {
        /// <summary>
        /// 使用最小控制
        /// </summary>
        public bool UseMinControl { get; set; }
        /// <summary>
        /// 最小值
        /// </summary>
        public double MinValue { get; set; }
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return null;
            if (parameter == null)
                return value;

            var pv = double.Parse(parameter.ToString());
            var vv = double.Parse(value.ToString());
            var result = pv + vv;
            if (UseMinControl)
            {
                result = Math.Max(result, MinValue);
            }
            return result;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }


    }
}
