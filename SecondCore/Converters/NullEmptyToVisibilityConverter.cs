using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace SecondCore.Converters
{
    /// <summary>
    /// 空字符串转为可视转换器
    /// </summary>
    public class NullEmptyToVisibilityConverter : IValueConverter
    {
        public NullEmptyToVisibilityConverter()
        { }
        /// <summary>
        /// 包含转换成显示，反之为false
        /// </summary>
        public bool EmptyIsVisible { get; set; } = true;
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var result = Visibility.Visible;
            if (string.IsNullOrWhiteSpace(value?.ToString()))
                result = Visibility.Visible;
            else
                result = Visibility.Collapsed;
            return EmptyIsVisible ? result : GetNegate(result);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        private Visibility GetNegate(Visibility origin)
        {
            if (origin == Visibility.Visible)
                return Visibility.Collapsed;
            return Visibility.Visible;
        }
    }

    /// <summary>
    /// 空字符串转为布尔值
    /// </summary>
    public class NullEmptyToBooleanConverter : IValueConverter
    {
        public NullEmptyToBooleanConverter()
        { }
        /// <summary>
        /// 空值标识为true
        /// </summary>
        public bool EmptyIsTrue { get; set; } = true;
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var result = string.IsNullOrWhiteSpace(value?.ToString());
            return EmptyIsTrue ? result : !result;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

    }
}
