using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using SecondCore.Utils;

namespace SecondCore.Controls
{
    public class DragDropManagerUtils
    {
        public static DragDropManager CreateAddRemoveManager()
        {
            var manager = new DragDropManager();
            manager.HandleDrop = AddRemoveState;
            return manager;
        }
        public static DragDropManager CreateMoveManager()
        {
            var manager = new DragDropManager();
            manager.HandleDrop = MoveState;
            manager.DragOver = MoveOverState;
            return manager;
        }
        #region 默认拖拽状态
        public static void AddRemoveState(DragDropManager manager, DragEventArgs args)
        {
            #region 默认执行方法
            var useType = manager.DataItemType;
            var targetSource = (manager.DragTarget as ItemsControl)?.ItemsSource;
            var dataItem = manager.DragDataItem;
            //增加新的，减少旧的
            var geType = typeof(ObservableCollection<>);
            var useCollection = geType.MakeGenericType(useType);
            var addMethod = useCollection.GetMethod("Add", new Type[] { useType });
            var removeMethod = useCollection.GetMethod("Remove", new Type[] { useType });
            if (targetSource != null && addMethod != null && manager.StartDataSource != null && removeMethod != null)
            {
                addMethod.Invoke(targetSource, new object[] { dataItem });
                removeMethod.Invoke(manager.StartDataSource, new object[] { dataItem });
            }
            #endregion
        }
        public static void MoveState(DragDropManager manager, DragEventArgs args)
        {
            #region 默认执行方法
            var useType = manager.DataItemType;
            var targetSource = (manager.DragTarget as ItemsControl).ItemsSource;
            var dataItem = manager.DragDataItem;
            //增加新的，减少旧的
            var geType = typeof(ObservableCollection<>);
            var useCollection = geType.MakeGenericType(useType);
            var moveMethod = useCollection.GetMethod("MoveItem", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (targetSource != null && moveMethod != null && manager.StartDataSource != null)
            {
                var dataGrid = manager.DragTarget as ItemsControl;
                var itemIndicator = manager.Tag as ItemIndicator;
                itemIndicator?.Clear();
                UIElement itemControl = itemIndicator?.ItemControl;
                if(itemControl==null)
                {
                    var point = args.GetPosition(dataGrid);
                    var testControl = dataGrid.InputHitTest(point) as UIElement;
                    itemControl = testControl?.FindVisualParent<DataGridRow>();
                    if (itemControl == null)
                        itemControl = testControl?.FindVisualParent<ListBoxItem>();
                }
                if (itemControl != null && manager.RealElement != null)
                {
                    int targetIndex = dataGrid.ItemContainerGenerator.IndexFromContainer(itemControl);
                    int sourceIndex = dataGrid.ItemContainerGenerator.IndexFromContainer(manager.RealElement);
                    if (itemIndicator != null)
                    {
                        //向上拖动，和向下拖动按照不同的逻辑修正targetIndex
                        if (!itemIndicator.IsTop && targetIndex < sourceIndex)
                        {
                            targetIndex++;
                        }
                        else if (itemIndicator.IsTop && targetIndex > sourceIndex)
                        {
                            targetIndex--;
                        }
                    }
                    moveMethod.Invoke(targetSource, new object[] { sourceIndex, targetIndex });
                }

                #endregion
            }
        }
        #endregion

        #region 拖拽显示样式
        public static void MoveOverState(DragDropManager manager, DragEventArgs args)
        {
            if(!(manager.Tag is ItemIndicator))
            {
                manager.Tag = new ItemIndicator();
            }
            #region 默认执行方法
            var testControl = args.OriginalSource as UIElement;
            var itemsControl = testControl?.FindVisualParent<ItemsControl>();
            var targetSource = itemsControl?.ItemsSource;
            if (targetSource == null)
                return;
            var dataItem = manager.DragDataItem;
            Control itemControl = testControl?.FindVisualParent<DataGridRow>();
            if (itemControl == null)
                itemControl = testControl?.FindVisualParent<ListBoxItem>();
            if (itemControl != null)
            {
                var height = itemControl.ActualHeight;
                var p=args.GetPosition(itemControl);
                if (p.Y > height / 2)
                {
                    //itemControl.BorderThickness = new Thickness(0, 0, 0, 3);
                    (manager.Tag as ItemIndicator)?.SetControl(itemControl, false);
                }
                else
                {
                    //itemControl.BorderThickness = new Thickness(0, 3, 0, 0);
                    (manager.Tag as ItemIndicator)?.SetControl(itemControl, true);
                }
            }
            #endregion
        }
        internal class ItemIndicator
        {
            public Control ItemControl { get; private set; }
            public bool IsTop { get; private set; }
            public Adorner Adorner { get; private set; }
            public void SetControl(Control control, bool isTop)
            {
                #region 操作之前将旧数据移除
                if (ItemControl != null)
                {
                    var adornerLayer = AdornerLayer.GetAdornerLayer(ItemControl);
                    if (Adorner != null)
                    {
                        adornerLayer.Remove(Adorner);
                        Adorner = null;
                    }
                    ItemControl = null;
                } 
                #endregion
                if (control != null)
                {
                    IsTop = isTop;
                    ItemControl = control;
                    Adorner = new IndicatorAdorner(control, isTop);
                    var adornerLayer = AdornerLayer.GetAdornerLayer(ItemControl);
                    adornerLayer.Add(Adorner);
                }
            }

            public void Clear()
            {
                SetControl(null, true);
            }
        }
        #endregion
    }

   
}
