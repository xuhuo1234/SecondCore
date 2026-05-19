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
    /// 布尔转换成字符串
    /// </summary>
    public class BoolToStringConverter : IValueConverter
    {
        private Dictionary<bool, string> m_DicItems;
        public BoolToStringConverter()
        {

        }
        public BoolToStringConverter(Dictionary<bool, string> dicItems)
        {
            m_DicItems = dicItems ?? new Dictionary<bool, string>();
        }
        /// <summary>
        /// 通过string format来初始化对照字典
        /// </summary>
        /// <param name="showFormat"></param>
        public BoolToStringConverter(string showFormat)
        {
            ShowFormat = showFormat;
        }
        #region 内部方法
        private string m_ShowFormat;
        /// <summary>
        /// 显示字典信息
        /// </summary>
        public string ShowFormat
        {
            get
            {
                return m_ShowFormat;
            }
            set
            {
                m_ShowFormat = value;
                ParseFormat(m_ShowFormat);
            }
        }
        private void ParseFormat(string format)
        {
            if (string.IsNullOrEmpty(format))
                return;
            var array = format.Split('|');
            if (array.Length < 2)
                return;
            var dic = new Dictionary<bool, string>();
            dic[true] = array[0];
            dic[false] = array[1];
            m_DicItems = dic;
        }
        #endregion
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || value.GetType() != typeof(bool))
                return string.Empty;
            string result = string.Empty;
            if (m_DicItems.TryGetValue((bool)value, out result))
            {
                return result;
            }
            return value.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (targetType != typeof(bool))
                return false;
            foreach (var mDicItem in m_DicItems)
            {
                if (mDicItem.Value == value?.ToString())
                    return mDicItem.Key;
            }
            return false;
        }
    }
    /// <summary>
    /// 可空类型转换成字符串
    /// </summary>
    public class BoolNullToStringConverter : IValueConverter
    {
        private Dictionary<bool, string> m_DicItems;
        private string m_NullItem = string.Empty;
        public BoolNullToStringConverter()
        {

        }
        public BoolNullToStringConverter(Dictionary<bool, string> dicItems)
        {
            m_DicItems = dicItems ?? new Dictionary<bool, string>();
        }
        /// <summary>
        /// 通过string format来初始化对照字典
        /// </summary>
        /// <param name="showFormat"></param>
        public BoolNullToStringConverter(string showFormat)
        {
            ShowFormat = showFormat;
        }
        #region 内部方法
        private string m_ShowFormat;
        /// <summary>
        /// 显示字典信息
        /// </summary>
        public string ShowFormat
        {
            get
            {
                return m_ShowFormat;
            }
            set
            {
                m_ShowFormat = value;
                ParseFormat(m_ShowFormat);
            }
        }
        private void ParseFormat(string format)
        {
            try
            {
                if (string.IsNullOrEmpty(format))
                    return;
                var array = format.Split('|');
                if (array.Length < 3)
                    return;
                var dic = new Dictionary<bool, string>();
                dic[true] = array[0];
                dic[false] = array[1];
                m_DicItems = dic;
                m_NullItem = array[2];
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.Write(ex.Message);

            }
        }
        #endregion
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || (value.GetType() != typeof(bool)&& value.GetType() != typeof(bool?)))
                return m_NullItem ?? string.Empty;
            string result = string.Empty;
            if (m_DicItems.TryGetValue((bool)value, out result))
            {
                return result;
            }
            return value.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (targetType != typeof(bool)&& targetType != typeof(bool?))
                return null;
            if (value==null||value?.ToString() == m_NullItem)
                return null;
            foreach (var mDicItem in m_DicItems)
            {
                if (mDicItem.Value == value?.ToString())
                    return mDicItem.Key;
            }
            return null;
        }
    }
}
