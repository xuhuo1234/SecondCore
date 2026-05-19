using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections;
namespace SecondCore
{
    [Serializable]
    public class BindingObject : INotifyPropertyChanged
    {
        [field:NonSerialized]
        public event PropertyChangedEventHandler PropertyChanged;
        protected void RaisePropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

      
    }

    /// <summary>
    /// 超级绑定对象，含有错误通知接口
    /// </summary>
    public class SBindingObject : BindingObject, INotifyDataErrorInfo
    {
        public NotifyErrorContainer ErrorContainer { get; private set; } = new NotifyErrorContainer();
        public bool HasErrors => ErrorContainer.HasErrors;

        public event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged;

        public virtual IEnumerable GetErrors(string propertyName)
        {
            return ErrorContainer.GetErrors(propertyName);
        }
        public void RaiseErrorsChanged([CallerMemberName] string propertyName = "")
        {
            if (ErrorsChanged != null)
                ErrorsChanged(this, new DataErrorsChangedEventArgs(propertyName));
        }
    }

}
