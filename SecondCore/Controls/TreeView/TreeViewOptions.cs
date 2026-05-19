using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace SecondCore.Controls
{
    /// <summary>
    /// TreeView操作选项
    /// </summary>
    public class TreeViewOptions
    {
        #region DataGrid 空数据设置
        public static readonly DependencyProperty EmptyContentProperty =
       DependencyProperty.RegisterAttached("EmptyContent", typeof(object), typeof(TreeViewOptions), new PropertyMetadata(string.Empty));
        [AttachedPropertyBrowsableForType(typeof(TreeView))]
        public static object GetEmptyContent(DependencyObject dp)
        {
            return (object)dp.GetValue(EmptyContentProperty);
        }
        [AttachedPropertyBrowsableForType(typeof(TreeView))]
        public static void SetEmptyContent(DependencyObject dp, object value)
        {
            dp.SetValue(EmptyContentProperty, value);
        }
        #endregion

        #region 索引相关
        private static readonly DependencyPropertyKey GlobalIndexKey =
           DependencyProperty.RegisterAttachedReadOnly("GlobalIndex", typeof(int), typeof(TreeViewOptions), new FrameworkPropertyMetadata(-1));
        public static readonly DependencyProperty GlobalIndexProperty = GlobalIndexKey.DependencyProperty;
        public static int GetGlobalIndex(DependencyObject obj)
        {
            return (int)obj.GetValue(GlobalIndexProperty);
        }

        private static readonly DependencyPropertyKey GlobalAlternationIndexKey =
           DependencyProperty.RegisterAttachedReadOnly("GlobalAlternationIndex", typeof(int), typeof(TreeViewOptions), new FrameworkPropertyMetadata(0));
        public static readonly DependencyProperty GlobalAlternationIndexProperty = GlobalAlternationIndexKey.DependencyProperty;
        public static int GetGlobalAlternationIndex(DependencyObject obj)
        {
            return (int)obj.GetValue(GlobalAlternationIndexProperty);
        }
        /// <summary>
        /// 非递归（栈）实现TreeView深度优先遍历，分配全局索引
        /// </summary>
        /// <param name="treeView">目标TreeView</param>
        /// <returns>全局索引最大值</returns>
        public static int CalcTreeViewItemIndex(TreeView treeView)
        {
            int globalIndex = 0;
            Stack<TreeViewItem> stack = new Stack<TreeViewItem>();

            // 先将根节点逆序压入栈（保证正序遍历）
            for (int i = treeView.Items.Count - 1; i >= 0; i--)
            {
                var dataItem = treeView.Items[i];
                var treeViewItem = treeView.ItemContainerGenerator.ContainerFromItem(dataItem) as TreeViewItem;
                if (treeViewItem != null)
                {
                    stack.Push(treeViewItem);
                }
            }
            // 遍历栈中节点
            while (stack.Count > 0)
            {
                TreeViewItem currentNode = stack.Pop();
                // 为当前节点分配全局索引
                currentNode.SetValue(GlobalIndexKey, globalIndex);
                if (treeView.AlternationCount > 0)
                {
                    currentNode.SetValue(GlobalAlternationIndexKey, globalIndex % treeView.AlternationCount);
                }
                globalIndex++;
                if (!currentNode.IsExpanded)
                {
                    continue;
                }
                for (int i = currentNode.Items.Count - 1; i >= 0; i--)
                {
                    var dataItem = currentNode.Items[i];
                    var treeViewItem = currentNode.ItemContainerGenerator.ContainerFromItem(dataItem) as TreeViewItem;
                    if (treeViewItem != null)
                    {
                        stack.Push(treeViewItem);
                    }
                }
            }
            return globalIndex;
        }
        #endregion
    }
}
