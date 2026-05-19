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
    /// 数据模板解析管理
    /// </summary>
    public class DataTemplateProvider: IDataTemplateProvider
    {
        #region 使用
        //可以增加对字符串类型的解析
        #endregion
        /// <summary>
        /// 默认的模板提供器
        /// </summary>
        public static readonly DataTemplateProvider Default = new DataTemplateProvider();

        /// <summary>
        /// 缓存信息
        /// </summary>
        public readonly Dictionary<Type, IDataTemplateProvider> m_DicProvider = new Dictionary<Type, IDataTemplateProvider>();
        /// <summary>
        /// 默认数字模板
        /// </summary>
        public DataTemplate DefaultTemplate { get; set; }
        /// <summary>
        /// 增加映射函数
        /// </summary>
        /// <param name="type"></param>
        /// <param name="parse"></param>
        public void Add(Type type, IDataTemplateProvider parse)
        {
            m_DicProvider[type] = parse;
        }
        /// <summary>
        /// 根据对象获取模板
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public virtual DataTemplate GetTemplate(object item)
        {
            IDataTemplateProvider provider = null;
            DataTemplate resultTemplate = null;
            do
            {
                if (item == null)
                {
                    break;
                }
                Type type = item as Type;
                if (type == null)
                {
                    type = item.GetType();
                }
                if (m_DicProvider.TryGetValue(type, out provider))
                {
                    break;
                }
            } while (false);
            if (provider != null)
            {
                resultTemplate = provider.GetTemplate(item);
            }
            return resultTemplate ?? GetDefaultTemplateTextBlock(item);
        }

        /// <summary>
        /// 获取默认的模板
        /// </summary>
        /// <returns></returns>
        protected virtual DataTemplate GetDefaultTemplate(object item)
        {
            if (DefaultTemplate != null)
                return DefaultTemplate;
            DataTemplate temp = new DataTemplate();
            FrameworkElementFactory root = new FrameworkElementFactory(typeof(TextBox), "Part_Text");
            Binding binding = new Binding("Value");
            binding.Mode = BindingMode.TwoWay;
            root.SetBinding(TextBox.TextProperty, binding);
            root.SetValue(TextBox.HeightProperty, double.NaN);
            root.SetValue(TextBox.BorderThicknessProperty, new Thickness(0));
            root.SetValue(TextBox.MarginProperty, new Thickness(0));
            root.SetValue(TextBox.VerticalContentAlignmentProperty, VerticalAlignment.Center);
            root.SetValue(TextBox.VerticalAlignmentProperty, VerticalAlignment.Stretch);
            //root.SetValue(TextBox.ForegroundProperty, Brushes.Red);
            //root.SetValue(ElementCopyOptions.UseCopyProperty, true);
            //root.SetBinding(ElementCopyOptions.CopyValueProperty, binding);
            temp.VisualTree = root;
            temp.Seal();
            return temp;
        }

        /// <summary>
        /// 创建默认模板(textBlock)
        /// </summary>
        /// <returns></returns>
        protected virtual DataTemplate GetDefaultTemplateTextBlock(object item)
        {
            if (DefaultTemplate != null)
                return DefaultTemplate;
            DataTemplate temp = new DataTemplate();
            FrameworkElementFactory root = new FrameworkElementFactory(typeof(TextBlock), "Part_TextBlock");
            Binding binding = new Binding("Value");
            binding.Mode = BindingMode.OneWay;
            root.SetBinding(TextBlock.TextProperty, binding);
            root.SetValue(TextBlock.HeightProperty, double.NaN);
            root.SetValue(TextBlock.MarginProperty, new Thickness(0));
            root.SetValue(TextBlock.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            // root.SetValue(TextBlock.TextAlignmentProperty, TextAlignment.Center);
            root.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);
            temp.VisualTree = root;
            temp.Seal();
            return temp;
        }
    }

    /// <summary>
    /// TemplateProvider 封装的Selector
    /// </summary>
    public class DataTemplateProviderSelector : DataTemplateSelector
    {
        /// <summary>
        /// 模板提供器
        /// </summary>
        private IDataTemplateProvider m_Provider;
        public DataTemplateProviderSelector(IDataTemplateProvider provider)
        {
            m_Provider = provider ?? throw new ArgumentNullException(nameof(provider));
        }
        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            DataTemplate template = m_Provider.GetTemplate(item);
            if (template == null)
            {
                template = CreateDefaultTemplate();
            }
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
    }
}
