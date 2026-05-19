using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
namespace SecondCore.Controls
{
    /// <summary>
    /// 对应扁平化集合操作集合。此集合不能再外部进行修改
    /// </summary>
    public class TreeGridFlatCollection : ObservableCollection<TreeGridItem>
    {
        private const string ModificationError = "该集合不能在外部信息修改.";

        private bool m_Modification;
        private HashSet<TreeGridItem> m_Keys;

        public TreeGridFlatCollection()
        {
            m_Keys = new HashSet<TreeGridItem>();
        }

        internal bool ContainsKey(TreeGridItem item)
        {
            return m_Keys.Contains(item);
        }

        #region 重写插入移除算法
        protected override void InsertItem(int index, TreeGridItem item)
        {
            Action action = () =>
            {
                m_Keys.Add(item);
                base.InsertItem(index, item);
            };
            ProxyModification(action);
        }

        protected override void RemoveItem(int index)
        {
            Action action = () =>
            {
                m_Keys.Remove(Items[index]);
                base.RemoveItem(index);
            };
            ProxyModification(action);
        }

        protected override void ClearItems()
        {
            Action action = () =>
            {
                m_Keys.Clear();
                base.ClearItems();
            };
            ProxyModification(action);
        }
        protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs args)
        {
            if (!m_Modification)
            {
                throw new InvalidOperationException(ModificationError);
            }
            base.OnCollectionChanged(args);
        }

        private void ProxyModification(Action action)
        {
            m_Modification = true;
            try
            {
                action();
            }
            finally
            {
                m_Modification = false;
            }

        }
        #endregion
        #region 移动控制
        internal void PrivateInsert(int index, TreeGridItem item)
        {
            Insert(index, item);
        }
        internal void PrivateInsertRange(int index, IList<TreeGridItem> items)
        {
            foreach (TreeGridItem child in items)
            {
                Insert(index++, child);
            }
        }
        internal void PrivateRemoveRange(int index, int count)
        {
            for (int itemIndex = 0; itemIndex < count; itemIndex++)
            {
                RemoveAt(index);
            }

        }      
        #endregion
    }
}
