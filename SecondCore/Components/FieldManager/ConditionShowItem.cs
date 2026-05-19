using System;
using System.ComponentModel;
using SecondCore.Data;
namespace SecondCore.Components
{
    /// <summary>
    /// 条件显示项
    /// </summary>
    public class ConditionShowItem : BindingObject, IItemPropertyChanged
    {
        /// <summary>
        /// 无字段信息标记
        /// </summary>
        public const string None = "无";

        public ConditionShowItem()
        {
            ItemsSource = new OwnerObservableCollection<FieldElement>(this);
            ItemsSource.CollectionChanged += ItemsSource_CollectionChanged;
        }

        private OwnerObservableCollection<FieldElement> m_ItemsSource;
        /// <summary>
        /// 数据集合
        /// </summary>
        public OwnerObservableCollection<FieldElement> ItemsSource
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
        /// 字段更改刷新数据源
        /// </summary>
        public void Refresh()
        {
            if (IsInnerEdit)
                return;
            IsInnerEdit = true;
            try
            {
                if (ItemsSource == null)
                    return;
                var noneIndex = 0;
                for (noneIndex = 0; noneIndex < ItemsSource.Count; noneIndex++)
                {
                    if (string.IsNullOrWhiteSpace(ItemsSource[noneIndex].Field) || ItemsSource[noneIndex].Field == None)
                        break;
                }
                if (noneIndex == ItemsSource.Count)
                {
                    //增加一个新的
                    if (NewObject != null)
                    {
                        var obj = NewObject();
                        if (obj != null)
                        {
                            ItemsSource.Add(obj);
                        }
                    }
                }
                else
                {
                    for (int i = ItemsSource.Count - 1; i > noneIndex; i--)
                    {
                        ItemsSource.RemoveAt(i);
                    }
                }
            }
            finally
            {
                IsInnerEdit = false;
            }
        }

        /// <summary>
        /// 创建新对象信息
        /// </summary>
        public Func<FieldElement> NewObject { get; set; }
        #region 字段值发生变化时刷新列表
        void IItemPropertyChanged.PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (IsInnerEdit)
                return;
            if (e.PropertyName == nameof(FieldElement.Field))
            {
                Refresh();
            }
            if (e.PropertyName == nameof(FieldElement.FieldDescription))
            {
                return;
            }
            if (!CollectionChanged()&&InfoChangeFilter != null)
            {
                InfoChangeFilterContext context = new InfoChangeFilterContext();
                context.ConditionItem = this;
                context.FieldElement = sender as FieldElement;
                context.ChangeProperty = e.PropertyName;
                if(!InfoChangeFilter.Filter(context))
                {
                    return;
                }
            }
            OnInfoChanged(e);
        }
        #endregion

        private void ItemsSource_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            //利用属性变化引起的集合变化。其实集合变化可以不监控
            //if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add)
            //    return;
            //OnInfoChanged(e);
        }
        /*捕获变化，和计算变化。计算变化更容易将变化整合
         */
        private int m_OldCount = 0;
        private bool CollectionChanged()
        {
            var newCount = this.ItemsSource.Count;
            //减少算变化，增加不算变化，增加通过其他方式触发变更事件
            var flag = newCount<m_OldCount;
            m_OldCount = newCount;
            return flag;
        }
        protected virtual void OnInfoChanged(EventArgs e)
        {
            if (IsInnerEdit)
                return;
            if (!WatchInfoChanged)
                return;
            InfoChanged?.Invoke(this, e);
        }
        public void RaiseInfoChanged()
        {
            InfoChanged?.Invoke(this, null);
        }
        public IInfoChangeFilter InfoChangeFilter { get; set; }
        /// <summary>
        /// 信息变化事件
        /// </summary>
        public event EventHandler<EventArgs> InfoChanged;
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
    }

}
