using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SecondCore.Controls
{
    /// <summary>
    /// 模板工具信息
    /// </summary>
    public class DataTemplateUtils
    {
        /// <summary>
        /// 读取指定路径下的数据模板信息
        /// </summary>
        /// <param name="uri"></param>
        /// <returns></returns>
        public static Dictionary<string, DataTemplate> ReadTemplates(Uri uri)
        {
            Dictionary<string, DataTemplate> dicTemplates = new Dictionary<string, DataTemplate>();
            try
            {
                ResourceDictionary dic = new ResourceDictionary();
                dic.Source = uri;
                foreach (var key in dic.Keys)
                {
                    DataTemplate tempTemplate = dic[key] as DataTemplate;
                    if (tempTemplate != null)
                    {
                        dicTemplates.Add(key.ToString(), tempTemplate);
                    }
                }
                return dicTemplates;
            }
            catch (Exception e)
            {
                Trace.Fail(e.Message);
            }
            return dicTemplates;
        }
    }
}
