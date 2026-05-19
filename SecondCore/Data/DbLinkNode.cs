using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    // <summary>
    /// 双向链表的节点
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class DbLinkNode<T>
    {
        #region 构造函数

        public DbLinkNode(T data, DbLinkNode<T> prev, DbLinkNode<T> next)
        {
            this.Data = data;
            this.Pre = prev;
            this.Next = next;
        }

        public DbLinkNode(DbLinkNode<T> pre, T data)
        {
            this.Data = data;
            this.Pre = pre;
            this.Next = null;
        }

        public DbLinkNode(T data, DbLinkNode<T> next)
        {
            this.Data = data;
            this.Pre = null;
            this.Next = next;
        }

        public DbLinkNode(DbLinkNode<T> next)
        {
            this.Data = default(T);
            this.Pre = next;
            this.Next = null;
        }

        public DbLinkNode(T data)
        {
            this.Data = data;
            this.Pre = null;
            this.Next = null;
        }

        public DbLinkNode()
        {
            this.Data = default(T);
            this.Pre = null;
            this.Next = null;
        }
        #endregion
        /// <summary>
        /// 节点的值
        /// </summary>
        public T Data { get; set; }
        /// <summary>
        /// 前驱节点
        /// </summary>
        public DbLinkNode<T> Pre { get; set; }

        /// <summary>
        /// 后继结点
        /// </summary>
        public DbLinkNode<T> Next { get; set; }
    }
}
