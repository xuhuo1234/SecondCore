using System;
using System.Collections;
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
    /// 集合包涵转换可见性数据转换器(单项)
    /// </summary>
    public class ListContainsToVisibilityConverter : IValueConverter
    {
        public ListContainsToVisibilityConverter()
        { }
        /// <summary>
        /// 包含转换成显示，反之为false
        /// </summary>
        public bool ContainsToVisible { get; set; }
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || parameter == null)
                return Visibility.Visible;
            if (value is IList list && list.Contains(parameter))
            {
                return ContainsToVisible ? Visibility.Visible : Visibility.Collapsed;
            }
            return Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
