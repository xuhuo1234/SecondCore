using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SecondCore.Data;

namespace SecondCore.Components
{
    /// <summary>
    /// 交互类型过滤器
    /// </summary>
    /// <typeparam name="T">交互数据值类型</typeparam>
    public class InteractiveItemFilter<T> : ItemFilter
    {
        public InteractiveItemFilter(string id,Func<InteractiveItemFilter<T>, object, bool> func)
        {
            this.Id = id;
            FilterFunc = func;
        }
        public InteractiveItemFilter(Func<InteractiveItemFilter<T>, object, bool> func)
        {
            FilterFunc = func;
        }
        /// <summary>
        /// 委托过滤器
        /// </summary>
        public Func<InteractiveItemFilter<T>, object, bool> FilterFunc { get; set; }
        #region 属性相关
        private string m_Description;
        /// <summary>
        /// 信息描述
        /// </summary>
        public string Description
        {
            get { return this.m_Description; }
            set
            {
                this.m_Description = value;
                RaisePropertyChanged(nameof(Description));
            }
        }

        private T m_Value;
        /// <summary>
        /// 值信息
        /// </summary>
        public T Value
        {
            get { return this.m_Value; }
            set
            {
                this.m_Value = value;
                RaisePropertyChanged(nameof(Value));
            }
        }

        private List<DisplayItem> m_ItemsSource;
        /// <summary>
        /// 显示数据源选项
        /// </summary>
        public List<DisplayItem> ItemsSource
        {
            get { return this.m_ItemsSource; }
            set
            {
                this.m_ItemsSource = value;
                RaisePropertyChanged(nameof(ItemsSource));
            }
        }
        #endregion

        public override bool Filter(object obj, object context)
        {
            var tempFunc = FilterFunc;
            if (tempFunc == null)
                return true;
            return tempFunc.Invoke(this, obj);
        }
    }
    /// <summary>
    /// 单值过滤器
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class SingleValueItemFilter<T> : InteractiveItemFilter<T>
    {
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="getValue">获取要比较的值</param>
        /// <param name="match">匹配函数（参数1 对象提供值，参数2 itemFilter提供的匹配值）</param>
        public SingleValueItemFilter(Func<object, T> getValue, Func<T, T, bool> match) :
            base((filter, element) => match?.Invoke(getValue(element), filter.Value) ?? true)
        {

        }
    }
}
