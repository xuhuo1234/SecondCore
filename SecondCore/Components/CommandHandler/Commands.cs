using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
namespace SecondCore.Components
{
    #region 算法描述
    /*
 * 标注的方法要求：返回值为void,参数列表均为Empty
 * 1、标注在非静态类上，类需要提供无参构造函数；优先寻找Execute方法，没有Execute方法，则检测类是否是Window的子类，调用Show方法
 * 1、标注在实例方法上，类需要提供无参构造函数；
 * 2、标注在静态方法上；
 * 
 * 设计思维：彻底拆分成两步，解析命令元数据和命令元数据生成Handler;
 * 在解析元数据的时候，没有必要加入Type接口的限制，加入它没有足够的好处，所以先去掉。
 * 
 * 构造通用转换器，面向单一接口的；和自定义元数据转换成命令接口的。
 */
    #endregion

    #region 命令元数据
    /// <summary>
    /// 命令元数据特性
    /// </summary>
    [AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CommandMetaAttribute : Attribute
    {
        public CommandMetaAttribute(string id, string category)
        {
            Id = id;
            Name = id;
            Category = category;
        }
        public CommandMetaAttribute(string id, string name, string category)
        {
            Id = id;
            Name = name;
            Category = category;
        }
        public string Id { get; set; }
        public string Name { get; set; }
        /// <summary>
        /// 是否忽略
        /// </summary>
        public bool Ignore { get; set; } = false;

        /// <summary>
        /// 命令所属分类;(不同类别命令，可以单独反射）
        /// </summary>
        public string Category { get; set; }
    }

    /// <summary>
    /// 命令元数据
    /// </summary>
    public class CommandMeta
    {
        public CommandMeta(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentNullException(nameof(id));
            Id = id;
        }

        /// <summary>
        /// 命令Id
        /// </summary>
        public string Id { get; internal set; }

        /// <summary>
        /// 命令显示名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 命令分类
        /// </summary>
        public string Category { get; set; }
        /// <summary>
        /// 实际关联反射成员
        /// </summary>
        public MemberInfo MemberInfo { get; set; }

        /// <summary>
        /// 是否关联Handler
        /// </summary>
        public bool HasReferenceHandler
        {
            get
            {
                return MemberInfo != null;
            }
        }
    }
    /// <summary>
    /// 命令元数据解析
    /// </summary>
    public class CommandMetaResolver
    {
        /// <summary>
        /// 构造命令描述信息
        /// </summary>
        /// <param name="cd"></param>
        /// <param name="attribute"></param>
        /// <returns></returns>
        public static CommandMeta Build(CommandMeta cd, CommandMetaAttribute attribute)
        {
            cd.Id = attribute.Id;
            cd.Name = attribute.Name;
            cd.Category = attribute.Category;
            return cd;
        }
        #region 检查项相关
        /// <summary>
        /// 基类程序集名称
        /// </summary>
        private static readonly string AssemblyName = typeof(CommandMetaResolver).Assembly.GetName().Name;
        /// <summary>
        /// 判断方法是否可用
        /// </summary>
        /// <param name="methodInfo"></param>
        /// <returns></returns>
        public static bool CheckMethod(MethodInfo methodInfo, MethodInfo targetMethodInfo)
        {
            var useMethod = targetMethodInfo;
            if (useMethod == null)
                return true;
            if (methodInfo.ReturnType != useMethod.ReturnType ||
                methodInfo.GetParameters().Length != useMethod.GetParameters().Length)
            {
                return false;
            }
            var input = methodInfo.GetParameters();
            var match = useMethod.GetParameters();
            for (int i = 0; i < methodInfo.GetParameters().Length; i++)
            {
                if (input[i].ParameterType != match[i].ParameterType)
                    return false;
            }
            return true;
        }
        /// <summary>
        /// 判断类型是否可用
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static bool CheckType(Type type, Type targetType)
        {
            if (type.IsAbstract)
                return false;
            if (targetType == null)
                return true;
            if (type.GetInterfaces().All(i => i != targetType))
                return false;
            return true;
        }
        /// <summary>
        /// 程序集是否可用
        /// </summary>
        /// <param name="assembly"></param>
        /// <returns></returns>
        private static bool CheckAssembly(Assembly assembly, ResolveOptions options)
        {
            var refAssemblies = assembly.GetReferencedAssemblies();
            if (assembly.GetName().Name != AssemblyName && refAssemblies.All(refAssembly => refAssembly.Name != AssemblyName))
            {
                return false;
            }
            var attributes = assembly.GetCustomAttributes<CommandMetaAttribute>();
            foreach (var attribute in attributes)
            {
                if (attribute != null && !attribute.Ignore && CheckOptions(attribute, options))
                    return true;
            }
            return false;
        }
        private static bool CheckOptions(CommandMetaAttribute attribute, ResolveOptions options)
        {
            if (options.Categories == null || options.Categories.Count == 0)
            {
                return true;
            }
            else
            {
                if (options.Categories.Any(c => c == attribute.Category))
                {
                    return true;
                }
            }
            return false;
        }
        /// <summary>
        /// 检查特性相关
        /// </summary>
        /// <param name="commandAttribute"></param>
        /// <returns></returns>
        private static bool CheckAttribute(CommandMetaAttribute commandAttribute, ResolveOptions options)
        {
            return !(string.IsNullOrWhiteSpace(commandAttribute.Id) || commandAttribute.Ignore
                || !CheckOptions(commandAttribute, options));
        }
        #endregion
        #region 基础解析
        /// <summary>
        /// 解析单个方法对象
        /// </summary>
        /// <param name="methodInfo"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        private static List<CommandMeta> BuildByMethod(MethodInfo methodInfo, ResolveOptions options)
        {
            List<CommandMeta> result = new List<CommandMeta>();
            var attributes = methodInfo.GetCustomAttributes<CommandMetaAttribute>();
            foreach (var atrribute in attributes)
            {
                if (!CheckAttribute(atrribute, options))
                    continue;
                CommandMeta description = new CommandMeta(atrribute.Id);
                description = Build(description, atrribute);
                description.MemberInfo = methodInfo;
                result.Add(description);
            }
            return result;
        }
        /// <summary>
        /// 解析单个类型对象
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private static List<CommandMeta> BuildByType(Type type, ResolveOptions options)
        {
            List<CommandMeta> result = new List<CommandMeta>();
            var attributes = type.GetCustomAttributes<CommandMetaAttribute>();
            foreach (var atrribute in attributes)
            {
                if (!CheckAttribute(atrribute, options))
                    continue;
                CommandMeta description = new CommandMeta(atrribute.Id);
                description = Build(description, atrribute);
                description.MemberInfo = type;
                result.Add(description);
            }
            return result;
        }
        #endregion
        #region 公开解析方法
        /// <summary>
        /// 解析程序集的属性关联细信息
        /// </summary>
        /// <param name="assembly"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public static List<CommandMeta> Resolve(Assembly assembly, ResolveOptions options)
        {
            List<CommandMeta> members = new List<CommandMeta>();
            try
            {
                var types = assembly.GetTypes();
                for (int i = 0; i < types.Length; i++)
                {
                    var type = types[i];
                    var commands = Resolve(type, options);
                    members.AddRange(commands);
                }
            }
            catch (Exception ex)
            {
                options.Log?.Invoke(ex);
            }
            return members;
        }

        /// <summary>
        /// 解析类型
        /// </summary>
        /// <param name="type"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public static List<CommandMeta> Resolve(Type type, ResolveOptions options)
        {
            List<CommandMeta> members = new List<CommandMeta>();
            if (!type.IsClass)
                return members;
            if (!type.IsAbstract)
            {
                var tempCommands = BuildByType(type, options);
                members.AddRange(tempCommands);
            }
            if (options.ContainMethod)
            {
                //也支持非静态方法
                var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
                foreach (var staticMethod in methods)
                {
                    var tempCommands = BuildByMethod(staticMethod, options);
                    members.AddRange(tempCommands);
                }
            }
            return members;
        }


        /// <summary>
        /// 自动加载当前domain中的类和方法
        /// </summary>
        /// <param name="containMethod"></param>
        /// <param name="category">过滤分类</param>
        /// <returns></returns>
        public static List<CommandMeta> AutoResolve(bool containMethod, string category = "")
        {
            List<CommandMeta> members = new List<CommandMeta>();
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            ResolveOptions options = new ResolveOptions() { ContainMethod = containMethod };
            options.AddCategory(category);
            for (int i = 0; i < assemblies.Length; i++)
            {
                if (!CheckAssembly(assemblies[i], options))
                    continue;
                var commands = Resolve(assemblies[i], options);
                members.AddRange(commands);
            }
            return members;
        }
        #endregion

    }

    /// <summary>
    /// 解析选项
    /// </summary>
    public class ResolveOptions
    {
        /// <summary>
        /// 解析Type信息时，是否继续深入到内部继续解析方法信息
        /// </summary>
        public bool ContainMethod { get; set; }
        /// <summary>
        /// 解析包含的的Categories;如果数量为0,则不做Category
        /// </summary>
        public List<string> Categories { get; private set; } = new List<string>();

        public void AddCategory(string category)
        {
            if (!string.IsNullOrWhiteSpace(category))
                Categories.Add(category);
        }
        /// <summary>
        /// 记录解析过程中的异常信息
        /// </summary>
        public Action<object> Log { get; set; }
    }
    #endregion


    #region 接口限定命令加载引擎
    /// <summary>
    /// 命令执行器
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class CommandHandler<T>
    {
        public CommandHandler(CommandMeta commandData)
        {
            CommandData = commandData;
        }
        public CommandMeta CommandData { get;private set; }

        public T Handler { get; set; }
    }
    /// <summary>
    /// 命令引擎
    /// </summary>
    public class CommandEngine<T>
    {
        public CommandEngine()
        {
            Init();
        }
        /// <summary>
        /// 检查项
        /// </summary>
        private readonly Dictionary<string, CommandHandler<T>> m_Handlers = new Dictionary<string, CommandHandler<T>>();
        /// <summary>
        /// 关联所有检查项
        /// </summary>
        public Dictionary<string, CommandHandler<T>> Handlers
        {
            get
            {
                return new Dictionary<string, CommandHandler<T>>(m_Handlers);
            }
        }
        public T this[string id]
        {
            get
            {
                if (!m_Handlers.TryGetValue(id, out CommandHandler<T> proxy))
                    return default(T);
                return proxy.Handler;
            }
        }

        #region 解析传入接口的方法签名;不使用静态方法，预防引起混淆
        protected MethodInfo m_DefaultMethod;
        protected void Init()
        {
            if (m_DefaultMethod != null)
                return;
            var type = typeof(T);
            m_DefaultMethod = type.GetMethods().FirstOrDefault();
        }
        public bool IsMatch(CommandMeta commandMeta,Type interfaceType,MethodInfo targetMethod)
        {
            if (commandMeta?.MemberInfo == null)
                return false;
            if(commandMeta.MemberInfo is Type type)
            {
                return CommandMetaResolver.CheckType(type, interfaceType);
            }
            else if(commandMeta.MemberInfo is MethodInfo method)
            {
                return CommandMetaResolver.CheckMethod(method, targetMethod);
            }
            return false;
            
        }
        #endregion
        #region 处理器维护
        /// <summary>
        /// 增加命令处理
        /// </summary>
        /// <param name="commandData"></param>
        public bool Put(CommandMeta commandData)
        {
            if (!IsMatch(commandData, typeof(T), m_DefaultMethod))
                return false;
            var proxy = CommandHandlerProxyBuilder.CreateHandlerProxy<T>();
            var realProxy = proxy as CommandHandlerProxy<T>;
            realProxy.SetMember(commandData.MemberInfo);
            if (realProxy != null)
            {
                m_Handlers[commandData.Id] = new CommandHandler<T>(commandData) { Handler = proxy };
                return true;
            }
            return false;
        }
        /// <summary>
        /// 增加命令处理
        /// </summary>
        /// <param name="commandData"></param>
        /// <param name="engine"></param>
        public bool Put(CommandMeta commandData, T engine)
        {
            m_Handlers[commandData.Id] = new CommandHandler<T>(commandData) { Handler = engine };
            return true;
        }
        #endregion


    }

    /// <summary>
    /// 命令引擎构造器
    /// </summary>
    public class CommandEngineBuilder<T>
    {
        public CommandEngineBuilder() : this(new CommandEngine<T>())
        {
        }
        public CommandEngineBuilder(CommandEngine<T> handlerEngine)
        {
            Engine = handlerEngine;
        }
        private CommandEngine<T> Engine { get; set; }
        #region 构建方法
        /// <summary>
        /// 自动加载当前domain中的类或方法
        /// </summary>
        /// <param name="containMethod"></param>
        /// <param name="category"></param>
        /// <returns></returns>
        public CommandEngineBuilder<T> AutoLoad(bool containMethod, string category = "")
        {
            PutRefMembers(CommandMetaResolver.AutoResolve(containMethod, category));
            return this;
        }
        /// <summary>
        /// 扩充程序集加载
        /// </summary>
        /// <param name="assembly"></param>
        /// <param name="containMethod"></param>
        /// <param name="category"></param>
        /// <returns></returns>
        public CommandEngineBuilder<T> Append(Assembly assembly, bool containMethod, string category = "")
        {
            var options = new ResolveOptions() { ContainMethod = containMethod };
            options.AddCategory(category);
            var commands = CommandMetaResolver.Resolve(assembly, options);
            PutRefMembers(commands);
            return this;
        }
        /// <summary>
        /// 扩充类型自动加载
        /// </summary>
        /// <param name="type"></param>
        /// <param name="containMethod"></param>
        /// <returns></returns>
        public CommandEngineBuilder<T> Append(Type type, bool containMethod, string category = "")
        {
            var options = new ResolveOptions() { ContainMethod = containMethod };
            options.AddCategory(category);
            var commands = CommandMetaResolver.Resolve(type, options);
            PutRefMembers(commands);
            return this;
        }
        /// <summary>
        /// 加入命令元数据
        /// </summary>
        /// <param name="commandMetas"></param>
        private void PutRefMembers(List<CommandMeta> commandMetas)
        {
            if (commandMetas == null)
                return;
            foreach (var commandMeta in commandMetas)
            {
                Engine.Put(commandMeta);
            }
        }
        #endregion

        public CommandEngine<T> ToEngine()
        {
            return this.Engine;
        }
    }
    /// <summary>
    /// 处理器引擎代理
    /// </summary>
    public class CommandHandlerProxy<T>
    {
        #region 初始化
        public CommandHandlerProxy()
        {
            m_Inited = false;
        }
        public CommandHandlerProxy(T engine)
        {
            Real = engine;
        }
        public CommandHandlerProxy(MemberInfo memberInfo)
        {
            RefMember = memberInfo;
        }
        #endregion
        public void SetMember(MemberInfo memberInfo)
        {
            RefMember = memberInfo;
        }
        /// <summary>
        /// 关联member
        /// </summary>
        public MemberInfo RefMember { get; private set; }
        /// <summary>
        /// 实际对象
        /// </summary>
        public T Real { get; private set; }


        private bool m_Inited = false;
        /// <summary>
        /// 获取执行的检查引擎
        /// </summary>
        /// <returns></returns>
        protected T GetRealHandler()
        {
            if (m_Inited)
                return Real;
            try
            {
                if (Real != null)
                    return Real;
                if (RefMember != null)
                {
                    Real = CreateHandler(RefMember);
                }
            }
            finally
            {
                m_Inited = true;
            }
            return Real;
        }
        /// <summary>
        /// 根据memberInfo创建引擎
        /// </summary>
        /// <param name="memberInfo"></param>
        /// <returns></returns>
        internal static T CreateHandler(MemberInfo memberInfo)
        {
            try
            {
                if (memberInfo is Type type)
                {
                    return (T)Activator.CreateInstance(type);
                }
                else if (memberInfo is MethodInfo methodInfo)
                {
                    return CommandHandlerProxyBuilder.CreateHandlerByMethod<T>(methodInfo);
                }
                return default(T);
            }
            catch (Exception)
            {
            }
            return default(T);
        }
    }

    /// <summary>
    /// (通过不同的对象，【构造】出相关使用复合接口
    /// </summary>
    public static class CommandHandlerProxyBuilder
    {
        /*
         * 这段代码的功能是根据 MethodInfo 生成实现指定接口的处理类，并创建对象。
         * 当前代码是通过调用静态方法来实现接口的，如何修改才能让它调用实例方法来实现接口?。
         */
        public static readonly AssemblyName AssemblyName;
        public static readonly AssemblyBuilder Assembly;
        public static readonly ModuleBuilder Module;
        static CommandHandlerProxyBuilder()
        {
            AssemblyName = new AssemblyName("{F91A88EB-5148-44e7-A409-B0CF97894AE2}");
            Assembly = AppDomain.CurrentDomain.DefineDynamicAssembly(AssemblyName,
                AssemblyBuilderAccess.RunAndSave);
            //必须有模块扩展名才能反编译好像。原因待查;原因1，模块要保存到程序集中
            Module = Assembly.DefineDynamicModule("{FE11E98C-1D44-41ec-AFAB-3AB15701E5A0}", $"{AssemblyName.Name}.dll");

        }
        #region 说明
        /*
         * 缓存相关类型
         */
        private readonly static Dictionary<string, Type> CacheTypes = new Dictionary<string, Type>();
        #endregion

        /// <summary>
        /// 根据MethodInfo生成指定接口的处理类，并创建对象(方法要和接口同签名）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="wrapperMethod"></param>
        /// <returns></returns>
        public static T CreateHandlerByMethod<T>(MethodInfo wrapperMethod)
        {
            var t = typeof(T);
            if (!t.IsInterface)
                throw new Exception("T必须是接口");
            ConstructorInfo useCtor = null;
            if (!wrapperMethod.IsStatic)
            {
                useCtor = wrapperMethod.DeclaringType.GetConstructor(Type.EmptyTypes);
                if (useCtor == null)
                {
                    throw new Exception("实例方法必须含有无参构造函数");
                }
            }
            string typeName = wrapperMethod.DeclaringType.FullName + "_" + wrapperMethod.Name;
            if (CacheTypes.TryGetValue(typeName, out Type proxyType))
            {
                return (T)Activator.CreateInstance(proxyType);
            }
            TypeBuilder tb =Module.DefineType(typeName, TypeAttributes.Class,
                typeof(object), new Type[] { t });

            var methods = typeof(T).GetMethods();
            if (methods.Length > 1)
                throw new Exception("目前只支持单个方法的接口");
            foreach (var method in methods)
            {
                var methodName = method.Name;
                var returnType = method.ReturnType;
                var parameters = method.GetParameters();
                var parameterTypes = method.GetParameters().Select(p => p.ParameterType).ToArray();
                MethodBuilder invoke = tb.DefineMethod(methodName, MethodAttributes.Public | MethodAttributes.Virtual,
               returnType,
               parameterTypes);

                var methodGenerator = invoke.GetILGenerator();
                LocalBuilder returnItem = null;
                if (returnType != typeof(void))
                {
                    returnItem = methodGenerator.DeclareLocal(returnType);
                }
                methodGenerator.Emit(OpCodes.Nop);
                if (!wrapperMethod.IsStatic)
                {
                    methodGenerator.Emit(OpCodes.Newobj, useCtor);
                    //methodGenerator.Emit(OpCodes.Ldarg_0);
                    #region 加不加类似
                    //LocalBuilder commandLocal = methodGenerator.DeclareLocal(useCtor.DeclaringType);
                    //methodGenerator.Emit(OpCodes.Stloc, commandLocal); // 存储到局部变量
                    //methodGenerator.Emit(OpCodes.Ldloc, commandLocal); //加载到堆栈中
                    #endregion
                }

                for (int i = 0; i < parameters.Length; i++)
                {
                    methodGenerator.Emit(OpCodes.Ldarg, i + 1);
                }
                methodGenerator.Emit(wrapperMethod.IsStatic ? OpCodes.Call : OpCodes.Callvirt, wrapperMethod);
                if (returnType != typeof(void))
                {
                    methodGenerator.Emit(OpCodes.Stloc_0);
                    methodGenerator.Emit(OpCodes.Nop);
                }
                if (method.ReturnType != typeof(void))
                {
                    //栈也不能瞎弹，要自己控制堆栈
                    methodGenerator.Emit(OpCodes.Ldloc_0);
                }
                methodGenerator.Emit(OpCodes.Ret);
            }


            var type = tb.CreateType();
            CacheTypes[typeName] = type;
            return (T)Activator.CreateInstance(type);
        }
        /// <summary>
        /// 创建处理方法的代理实例
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static T CreateHandlerProxy<T>()
        {
            var t = typeof(T);
            if (!t.IsInterface)
                throw new Exception("T必须是接口");
            string typeName = t.FullName + "_" + "proxy";
            if (CacheTypes.TryGetValue(typeName, out Type proxyType))
            {
                return (T)Activator.CreateInstance(proxyType);
            }
            TypeBuilder tb = Module.DefineType(typeName, TypeAttributes.Class,
                typeof(CommandHandlerProxy<T>), new Type[] { t });
            MethodInfo getRealEngine = typeof(CommandHandlerProxy<T>).GetMethod("GetRealHandler", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            var methods = typeof(T).GetMethods();
            if (methods.Length > 1)
                throw new Exception("目前只支持单个方法的接口");
            foreach (var method in methods)
            {
                var methodName = method.Name;
                var returnType = method.ReturnType;
                var parameters = method.GetParameters();
                var parameterTypes = method.GetParameters().Select(p => p.ParameterType).ToArray();
                MethodBuilder invoke = tb.DefineMethod(methodName, MethodAttributes.Public | MethodAttributes.Virtual,
               returnType,
               parameterTypes);

                var methodGenerator = invoke.GetILGenerator();

                var realEngine = methodGenerator.DeclareLocal(typeof(T));
                LocalBuilder returnItem = null;
                if (returnType != typeof(void))
                {
                    returnItem = methodGenerator.DeclareLocal(returnType);
                }

                methodGenerator.Emit(OpCodes.Nop);
                methodGenerator.Emit(OpCodes.Ldarg_0);
                methodGenerator.Emit(OpCodes.Call, getRealEngine);
                methodGenerator.Emit(OpCodes.Stloc_0);
                //这一步非常重要
                methodGenerator.Emit(OpCodes.Ldloca_S, 0);
                for (int i = 0; i < parameters.Length; i++)
                {
                    methodGenerator.Emit(OpCodes.Ldarg, i + 1);
                }
                methodGenerator.Emit(OpCodes.Constrained, typeof(T));
                methodGenerator.Emit(OpCodes.Callvirt, method);
                if (returnType != typeof(void))
                {
                    methodGenerator.Emit(OpCodes.Stloc_1);
                    methodGenerator.Emit(OpCodes.Nop);
                    methodGenerator.Emit(OpCodes.Ldloc_1);
                }
                methodGenerator.Emit(OpCodes.Ret);
            }
            var type = tb.CreateType();
            CacheTypes[typeName] = type;
            return (T)Activator.CreateInstance(type);
        }
    }
    #endregion   
}
