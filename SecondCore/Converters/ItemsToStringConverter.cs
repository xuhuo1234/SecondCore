using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace SecondCore.Converters
{
    [ValueConversion(typeof(IEnumerable),typeof(string))]
    public class ItemsToStringConverter : IValueConverter
    {
       
        public ItemsToStringConverter():this(string.Empty)
        { }
        public ItemsToStringConverter(string zeroItemDefaultDisplay)
        {
            ZeroItemDefaultDisplay = zeroItemDefaultDisplay;
        }
        /// <summary>
        /// 零项目默认显示信息
        /// </summary>
        public string ZeroItemDefaultDisplay { get; set; }
        /// <summary>
        /// 分割信息
        /// </summary>
        public string Separator { get; set; }
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var items = value as IEnumerable;
            if (items == null)
                return ZeroItemDefaultDisplay;
            List<object> tempItems = new List<object>();
            foreach (var item in items)
            {
                tempItems.Add(item);
            }
            var result = string.Join(string.IsNullOrEmpty(Separator)?",": Separator, tempItems);
            if (string.IsNullOrEmpty(result))
            {
                result = ZeroItemDefaultDisplay;
            }
            return result;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
