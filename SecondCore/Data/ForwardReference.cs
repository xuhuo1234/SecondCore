using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    /// <summary>
    /// 前向引用对象
    /// </summary>
    /// <typeparam name="D"></typeparam>
    /// <typeparam name="E"></typeparam>
    public sealed class ForwardReference<D, E>
    {
        public ForwardReference(ForwardReference<D, E> previous, D data)
        {
            Previous = previous;
            Data = data;
        }
        public ForwardReference( D data)
        {
            Data = data;
        }
        /// <summary>
        /// 前置节点
        /// </summary>
        public ForwardReference<D, E> Previous { get; private set; }
        /// <summary>
        /// 当前数据
        /// </summary>
        public D Data { get; private set; }
        /// <summary>
        /// 扩展数据
        /// </summary>
        public E ExtendData { get; set; }
        /// <summary>
        /// 设置前置节点
        /// </summary>
        /// <param name="previous"></param>
        public void SetPrevious(ForwardReference<D, E> previous)
        {
            Previous = previous;
        }
    }
    /// <summary>
    /// 前向引用对象
    /// </summary>
    /// <typeparam name="D"></typeparam>
    public sealed class ForwardReference<D>
    {
        public ForwardReference(ForwardReference<D> previous, D data)
        {
            Previous = previous;
            Data = data;
        }
        public ForwardReference(D data)
        {
            Data = data;
        }
        /// <summary>
        /// 前置节点
        /// </summary>
        public ForwardReference<D> Previous { get; private set; }
        /// <summary>
        /// 当前数据
        /// </summary>
        public D Data { get; private set; }
        /// <summary>
        /// 扩展数据
        /// </summary>
        public object ExtendData { get; set; }
        /// <summary>
        /// 设置前置节点
        /// </summary>
        /// <param name="previous"></param>
        public void SetPrevious(ForwardReference<D> previous)
        {
            Previous = previous;
        }
    }
}
