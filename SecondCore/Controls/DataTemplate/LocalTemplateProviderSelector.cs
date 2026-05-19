using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SecondCore.Controls
{
    /// <summary>
    /// TemplateProvider 封装的Selector
    /// </summary>
    public class LocalTemplateProviderSelector : DataTemplateSelector
    {
        /// <summary>
        /// 模板提供器
        /// </summary>
        private IDataTemplateProvider m_Provider;
        private bool m_FirstUseLocal;
        private Func<object, string> m_KeySelect;
        public LocalTemplateProviderSelector(IDataTemplateProvider provider, bool firstUseLocal, Func<object, string> keySelect)
        {
            m_Provider = provider ?? throw new ArgumentNullException(nameof(provider));
            m_FirstUseLocal = firstUseLocal;
            m_KeySelect = keySelect;

        }
        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            DataTemplate template = null;
            if (m_FirstUseLocal)
            {
                template = GetLocalTemplate(item, container);
            }
            if (template != null)
                return template;
            template = m_Provider.GetTemplate(item);
            if (template != null)
                return template;
            if (!m_FirstUseLocal)
            {
                template = GetLocalTemplate(item, container);
            }
            if (template != null)
                return template;
            template = CreateDefaultTemplate();
            return template;
        }
        /// <summary>
        /// 创建默认模板
        /// </summary>
        /// <returns></returns>
        protected virtual DataTemplate CreateDefaultTemplate()
        {
            DataTemplate temp = new DataTemplate();
            FrameworkElementFactory root = new FrameworkElementFactory(typeof(TextBlock));
            Binding binding = new Binding("Value");
            root.SetBinding(TextBlock.TextProperty, binding);
            temp.VisualTree = root;
            temp.Seal();
            return temp;
        }

        private DataTemplate GetLocalTemplate(object item, DependencyObject container)
        {
            var fe = container as FrameworkElement;
            var useKey = m_KeySelect?.Invoke(item);
            if (!string.IsNullOrWhiteSpace(useKey) && fe != null)
            {
                return fe.TryFindResource(useKey) as DataTemplate;
            }
            return null;
        }
    }
}
