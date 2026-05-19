using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace SecondCore.Utils
{
    /// <summary>
    /// wpf下字体相关命令
    /// </summary>
    public class FontUtils
    {

        #region 静态方法
        static FontUtils()
        {
            try
            {   
                //zh-cn
                Awesome = new FontFamily(new Uri(@"pack://application:,,,/SecondCore;component/Resources/"), "./#FontAwesome");
            }
            catch (Exception)
            {
            }
        }
        #endregion

        #region 获取系统字体列表
        private static List<string> m_FontNames;
        /// <summary>
        /// 所有字体名称
        /// </summary>
        public static List<string> FontNames
        {
            get
            {
                if (m_FontNames == null)
                {
                    m_FontNames = GetAllFontNames();
                }
                return m_FontNames;
            }
        }
        /// <summary>
        /// 获取所有的字体信息
        /// </summary>
        /// <returns></returns>
        private static List<string> GetAllFontNames()
        {
            List<string> names = new List<string>();
            var collection = Fonts.SystemFontFamilies;
            foreach (var fontFamily in collection)
            {
                var tempFontName = fontFamily.FamilyNames;
                var chName = tempFontName.FirstOrDefault(c => c.Key.IetfLanguageTag == "zh-cn");
                if (chName.Key == null)
                {
                    chName = tempFontName.FirstOrDefault();
                }
                if (chName.Key == null)
                    continue;
                names.Add(chName.Value);
            }
            return names;

        } 
        #endregion

        /// <summary>
        /// Awesome字体
        /// </summary>
        public static FontFamily Awesome { get; private set; }
    }
}
