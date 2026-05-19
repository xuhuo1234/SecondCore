using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SecondCore.Converters
{
    public class DataGridColumnsWidthConverter : IValueConverter
    {

        public DataGridColumnsWidthConverter()
        { }
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var items = value as DataGrid;
            if (items == null)
                return 0.0;
            double result = 0.0;
            for (int i = 0; i < items.Columns.Count; i++)
            {
                if (items.Columns[i].Visibility == Visibility.Visible)
                {
                    result += items.Columns[i].ActualWidth;
                }
            }

            return result;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
