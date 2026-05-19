using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using SecondCore.Data;
using SecondCore.Utils;
namespace SecondCore.Controls
{
    /*
     * 部分功能未实现，测试添加是否联动
     */

    public class TreeGridItem : INotifyPropertyChanged
    {
        public TreeGridItem()
        {
            Nodes = new TreeGridItemCollection(this);
            IsVisible = true;
            IsChecked = true;
            Nodes.CollectionChanged += Nodes_CollectionChanged;
        }

        #region 基础方法，最为层级对象使用
        public TreeGridItem Parent { get; set; }
        /// <summary>
        /// 节点名字
        /// </summary>
        public virtual string Name { get; set; }
        /// <summary>
        /// 子节点
        /// </summary>
        public TreeGridItemCollection Nodes { get; private set; }
        /// <summary>
        /// 节点关联信息
        /// </summary>
        public object Tag { get; set; }
        /// <summary>
        /// 是否是叶子节点
        /// </summary>
        public bool IsLeaf { get { return this.Nodes.Count == 0; } }
        
        /// <summary>
        /// 获取node在竖向类别中的级别,该属性必须
        /// </summary>
        public int Level
        {
            get
            {
                int tempLevel = 0;
                for (TreeGridItem parent = this.Parent; parent != null; parent = parent.Parent)
                {
                    tempLevel++;
                }

                return tempLevel;
            }
        }
       
        public IEnumerable<TreeGridItem> GetLeaves()
        {
            return GetLeaves(new List<TreeGridItem>() { this });
        }

        internal static IEnumerable<TreeGridItem> GetLeaves(List<TreeGridItem> nodes)
        {
            for (int i = 0; i < nodes.Count; i++)
            {
                TreeGridItem tempNode = nodes[i];
                if (tempNode.IsLeaf)
                {
                    yield return tempNode;
                }
                else
                {
                    foreach (var deepItem in GetLeaves(tempNode.Nodes.ToList()))
                    {
                        yield return deepItem;
                    }
                }
            }
            yield break;
        }
        /// <summary>
        /// 获取自该元素以下所有子元素【包括本身】
        /// </summary>
        /// <returns></returns>
        public List<TreeGridItem> GetAllNodes()
        {
            List<TreeGridItem> nodes = new List<TreeGridItem>() { this };
            for (int i = 0; i < nodes.Count; i++)
            {
                TreeGridItem tempNode = nodes[i];
                nodes.AddRange(tempNode.Nodes);
            }
            return nodes;
        }
        /// <summary>
        /// 获取所有子元素
        /// </summary>
        /// <returns></returns>
        public List<TreeGridItem> GetAllChildNodes()
        {
            List<TreeGridItem> nodes = new List<TreeGridItem>(this.Nodes);
            for (int i = 0; i < nodes.Count; i++)
            {
                TreeGridItem tempNode = nodes[i];
                nodes.AddRange(tempNode.Nodes);
            }
            return nodes;
        }

        #region 节点是否选中
        private bool m_IsSelected;
        /// <summary>
        /// 节点是否选中
        /// </summary>
        public virtual bool IsSelected
        {
            get
            {
                return m_IsSelected;
            }
            set
            {
                m_IsSelected = value;
                RaisePropertyChanged(nameof(this.IsSelected));
            }
        }
        #endregion
        #region 是否展开
        private bool m_IsExpanded;
        /// <summary>
        /// 是否展开显示
        /// </summary>
        public virtual bool IsExpanded
        {
            get { return m_IsExpanded; }
            set
            {
                var hasChange = m_IsExpanded != value;
                m_IsExpanded = value;
                RaisePropertyChanged(nameof(IsExpanded));
                if (Owner == null || !hasChange)
                    return;
                if (m_IsExpanded)
                {
                    Owner.Expand(this);
                }
                else
                {
                    Owner.Collapse(this);
                }
            }
        }
        #endregion
        #region 是否可用
        private bool m_IsEnabled;
        /// <summary>
        /// 是否可用
        /// </summary>
        public virtual bool IsEnabled
        {
            get { return this.m_IsEnabled; }
            set
            {
                this.m_IsEnabled = value;
                RaisePropertyChanged(nameof(this.IsEnabled));
            }
        }
        #endregion
        #region 是否可见
        private bool m_IsVisible;
        /// <summary>
        /// 是否可用
        /// </summary>
        public virtual bool IsVisible
        {
            get { return this.m_IsVisible; }
            set
            {
                this.m_IsVisible = value;
                RaisePropertyChanged(nameof(this.IsVisible));
            }
        }
        #endregion
        #region Checked是否选中

