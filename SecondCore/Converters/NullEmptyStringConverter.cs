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
    /// null或空字符串相关信息转换
    /// </summary>
    public class NullEmptyStringConverter : IValueConverter
    {

        public NullEmptyStringConverter() : this(string.Empty)
        { }
        public NullEmptyStringConverter(string zeroItemDefaultDisplay)
        {
            NullEmptyDefaultDisplay = zeroItemDefaultDisplay;
        }
        /// <summary>
        /// 值为null或者String.Empty时的显示结果
        /// </summary>
        public string NullEmptyDefaultDisplay { get; set; }
        /// <summary>
        /// 获取默认空值的显示值
        /// </summary>
        /// <param name="parameter"></param>
        /// <returns></returns>
        private string GetNullEmptyDefaultDisplay(object parameter)
        {
            var pStr = parameter?.ToString();
            if (string.IsNullOrWhiteSpace(pStr))
            {
                return NullEmptyDefaultDisplay;
            }
            return pStr;
        }
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var result = value?.ToString();
            if (string.IsNullOrWhiteSpace(result))
            {
                result = GetNullEmptyDefaultDisplay(parameter);
            }
            return result;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
