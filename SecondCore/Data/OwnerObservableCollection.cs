using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    /// <summary>
    /// item变化通知列表
    /// </summary>
    public interface IItemPropertyChanged
    {
        void PropertyChanged(object sender, PropertyChangedEventArgs e);
    }
    /// <summary>
    /// 包含所有者的项目集合
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class OwnerObservableCollection<T> : ObservableCollection<T>
    {
        public IItemPropertyChanged Owner { get; private set; }

        public OwnerObservableCollection(IItemPropertyChanged owner)
        {
            Owner = owner;
        }
        protected override void ClearItems()
        {
            foreach (var item in this)
            {
                if (item is INotifyPropertyChanged itemChaned)
                {
                    itemChaned.PropertyChanged -= Owner.PropertyChanged;
                }

            }
            base.ClearItems();
        }
        protected override void InsertItem(int index, T item)
        {

            base.InsertItem(index, item);
            if (item is INotifyPropertyChanged itemChaned)
            {
                itemChaned.PropertyChanged += Owner.PropertyChanged;
            }

        }
        protected override void RemoveItem(int index)
        {
            var item = this[index];
            if (item is INotifyPropertyChanged itemChaned)
            {
                itemChaned.PropertyChanged -= Owner.PropertyChanged;
            }
            base.RemoveItem(index);
        }
        protected override void SetItem(int index, T item)
        {

            base.SetItem(index, item);
            if (item is INotifyPropertyChanged itemChaned)
            {
                itemChaned.PropertyChanged += Owner.PropertyChanged;
            }
        }

        public void AddRange(IEnumerable<T> items)
        {
            foreach (var item in items)
            {
                this.Add(item);
            }
        }
    }
}
