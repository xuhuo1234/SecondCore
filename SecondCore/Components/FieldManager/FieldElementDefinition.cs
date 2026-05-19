using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SecondCore.Components
{
    public class FieldElementDefinition : INotifyPropertyChanged
    {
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


        private string m_Name;
        /// <summary>
        /// 字段名称
        /// </summary>
        public string Name
        {
            get { return this.m_Name; }
            set
            {
                this.m_Name = value;
                RaisePropertyChanged(nameof(Name));
            }
        }


        private string m_ValueType;
        /// <summary>
        /// 值类型
        /// </summary>
        public string ValueType
        {
            get { return this.m_ValueType; }
            set
            {
                this.m_ValueType = value;
                RaisePropertyChanged(nameof(ValueType));
            }
        }


        private object m_RealObject;
        /// <summary>
        /// 关联真实对象
        /// </summary>
        public object RealObject
        {
            get { return this.m_RealObject; }
            set
            {
                this.m_RealObject = value;
                RaisePropertyChanged(nameof(RealObject));
            }
        }

        public override string ToString()
        {
            return this.Name ?? string.Empty;
        }
    }
}
