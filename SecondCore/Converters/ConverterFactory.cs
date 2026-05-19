using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace SecondCore.Converters
{
    public class ConverterFactory
    {
        /// <summary>
        /// 获取行编号
        /// </summary>
        public readonly static IValueConverter RowIndex = new RowIndexConverter();
        /// <summary>
        /// 获取行编号
        /// </summary>
        public readonly static IMultiValueConverter RowIndexMulti = new RowIndexMultiConverter();
    }
}
