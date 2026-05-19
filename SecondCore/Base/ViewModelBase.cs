using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Xml.Serialization;

namespace SecondCore
{
    #region 命令自动注册相关辅助工具
    internal static class CodeGenerator
    {
        public static readonly System.Reflection.AssemblyName AssemblyName = new System.Reflection.AssemblyName("{F92A99EB-5131-4447-A409-B0CF97894AE2}");
        public static readonly AssemblyBuilder Assembly = AppDomain.CurrentDomain.DefineDynamicAssembly(AssemblyName, AssemblyBuilderAccess.Run);
        public static readonly ModuleBuilder Module = Assembly.DefineDynamicModule("{FE71E98C-1411-41ec-AFAB-3AB15701E5A0}");
    }
    /// <summary>
    /// 命令的信息类
    /// </summary>
    public class CommandInfo
    {
        /// <summary>
        /// 命令的引用实例
        /// </summary>
        private ICommand m_CommandReference;

        /// <summary>
        /// 命令的引用实例
        /// </summary>
        public ICommand CommandReference
        {
            get { return m_CommandReference; }
            set { m_CommandReference = value; }
        }
        /// <summary>
        /// 命令的名字
        /// </summary>
        private String m_CommandName;

        /// <summary>
        /// 命令的名字
        /// </summary>
        public String CommandName
        {
            get { return m_CommandName; }
            set { m_CommandName = value; }
        }
    }
    /// <summary>
    /// 事件参数类
    /// </summary>
    public class CommandEventArgs : EventArgs
    {
        private CommandAdapter m_Adapter;

        public CommandAdapter Adapter { get { return m_Adapter; } }

        private CommandInfo m_Command;
        public CommandInfo Command { get { return m_Command; } }

        public CommandEventArgs(CommandAdapter adapter, CommandInfo command)
        {
            m_Adapter = adapter;
            m_Command = command;
        }
    }
    /// <summary>
    /// 泛型CommandAdapterFactory类
    /// </summary>
    /// <typeparam name="T"></typeparam>
    internal static class CommandAdapterFactory<T> where T : class
    {
        private static readonly Type m_Type;

        /// <summary>
        /// 创建命令适配器（获取Execute方法和CanExecute方法为创建ICommand接口实例准备）
        /// </summary>
        /// <param name="sender"></param>
        /// <returns></returns>
        public static object Create(object sender)
        {
            CommandAdapter inst = (CommandAdapter)m_Type.GetConstructor(new Type[] { }).Invoke(new object[] { });
            Type thisType = typeof(T);
            MethodInfo[] methods = thisType.GetMethods();

            foreach (MethodInfo methodItem in methods)
            {
                CommandAttribute[] attrs =
                    methodItem.GetCustomAttributes(typeof(CommandAttribute), true) as CommandAttribute[];
                if ((attrs != null) && (attrs.Length != 0))
                {
                    string methodName = methodItem.Name;

                    string canDoMethodName = "Can" + methodName;
                    bool hasCanDoMethod = (from method in methods
                                           where method.Name == canDoMethodName
                                           select method).FirstOrDefault() != null;

                    #region 初始化命令
                    GenericCommand cmd = new GenericCommand(
                                 (x) =>
                                 {
                                     CommandEventArgs eargs = new CommandEventArgs(inst,
                                         new CommandInfo() { CommandName = methodName });
                                     inst.DoBeforeCommand(eargs);
                                     try
                                     {
                                         try
                                         {
                                             MethodInfo miLocal = thisType.GetMethod(methodName);
                                             ParameterInfo[] pi = miLocal.GetParameters();
                                             if (pi.Length == 0)
                                             {
                                                 thisType.InvokeMember(methodName, BindingFlags.Public, null, sender,
                                                     new object[] { });
                                             }
                                             else if (pi.Length == 1)
                                             {
                                                 thisType.InvokeMember(methodName,
                                                     BindingFlags.InvokeMethod, null,
                                                     sender, new object[] { x });

                                             }
                                         }
                                         catch
                                         {
                                             throw;
                                         }
                                     }
                                     finally
                                     {
                                         inst.DoAfterCommand(eargs);
                                     }
                                 }, hasCanDoMethod
                                     ? (Predicate<object>)
                                         (
                                             (x) =>
                                             {
                                                 return (bool)thisType.InvokeMember(canDoMethodName,
                                                     BindingFlags.InvokeMethod, null, sender, new object[] { x });
                                             }
                                             )
                                     : null

                                 );
                    #endregion

                    m_Type.InvokeMember(methodItem.Name, BindingFlags.SetProperty, null, inst,
                        new object[] { cmd });
                    inst.m_Commands.Add(cmd);
                }
            }
            return inst;
        }

