using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{

    /// <summary>
    /// Id 集合项
    /// </summary>
    public interface IdSetItem
    {
        string Id { get; }
    }

    /// <summary>
    /// Id对象集合
    /// </summary>
    /// <remarks>能够维持插入序</remarks>
    public class IdSet<I,T> : IEnumerable<T>
    {
        /// <summary>
        /// 关联标记字典
        /// </summary>
        protected OrderedHashDictionary<I, T> Items { get; private set; } = new OrderedHashDictionary<I, T>();
        private Func<T, I> m_IdMap;
        public IdSet()
        {
        }
        public IdSet(Func<T, I> idMap)
        {
            m_IdMap = idMap;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private I GetItemId(T item)
        {
            if (m_IdMap != null)
            {
                return m_IdMap.Invoke(item);
            }
            if (item is IdSetItem setItem && typeof(I) == typeof(string))
                return (I)(object)setItem.Id;
            return default(I);
        }

        /// <summary>
        /// 加入或修改数据项
        /// </summary>
        /// <param name="item"></param>
        public virtual bool Put(T item)
        {
            var id = GetItemId(item);
            if (item == null || id == null)
                return false;
            Items[id] = item;
            return true;
        }
        /// <summary>
        /// 加入或修改数据项
        /// </summary>
        /// <param name="item"></param>
        public virtual bool Put(IEnumerable<T> items)
        {
            bool flag = true;
            foreach (var item in items)
            {
                if (!Put(item))
                {
                    flag = false;
                }
            }
            return flag;
        }
        /// <summary>
        /// 获取指定id的标记，如果参数不存在返回null
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public virtual T this[I id]
        {
            get
            {
                if (Items.TryGetValue(id, out T item))
                {
                    return item;
                }
                return default(T);
            }
            set
            {
                Items[id] = value;
            }
        }
        /// <summary>
        /// 移除标记
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Remove(I id)
        {
            return this.Items.Remove(id);
        }

        /// <summary>
        /// 属性集是否包含指定标记id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public virtual bool Contains(I id)
        {
            if (id == null)
                return false;
            return Items.ContainsKey(id);
        }
        /// <summary>
        /// 清除数据项
        /// </summary>
        public void Clear()
        {
            Items.Clear();
        }
        #region 实现迭代器

        IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            return Items.Values.GetEnumerator();
        }

        public System.Collections.IEnumerator GetEnumerator()
        {
            return Items.Values.GetEnumerator();
        }
        #endregion
    }

    /// <summary>
    /// Id对象集合
    /// </summary>
    /// <remarks>能够维持插入序</remarks>
    public class IdSet<T> : IdSet<string, T>
    {
        public IdSet() : base()
        {
        }
        public IdSet(Func<T, string> idMap) : base(idMap)
        {
        }

        /// <summary>
        /// 属性集是否包含指定标记id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public override bool Contains(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return false;
            return Items.ContainsKey(id);
        }
    }
}
