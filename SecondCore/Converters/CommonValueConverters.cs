using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SecondCore.Converters
{

    /// <summary>
    /// 枚举到布尔类型转换器（双向）
    /// </summary>
    [ValueConversion(typeof(Enum), typeof(bool))]
    public class EnumToBoolConverter : IValueConverter
    {
        public static IValueConverter Instance = new EnumToBoolConverter();
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            object returnValue = false;
            if (value == null)
                return returnValue;
            if (Enum.IsDefined(value.GetType(), value))
            {
                Object paramValue = Enum.Parse(value.GetType(), parameter?.ToString() ?? string.Empty, true);
                returnValue = paramValue.Equals(value);
            }
            return returnValue;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || !value.Equals(true))
                return Binding.DoNothing;
            return Enum.Parse(targetType, parameter?.ToString() ?? string.Empty, true);
        }
    }

    /// <summary>
    /// 布尔类型相反转换
    /// </summary>
    [ValueConversion(typeof(bool), typeof(bool))]
    public class BooleanOppositionConverter : IValueConverter
    {
        public static IValueConverter Instance = new BooleanOppositionConverter();
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return true;
            var isbool = (bool)value;
            return !isbool;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return true;
            var isbool = (bool)value;
            return !isbool;
        }
    }

    /// <summary>
    /// 布尔类型翻转对应可见性
    /// </summary>
    public class BooleanOppositionToVisibilityConverter : IValueConverter
    {
        public static IValueConverter Instance = new BooleanOppositionToVisibilityConverter();
        private BooleanToVisibilityConverter m_tempConvert;

        public BooleanOppositionToVisibilityConverter()
        {
            m_tempConvert = new BooleanToVisibilityConverter();
        }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return m_tempConvert.Convert(!(System.Convert.ToBoolean(value)), targetType, parameter, culture);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return !(System.Convert.ToBoolean(m_tempConvert.ConvertBack(value, targetType, parameter, culture)));
        }
    }

    /// <summary>
    /// flag标记转成是否可见
    /// </summary>
    public class FlagToVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// 如果匹配成功则返回可见，否则（匹配成功则返回不可见）
        /// </summary>
        public bool MatchToVisibility { get; set; } = true;
        private Visibility GetRealVisibility(Visibility visibility)
        {
            if (MatchToVisibility)
                return visibility;
            return visibility == Visibility.Collapsed ? Visibility.Visible : Visibility.Collapsed;
        }
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null && parameter == null)
                return Visibility.Collapsed;
            if (value?.ToString() == parameter?.ToString())
                return GetRealVisibility(Visibility.Visible);
            return GetRealVisibility(Visibility.Collapsed);
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 可见性转成布尔值
    /// </summary>
    public class VisibilityToBooleanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            BooleanToVisibilityConverter converter = new BooleanToVisibilityConverter();
            return converter.ConvertBack(value, targetType, parameter, culture);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            BooleanToVisibilityConverter converter = new BooleanToVisibilityConverter();
            return converter.Convert(value, targetType, parameter, culture);
        }
    }
    /// <summary>
    /// 可见性转成布尔值的否定形式
    /// </summary>
    public class VisibilityToOppositionBooleanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            BooleanToVisibilityConverter converter = new BooleanToVisibilityConverter();
            var result = converter.ConvertBack(value, targetType, parameter, culture);
            if (result is bool bResult)
            {
                return !bResult;
            }
            return result;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            BooleanToVisibilityConverter converter = new BooleanToVisibilityConverter();
            var result = converter.Convert(value, targetType, parameter, culture);
            if (result is Visibility vResult)
            {
                if (vResult == Visibility.Visible)
                {
                    result = Visibility.Collapsed;
                }
                else
                {
                    result = Visibility.Visible;
                }
            }
            return result;
        }
    }

    /// <summary>
    /// flag标记转成是否
    /// </summary>
    public class FlagToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return false;
            if (parameter is string str)
                return str == value?.ToString();
            return value.Equals(parameter);
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            //true的时候直接返回？false返回啥...
            return value != null && value.Equals(true) ? parameter : Binding.DoNothing;
        }
    }
}


