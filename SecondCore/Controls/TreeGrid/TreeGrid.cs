using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace SecondCore.Controls
{
    public class TreeGrid : DataGrid
    {
        public static readonly DependencyProperty TreeItemsProperty;
        public static readonly DependencyProperty ChildrenPathProperty;

        static TreeGrid()
        {
            //DefaultStyleKeyProperty.OverrideMetadata(typeof(TreeGrid), new FrameworkPropertyMetadata(typeof(TreeGrid)));
            TreeItemsProperty = DependencyProperty.Register("TreeItems", typeof(IEnumerable), typeof(TreeGrid),
                new PropertyMetadata(default(IEnumerable), new PropertyChangedCallback(PropertyChangedCallback)));
            ChildrenPathProperty = DependencyProperty.Register("ChildrenPath", typeof(string), typeof(TreeGrid),
                new PropertyMetadata(default(string), new PropertyChangedCallback(PropertyChangedCallback)));
            DefaultShowStyleKey = new ComponentResourceKey(typeof(TreeGrid), "DefaultShowStyleKey");
        }
        public static ResourceKey DefaultShowStyleKey { get; private set; }
        public TreeGrid()
        {
            AutoGenerateColumns = false;
            CanUserAddRows = false;
            CanUserSortColumns = false;
            GridLinesVisibility = DataGridGridLinesVisibility.None;
        }
        /// <summary>
        /// 树形结构数据源
        /// </summary>
        public object TreeItems
        {
            get { return GetValue(TreeItemsProperty); }
            set { SetValue(TreeItemsProperty, value); }
        }

        public string ChildrenPath
        {
            get { return (string) GetValue(ChildrenPathProperty); }
            set { SetValue(ChildrenPathProperty, value); }
        }

        private static void PropertyChangedCallback(DependencyObject sender, DependencyPropertyChangedEventArgs args)
        {
            TreeGrid grid = sender as TreeGrid;
            if (grid != null)
            {
                string propeertyName = args.Property.Name;
                switch (propeertyName)
                {
                    case "TreeItems":
                    {
                        grid.CreateItemsSource(args.NewValue,grid.ChildrenPath == null ? "" : (string) grid.ChildrenPath);
                        break;
                    }
                    case "ChildrenPath":
                    {
                        grid.CreateItemsSource(grid.TreeItems, args.NewValue == null ? "" : (string) args.NewValue);
                        break;
                    }
                }
            }
        }

        private void CreateItemsSource(object source, string childrenPath)
        {
            object tempObject = source;
            if (tempObject is TreeGridCollection directData)
            {
                ItemsSource = directData.FlatModel;
                return;
            }
            if (tempObject == null)
            {
                TreeItems = null;
                ItemsSource = null;
                return;
            }
            var type = tempObject.GetType().GetInterface(typeof(IEnumerable<>).Name);
            if (type == null)
            {
                throw new Exception("数据源需要实现IEnumerable接口");
            }
            IEnumerator enumerator = ((IEnumerable) tempObject).GetEnumerator();

            try
            {
                TreeGridCollection collection = new TreeGridCollection();
                PropertyDescriptor childrenProperty = null;
                while (enumerator.MoveNext())
                {
                    var currentItem = enumerator.Current;
                    if (currentItem != null)
                    {
                        if (childrenProperty == null)
                        {
                            var properties = TypeDescriptor.GetProperties(currentItem.GetType());
                            childrenProperty = properties.Find(childrenPath, true);
                        }
                        collection.Add(TreeGridItem.CreateGridItem(currentItem, childrenProperty));
                    }
                }

                collection.AttachChangedEvent(tempObject, childrenPath);
                ItemsSource = collection.FlatModel;
            }
            finally
            {
                enumerator.Reset();
            }
        }
    }
}