using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SecondCore.Components
{
    /// <summary>
    /// 字段元素
    /// </summary>
    public class FieldElement : INotifyPropertyChanged
    {

        private string m_Field;
        /// <summary>
        /// 字段标识
        /// </summary>
        public string Field
        {
            get { return this.m_Field; }
            set
            {
                this.m_Field = value;
                RaisePropertyChanged(nameof(Field));
            }
        }


        private object m_FieldDescription;
        /// <summary>
        /// 字段详情
        /// </summary>
        public object FieldDescription
        {
            get { return this.m_FieldDescription; }
            set
            {
                this.m_FieldDescription = value;
                RaisePropertyChanged(nameof(FieldDescription));
            }
        }

        private object m_Tag;
        /// <summary>
        /// 关联扩展对象
        /// </summary>
        public object Tag
        {
            get { return this.m_Tag; }
            set
            {
                this.m_Tag = value;
                RaisePropertyChanged(nameof(Tag));
            }
        }

        #region 接口实现
        public event PropertyChangedEventHandler PropertyChanged;
        /// <summary>
        /// 提交变化属性
        /// </summary>
        /// <param name="propertyName"></param>
        public virtual void RaisePropertyChanged([CallerMemberName]string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion
    }
}
