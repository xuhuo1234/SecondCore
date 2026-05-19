using System;
using System.ComponentModel;

namespace SecondCore.Data
{
    /// <summary>
    /// 简单属性控制
    /// </summary>
    public class SimplePropertyControl : INotifyPropertyChanged
    {
        public SimplePropertyControl()
        {
            Visible = true;
            Enabled = true;
            LabelVisible = true;
            ReadOnly = false;
            Optional = false;
           
            ShowButton = false;
            ButtonContent = "…";
        }
        #region 通知接口实现
        public event PropertyChangedEventHandler PropertyChanged = (sender, e) => { };
        /// <summary>
        /// 提交变更
        /// </summary>
        /// <param name="propertyName">变更属性名称</param>
        protected virtual void RaisePropertyChanged(String propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion
        private int m_OrderIndex;
        /// <summary>
        /// 排序顺序
        /// </summary>
        public int OrderIndex
        {
            get { return this.m_OrderIndex; }
            set
            {
                this.m_OrderIndex = value;
                RaisePropertyChanged(nameof(OrderIndex));
            }
        }

        private bool m_ReadOnly;
        /// <summary>
        /// 只读
        /// </summary>
        public bool ReadOnly
        {
            get { return this.m_ReadOnly; }
            set
            {
                this.m_ReadOnly = value;
                RaisePropertyChanged(nameof(ReadOnly));
            }
        }


        private bool m_Visible;
        /// <summary>
        /// 可见
        /// </summary>
        public bool Visible
        {
            get { return this.m_Visible; }
            set
            {
                this.m_Visible = value;
                RaisePropertyChanged(nameof(this.Visible));
            }
        }


        private bool m_Enabled;
        /// <summary>
        /// 可用
        /// </summary>
        public bool Enabled
        {
            get { return this.m_Enabled; }
            set
            {
                this.m_Enabled = value;
                RaisePropertyChanged(nameof(Enabled));
            }
        }

        private bool m_Optional;
        /// <summary>
        /// 可选项
        /// </summary>
        public bool Optional
        {
            get { return this.m_Optional; }
            set
            {
                this.m_Optional = value;
                RaisePropertyChanged(nameof(this.Optional));
            }
        }


        private bool m_IsUsed;
        /// <summary>
        /// 是否被使用
        /// </summary>
        public bool IsUsed
        {
            get { return this.m_IsUsed; }
            set
            {
                this.m_IsUsed = value;
                RaisePropertyChanged(nameof(IsUsed));
            }
        }


        private bool m_LabelVisible;
        /// <summary>
        /// 标签项是否显示
        /// </summary>
        public bool LabelVisible
        {
            get { return this.m_LabelVisible; }
            set
            {
                this.m_LabelVisible = value;
                RaisePropertyChanged(nameof(LabelVisible));
            }
        }

        private bool m_ShowButton;
        /// <summary>
        /// 是否显示按钮
        /// </summary>
        public bool ShowButton
        {
            get { return this.m_ShowButton; }
            set
            {
                this.m_ShowButton = value;
                RaisePropertyChanged(nameof(this.ShowButton));
            }
        }
        private object m_ButtonContent;
        /// <summary>
        /// 按钮的内容
        /// </summary>
        public object ButtonContent
        {
            get { return this.m_ButtonContent; }
            set
            {
                this.m_ButtonContent = value;
                RaisePropertyChanged(nameof(this.ButtonContent));
            }
        }
    }
}
