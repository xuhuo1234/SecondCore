

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace SecondCore.Data
{
    /*
    * 到底要不要把通知接口放在基类，待论证
    */

    /// <summary>
    /// 自引用showNode,泛型必须传子类本身。但是好处是，Nodes中的变量不用类型转换就能直接使用
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class TSelfShowNode<T> : TSelfNode<T>, INotifyPropertyChanged where T : TSelfShowNode<T>
    {
        public TSelfShowNode()
        {
            IsExpanded = true;
            IsEnabled = true;
            IsVisible = true;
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
        private bool m_IsExpanded;
        /// <summary>
        /// 节点是否展开
        /// </summary>
        public virtual bool IsExpanded
        {
            get
            {
                return m_IsExpanded;
            }
            set
            {
                m_IsExpanded = value;
                RaisePropertyChanged(nameof(this.IsExpanded));
            }
        }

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
        #region 选中相关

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
                    RaisePropertyChanged(nameof(IsChecked));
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
                RaisePropertyChanged(nameof(IsChecked));
            }
        }

        /// <summary>
        /// 更新选中状态。【初始化时，只对叶节点调用即可】
        /// </summary>
        /// <returns></returns>
        public void UpdateCheckedState()
        {
            /*
             * 本身向上更改
             */
            //var parent = this.Parent;
            //while (parent != null)
            //{
            //    parent.UpdateCheckedState();
            //    parent = parent.Parent;
            //}
            var useNode = this;
            if (!this.IsLeaf)
            {
                useNode = this.GetFirstLeave();
            }
            useNode.IsChecked = useNode.IsChecked;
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
    }
    /// <summary>
    /// 树形结构展示元素
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class TShowNode<T> : TSelfShowNode<TShowNode<T>>
    {
        public TShowNode()
        {
            IsExpanded = true;
        }
        public TShowNode(T t) : this(t, true)
        {

        }
        public TShowNode(T t, bool isExpanded)
        {
            IsExpanded = isExpanded;
            this.RefItem = t;
        }
        /// <summary>
        /// 节点关联元素
        /// </summary>
        public T RefItem { get; set; }
    }

    /// <summary>
    /// 通用显示节点类
    /// </summary>
    public class TShowNode : TShowNode<object>
    {
        public TShowNode()
        {
            IsChecked = true;
        }

    }
}
