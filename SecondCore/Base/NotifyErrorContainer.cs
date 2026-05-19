using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore
{
    /// <summary>
    /// 错误通知容器
    /// </summary>
    public class NotifyErrorContainer
    {
        private readonly IDictionary<string, IList<string>> m_Errors = new Dictionary<string, IList<string>>(0);
        /// <summary>
        /// 是否包含错误信息
        /// </summary>
        public bool HasErrors
        {
            get
            {
                return m_Errors.Any(c => c.Value.Any(error => !string.IsNullOrWhiteSpace(error)));
            }
        }
        public IList<string> GetErrors(string propertyName)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
                return null;
            //获取之前再算一次，因为可能其他值的变化，引起当前检查的结果
            m_Errors.TryGetValue(propertyName, out IList<string> result);
            return result;
        }
        public void AddErrorInfo(string propertyName, List<string> errors)
        {
            if (string.IsNullOrWhiteSpace(propertyName) || errors == null || errors.Count == 0)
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
        public void ResetErrorInfo(string propertyName, List<string> errors)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
                return;
            m_Errors[propertyName] = (errors ?? new List<string>()).Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
        }
        public void RemoveErrorInfo(string propertyName)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
                return;
            m_Errors.Remove(propertyName);
        }

        public void ClearAll()
        {
            m_Errors.Clear();
        }
        //这里如果非要实现通知接口，则需要调用监控对象的回调函数才能计算，现在没有特别必要这样做
        //private INotifyDataErrorInfo m_DataErrorInfo;
        //public void RaiseErrorsChanged([CallerMemberName] string propertyName = "")
        //{
        //    if (m_DataErrorInfo?.ErrorsChanged != null)
        //        ErrorsChanged(this, new DataErrorsChangedEventArgs(propertyName));
        //}
    }
}
