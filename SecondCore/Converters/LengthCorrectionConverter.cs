using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace SecondCore.Converters
{
    /// <summary>
    /// 尺寸修正转换器
    /// </summary>
    public class LengthCorrectionConverter : IValueConverter
    {
        /// <summary>
        /// 修正值信息
        /// </summary>
        public double CorrectionValue { get; set; }
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (value == null)
                    return value;
                double.TryParse(value?.ToString(), out double inputValue);
                return inputValue + CorrectionValue;
            }
            catch (Exception)
            {
               
            }
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (value == null)
                    return value;
                double.TryParse(value?.ToString(), out double inputValue);
                return inputValue - CorrectionValue;
            }
            catch (Exception)
            {

            }
            return value;
        }
    }
}
