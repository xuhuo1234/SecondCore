using SecondCore.Data;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace SecondCore.Components
{

    /// <summary>
    /// 项目过滤事件参数
    /// </summary>
    public class ItemFilterEventArgs : EventArgs
    {
        /// <summary>
        /// 数据源
        /// </summary>
        public object Source { get; set; }
        /// <summary>
        /// 内部事件项目事件
        /// </summary>
        public PropertyChangedEventArgs ItemArgs { get; set; }
        /// <summary>
        /// 内部集合事件
        /// </summary>
        public NotifyCollectionChangedEventArgs CollectionArgs { get; set; }
        /// <summary>
        /// 是否是Item事件
        /// </summary>
        public bool IsItemArgs
        {
            get
            {
                return ItemArgs != null;
            }
        }
    }
    /// <summary>
    /// 条目过滤集合
    /// </summary>
    public class ItemFilterSet : BindingObject, IItemPropertyChanged
    {
        #region 数据方法
        public ItemFilterSet()
        {
            ItemsSource = new OwnerObservableCollection<ItemFilter>(this);
            ItemsSource.CollectionChanged += ItemsSource_CollectionChanged;
        }
        #endregion

        private OwnerObservableCollection<ItemFilter> m_ItemsSource;
        /// <summary>
        /// 数据集合
        /// </summary>
        public OwnerObservableCollection<ItemFilter> ItemsSource
        {
            get { return this.m_ItemsSource; }
            private set
            {

                this.m_ItemsSource = value;
                RaisePropertyChanged(nameof(ItemsSource));
            }
        }
        /// <summary>
        /// 是否时内部编辑
        /// </summary>
        public bool IsInnerEdit { get; private set; } = false;
        /// <summary>
        /// 关联数据项
        /// </summary>
        public object DataSource { get; set; }
        #region 索引信息维护
        /// <summary>
        /// 是否更新字典数据源
        /// </summary>
        private bool ChangeCache { get; set; } = true;
        private Dictionary<string, ItemFilter> FilterCache = new Dictionary<string, ItemFilter>();
        /// <summary>
        /// 获取指定id的过滤器，如果id不存在返回null
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public  virtual ItemFilter this[string id]
        {
            get
            {
                if(ChangeCache)
                {
                    try
                    {
                        FilterCache.Clear();
                        foreach (ItemFilter item in ItemsSource)
                        {
                            if (string.IsNullOrWhiteSpace(item.Id))
                                continue;
                            FilterCache[item.Id] = item;
                        }
                    }
                    finally
                    {
                        ChangeCache = false;
                    }
                }
                if (string.IsNullOrEmpty(id))
                    return null;
                if (FilterCache.TryGetValue(id, out ItemFilter property))
                {
                    return property;
                }
                return null;
            }
        }
        #endregion

        #region 字段值变化监控
        void IItemPropertyChanged.PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            //可在sender中找到获取需要监视的属性，变化。这个模块为自动跟踪提供可能
            if (e.PropertyName == "Value")
            {
               // return;
                OnInfoChanged(new ItemFilterEventArgs() { Source = sender, ItemArgs = e });
            }
         
        }
        #endregion

        #region 集合变化监控
        private void ItemsSource_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            ChangeCache = true;
            //利用属性变化引起的集合变化。其实集合变化可以不监控
            OnInfoChanged(new ItemFilterEventArgs() { Source = sender, CollectionArgs = e });
            //通知属性值变化信息
            //RaisePropertyChanged(Binding.IndexerName);
        }
        #endregion
        protected virtual void OnInfoChanged(ItemFilterEventArgs e)
        {
            if (IsInnerEdit)
                return;
            if (!WatchInfoChanged)
                return;
            InfoChanged?.Invoke(this, e);
        }
        #region 监视控制相关
        /// <summary>
        /// 信息变化事件
        /// </summary>
        public event EventHandler<ItemFilterEventArgs> InfoChanged;
        /// <summary>
        /// 开始内部编辑
        /// </summary>
        public void BeginInEdit()
        {
            IsInnerEdit = true;
        }
        /// <summary>
        /// 技术内部编辑
        /// </summary>
        public void EndInEdit()
        {
            IsInnerEdit = false;
        }

        /// <summary>
        /// 检测属性变化
        /// </summary>
        public bool WatchInfoChanged { get; set; } = false;
        #endregion
        /// <summary>
        /// 触发信息改变（args中soure信息可能为空）
        /// </summary>
        public void RaiseChanged()
        {
            OnInfoChanged(new ItemFilterEventArgs() { Source = this});
        }

        #region 联动控制器
        /// <summary>
        /// 联动控制器
        /// </summary>
        public ControlManager<ItemFilterSet> ControlManager { get; set; }
        #endregion

        #region 初始化控制
        public Action<ItemFilterSet> InitSetDataAction { get; set; }
        /// <summary>
        /// 初始化过滤集数据
        /// </summary>
        public void InitSetData()
        {
            InitSetDataAction?.Invoke(this);
        }
        #endregion
    }
}
