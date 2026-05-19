using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Components
{
    #region 说明
    /*
     * 为完善功能，可能后期重新规划过滤接口
     */
    #endregion
    /// <summary>
    /// 条目过滤器
    /// </summary>
    public interface IItemFilter
    {
        /// <summary>
        /// 过滤对象
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        bool Filter(object obj,object context);
        /// <summary>
        /// 是否可用
        /// </summary>
        bool Enabled { get; }
    }
    /// <summary>
    /// 条目过滤器
    /// </summary>
    public abstract class ItemFilter: IItemFilter,INotifyPropertyChanged
    {

        /// <summary>
        /// 过滤信息标记
        /// </summary>
        public string Id { get; set; }
        private object m_Tag;
        /// <summary>
        /// 关联扩展对象
        /// </summary>
        public object Tag
        {
            get { return this.m_Tag; }
            set
            {
                this.m_Tag = value;
                RaisePropertyChanged(nameof(Tag));
            }
        }

        #region 抽象对象
        /// <summary>
        /// 过滤方法
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public abstract bool Filter(object obj, object context); 
        #endregion

        #region 接口实现
        public event PropertyChangedEventHandler PropertyChanged;
        /// <summary>
        /// 提交变化属性
        /// </summary>
        /// <param name="propertyName"></param>
        public virtual void RaisePropertyChanged([CallerMemberName]string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion



        private bool m_Enabled=true;
        /// <summary>
        /// 是否可用
        /// </summary>
        public bool Enabled
        {
            get { return this.m_Enabled; }
            set
            {
                this.m_Enabled = value;
                RaisePropertyChanged(nameof(Enabled));
            }
        }
    }

    /// <summary>
    /// 委托类型过滤器（可在Tag附加业务信息数据）
    /// </summary>
    public class DelegateItemFilter : ItemFilter
    {
        public DelegateItemFilter()
        { }
        public DelegateItemFilter(Func<DelegateItemFilter, object, bool> func)
        {
            FilterFunc = func;
        }
        /// <summary>
        /// 委托过滤器
        /// </summary>
        public Func<DelegateItemFilter,object,bool> FilterFunc { get; set; }
        /// <summary>
        /// 过滤相关信息
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Filter(object obj, object context)
        {
            var tempFunc = FilterFunc;
            if (tempFunc == null)
                return true;
            return tempFunc.Invoke(this, obj);
        }
    }

   

}
