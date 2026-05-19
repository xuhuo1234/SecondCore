using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using SecondCore.Data;

namespace SecondCore.Converters
{
    /// <summary>
    /// 字典数据转换器
    /// </summary>
    public class DictionaryInfoConverter : IValueConverter
    {
        public DictionaryInfoConverter()
        { }
        public DictionaryInfoConverter(List<DisplayItem> items)
        {
            DisplayItems = items;
        }
        private Dictionary<string, string> m_DicItems;
        private List<DisplayItem> m_DisplayItems;
        public List<DisplayItem> DisplayItems
        {
            get
            {
                return m_DisplayItems;
            }
            set
            {
                m_DisplayItems = value;
                #region //转化成字典信息
                if (m_DisplayItems == null)
                {
                    m_DicItems = null;
                    return;
                }
                m_DicItems = new Dictionary<string, string>();
                foreach (var item in m_DisplayItems)
                {
                    m_DicItems[item.Value.ToString()] = item.Display;
                } 
                #endregion
            }
        }
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return string.Empty;
            string result = string.Empty;
            if (m_DicItems.TryGetValue(value.ToString(), out result))
            {
                return result;
            }
            return value.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            //if (targetType != typeof(bool))
            //    return false;
            //foreach (var mDicItem in m_DicItems)
            //{
            //    if (mDicItem.Value == value.ToString())
            //        return mDicItem.Key;
            //}
            //return false;r
            return null;
        }
    }

    
}
