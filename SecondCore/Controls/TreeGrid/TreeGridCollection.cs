
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using SecondCore.Utils;

namespace SecondCore.Controls
{
    /// <summary>
    /// 内置集合
    /// </summary>
    public class TreeGridCollection : ObservableCollection<TreeGridItem>
    {
        /// <summary>
        /// 关联扁平结构，（即实际的数据绑定源）
        /// </summary>
        public TreeGridFlatCollection FlatModel { get; private set; }

        /// <summary>
        /// 操作中缓存集合
        /// </summary>
        private List<TreeGridItem> m_ItemsCache;

        public TreeGridCollection()
        {
            m_ItemsCache = new List<TreeGridItem>();
            FlatModel = new TreeGridFlatCollection();
        }

        #region 重写相关方法
        protected override void InsertItem(int index, TreeGridItem item)
        {
            if (item != null)
            {
                item.Owner = this;
            }
            base.InsertItem(index, item);
        }

        protected override void RemoveItem(int index)
        {
            if (index > -1 && index < Items.Count&& Items[index].Owner==this)
                Items[index].Owner = null;
            base.RemoveItem(index);
        }

        protected override void SetItem(int index, TreeGridItem item)
        {
            if (item != null)
            {
                item.Owner = this;
            }
            base.SetItem(index, item);
        }

        protected override void ClearItems()
        {
            foreach (var item in Items)
            {
                if (item != null && item.Owner == this)
                {
                    item.Owner = null;
                }
            }
            base.ClearItems();
        }

        #region 集合变动关联操作

        protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs args)
        {
            /*
             * 加入的时候特殊处理
             */
            switch (args.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    OnRootAdded(args.NewItems[0]);
                    break;
                case NotifyCollectionChangedAction.Remove:
                    break;
                case NotifyCollectionChangedAction.Replace:
                    break;
                case NotifyCollectionChangedAction.Move:
                    break;
                case NotifyCollectionChangedAction.Reset:
                    FlatModel.Clear();
                    break;
            }
        }
        private void OnRootAdded(object item)
        {
            TreeGridItem root = item as TreeGridItem;
            if (root == null)
                return;
            int index = FindFlatInsertionIndex(root);
            FlatModel.PrivateInsert(index, root);
            Expand(root);
        }

        #endregion

        #endregion

        #region 影响扁平集合变换的操作

        internal void Expand(TreeGridItem item)
        {
            //目前需要一步一步展开，需要判断要在这个结构中。按每次遍历处理，也是可行办法，但效率过于低下
            if (!FlatModel.ContainsKey(item) || !item.IsExpanded)
            {
                return;
            }
            m_ItemsCache.Clear();
            //计算需要展开的数据，扁平化处理
            CacheFlatChildren(item);
            int index = (FlatModel.IndexOf(item) + 1);
            FlatModel.PrivateInsertRange(index, m_ItemsCache);
        }

        internal void Collapse(TreeGridItem item)
        {
            //如果结构中，不包含元素，则没有必要处理收缩功能
            if (!FlatModel.ContainsKey(item))
            {
                return;
            }
            int index = (FlatModel.IndexOf(item) + 1);
            int count = CountFlatChildren(item);
            FlatModel.PrivateRemoveRange(index, count);
        }

        internal void OnChildAdded(TreeGridItem child)
        {
            TreeGridItem parent = child.Parent as TreeGridItem;
            if (parent == null)
                return;
            if (!FlatModel.ContainsKey(parent) || !parent.IsExpanded)
            {
                return;
            }
            int index = FindFlatInsertionIndex(child);
            FlatModel.PrivateInsert(index, child);
            Expand(child);
        }

        internal void OnChildReplaced(TreeGridItem oldChild, TreeGridItem child, int index)
        {

        }

        internal void OnChildRemoved(TreeGridItem child)
        {

        }

        internal void OnChildrenRemoved(TreeGridItem parent, IList children)
        {

        }


        #endregion

        private void CacheFlatChildren(TreeGridItem item)
        {
            foreach (TreeGridItem child in item.Nodes.OfType<TreeGridItem>())
            {
                m_ItemsCache.Add(child);
                if (child.IsExpanded)
                {
                    CacheFlatChildren(child);
                }
            }
        }

        private int CountFlatChildren(TreeGridItem item)
        {
            int children = item.Nodes.Count;
            foreach (TreeGridItem child in item.Nodes.OfType<TreeGridItem>())
            {
                if (child.IsExpanded)
                {
                    children += CountFlatChildren(child);
                }
            }
            return children;
        }

        /// <summary>
        /// 查找元素插入点
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private int FindFlatInsertionIndex(TreeGridItem item)
        {
            //执行到这里，插入节点的同级节点都在节点中
            TreeGridItem parent = item.Parent as TreeGridItem;
            IList<TreeGridItem> items = ((parent != null) ? parent.Nodes.OfType<TreeGridItem>().ToList() : this.ToList());
            int index = items.IndexOf(item);
            int lastIndex = (items.Count - 1);
            if (index < lastIndex)
            {
                return FlatModel.IndexOf(items[(index + 1)]);
            }
            else if (parent != null)
            {
                int children = CountFlatChildren(parent);
                return (FlatModel.IndexOf(parent) + children);
            }
            else
            {
                return FlatModel.Count;
            }
        }


        #region 主体跟踪

        public void AttachChangedEvent(object dataSource,string childrenPath)
        {
            if (dataSource == null)
                return;
            var useType = dataSource.GetType();
            bool isGeneric=useType.TryIsGenericType(typeof(ObservableCollection<>), out Type[] pTypes);
           
            if (isGeneric)
            {
                var properties = TypeDescriptor.GetProperties(pTypes[0]);
                var childrenProperty = properties.Find(childrenPath, true);

                var eventInfo = useType.GetEvent("CollectionChanged",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
                if (eventInfo != null)
                {
                    eventInfo.AddEventHandler(dataSource, new NotifyCollectionChangedEventHandler((sender, args) =>
                    {
                        switch (args.Action)
                        {
                            case NotifyCollectionChangedAction.Add:
                                this.Insert(args.NewStartingIndex,
                                    TreeGridItem.CreateGridItem(args.NewItems[0], childrenProperty));
                                break;

                            case NotifyCollectionChangedAction.Replace:

                                break;

                            case NotifyCollectionChangedAction.Remove:
                                foreach (var oldItem in args.OldItems)
                                {
                                    this.Remove(oldItem as TreeGridItem);
                                }

                                break;

                            case NotifyCollectionChangedAction.Reset:
                                this.Clear();
                                break;
                        }
                    }));
                }

            }

        }
        #endregion
    }
}