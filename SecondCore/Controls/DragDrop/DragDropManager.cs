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
    /// 拖拽管理器
    /// </summary>
    public class DragDropManager
    {
        public static readonly DragDropManager Default = new DragDropManager();
        #region 外部属性控制
        #region 拖拽源设置
        public static readonly DependencyProperty CanDragProperty =
        DependencyProperty.RegisterAttached("CanDrag", typeof(bool), typeof(DragDropManager), new PropertyMetadata(false, OnCanDragChanged));
        public static bool GetCanDrag(DependencyObject dp)
        {
            return (bool)dp.GetValue(CanDragProperty);
        }
        public static void SetCanDrag(DependencyObject dp, bool value)
        {
            dp.SetValue(CanDragProperty, value);
        }
        public static void OnCanDragChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            UIElement uiElement = d as UIElement;
            if (uiElement == null)
                return;
            var canDrag = (bool)e.NewValue;
            uiElement.PreviewMouseLeftButtonDown -= Source_PreviewMouseLeftButtonDown;
            uiElement.PreviewMouseMove -= Source_PreviewMouseMove;
            uiElement.PreviewQueryContinueDrag -= Source_PreviewQueryContinueDrag;
            if (canDrag)
            {
                uiElement.PreviewMouseLeftButtonDown += Source_PreviewMouseLeftButtonDown;
                uiElement.PreviewMouseMove += Source_PreviewMouseMove;
                uiElement.PreviewQueryContinueDrag += Source_PreviewQueryContinueDrag;
            }
        }
        private static void Source_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            UIElement uiElement = sender as UIElement;
            if (uiElement == null)
                return;
            DragDropManager manager = GetDragDropManagerInner(sender);
            if (manager == null)
                return;
            manager.IsDown = true;
            manager.DownPoint = e.GetPosition(uiElement);
        }
        private static void Source_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            UIElement uiElement = sender as UIElement;
            if (uiElement == null)
                return;
            DragDropManager manager = GetDragDropManagerInner(sender);
            if (manager == null || !manager.IsDown)
                return;
            var currentPoint = e.GetPosition(uiElement);
            if ((manager.DownPoint - currentPoint).Length <= 2)
            {
                return;
            }
            manager.IsDown = false;
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                var tempPoint = manager.DownPoint;// e.GetPosition(uiElement)
                #region 开启拖拽
                HitTestResult htr = VisualTreeHelper.HitTest(uiElement, tempPoint);
                if (htr == null)
                    return;
                var hitElement = htr.VisualHit as Visual;
                if (hitElement == null)
                    return;
                StartDragArgs dragArgs = new StartDragArgs();
                dragArgs.HitElement = hitElement;
                dragArgs.Container = uiElement;
                manager.OnHandleDrag(dragArgs);
                if (!dragArgs.CanDrag || dragArgs.DragObject == null)
                    return;
                manager.CreatePopup(dragArgs.RealElement);
                manager.ShowPopup(null);
                manager.DataItemType = dragArgs.DragObject.GetType();
                manager.DataItem = dragArgs.DragObject;
                manager.DragSource = dragArgs.Container;
                manager.StartDataSource = dragArgs.ItemsSorce;
                manager.IsPressed = true;
                manager.RealElement = dragArgs.RealElement;
                Task t = new Task((obj) =>
                {
                    Thread.Sleep(500);
                    if (!(obj is DragDropManager ma))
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
                DragDrop.DoDragDrop(uiElement, manager.DataItem, DragDropEffects.Move);
                #endregion
            }
        }
        private static void Source_PreviewQueryContinueDrag(object sender, QueryContinueDragEventArgs e)
        {
            DragDropManager manager = GetDragDropManagerInner(sender);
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
        DependencyProperty.RegisterAttached("CanDrop", typeof(bool), typeof(DragDropManager), new PropertyMetadata(false, OnCanDropChanged));
        public static bool GetCanDrop(DependencyObject dp)
        {
            return (bool)dp.GetValue(CanDropProperty);
        }
        public static void SetCanDrop(DependencyObject dp, bool value)
        {
            dp.SetValue(CanDropProperty, value);
        }
        public static void OnCanDropChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            UIElement uiElement = d as UIElement;
            if (uiElement == null)
                return;
            var canDrag = (bool)e.NewValue;
            uiElement.DragOver -= Target_DragOver;
            uiElement.Drop -= Target_Drop;
            if (canDrag)
            {
                uiElement.DragOver += Target_DragOver;
                uiElement.Drop += Target_Drop;
            }
        }
        private static void Target_DragOver(object sender, DragEventArgs e)
        {
            UIElement uiElement = sender as UIElement;
            if (uiElement == null)
                return;
            DragDropManager manager = GetDragDropManagerInner(sender);
            if (manager != null)
            {
                manager.OnDragOver(e);
            }
            Point pos = e.GetPosition(uiElement);
            double comparValue = 20;
            //如果靠近下边框，或者上边框20以内，则进行滚动
            HitTestResult result = VisualTreeHelper.HitTest(uiElement, pos);
            if (result == null)
                return;
            var visual = result.VisualHit as Visual;
            if (visual == null)
                return;
            //找到相关位置向下滑动
            var useScroll = visual.FindVisualParent<ScrollViewer>();
            while (useScroll != null && useScroll.ComputedVerticalScrollBarVisibility == Visibility.Collapsed)
            {
                useScroll = useScroll.FindVisualParent<ScrollViewer>(false);
            }
            if (useScroll != null)
            {
                Point relativePos = e.GetPosition(useScroll);
                if (useScroll.ActualHeight - relativePos.Y <= comparValue)
                {
                    useScroll.ScrollToVerticalOffset(useScroll.VerticalOffset + 5);
                }
                if (relativePos.Y <= comparValue)
                {
                    useScroll.ScrollToVerticalOffset(useScroll.VerticalOffset - 5);
                }
                // Console.WriteLine(uiElement.ToString());
            }
        }

        private static void Target_Drop(object sender, DragEventArgs e)
        {
            DragDropManager manager = GetDragDropManagerInner(sender);
            if (manager == null)
                return;
            manager.HidePopup(null);
            UIElement target = sender as UIElement;
            if (target == null)
                return;
            var useType = manager.DataItemType;
            if (useType == null)
                return;
            manager.DragTarget = target;
            //TODO 以后扩展计算索引项，进行可视化显示
            var dataItem = e.Data.GetData(useType);
            manager.DragDataItem = dataItem;
            manager.OnHandleDrop(e);
        }
        #endregion
        #region 拖放管理类
        public static readonly DependencyProperty DragDropManagerProperty =
  DependencyProperty.RegisterAttached("DragDropManager", typeof(DragDropManager), typeof(DragDropManager), new PropertyMetadata(defaultValue: null));
        public static DragDropManager GetDragDropManager(DependencyObject dp)
        {
            return (DragDropManager)dp.GetValue(DragDropManagerProperty);
        }
        public static void SetDragDropManager(DependencyObject dp, DragDropManager value)
        {
            dp.SetValue(DragDropManagerProperty, value);
        }
        /// <summary>
        /// 获取拖拽管理器
        /// </summary>
        /// <param name="sender"></param>
        /// <returns></returns>
        private static DragDropManager GetDragDropManagerInner(object sender)
        {
            UIElement uiElement = sender as UIElement;
            if (uiElement == null)
                return null;
            DragDropManager manager = GetDragDropManager(uiElement);
            return manager;
        }
        #endregion

        #endregion
        #region Drag特殊处理
        public class StartDragArgs
        {
            /// <summary>
            ///命中元素
            /// </summary>
            public Visual HitElement { get; set; }
            /// <summary>
            ///实际拖拽对象
            /// </summary>
            public FrameworkElement RealElement { get; set; }
            /// <summary>
            /// 关联容器
            /// </summary>
            public UIElement Container { get; set; }
            /// <summary>
            /// 关联容器的数据源
            /// </summary>
            public object ItemsSorce { get; set; }
            /// <summary>
            /// 拖拽的数据对象
            /// </summary>
            public object DragObject { get; set; }
            /// <summary>
            /// 是否能拖拽
            /// </summary>
            public bool CanDrag { get; set; }
        }
        public Action<DragDropManager, StartDragArgs> HandleDrag { get; set; }
        /// <summary>
        /// 处理拽操作
        /// </summary>
        /// <param name="args"></param>
        protected virtual void OnHandleDrag(StartDragArgs args)
        {
            if (HandleDrag != null)
            {
                HandleDrag.Invoke(this, args);
                return;
            }
            #region 获取DataGridRow
            //点到DataGridRow才生效
            Control itemControl = null;
            object useItem = null;
            #region 处理DatagGridRow
            var dgr = args.HitElement.FindVisualParent<DataGridRow>() as DataGridRow;
            itemControl = dgr;
            if (dgr != null)
            {
                useItem = dgr.Item;
            }
            #endregion
            #region 处理listBox
            if (itemControl == null)
            {
                var listBoxItem = args.HitElement.FindVisualParent<ListBoxItem>() as ListBoxItem;
                itemControl = listBoxItem;
                if (listBoxItem != null)
                {
                    useItem = listBoxItem.DataContext;
                }
            }
            #endregion
            if (itemControl == null)
            {
                args.CanDrag = false;
                return;
            }
            var directContainer = itemControl.FindVisualParent<ItemsControl>();
            if (directContainer != args.Container)
            {
                args.CanDrag = false;
                return;
            }
            args.ItemsSorce = directContainer.ItemsSource;
            args.RealElement = itemControl;
            args.DragObject = useItem;
            args.CanDrag = true;
            #endregion
        }
        #endregion
        #region Drop特殊处理
        protected virtual void OnHandleDrop(DragEventArgs args)
        {
            if (HandleDrop != null)
            {
                HandleDrop.Invoke(this, args);
                return;
            }
        }
        public Action<DragDropManager, DragEventArgs> HandleDrop { get; set; }
        #endregion

        #region 实时变化项
        public Action<DragDropManager, DragEventArgs> DragOver { get; set; }
        protected virtual void OnDragOver(DragEventArgs args)
        {
            if (DragOver != null)
            {
                DragOver.Invoke(this, args);
            }
        }
        #endregion
        #region 实例属性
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
        public Point DownPoint { get; private set; }

        /// <summary>
        ///实际拖拽对象
        /// </summary>
        public FrameworkElement RealElement { get; set; }

        /// <summary>
        /// 关联扩展信息
        /// </summary>
        public object Tag { get; set; }
        #endregion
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
