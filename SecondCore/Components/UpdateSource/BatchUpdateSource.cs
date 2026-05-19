using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Components
{
    /// <summary>
    /// 批量更新数据源
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class BatchUpdateSource
    {
        #region 说明
        /*
         * Source:由构造注入，转换成属性注入
         * 使用方式不限于事件绑定的形式，还可以采取直接关联赋值的形式。
         * 具体联动更新方式，可以更灵活的组织而不限实现方式。
         */
        #endregion
        /// <summary>
        /// 待变更数据源
        /// </summary>
        public ReadOnlyCollection<object> Source { get; private set; }
        /// <summary>
        /// 默认绑定触发操作
        /// </summary>
        public Action<object, BatchUpdateSource> BindingAction { get; set; }
        /// <summary>
        /// 默认解绑定触发操作
        /// </summary>
        public Action<object, BatchUpdateSource> UnBindingAction { get; set; }
        /// <summary>
        /// 设置数据源
        /// </summary>
        /// <param name="source"></param>
        public virtual void SetSource(IEnumerable<object> source)
        {
            UnBindingChanged(UnBindingAction);
            Source = new ReadOnlyCollection<object>(source.ToList());
            BindingChanged(BindingAction);
        }
        /// <summary>
        /// 绑定每个元素的基本操作
        /// </summary>
        /// <param name="action"></param>
        public virtual void BindingChanged(Action<object, BatchUpdateSource> action)
        {
            if (Source == null|| action==null)
                return;
            foreach (var item in Source)
            {
                action(item, this);
            }
        }
        /// <summary>
        /// 解绑定每个元素的基本操作
        /// </summary>
        /// <param name="action"></param>
        public virtual void UnBindingChanged(Action<object, BatchUpdateSource> action)
        {
            if (Source == null || action == null)
                return;
            foreach (var item in Source)
            {
                action(item, this);
            }
        }
      
        /// <summary>
        /// 更新联动信息
        /// </summary>
        /// <param name="use"></param>
        /// <param name="updateAction">para1:修改对象，para2:联动对象</param>
        public virtual  void Update(object use, Action<object, object> updateAction)
        {
            if (Source == null ||InnerEdit)
                return;
            try
            {
                InnerEdit = true;
                foreach (var item in Source)
                {
                    if (item == null || item.Equals(use))
                        continue;
                    updateAction(use, item);
                }
            }
            finally
            {
                InnerEdit = false;
            }
        }
        /// <summary>
        /// 判断是否包含指定项
        /// </summary>
        /// <param name="use"></param>
        /// <returns></returns>
        public virtual bool Contans(object use)
        {
            return Source.Any(t => t != null && t.Equals(use));
        }

        /// <summary>
        /// 是否是内部编辑
        /// </summary>
        public bool InnerEdit { get; set; }
    }
}
