using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using SecondCore.Utils;

namespace SecondCore.Converters
{
    /// <summary>
    /// 集合复制转换器（应对一个数据源绑定多个控件时，涉及到的过滤的情况）
    /// </summary>
    public class ListCloneConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var result = value as IEnumerable;
            if (result == null)
                return value;
           return ObjectCloneUtils.Clone(value);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
