using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.ComponentModel;
namespace SecondCore
{
    /// <summary>
    /// 通用命令
    /// </summary>
    public class GenericCommand : ICommand
    {
        private Action<object> _execute;
        private Predicate<object> _canExecute;
        /// <summary>
        /// 初始化命令类
        /// </summary>
        /// <param name="execute"></param>
        /// <param name="canExecute"></param>
        public GenericCommand(Action<object> execute, Predicate<object> canExecute)
        {
            this._execute = execute;
            this._canExecute = canExecute;
        }
        #region 接口实现

        public virtual bool CanExecute(object parameter)
        {
            return this._canExecute == null || this._canExecute(parameter);
        }
        private EventHandler _canExecuteChanged;
        public virtual event EventHandler CanExecuteChanged
        {
            add
            {
                _canExecuteChanged += value;
                CommandManager.RequerySuggested += value;
            }
            remove
            {
                _canExecuteChanged -= value;
                CommandManager.RequerySuggested -= value;
            }
        }

        public virtual void Execute(object parameter)
        {
            if (this._execute != null)
            {
                this._execute(parameter);
            }
        }
        #endregion
        public void RaiseExecuteChanged()
        {
            //CommandManager.InvalidateRequerySuggested();
            //var delegates=  _canExecuteChanged?.GetInvocationList() ?? Array.Empty<Delegate>();
            //foreach (Delegate d in delegates)
            //{
            //    ((EventHandler)d)?.Invoke(this,new EventArgs());
            //}
            _canExecuteChanged?.Invoke(this, new EventArgs());
        }
    }

    /// <summary>
    /// 带绑定功能的通用命令
    /// </summary>
    public class BindingGenericCommand : GenericCommand, INotifyPropertyChanged
    {
        #region ICommand接口实现
        public BindingGenericCommand(Action<object> action) : base(action, (obj) => true)
        {

        }
        public BindingGenericCommand(Action<object> action, Predicate<object> canExecute) : base(action, canExecute)
        {

        }
        #endregion

        #region 通知接口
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

        private bool m_Visible = true;
        /// <summary>
        /// 是否可见
        /// </summary>
        public bool Visible
        {
            get { return this.m_Visible; }
            set
            {
                this.m_Visible = value;
                RaisePropertyChanged(nameof(Visible));
            }
        }
    }

    /// <summary>
    /// 命令管理器
    /// </summary>
    public class GenericCommandManager
    {
        Func<Action<object>, Predicate<object>, ICommand> _commandFactory;
        public GenericCommandManager()
        {
            _commandFactory = (e,ce)=>new GenericCommand(e,ce);
        }
        public GenericCommandManager(Func<Action<object>, Predicate<object>, ICommand> commandFactory)
        {
            _commandFactory = commandFactory;
        }
        private readonly Dictionary<string, ICommand> m_Commands = new Dictionary<string, ICommand>();

        public ICommand RegisterCommand(string name, ICommand baseCommand)
        {
            return m_Commands[name] = baseCommand;
        }

        public ICommand RegisterCommand(string name, Action<object> execute, Predicate<object> canExecute)
        {
            return m_Commands[name] = _commandFactory?.Invoke(execute, canExecute);
        }
        public ICommand GetCommand(string name)
        {
            ICommand command;
            m_Commands.TryGetValue(name, out command);
            return command;
        }
        public ICommand this[string key]
        {
            get
            {
                m_Commands.TryGetValue(key, out ICommand command);
                return command;
            }
        }
        public void RemoveCommand(string name)
        {
            m_Commands.Remove(name);
        }
        public void ClearCommand()
        {
            m_Commands.Clear();
        }
      
    }
}