        public virtual void RaiseCheckedChange()
        {
            RaisePropertyChanged(nameof(IsChecked));
        }

        /*
         * 叶子元素只能是true,和false
         */

        private bool? m_IsChecked;
        /// <summary>
        /// 节点是否选中
        /// </summary>
        public virtual bool? IsChecked
        {
            get
            {
                #region 叶子节点处理
                if (this.IsLeaf)
                {
                    if (m_IsChecked == true)
                        return m_IsChecked;
                    else
                        return false;
                }
                #endregion
                return m_IsChecked;
            }
            set
            {
                #region 叶子节点处理
                if (this.IsLeaf)
                {
                    if (value == true)
                        m_IsChecked = true;
                    else
                        m_IsChecked = false;
                }
                else
                {
                    m_IsChecked = value;
                }
                #endregion
                //赋值为空不处理
                if (value == null)
                {
                    RaiseCheckedChange();
                    return;
                }

                #region 处理子节点
                foreach (var childNode in this.GetAllChildNodes())
                {
                    childNode.m_IsChecked = value;
                    childNode.RaiseCheckedChange();
                }
                #endregion
                #region 处理父节点
                var parent = this.Parent;
                while (parent != null)
                {
                    int trueCount = 0;
                    int falseCount = 0;
                    int nullCount = 0;
                    foreach (var node in parent.Nodes)
                    {
                        if (node.IsChecked == true)
                        {
                            trueCount++;
                        }
                        else if (node.IsChecked == false)
                        {
                            falseCount++;
                        }
                        else if (node.IsChecked == null)
                        {
                            nullCount++;
                        }
                        //if (trueCount != 0 && falseCount != 0)
                        //{
                        //    break;
                        //}
                    }
                    /*
                     * 往上走是否需要这种
                     */
                    if (nullCount != 0)
                    {
                        parent.m_IsChecked = null;
                    }
                    else if (trueCount != 0 && falseCount == 0)
                    {
                        parent.m_IsChecked = true;
                    }
                    else if (trueCount == 0 && falseCount != 0)
                    {
                        parent.m_IsChecked = false;
                    }
                    else if (trueCount != 0 && falseCount != 0)
                    {
                        parent.m_IsChecked = null;
                    }
                    parent.RaiseCheckedChange();
                    parent = parent.Parent;
                }
                #endregion
                RaiseCheckedChange();
            }
        }
        #endregion

