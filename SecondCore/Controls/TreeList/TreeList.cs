///////////////////////////////////////////////////////////////////////////////   
//文件名称: TreeList.cs
//文件描述: TreeList实现，根据网上开源项目改写
//创 建 者: xls        
//创建日期: 2018-1-11
//版 本 号：1.0.0.0
////////////////////////////////////////////////////////////////////////////////
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;

namespace SecondCore.Controls
{
    /// <summary>
    /// 树形列表控件
    /// </summary>
    public class TreeList : TreeView
    {
        static TreeList()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TreeList), new FrameworkPropertyMetadata(typeof(TreeList)));
            HeaderStyleKey = new ComponentResourceKey(typeof(TreeList), "HeaderStyleKey");
        }
        public static ResourceKey HeaderStyleKey { get; private set; }
        public TreeList()
        {
            Columns = new GridViewColumnCollection();
        }
        protected override DependencyObject GetContainerForItemOverride()
        {
            return new TreeListItem();
        }

        protected override bool IsItemItsOwnContainerOverride(object item)
        {
            return item is TreeListItem;
        }
        /// <summary>
        /// 关联列信息
        /// </summary>
        public GridViewColumnCollection Columns { get; set; }
        private BindingBase m_ChildItemsSourceBinding;
        /// <summary>
        /// 子对象绑定索引
        /// </summary>
        public BindingBase ChildItemsSourceBinding
        {
            get
            {
                return m_ChildItemsSourceBinding;
            }
            set
            {
                m_ChildItemsSourceBinding = value;
                if (value != null)
                {
                    HierarchicalDataTemplate hTemplate = new HierarchicalDataTemplate();
                    hTemplate.ItemsSource = m_ChildItemsSourceBinding;
                    hTemplate.Seal();
                    this.ItemTemplate = hTemplate;
                }
            }
        }
        #region 表头样式
        public static readonly DependencyProperty GridViewColumnHeaderStyleProperty = DependencyProperty.Register("GridViewColumnHeaderStyle",
         typeof(Style),
         typeof(TreeList), new PropertyMetadata(null));
        /// <summary>
        /// 表头样式
        /// </summary>
        public Style GridViewColumnHeaderStyle
        {
            get { return (Style)GetValue(GridViewColumnHeaderStyleProperty); }
            set { SetValue(GridViewColumnHeaderStyleProperty, value); }
        }
        #endregion


    }

    /// <summary>
    /// TreeListItem项定义
    /// </summary>
    public class TreeListItem : TreeViewItem
    {
        static TreeListItem()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TreeListItem), new FrameworkPropertyMetadata(typeof(TreeListItem)));
        }
        private int _level = -1;
        /// <summary>
        /// Item's hierarchy in the tree
        /// </summary>
        public int Level
        {
            get
            {
                if (_level == -1)
                {
                    TreeListItem parent =
                        ItemsControl.ItemsControlFromItemContainer(this)
                            as TreeListItem;
                    _level = (parent != null) ? parent.Level + 1 : 0;
                }
                return _level;
            }
        }
        protected override DependencyObject GetContainerForItemOverride()
        {
            return new TreeListItem();
        }

        protected override bool IsItemItsOwnContainerOverride(object item)
        {
            return item is TreeListItem;
        }

        public static readonly DependencyProperty HeaderHeightProperty = DependencyProperty.Register("HeaderHeight", typeof(double), typeof(TreeListItem), new PropertyMetadata(20.0));
        /// <summary>
        /// 头部高度
        /// </summary>
        public double HeaderHeight
        {
            get { return (double)GetValue(HeaderHeightProperty); }
            set { SetValue(HeaderHeightProperty, value); }
        }


        public static readonly DependencyProperty MouseOverBackgroundProperty = DependencyProperty.Register("MouseOverBackground", typeof(Brush), typeof(TreeListItem), new PropertyMetadata(Brushes.Gray));
        /// <summary>
        /// mouseOverBackground
        /// </summary>
        public Brush MouseOverBackground
        {
            get { return (Brush)GetValue(MouseOverBackgroundProperty); }
            set { SetValue(MouseOverBackgroundProperty, value); }
        }

        public static readonly DependencyProperty MouseOverForegroundProperty = DependencyProperty.Register("MouseOverForeground", typeof(Brush), typeof(TreeListItem), new PropertyMetadata(Brushes.White));
        /// <summary>
        /// mouseOverForeground
        /// </summary>
        public Brush MouseOverForeground
        {
            get { return (Brush)GetValue(MouseOverForegroundProperty); }
            set { SetValue(MouseOverForegroundProperty, value); }
        }

        public static readonly DependencyProperty SelectedBackgroundProperty = DependencyProperty.Register("SelectedBackground", typeof(Brush), typeof(TreeListItem), new PropertyMetadata(Brushes.Gray));
        /// <summary>
        /// SelectedBackground
        /// </summary>
        public Brush SelectedBackground
        {
            get { return (Brush)GetValue(SelectedBackgroundProperty); }
            set { SetValue(SelectedBackgroundProperty, value); }
        }

        public static readonly DependencyProperty SelectedForegroundProperty = DependencyProperty.Register("SelectedForeground", typeof(Brush), typeof(TreeListItem), new PropertyMetadata(Brushes.White));
        /// <summary>
        /// SelectedForeground
        /// </summary>
        public Brush SelectedForeground
        {
            get { return (Brush)GetValue(SelectedForegroundProperty); }
            set { SetValue(SelectedForegroundProperty, value); }
        }

    }

    /// <summary>
    /// 可折叠列
    /// </summary>
    public class FoldingColumnControl : ContentControl
    {
        static FoldingColumnControl()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FoldingColumnControl), new FrameworkPropertyMetadata(typeof(FoldingColumnControl)));
        }
        public static readonly DependencyProperty ArrowStyleProperty = DependencyProperty.Register("ArrowStyle", typeof(Style), typeof(FoldingColumnControl), new PropertyMetadata(null));
        /// <summary>
        /// 箭头样式
        /// </summary>
        public Style ArrowStyle
        {
            get { return (Style)GetValue(ArrowStyleProperty); }
            set { SetValue(ArrowStyleProperty, value); }
        }

    }
}