        /// <summary>
        /// 动态创建属性
        /// </summary>
        static CommandAdapterFactory()
        {
            try
            {
                ModuleBuilder Module = CodeGenerator.Assembly.DefineDynamicModule(Guid.NewGuid().ToString());

                TypeBuilder tb = Module.DefineType(typeof(T).Name + "*Commands", TypeAttributes.Class,
                    typeof(CommandAdapter));

                Type thisType = typeof(T);
                MethodInfo[] methods = thisType.GetMethods();
                foreach (MethodInfo methodItem in methods)
                {
                    CommandAttribute[] attrs =
                        methodItem.GetCustomAttributes(typeof(CommandAttribute), true) as CommandAttribute[];
                    if ((attrs != null) && (attrs.Length != 0))
                    {
                        FieldBuilder cmdField = tb.DefineField("_" + methodItem.Name, typeof(ICommand),
                            FieldAttributes.Private);

                        MethodBuilder cmdGet = tb.DefineMethod("get_" + methodItem.Name, MethodAttributes.Public,
                            typeof(ICommand), new Type[] { });
                        ILGenerator cmdGetIL = cmdGet.GetILGenerator();
                        cmdGetIL.Emit(OpCodes.Ldarg_0);
                        cmdGetIL.Emit(OpCodes.Ldfld, cmdField);
                        cmdGetIL.Emit(OpCodes.Ret);

                        MethodBuilder cmdSet = tb.DefineMethod("set_" + methodItem.Name,
                            MethodAttributes.Public | MethodAttributes.HideBySig | MethodAttributes.SpecialName,
                            typeof(void), new Type[] { typeof(ICommand) });
                        ILGenerator cmdSetIL = cmdSet.GetILGenerator();
                        cmdSetIL.Emit(OpCodes.Ldarg_0);
                        cmdSetIL.Emit(OpCodes.Ldarg_1);
                        cmdSetIL.Emit(OpCodes.Stfld, cmdField);
                        cmdSetIL.Emit(OpCodes.Ret);


                        PropertyBuilder cmdProperty = tb.DefineProperty(methodItem.Name, PropertyAttributes.None,
                            typeof(ICommand),
                            new Type[] { });
                        cmdProperty.SetGetMethod(cmdGet);
                        cmdProperty.SetSetMethod(cmdSet);


                    }
                }

                m_Type = tb.CreateType();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }
    }

    public class CommandAdapter
    {
        public object Tag { get; set; }
        /// <summary>
        /// 自定义事件BeforeCommand
        /// </summary>
        public event EventHandler<CommandEventArgs> BeforeCommand;
        /// <summary>
        /// 自定义事件AfterCommand
        /// </summary>
        public event EventHandler<CommandEventArgs> AfterCommand;
        /// <summary>
        /// 在命令执行之前执行的方法
        /// </summary>
        /// <param name="args"></param>
        public void DoBeforeCommand(CommandEventArgs args)
        {
            EventHandler<CommandEventArgs> handler = this.BeforeCommand;
            if (handler != null)
                handler(this, args);
        }
        /// <summary>
        /// 在命令执行之后执行的方法
        /// </summary>
        /// <param name="args"></param>
        public void DoAfterCommand(CommandEventArgs args)
        {
            EventHandler<CommandEventArgs> handler = this.AfterCommand;
            if (handler != null)
                handler(this, args);
        }

        internal List<ICommand> m_Commands = new List<ICommand>();
        public IEnumerable<ICommand> Commands { get { return m_Commands; } }

        /// <summary>
        /// 刷新所有的命令
        /// </summary>
        public void RefreshAllCommands()
        {
            foreach (ICommand itemCommand in Commands)
            {
                (itemCommand as GenericCommand)?.RaiseExecuteChanged();
            }

        }
        EventHandler m_RequerySuggested;
        /// <summary>
        /// 注册事件
        /// </summary>
        public CommandAdapter()
        {
            m_RequerySuggested = new EventHandler(CommandManager_RequerySuggested);
            System.Windows.Input.CommandManager.RequerySuggested += m_RequerySuggested;
        }

        void CommandManager_RequerySuggested(object sender, EventArgs e)
        {
            RefreshAllCommands();
        }
    }
    #endregion

    /// <summary>
    /// 特性标记类 标记方法是否是Command方法,控制命令对象的动态生成
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class CommandAttribute : Attribute
    {
    }
  
   /// <summary>
   /// ViewModel
   /// </summary>
    public class ViewModelBase : BindingObject
    {
        private CommandAdapter _commands;

        public CommandAdapter Commands
        {
            get
            {
                if (this._commands == null)
                {
                    Type type = typeof(CommandAdapterFactory<>).MakeGenericType(new Type[] { base.GetType() });
                    this._commands = (CommandAdapter)(type.GetMember("Create").FirstOrDefault<MemberInfo>() as MethodInfo).Invoke(null, new object[] { this });
                }
                return this._commands;
            }
        }

        #region 内部属性变更模块
        public bool IsInEditing { get; private set; }
        public void BeginInEdit()
        { IsInEditing = true; }
        public void EndInEdit()
        { IsInEditing = false; }
        #endregion

        #region 前台验证是否通过
        private Func<bool> m_WatchValidate;
        public void WatchValidateResult(Func<bool> action)
        {
            m_WatchValidate = action;
        }
        /// <summary>
        /// 界面验证是否通过
        /// </summary>
        public bool IsValidated
        {
            get
            {
                var temp = m_WatchValidate;
                if (temp != null)
                {
                    return temp();
                }
                return true;
            }
        }
        #endregion

        #region 注册相关

        private VirtualRemoteCaller m_Caller;
        public VirtualRemoteCaller Caller
        {
            get
            {
                if (m_Caller == null)
                {
                    m_Caller = new VirtualRemoteCaller();
                }
                return m_Caller;
            }
        }
        private const string VIEWKEY = "{8526A703-2562-4613-896D-C97E362AA238}";
        /// <summary>
        /// 设置相关联view
        /// </summary>
        /// <param name="view"></param>
        public void SetView(object view)
        {
            Caller.Regist(VIEWKEY, view);
        }
        public object GetView()
        {
            return Caller.Get(VIEWKEY);
        }
        #endregion
    }
}
