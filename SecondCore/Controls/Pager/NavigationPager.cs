using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace SecondCore.Controls
{ /// <summary>
  /// 导航分页
  /// </summary>
    public class NavigationPager : Control, INotifyPropertyChanged
    {
        public static readonly DependencyProperty AttachElementProperty = DependencyProperty.Register("AttachElement",
            typeof(UIElement),
            typeof(NavigationPager), new PropertyMetadata(null));

        public static readonly RoutedEvent PageIndexChangingEvent = EventManager.RegisterRoutedEvent("PageIndexChanging",
            RoutingStrategy.Direct, typeof(EventHandler<PageChangingEventArgs>), typeof(NavigationPager));
        public static readonly RoutedEvent PageIndexChangedEvent = EventManager.RegisterRoutedEvent("PageIndexChanged",
            RoutingStrategy.Direct, typeof(EventHandler<PageChangedEventArgs>), typeof(NavigationPager));
        /// <summary>
        /// 当前页索引，从1开始
        /// </summary>
        public static readonly DependencyProperty CurrentPageIndexProperty;
        /// <summary>
        /// 总页数
        /// </summary>
        public static readonly DependencyProperty TotalPageCountProperty;
        /// <summary>
        /// 总页数标签是否显示
        /// </summary>
        public static readonly DependencyProperty TotalPageVisibleProperty;
        /// <summary>
        /// 每页项目数量
        /// </summary>
        public static readonly DependencyProperty PerPageItemCountProperty;



        static NavigationPager()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(NavigationPager), new FrameworkPropertyMetadata(typeof(NavigationPager)));
            CurrentPageIndexProperty = DependencyProperty.Register("CurrentPageIndex", typeof(int), typeof(NavigationPager), new PropertyMetadata(1, new PropertyChangedCallback(OnCurrentPageChanged), new CoerceValueCallback(OnCoerceCurrentPage)));
            TotalPageCountProperty = DependencyProperty.Register("TotalPageCount", typeof(int), typeof(NavigationPager), new PropertyMetadata(0, new PropertyChangedCallback(OnPageCountChanged)));
            TotalPageVisibleProperty = DependencyProperty.Register("TotalPageVisible", typeof(bool), typeof(NavigationPager), new PropertyMetadata(true, null));
            PerPageItemCountProperty = DependencyProperty.Register("PerPageItemCount", typeof(int), typeof(NavigationPager), new PropertyMetadata(50, null, new CoerceValueCallback(OnCoercePerPageItemCount)));
        }
        /// <summary>
        /// 当前页索引
        /// </summary>
        public int CurrentPageIndex
        {
            get { return (int)GetValue(CurrentPageIndexProperty); }
            set { SetValue(CurrentPageIndexProperty, value); }
        }
        /// <summary>
        /// 总页数
        /// </summary>
        public int TotalPageCount
        {
            get { return (int)GetValue(TotalPageCountProperty); }
            set { SetValue(TotalPageCountProperty, value); }
        }
        /// <summary>
        /// 总页数是否显示
        /// </summary>
        public bool TotalPageVisible
        {
            get { return (bool)GetValue(TotalPageVisibleProperty); }
            set { SetValue(TotalPageVisibleProperty, value); }
        }
        /// <summary>
        /// 每页条目数量（变动时，不实时引起刷新，实时刷新暂不实现）
        /// </summary>
        public int PerPageItemCount
        {
            get { return (int)GetValue(PerPageItemCountProperty); }
            set { SetValue(PerPageItemCountProperty, value); }
        }
        /// <summary>
        /// 附加元素
        /// </summary>
        public UIElement AttachElement
        {
            get { return this.GetValue(AttachElementProperty) as UIElement; }
            set { this.SetValue(AttachElementProperty, value); }
        }
        private static void OnCurrentPageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            NavigationPager p = d as NavigationPager;
            p?.ChangePageIndex((int)e.OldValue, (int)e.NewValue);
            //p?.NotifyBtnEnabled();
        }
        private static object OnCoerceCurrentPage(DependencyObject d, object value)
        {
            NavigationPager rangeBase = (NavigationPager)d;
            var currentPage = (int)value;
            int totalPageCount = rangeBase.TotalPageCount;
            if (currentPage < 1)
            {
                return 1;
            }
            if (currentPage > totalPageCount)
            {
                return totalPageCount;
            }
            return value;
        }
        private static void OnPageCountChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            NavigationPager p = d as NavigationPager;
            p?.NotifyBtnEnabled();
        }

        #region 模板元素操作
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            var btnFirst = this.Template.FindName("BtnFirst", this) as Button;
            if (btnFirst != null)
            {
                btnFirst.Click += BtnFirst_Click;
            }
            var btnPrevious = this.Template.FindName("BtnPrevious", this) as Button;
            if (btnPrevious != null)
            {
                btnPrevious.Click += BtnPrevious_Click; ;
            }
            var btnNext = this.Template.FindName("BtnNext", this) as Button;
            if (btnNext != null)
            {
                btnNext.Click += BtnNext_Click;
            }
            var btnLast = this.Template.FindName("BtnLast", this) as Button;
            if (btnLast != null)
            {
                btnLast.Click += BtnLast_Click;
            }
            var textBox = this.Template.FindName("PART_CurrentPage", this) as TextBox;
            if (textBox != null)
            {
                textBox.KeyUp += TextBox_KeyUp;
                textBox.LostFocus += TextBox_LostFocus;
            }
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var textBox = sender as TextBox;
            if (textBox != null)
            {
                BindingExpression binding = textBox.GetBindingExpression(TextBox.TextProperty);
                //恢复默认值
                binding.UpdateTarget();
                //textBox.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
            }
        }

        private void TextBox_KeyUp(object sender, KeyEventArgs e)
        {
            //强制页码更新 
            var textBox = sender as TextBox;
            if (e.Key == Key.Enter && textBox != null)
            {
                BindingExpression binding = textBox.GetBindingExpression(TextBox.TextProperty);
                binding.UpdateSource();
                //textBox.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
            }
        }

        private void BtnLast_Click(object sender, RoutedEventArgs e)
        {
            SetCurrentPageIndex(this.TotalPageCount);
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            SetCurrentPageIndex(Math.Min(this.CurrentPageIndex + 1, this.TotalPageCount));
        }

        private void BtnPrevious_Click(object sender, RoutedEventArgs e)
        {
            SetCurrentPageIndex(Math.Max(this.CurrentPageIndex - 1, 1));
        }

        private void BtnFirst_Click(object sender, RoutedEventArgs e)
        {
            SetCurrentPageIndex(1);
        }
        #endregion
        /// <summary>
        /// 能跳转到第一个
        /// </summary>

        public bool CanGoFirst
        {
            get { return this.CurrentPageIndex > 1; }
        }
        /// <summary>
        /// 能跳转到最后一个
        /// </summary>
        public bool CanGoLast
        {
            get { return this.CurrentPageIndex < TotalPageCount; }
        }


        #region 相关事件处理
        /// <summary>
        /// 是否是内部编辑
        /// </summary>
        private bool InnerEditing { get; set; }
        public void BeginInEdit()
        {
            InnerEditing = true;
        }
        public void EndInEdit()
        {
            InnerEditing = false;
        }
        public void SetCurrentPageIndex(int index)
        {
            ChangePageIndex(this.CurrentPageIndex, index);
        }

        private void ChangePageIndex(int oldIndex, int newIndex)
        {
            if (InnerEditing)
                return;
            try
            {
                BeginInEdit();
                //index相同也要重新执行，当刷新
                var eventArgs = new PageChangingEventArgs() { OldPageIndex = oldIndex, NewPageIndex = newIndex };
                eventArgs.RoutedEvent = PageIndexChangingEvent;
                eventArgs.Source = this;
                this.RaiseEvent(eventArgs);
                if (!eventArgs.IsCancel)
                {
                    this.CurrentPageIndex = newIndex;
                    var eventChangedArgs = new PageChangedEventArgs() { CurrentPageIndex = newIndex };
                    eventChangedArgs.RoutedEvent = PageIndexChangedEvent;
                    eventChangedArgs.Source = this;
                    this.RaiseEvent(eventChangedArgs);

                    #region 自动更新处理
                    //page变更事件和自动处理同时进行
                    if (this.CanAutoPaginationManager())
                    {
                        this.UpdatePageItem(this.RefItemsSource.OfType<object>().ToList(), this.ItemsControl);
                    }
                    #endregion
                }
                else
                {
                    this.CurrentPageIndex = oldIndex;
                }
            }
            finally
            {
                EndInEdit();
                NotifyBtnEnabled();
            }
        }
        public event EventHandler<PageChangingEventArgs> PageIndexChanging
        {
            add { this.AddHandler(PageIndexChangingEvent, value); }
            remove { this.RemoveHandler(PageIndexChangingEvent, value); }
        }
        public event EventHandler<PageChangedEventArgs> PageIndexChanged
        {
            add { this.AddHandler(PageIndexChangedEvent, value); }
            remove { this.RemoveHandler(PageIndexChangedEvent, value); }
        }
        #endregion
        #region INotifyPropertyChanged成员
        public event PropertyChangedEventHandler PropertyChanged;
        public void NotifyPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        public void NotifyBtnEnabled()
        {
            NotifyPropertyChanged(nameof(CanGoFirst));
            NotifyPropertyChanged(nameof(CanGoLast));
        }

        #endregion

        #region 自动控制模式
        /// <summary>
        /// 是否自动分页
        /// </summary>
        public static readonly DependencyProperty AutoPaginationProperty = DependencyProperty.Register("AutoPagination", typeof(bool), typeof(NavigationPager),
            new PropertyMetadata(false, new PropertyChangedCallback(OnChangedAutoPaginationManager)));
        /// <summary>
        /// 关联构件
        /// </summary>
        public static readonly DependencyProperty ItemsControlProperty = DependencyProperty.Register("ItemsControl", typeof(ItemsControl), typeof(NavigationPager),
            new PropertyMetadata(null, new PropertyChangedCallback(OnChangedAutoPaginationManager)));
        /// <summary>
        /// 关联数据源
        /// </summary>
        public static readonly DependencyProperty RefItemsSourceProperty = DependencyProperty.Register("RefItemsSource", typeof(IEnumerable), typeof(NavigationPager),
            new PropertyMetadata(null, new PropertyChangedCallback(OnChangedAutoPaginationManager)));
        /// <summary>
        /// 数据源刷新是否重置当前索引,默认为false
        /// </summary>
        public static readonly DependencyProperty ResetIndexProperty = DependencyProperty.Register("ResetIndex", typeof(bool), typeof(NavigationPager),
            new PropertyMetadata(false));
        /// <summary>
        /// 自动分页
        /// </summary>
        public bool AutoPagination
        {
            get { return (bool)GetValue(AutoPaginationProperty); }
            set { SetValue(AutoPaginationProperty, value); }
        }
        /// <summary>
        /// 关联构件
        /// </summary>
        public ItemsControl ItemsControl
        {
            get { return (ItemsControl)GetValue(ItemsControlProperty); }
            set { SetValue(ItemsControlProperty, value); }
        }
        /// <summary>
        /// 关联数据源
        /// </summary>
        public IEnumerable RefItemsSource
        {
            get { return (IEnumerable)GetValue(RefItemsSourceProperty); }
            set { SetValue(RefItemsSourceProperty, value); }
        }
        /// <summary>
        ///  数据源刷新是否重置当前索引
        /// </summary>
        public bool ResetIndex
        {
            get { return (bool)GetValue(ResetIndexProperty); }
            set { SetValue(ResetIndexProperty, value); }
        }
        private static void OnChangedAutoPaginationManager(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            NavigationPager p = d as NavigationPager;
            if (p == null || !p.CanAutoPaginationManager())
                return;
            //p.CurrentPageIndex = 1;//自动发生变化时，将当前页索引设置成1；页索引从1开始
            if (e.Property == RefItemsSourceProperty)
            {
                if (e.NewValue is INotifyCollectionChanged collection)
                {
                    collection.CollectionChanged -= p.Collection_CollectionChanged;
                    collection.CollectionChanged += p.Collection_CollectionChanged;
                }
                if (e.OldValue is INotifyCollectionChanged collectionOld)
                {
                    collectionOld.CollectionChanged -= p.Collection_CollectionChanged;
                }
            }
            var useItems = p.RefItemsSource.OfType<object>().ToList();
            p.TotalPageCount = Math.Max(0, useItems.Count - 1) / p.PerPageItemCount + 1;
            p.UpdatePageItem(useItems, p.ItemsControl);
            //页码要不要归1?；
            if (p.ResetIndex)
            {
                p.CurrentPageIndex = 1;
            }
        }

        private void Collection_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            var useItems = this.RefItemsSource.OfType<object>().ToList();
            this.TotalPageCount = Math.Max(0, useItems.Count - 1) / this.PerPageItemCount + 1;
            this.UpdatePageItem(useItems, this.ItemsControl);
        }

        private bool CanAutoPaginationManager()
        {
            if (!this.AutoPagination || this.RefItemsSource == null || this.ItemsControl == null)
                return false;
            return true;
        }
        private static object OnCoercePerPageItemCount(DependencyObject d, object value)
        {
            NavigationPager rangeBase = (NavigationPager)d;
            var perPageItemCount = (int)value;
            if (perPageItemCount < 1)
            {
                return 1;
            }
            return value;
        }
        #endregion

        #region 更新分页封装
        /// <summary>
        /// 更新分页显示信息
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="items"></param>
        /// <param name="currentPage"></param>
        /// <param name="countPerPage"></param>
        /// <param name="callBack"></param>
        public static void UpdatePageItem<T>(List<T> items, int currentPage, int countPerPage, Action<List<T>> callBack)
        {
            if (items == null)
                return;
            //在数组中，某个位置索引是n,那么代表它前面出现了n个对象
            var useOffset = Math.Min(items.Count - (currentPage - 1) * countPerPage, countPerPage);
            var useItems = items.GetRange((currentPage - 1) * countPerPage, useOffset);
            callBack?.Invoke(useItems);
        }
        /// <summary>
        /// 更新分页显示信息
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="items"></param>
        /// <param name="currentPage"></param>
        /// <param name="countPerPage"></param>
        /// <param name="itemsControl"></param>
        public static void UpdatePageItem<T>(List<T> items, int currentPage, int countPerPage, ItemsControl itemsControl)
        {
            if (items == null)
                return;
            var startIndex = (currentPage - 1) * countPerPage;
            if (startIndex >= items.Count && items.Count != 0)
            {
                return;
            }
            var useOffset = Math.Min(items.Count - startIndex, countPerPage);
            var useItems = items.GetRange(startIndex, useOffset);
            itemsControl.ItemsSource = null;
            itemsControl.ItemsSource = new ObservableCollection<T>(useItems);
        }
        /// <summary>
        /// 变更分页项
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="items"></param>
        /// <param name="callBack"></param>
        public void UpdatePageItem<T>(List<T> items, Action<List<T>> callBack)
        {
            UpdatePageItem(items, this.CurrentPageIndex, this.PerPageItemCount, callBack);
        }
        /// <summary>
        /// 变更分页项
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="items"></param>
        /// <param name="itemsControl"></param>
        public void UpdatePageItem<T>(List<T> items, ItemsControl itemsControl)
        {
            var startIndex = (CurrentPageIndex - 1) * PerPageItemCount;
            if (startIndex >= items.Count && CurrentPageIndex != 1)
            {
                //设置当前索引，触发变换;
                CurrentPageIndex = 1;
                return;
            }
            //否则，手动触发
            UpdatePageItem(items, this.CurrentPageIndex, this.PerPageItemCount, itemsControl);
        }
        #endregion
    }

    #region 关联事件类
    /// <summary>
    /// 当前索引正在变化参数
    /// </summary>
    public class PageChangingEventArgs : RoutedEventArgs
    {
        public int OldPageIndex { get; set; }
        public int NewPageIndex { get; set; }
        public bool IsCancel { get; set; }
    }
    /// <summary>
    /// 当前索引变化完成参数
    /// </summary>
    public class PageChangedEventArgs : RoutedEventArgs
    {
        public int CurrentPageIndex { get; set; }
    }
    #endregion
}
