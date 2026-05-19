using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    /// <summary>
    /// 显示条目类(泛型)
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class DisplayItem<T> : INotifyPropertyChanged
    {
        public DisplayItem()
        {
            IsEnabled = true;
        }
        public DisplayItem(T value, string display)
        {
            m_Value = value;
            m_Display = display;
        }
        private T m_Value;
        /// <summary>
        /// 关联值
        /// </summary>
        public T Value
        {
            get { return m_Value; }
            set { m_Value = value; }
        }
        private string m_Display;
        /// <summary>
        /// 显示值
        /// </summary>
        public string Display
        {
            get { return m_Display; }
            set { m_Display = value; }
        }

        private object m_Tag;
        /// <summary>
        /// 扩展值
        /// </summary>
        public object Tag
        {
            get { return m_Tag; }
            set { m_Tag = value; }
        }


        private bool m_IsEnabled;
        /// <summary>
        /// 是否可用
        /// </summary>
        public bool IsEnabled
        {
            get { return this.m_IsEnabled; }
            set
            {
                this.m_IsEnabled = value;
                RaisePropertyChanged(nameof(IsEnabled));
            }
        }

        public override string ToString()
        {
            return Display ?? Value?.ToString();
        }
        #region 实现通知接口
        public event PropertyChangedEventHandler PropertyChanged = (sender, e) => { };
        protected virtual void RaisePropertyChanged(String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
        #endregion
    }
    /// <summary>
    /// 显示条目类
    /// </summary>
    public class DisplayItem : DisplayItem<object>
    {
        public DisplayItem()
        {

        }
        public DisplayItem(object value, string display) : base(value, display)
        {

        }
    }
    /// <summary>
    /// 可选中显示Item
    /// </summary>
    public class CheckDisplayItem<T> : DisplayItem<T>
    {
        private bool m_IsChecked;
        /// <summary>
        /// 是否被选中
        /// </summary>
        public bool IsChecked
        {
            get
            {
                return m_IsChecked;
            }

            set
            {
                m_IsChecked = value;
                RaisePropertyChanged(nameof(IsChecked));
            }
        }
    }
}