        #region 通知接口实现
        public event PropertyChangedEventHandler PropertyChanged;
        protected void RaisePropertyChanged(String propertyName = "")
        {
            if (PropertyChanged != null)
            {

                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
        #endregion

        /// <summary>
        /// 节点关联元素
        /// </summary>
        public object RefItem { get; set; }
        #endregion


        #region 最顶层集合所属相关
        private TreeGridCollection m_Owner;
        private TreeGridCollection GetOwner()
        {
            if (m_Owner != null)
                return m_Owner;
            for (var temp = Parent; temp != null; temp = temp.Parent)
            {
                TreeGridItem gridItem = temp as TreeGridItem;
                if (gridItem != null && gridItem.m_Owner != null)
                    return gridItem.m_Owner;
            }
            return null;
        }
        /// <summary>
        /// 关联集合
        /// </summary>
        internal TreeGridCollection Owner
        {
            get { return GetOwner(); }
            set { m_Owner = value; }
        }
        #endregion

        /// <summary>
        /// 生成TreeGridItem
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="childrenProperty"></param>
        /// <returns></returns>
        internal static TreeGridItem CreateGridItem(object obj, PropertyDescriptor childrenProperty)
        {
            TreeGridItem item = obj as TreeGridItem;
            if (item != null)
            {
                return item;
            }

            item = new TreeGridItem();
            item.RefItem = obj;
            if (childrenProperty == null)
                return item;
            var objChildren = childrenProperty.GetValue(obj);
            IEnumerable enumer = objChildren as IEnumerable;
            if (enumer == null)
            {
                return item;
                //throw new ArgumentException("childrenProperty 必须继承自IEnumerable");
            }
            item.Nodes.AddRange(enumer.OfType<object>().Select(s => CreateGridItem(s, childrenProperty)));
            var childrenType = objChildren.GetType();
            if (childrenType.IsGenericType(typeof(ObservableCollection<>)))
            {
                var eventInfo = childrenType.GetEvent("CollectionChanged",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
                if (eventInfo != null)
                {
                    eventInfo.AddEventHandler(objChildren, new NotifyCollectionChangedEventHandler((sender, args) =>
                    {
                        switch (args.Action)
                        {
                            case NotifyCollectionChangedAction.Add:
                                item.Nodes.Insert(args.NewStartingIndex,
                                    CreateGridItem(args.NewItems[0], childrenProperty));
                                break;

                            case NotifyCollectionChangedAction.Replace:

                                break;

                            case NotifyCollectionChangedAction.Remove:
                                foreach (var oldItem in args.OldItems)
                                {
                                    item.Nodes.Remove(oldItem as TreeGridItem);
                                }

                                break;

                            case NotifyCollectionChangedAction.Reset:
                                break;
                        }
                    }));
                }

            }

            return item;
        }

        #region 联动逻辑

        private void Nodes_CollectionChanged(object sender, NotifyCollectionChangedEventArgs args)
        {
            switch (args.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    OnChildAdded(args.NewItems[0]);
                    break;

                case NotifyCollectionChangedAction.Replace:
                    OnChildReplaced((TreeGridItem)args.OldItems[0], args.NewItems[0], args.NewStartingIndex);
                    break;

                case NotifyCollectionChangedAction.Remove:
                    OnChildRemoved((TreeGridItem)args.OldItems[0]);
                    break;

                case NotifyCollectionChangedAction.Reset:
                    OnChildrenCleared(args.OldItems);
                    break;
            }
        }

        private void OnChildAdded(object item)
        {
            TreeGridItem child = item as TreeGridItem;
            if (child == null)
                return;
            if (Owner != null)
            {
                Owner.OnChildAdded(child);
            }
            UpdateHasItems();
        }

        private void OnChildReplaced(TreeGridItem oldChild, object item, int index)
        {
            TreeGridItem child = item as TreeGridItem;
            if (child == null)
                return;
            if (Owner != null)
            {
                Owner.OnChildReplaced(oldChild, child, index);
            }
            UpdateHasItems();
        }

        private void OnChildRemoved(TreeGridItem child)
        {
            if (Owner != null)
            {
                Owner.OnChildRemoved(child);
            }
            UpdateHasItems();
        }

        private void OnChildrenCleared(IList children)
        {
            if (Owner != null)
            {
                Owner.OnChildrenRemoved(this, children);
            }
            UpdateHasItems();
        }

        #endregion
        private bool m_HasItems;
        /// <summary>
        /// 是否有子节点
        /// </summary>
        public bool HasItems
        {
            get { return this.m_HasItems; }
            set
            {
                this.m_HasItems = value;
                RaisePropertyChanged(nameof(HasItems));
            }
        }

        public void UpdateHasItems()
        {
            HasItems = this.Nodes.Count > 0;
        }
    }
    /// <summary>
    /// TreeGridItem 集合维护，处理子节点信息。
    /// </summary>
    public class TreeGridItemCollection : ObservableCollection<TreeGridItem>
    {
        private TreeGridItem m_Parent;
        internal TreeGridItemCollection(TreeGridItem parent)
        {
            m_Parent = parent;
        }
        protected override void ClearItems()
        {
            foreach (var item in this)
            {
                if (item != null)
                {
                    item.Parent = null;
                }

            }
            base.ClearItems();
        }
        protected override void InsertItem(int index, TreeGridItem item)
        {
            if (item != null && item.Parent != m_Parent)
            {
                item.Parent = m_Parent;
            }
            base.InsertItem(index, item);
        }
        protected override void RemoveItem(int index)
        {
            if (this[index] != null && this[index]?.Parent == m_Parent)
            {
                this[index].Parent = null;
            }
            base.RemoveItem(index);
        }
        protected override void SetItem(int index, TreeGridItem item)
        {
            if (item != null)
            {
                item.Parent = m_Parent;
            }
            base.SetItem(index, item);
        }

        public void AddRange(IEnumerable<TreeGridItem> items)
        {
            foreach (var item in items)
            {
                this.Add(item);
            }
        }
    }
}