using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    /// <summary>
    /// 属性对象
    /// </summary>
    /// <typeparam name="D">属性定义对象</typeparam>
    public class Property<D>: INotifyPropertyChanged, INotifyDataErrorInfo where D:PropertyDefinition
    {
        /// <summary>
        /// 构造属性对象
        /// </summary>
        /// <param name="propertyId"></param>
        public Property(string propertyId)
        {
            if (string.IsNullOrWhiteSpace(propertyId))
                throw new ArgumentNullException(nameof(propertyId));
            Id = propertyId;
        }
        #region id定义
        /// <summary>
        /// Id信息
        /// </summary>
        public string Id { get; protected set; }
        #endregion

        #region 值维护
        protected object m_Value;
        /// <summary>
        /// 关联的值相关
        /// </summary>
        public virtual object Value
        {
            get { return this.m_Value; }
            set
            {
                CheckValueType(value, Definition?.ValueType);
                PropertyValueChangeArgs args = new PropertyValueChangeArgs(nameof(Value))
                {
                    NewValue = value,
                    OldValue = this.m_Value,
                };
                PropertyValueChanging?.Invoke(this, args);
                if (!args.Handled)
                {
                    this.m_Value = value;
                    PropertyValueChanged?.Invoke(this, args);
                }
                //先更新错误消息，然后再提交更改
                UpdateErrorInfo();
                RaisePropertyChanged();
                NotifyErrorsChanged();
            }
        }
        #endregion


        #region 属性定义
        protected D m_Definition;
        /// <summary>
        /// 定义
        /// </summary>
        public D Definition
        {
            get { return m_Definition; }
        }
        /// <summary>
        /// 初始化属性定义
        /// </summary>
        public void InitDefinition(Func<string, D> create)
        {
            if(create!=null)
            {
                m_Definition = create.Invoke(Id);
            }
        }
        #endregion

        #region 通知接口实现
        public event PropertyChangedEventHandler PropertyChanged = (sender, e) => { };
        /// <summary>
        /// 提交变化属性
        /// </summary>
        /// <param name="propertyName"></param>
        public virtual void RaisePropertyChanged([CallerMemberName]string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

        #region 自定义属性变化值
        /// <summary>
        /// 属性值变化中
        /// </summary>
        public event PropertyValueChangeHandler<D> PropertyValueChanging;
        /// <summary>
        /// 属性值发生变化
        /// </summary>
        public event PropertyValueChangeHandler<D> PropertyValueChanged;
        #endregion


        #region 扩展属性值

        private object m_ExtendObject;
        /// <summary>
        /// 扩展属性值
        /// </summary>
        public object ExtendObject
        {
            get { return this.m_ExtendObject; }
            set
            {
                this.m_ExtendObject = value;
                RaisePropertyChanged(nameof(ExtendObject));
            }
        }
        #endregion

        /// <summary>
        /// 检查数据值的数据类型死否合法
        /// </summary>
        /// <param name="value"></param>
        /// <param name="valueType"></param>
        protected void CheckValueType(object value,Type valueType)
        {
            if (valueType == null)
                return;
            if (value == null && !valueType.IsClass)
                throw new ArgumentException("输入值类型不匹配");
            if(value !=null&& !valueType.IsAssignableFrom(value.GetType()))
                throw new ArgumentException("输入值类型不匹配"); 
        }



        #region 所属集合
        /// <summary>
        /// 所属集合
        /// </summary>
        public object OwnerSet { get; internal set; }

        #endregion

        #region 错误验证信息
        private readonly IDictionary<string, IList<string>> m_Errors = new Dictionary<string, IList<string>>();
        public event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged;
        public virtual bool HasErrors => m_Errors.Any(c => c.Value.Any(error => !string.IsNullOrWhiteSpace(error)));
      
        public IEnumerable GetErrors(string propertyName)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
                return null;
            //获取之前再算一次，因为可能其他值的变化，引起当前检查的结果
            m_Errors.TryGetValue(propertyName, out IList<string> result);
            return result;
        }
        public void NotifyErrorsChanged([CallerMemberName]string propertyName = "")
        {
            if (ErrorsChanged != null)
                ErrorsChanged(this, new DataErrorsChangedEventArgs(propertyName));
        }
        public virtual void UpdateErrorInfo([CallerMemberName]string propertyName = "")
        {
            //错误信息空值都不能存在  
        }
        public  void AddErrorInfo(string propertyName,List<string> errors)
        {
            if (string.IsNullOrWhiteSpace(propertyName)|| errors==null||errors.Count==0)
                return;
            m_Errors.TryGetValue(propertyName, out IList<string> oldErrors);
            if (oldErrors == null)
            {
                m_Errors[propertyName] = errors.Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
            }
            else
            {
                foreach (var error in errors.Where(s => !string.IsNullOrWhiteSpace(s)))
                {
                    oldErrors.Add(error);
                }
            }
        }
        public  void ResetErrorInfo(string propertyName, List<string> errors)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
                return;
            m_Errors[propertyName] = (errors ?? new List<string>()).Where(s=>!string.IsNullOrWhiteSpace(s)).ToList();
        }
        public void RemoveErrorInfo(string propertyName)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
                return;
            m_Errors.Remove(propertyName);
        }
        #endregion
    }
}
