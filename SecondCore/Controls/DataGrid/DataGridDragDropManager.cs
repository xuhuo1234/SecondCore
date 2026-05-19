using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using SecondCore.Utils;

namespace SecondCore.Controls
{
    /// <summary>
    /// DataGrid拖拽管理器
    /// </summary>
    public class DataGridDragDropManager
    {
        public static readonly DataGridDragDropManager Default = new DataGridDragDropManager();
        #region 外部属性控制
        #region 拖拽源设置
        public static readonly DependencyProperty CanDragProperty =
        DependencyProperty.RegisterAttached("CanDrag", typeof(bool), typeof(DataGridDragDropManager), new PropertyMetadata(false, OnCanDragChanged));
        [AttachedPropertyBrowsableForType(typeof(DataGrid))]
        public static bool GetCanDrag(DependencyObject dp)
        {
            return (bool)dp.GetValue(CanDragProperty);
        }
        [AttachedPropertyBrowsableForType(typeof(DataGrid))]
        public static void SetCanDrag(DependencyObject dp, bool value)
        {
            dp.SetValue(CanDragProperty, value);
        }
        public static void OnCanDragChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            DataGrid dataGrid = d as DataGrid;
            if (dataGrid == null)
                return;
            var canDrag = (bool)e.NewValue;
            dataGrid.PreviewMouseLeftButtonDown -= DataGrid_PreviewMouseLeftButtonDown;
            dataGrid.PreviewMouseMove -= DataGrid_PreviewMouseMove;
            dataGrid.PreviewQueryContinueDrag -= DataGrid_PreviewQueryContinueDrag;
            if (canDrag)
            {
                dataGrid.PreviewMouseLeftButtonDown += DataGrid_PreviewMouseLeftButtonDown;
                dataGrid.PreviewMouseMove += DataGrid_PreviewMouseMove;
                dataGrid.PreviewQueryContinueDrag += DataGrid_PreviewQueryContinueDrag;
            }
        }
        private static void DataGrid_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DataGrid dataGrid = sender as DataGrid;
            if (dataGrid == null)
                return;
            DataGridDragDropManager manager = GetDragDropManagerInner(sender);//获取manager
            if (manager == null)
                return;
            manager.IsDown = true;
            manager.DownPoint = e.GetPosition(dataGrid);
        }
        private static void DataGrid_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            DataGrid dataGrid = sender as DataGrid;
            if (dataGrid == null)
                return;
            DataGridDragDropManager manager = GetDragDropManagerInner(sender);
            if (manager == null)
                return;
            if (!manager.IsDown)
                return;
            var currentPoint = e.GetPosition(dataGrid);
            if ((manager.DownPoint - currentPoint).Length <= 2)
            {
                return;
            }
            manager.IsDown = false;
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                #region 开启拖拽
                #region 获取dataGridCell
                //点到单元格才执行命令
                HitTestResult htr = VisualTreeHelper.HitTest(dataGrid, e.GetPosition(dataGrid));
                if (htr == null)
                    return;
                var o = htr.VisualHit as Visual;
                if (o == null)
                    return;
                DataGridRow dgr = o.FindVisualParent<DataGridRow>() as DataGridRow;
                if (dgr == null)
                    return;
                var directGrid = dgr.FindVisualParent<DataGrid>();
                if (directGrid != dataGrid)
                    return;
                #endregion
                manager.CreatePopup(dgr);
                manager.ShowPopup(null);

                //记录数据源对象
                if (dgr.Item == null)
                    return;
                manager.DataItemType = dgr.Item.GetType();
                manager.DataItem = dgr.Item;
                manager.DragSource = dataGrid;
                manager.StartDataSource = dataGrid.ItemsSource;
                manager.IsPressed = true;
                Task t = new Task((obj) =>
                {
                    Thread.Sleep(500);
                    if (!(obj is DataGridDragDropManager ma))
                    {
                        return;
                    }
                    while (true)
                    {
                        Thread.Sleep(100);
                        if (!ma.IsPressed)
                        {
                            ma.HidePopup(null);
                            break;
                        }
                        manager.IsPressed = false;
                    }

                }, manager);
                t.Start();
                DragDrop.DoDragDrop(dataGrid, dgr.Item, DragDropEffects.Move);
                #endregion
            }
        }
        private static void DataGrid_PreviewQueryContinueDrag(object sender, QueryContinueDragEventArgs e)
        {
            DataGridDragDropManager manager = GetDragDropManagerInner(sender);//获取manager
            if (manager == null)
                return;
            manager.IsPressed = true;
            switch (e.Action)
            {
                case DragAction.Continue:
                    manager.ShowPopup(null);
                    break;
                case DragAction.Drop:
                case DragAction.Cancel:
                    manager.HidePopup(null);
                    break;
                default:
                    break;
            }
        }
        #endregion

        #region 拖放目标设置
        public static readonly DependencyProperty CanDropProperty =
        DependencyProperty.RegisterAttached("CanDrop", typeof(bool), typeof(DataGridDragDropManager), new PropertyMetadata(false, OnCanDropChanged));
        [AttachedPropertyBrowsableForType(typeof(DataGrid))]
        public static bool GetCanDrop(DependencyObject dp)
        {
            return (bool)dp.GetValue(CanDropProperty);
        }
        [AttachedPropertyBrowsableForType(typeof(DataGrid))]
        public static void SetCanDrop(DependencyObject dp, bool value)
        {
            dp.SetValue(CanDropProperty, value);
        }
        public static void OnCanDropChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            DataGrid dataGrid = d as DataGrid;
            if (dataGrid == null)
                return;
            var canDrag = (bool)e.NewValue;
            dataGrid.DragOver -= DataGrid_DragOver;
            dataGrid.Drop -= DataGrid_Drop;
            if (canDrag)
            {
                dataGrid.DragOver += DataGrid_DragOver;
                dataGrid.Drop += DataGrid_Drop;
            }
        }
        private static void DataGrid_DragOver(object sender, DragEventArgs e)
        {
            DataGrid dataGrid = sender as DataGrid;
            if (dataGrid == null)
                return;
            Point pos = e.GetPosition(dataGrid);
            double comparValue = 20;
            //如果靠近下边框，或者上边框20以内，则进行滚动
            //嵌套显示，暂时不做处理
            //if (Math.Abs(pos.Y) > comparValue && Math.Abs(dataGrid.ActualHeight - pos.Y) > comparValue)
            //{
            //    return;
            //}
            HitTestResult result = VisualTreeHelper.HitTest(dataGrid, pos);
            if (result == null)
                return;
            var visual = result.VisualHit as Visual;
            if (visual == null)
                return;
            //dataGridRow.IsSelected = true;

            //找到相关位置乡下滑动
            var useScroll = visual.FindVisualParent<ScrollViewer>();
            while (useScroll != null && useScroll.ComputedVerticalScrollBarVisibility == Visibility.Collapsed)
            {
                useScroll = useScroll.FindVisualParent<ScrollViewer>(false);
            }
            if (useScroll != null)
            {
                if (useScroll.ActualHeight - pos.Y <= comparValue)
                {
                    useScroll.ScrollToVerticalOffset(useScroll.VerticalOffset + 5);
                }
                if (Math.Abs(pos.Y) <= comparValue)
                {
                    useScroll.ScrollToVerticalOffset(useScroll.VerticalOffset - 5);
                }
            }
        }

        private static void DataGrid_Drop(object sender, DragEventArgs e)
        {
            DataGridDragDropManager manager = GetDragDropManagerInner(sender);//获取manager
            if (manager == null)
                return;
            manager.HidePopup(null);
            DataGrid dataGrid = sender as DataGrid;
            if (dataGrid == null)
                return;
            var useType = manager.DataItemType;
            if (useType == null)
                return;
            manager.DragTarget = dataGrid;
            //以后扩展计算索引
            var dataItem = e.Data.GetData(useType);
            manager.DragDataItem = dataItem;
            manager.OnHandleDrop(e);
        }
        #endregion
        #region 拖放管理类
        public static readonly DependencyProperty DragDropManagerProperty =
  DependencyProperty.RegisterAttached("DragDropManager", typeof(DataGridDragDropManager), typeof(DataGridDragDropManager), new PropertyMetadata(defaultValue: null));
        [AttachedPropertyBrowsableForType(typeof(DataGrid))]
        public static DataGridDragDropManager GetDragDropManager(DependencyObject dp)
        {
            return (DataGridDragDropManager)dp.GetValue(DragDropManagerProperty);
        }
        [AttachedPropertyBrowsableForType(typeof(DataGrid))]
        public static void SetDragDropManager(DependencyObject dp, DataGridDragDropManager value)
        {
            dp.SetValue(DragDropManagerProperty, value);
        }
        private static DataGridDragDropManager GetDragDropManagerInner(object sender)
        {
            DataGrid dataGrid = sender as DataGrid;
            if (dataGrid == null)
                return null;
            DataGridDragDropManager manager = GetDragDropManager(dataGrid);// m_Manager;
            return manager;
        }
        #endregion
        protected virtual void OnHandleDrop(DragEventArgs args)
        {
            if (HandleDrop != null)
            {
                HandleDrop.Invoke(this, args);
                return;
            }
            #region 默认执行方法
            var manager = this;
            var useType = manager.DataItemType;
            var targetSource = (manager.DragTarget as DataGrid)?.ItemsSource;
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
        public Action<DataGridDragDropManager, DragEventArgs> HandleDrop { get; set; }
        #endregion
        /// <summary>
        /// 弹窗监控
        /// </summary>
        internal Task PopTaskWatcher { get; private set; }
        /// <summary>
        /// 鼠标是否是按下状态
        /// </summary>
        internal bool IsPressed { get; private set; }
        /// <summary>
        /// 鼠标是否按下
        /// </summary>
        internal bool IsDown { get; private set; }
        /// <summary>
        /// 拖拽数据类型
        /// </summary>
        public Type DataItemType { get; private set; }
        /// <summary>
        /// 拖拽数据
        /// </summary>
        public object DataItem { get; private set; }
        /// <summary>
        /// 拖拽数据源信息
        /// </summary>
        public object StartDataSource { get; private set; }
        /// <summary>
        /// 拖拽源
        /// </summary>
        public DependencyObject DragSource { get; private set; }
        /// <summary>
        /// 拖拽目标
        /// </summary>
        public DependencyObject DragTarget { get; private set; }
        /// <summary>
        /// 拖拽的数据项
        /// </summary>
        public object DragDataItem { get; private set; }

        /// <summary>
        /// 鼠标点下时的点
        /// </summary>
        public Point DownPoint { get;private set; }
        #region 拖拽展示模块
        private Popup m_DragPopup;
        private Popup CreatePopup(FrameworkElement frameworkElement)
        {
            if (m_DragPopup != null)
            {
                return m_DragPopup;
            }
            var brush = new VisualBrush(frameworkElement)
            {
                AlignmentX = AlignmentX.Left,
                AlignmentY = AlignmentY.Top,
                Stretch = Stretch.None,
            };
            Popup result = new Popup();
            result.IsHitTestVisible = false;
            result.Placement = PlacementMode.Mouse;
            result.AllowsTransparency = true;
            Border border = new Border() { BorderBrush = Brushes.LightSteelBlue, BorderThickness = new Thickness(2), Opacity = 0.75 };
            border.Height = frameworkElement.ActualHeight;
            border.Width = frameworkElement.ActualWidth;
            border.Background = brush;

            result.Child = border;
            //border.Child = new Rectangle() { Fill = brush };
            m_DragPopup = result;
            return result;
        }
        private void ShowPopup(MouseEventArgs e)
        {
            if (m_DragPopup == null)
                return;
            m_DragPopup.IsOpen = false;
            m_DragPopup.IsOpen = true;
        }
        private void HidePopup(MouseEventArgs e)
        {
            if (m_DragPopup == null)
                return;
            m_DragPopup.Dispatcher.Invoke(() => m_DragPopup.IsOpen = false);
            //要置空吧
            m_DragPopup = null;
        }
        #endregion
    }
}
