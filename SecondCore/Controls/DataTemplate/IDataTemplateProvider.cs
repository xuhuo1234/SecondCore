using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SecondCore.Controls
{
    /// <summary>
    /// 数据模版提供器
    /// </summary>
    public interface IDataTemplateProvider
    {
        DataTemplate GetTemplate(object ob);
    }

    /// <summary>
    /// URI模板解析器
    /// </summary>
    public class UriDataTemplateProvider : IDataTemplateProvider
    {
        //检测项和传入项目一致，在思维上更加合理
        protected Dictionary<string, DataTemplate> m_DataTemplateDic = new Dictionary<string, DataTemplate>();
        protected Func<object, string> m_KeySelect;
        public UriDataTemplateProvider(Uri uri, Func<object, string> keySelect)
        {
            if (uri == null)
                throw new ArgumentNullException(nameof(uri));
            if (keySelect == null)
                throw new ArgumentNullException(nameof(keySelect));

            m_DataTemplateDic = DataTemplateUtils.ReadTemplates(uri);
            m_KeySelect = keySelect;
        }
        public virtual DataTemplate GetTemplate(object obj)
        {
            var s = m_KeySelect(obj);
            if (string.IsNullOrWhiteSpace(s))
            {
                return null;
            }
            m_DataTemplateDic.TryGetValue(s, out DataTemplate template);
            return template;
        }
    }
}
