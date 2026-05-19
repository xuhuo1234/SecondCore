
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace SecondCore.Data
{
    /*
  * 以后自引用泛型，以self命令
  * TNode<T> 定义类型本身需要使节点，当用到子类是，都要继承自节点
  * 
  * 
  */
    public class TNode
    {
        public TNode()
        {
            Nodes = new TNodeCollection(this);
        }
        public TNode Parent { get; internal set; }
        /// <summary>
        /// 节点名字
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 子节点
        /// </summary>
        public TNodeCollection Nodes { get; private set; }
        /// <summary>
        /// 节点关联信息
        /// </summary>
        public object Tag { get; set; }
        /// <summary>
        /// 是不是叶子节点
        /// </summary>
        public bool IsLeaf { get { return this.Nodes.Count == 0; } }

        public void AddChild(TNode node)
        {
            node.Parent = this;
            this.Nodes.Add(node);
        }
        public void AddChildren(List<TNode> nodes)
        {
            nodes.ForEach(n => n.Parent = this);
            this.Nodes.AddRange(nodes);
        }
        /// <summary>
        /// 深度
        /// </summary>
        public int Height
        {
            get
            {
                return GetHeight(this, 1);
            }
        }
        /// <summary>
        /// 获取node在竖向类别中的级别
        /// </summary>
        public int Level
        {
            get
            {
                int tempLevel = 1;
                for (TNode parent = this.Parent; parent != null; parent = parent.Parent)
                {
                    tempLevel++;
                }

                return tempLevel;
            }
        }
        /// <summary>
        /// 叶子的数量
        /// </summary>
        public int LeafCount
        {
            get
            {
                int count = 0;
                List<TNode> nodes = new List<TNode>() { this };
                for (int i = 0; i < nodes.Count; i++)
                {
                    TNode tempNode = nodes[i];
                    if (tempNode.IsLeaf)
                    {
                        count++;
                    }
                    else
                    {
                        nodes.AddRange(tempNode.Nodes);
                    }
                }
                return count;
            }
        }
        private int GetHeight(TNode node, int currentHeight)
        {
            int height = currentHeight;
            if (node.IsLeaf)
                return height;
            foreach (TNode item in node.Nodes)
            {
                int tempdepth = GetHeight(item, currentHeight + 1);
                height = Math.Max(tempdepth, height);
            }
            return height;
        }

        public List<TNode> GetLeaves()
        {
            return GetLeaves(new List<TNode>() { this });
        }

        #region 便捷查找

        public TNode FirstOrDefault()
        {
            return this;
        }
        /// <summary>
        /// 查找第一个满足条件的节点
        /// </summary>
        /// <param name="predicateNode"></param>
        /// <returns></returns>
        public TNode FirstOrDefault(Predicate<TNode> predicateNode)
        {
            if (predicateNode == null)
                return this;
            var usePredicate = predicateNode;
            var queueNodes = new Queue<TNode>();
            queueNodes.Enqueue(this);
            while (queueNodes.Any())
            {
                var useNode = queueNodes.Dequeue();
                if (usePredicate(useNode))
                {
                    return useNode;
                }

                useNode.Nodes.ToList().ForEach(queueNodes.Enqueue);
            }
            return null;
        }
        #endregion

        public static List<TNode> GetLeaves(List<TNode> nodes)
        {
            List<TNode> leaves = new List<TNode>();
            for (int i = 0; i < nodes.Count; i++)
            {
                TNode tempNode = nodes[i];
                if (tempNode.IsLeaf)
                {
                    leaves.Add(tempNode);
                }
                else
                {
                    leaves.AddRange(GetLeaves(tempNode.Nodes.ToList()));
                }
            }
            return leaves;
        }

        /// <summary>
        /// 获取tag相应类型的值
        /// </summary>
        /// <typeparam name="V"></typeparam>
        /// <returns></returns>
        public V GetTagInstance<V>()
        {
            return (V)Tag;
        }
    }
    /// <summary>
    /// 节点集合
    /// </summary>
    public class TNodeCollection : Collection<TNode>
    {
        private TNode m_Parent;
        internal TNodeCollection(TNode parent)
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
        protected override void InsertItem(int index, TNode item)
        {

            base.InsertItem(index, item);
            item.Parent = m_Parent;
        }
        protected override void RemoveItem(int index)
        {
            if (this[index] != null)
            {
                this[index].Parent = null;
            }
            base.RemoveItem(index);
        }
        protected override void SetItem(int index, TNode item)
        {

            base.SetItem(index, item);
            item.Parent = m_Parent;
        }

        public void AddRange(IEnumerable<TNode> items)
        {
            foreach (var item in items)
            {
                this.Add(item);
            }
        }
    }

    /// <summary>
    /// 自引用节点
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class TSelfNode<T> where T : TSelfNode<T>
    {
        public TSelfNode()
        {
            Nodes = new TNodeCollection<T>(this as T);
        }
        public T Parent { get; set; }
        /// <summary>
        /// 节点名字
        /// </summary>
        public virtual string Name { get; set; }
        /// <summary>
        /// 子节点
        /// </summary>
        public TNodeCollection<T> Nodes { get; private set; }
        /// <summary>
        /// 节点关联信息
        /// </summary>
        public object Tag { get; set; }
        /// <summary>
        /// 是不是叶子节点
        /// </summary>
        public bool IsLeaf { get { return this.Nodes.Count == 0; } }
        /// <summary>
        /// 深度
        /// </summary>
        public int Height
        {
            get
            {
                return GetHeight(this, 1);
            }
        }
        /// <summary>
        /// 获取node在竖向类别中的级别
        /// </summary>
        public int Level
        {
            get
            {
                int tempLevel = 1;
                for (TSelfNode<T> parent = this.Parent; parent != null; parent = parent.Parent)
                {
                    tempLevel++;
                }

                return tempLevel;
            }
        }
        /// <summary>
        /// 叶子的数量
        /// </summary>
        public int LeafCount
        {
            get
            {
                int count = 0;
                List<TSelfNode<T>> nodes = new List<TSelfNode<T>>() { this };
                for (int i = 0; i < nodes.Count; i++)
                {
                    TSelfNode<T> tempNode = nodes[i];
                    if (tempNode.IsLeaf)
                    {
                        count++;
                    }
                    else
                    {
                        nodes.AddRange(tempNode.Nodes);
                    }
                }
                return count;
            }
        }
        private int GetHeight(TSelfNode<T> node, int currentHeight)
        {
            int height = currentHeight;
            if (node.IsLeaf)
                return height;
            foreach (T item in node.Nodes)
            {
                int tempheight = GetHeight(item, currentHeight + 1);
                height = Math.Max(tempheight, height);
            }
            return height;
        }

        public List<T> GetLeaves()
        {
            return GetLeaves(new List<T>() { this as T });
        }
        /// <summary>
        /// 获取第一个叶子节点
        /// </summary>
        /// <returns></returns>
        public T GetFirstLeave()
        {
            List<T> nodes = new List<T>() { this as T };
            for (int i = 0; i < nodes.Count; i++)
            {
                T tempNode = nodes[i];
                if (tempNode.IsLeaf)
                {
                    return tempNode;
                }
                else
                {
                    nodes.AddRange(tempNode.Nodes);
                }
            }
            return null;
        }

        public static List<T> GetLeaves(List<T> nodes)
        {
            List<T> leaves = new List<T>();
            for (int i = 0; i < nodes.Count; i++)
            {
                T tempNode = nodes[i];
                if (tempNode.IsLeaf)
                {
                    leaves.Add(tempNode);
                }
                else
                {
                    leaves.AddRange(GetLeaves(tempNode.Nodes.ToList()));
                }
            }
            return leaves;
        }
        /// <summary>
        /// 获取自该元素以下所有子元素【包括本身】
        /// </summary>
        /// <returns></returns>
        public List<T> GetAllNodes()
        {
            T baseNode = this as T;
            if (baseNode == null)
                return new List<T>();
            List<T> nodes = new List<T>() { baseNode };
            for (int i = 0; i < nodes.Count; i++)
            {
                T tempNode = nodes[i];
                nodes.AddRange(tempNode.Nodes);
            }
            return nodes;
        }
        /// <summary>
        /// 获取所有子元素
        /// </summary>
        /// <returns></returns>
        public List<T> GetAllChildNodes()
        {
            T baseNode = this as T;
            if (baseNode == null)
                return new List<T>();
            List<T> nodes = new List<T>(baseNode.Nodes);
            for (int i = 0; i < nodes.Count; i++)
            {
                T tempNode = nodes[i];
                nodes.AddRange(tempNode.Nodes);
            }
            return nodes;
        }

        #region 便捷查找

        public T FirstOrDefault()
        {
            return this as T;
        }
        /// <summary>
        /// 查找第一个满足条件的节点
        /// </summary>
        /// <param name="predicateNode"></param>
        /// <returns></returns>
        public T FirstOrDefault(Predicate<T> predicateNode)
        {
            if (predicateNode == null)
                return this as T;
            var usePredicate = predicateNode;
            var queueNodes = new Queue<T>();
            queueNodes.Enqueue(this as T);
            while (queueNodes.Any())
            {
                var useNode = queueNodes.Dequeue();
                if (usePredicate(useNode))
                {
                    return useNode;
                }

                useNode.Nodes.ToList().ForEach(queueNodes.Enqueue);
            }
            return null;
        }
        #endregion
        /// <summary>
        /// 获取tag相应类型的值
        /// </summary>
        /// <typeparam name="V"></typeparam>
        /// <returns></returns>
        public V GetTagInstance<V>()
        {
            return (V)Tag;
        }
    }

    public class TNodeCollection<T> : ObservableCollection<T> where T : TSelfNode<T>
    {
        private T m_Parent;
        internal TNodeCollection(T parent)
        {
            m_Parent = parent;
        }

        protected override void ClearItems()
        {
            foreach (var item in this)
            {
                if (item != null && item?.Parent == m_Parent)
                {
                    item.Parent = null;
                }
            }
            base.ClearItems();
        }
        protected override void InsertItem(int index, T item)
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
        protected override void SetItem(int index, T item)
        {
            if (item != null)
            {
                item.Parent = m_Parent;
            }
            base.SetItem(index, item);
        }

        public void AddRange(IEnumerable<T> items)
        {
            foreach (var item in items)
            {
                this.Add(item);
            }
        }
    }

    /// <summary>
    /// 可以操作组合模式的节点类型
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class TNode<T> : TSelfNode<TNode<T>>
    {
        /// <summary>
        /// 节点关联元素
        /// </summary>
        public T RefItem { get; set; }
    }
}
