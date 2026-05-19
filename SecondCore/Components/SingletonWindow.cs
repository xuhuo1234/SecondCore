using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
namespace SecondCore.Components
{
    /// <summary>
    /// 单例窗体
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class SingletonWindow<T> where T : Window
    {
        private Func<T> m_Factory;
        public SingletonWindow()
        { }
        public SingletonWindow(Func<T> factory)
        {
            m_Factory = factory;
        }
        public T Instance { get; private set; }
        /// <summary>
        /// 清理关联实体
        /// </summary>
        public void Clear()
        {
            try
            {
                Instance?.Close();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                Instance = null;
            }
        }
        public bool Show(Func<T> factory, Action<T> refreshAction = null)
        {
            if (Instance == null)
            {
                Instance = factory?.Invoke();
                if (Instance == null)
                    return false;
                Instance.Closed += WindowOnClosed;
            }
            refreshAction?.Invoke(Instance);
            if (Instance.WindowState == WindowState.Minimized)
            {
                Instance.WindowState = WindowState.Normal;
            }
            Instance.Show();
            Instance.Activate();
            return true;
        }
        public bool Show(Action<T> refreshAction = null)
        {
            var tempFactory = m_Factory;
            if (tempFactory == null)
            {
                tempFactory = CreateInstanceByNoParamCtor;
            }
            return Show(tempFactory, refreshAction);
        }
        private void WindowOnClosed(object sender, System.EventArgs e)
        {
            Instance = null;
        }

        /// <summary>
        /// 通过无参构造函数创建实例
        /// </summary>
        /// <returns></returns>
        private static T CreateInstanceByNoParamCtor()
        {
            try
            {
                Type targetType = typeof(T);
                ConstructorInfo ctor = targetType.GetConstructor(Type.EmptyTypes);
                if (ctor == null)
                {
                    return null;
                }
                object instance = ctor.Invoke(null);
                return instance as T;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }


    /// <summary>
    /// 单例窗体多窗体管理
    /// </summary>
    public class SingletonWindowsManager
    {
        #region 扩展属性
        /// <summary>
        /// 是否中断关闭功能
        /// </summary>
        private static readonly DependencyPropertyKey InterruptClosingPropertyKey =
    DependencyProperty.RegisterAttachedReadOnly("InterruptClosing", typeof(bool), typeof(SingletonWindowsManager), new FrameworkPropertyMetadata(false));
        public static DependencyProperty InterruptClosingProperty = InterruptClosingPropertyKey.DependencyProperty;
        public static bool GetInterruptClosing(DependencyObject obj)
        {
            return (bool)obj.GetValue(InterruptClosingProperty);
        }
        private static void SetInterruptClosing(DependencyObject obj, bool flag)
        {
            obj.SetValue(InterruptClosingPropertyKey, flag);
        }

        /// <summary>
        /// 阻塞关闭时是否隐藏
        /// </summary>
        public static readonly DependencyProperty InterruptClosingHiddenProperty =
        DependencyProperty.RegisterAttached("InterruptClosingHidden", typeof(bool), typeof(SingletonWindowsManager), new PropertyMetadata(true));
        [AttachedPropertyBrowsableForType(typeof(Window))]
        public static bool GetInterruptClosingHidden(DependencyObject dp)
        {
            return (bool)dp.GetValue(InterruptClosingHiddenProperty);
        }
        [AttachedPropertyBrowsableForType(typeof(Window))]
        public static void SetInterruptClosingHidden(DependencyObject dp, bool value)
        {
            dp.SetValue(InterruptClosingHiddenProperty, value);
        }

        /// <summary>
        /// Key标记属性
        /// </summary>
        private static readonly DependencyPropertyKey KeyFlagPropertyKey =
        DependencyProperty.RegisterAttachedReadOnly("KeyFlag", typeof(object), typeof(SingletonWindowsManager), new PropertyMetadata(null, null));
        public static DependencyProperty KeyFlagProperty = KeyFlagPropertyKey.DependencyProperty;
        [AttachedPropertyBrowsableForType(typeof(Window))]
        public static object GetKeyFlag(DependencyObject dp)
        {
            return dp.GetValue(KeyFlagProperty);
        }
        [AttachedPropertyBrowsableForType(typeof(Window))]
        private static void SetKeyFlag(DependencyObject dp, object value)
        {
            dp.SetValue(KeyFlagPropertyKey, value);
        }
        #endregion

        public readonly static SingletonWindowsManager Default = new SingletonWindowsManager();

        private readonly Dictionary<object, WindowConfig> _ownerWindows = new Dictionary<object, WindowConfig>();
        public void Add(object key, Func<object, Window> windowFactory)
        {
            _ownerWindows[key] = new WindowConfig() { Factory = windowFactory };
        }
        public void Show(object key, Func<object, Window> windowFactory, Action<Window> refreshAction)
        {
            _ownerWindows.TryGetValue(key, out var windowConfig);
            if (windowConfig == null)
            {
                _ownerWindows[key] = new WindowConfig() { Factory = windowFactory };
            }
            ActiveWindow(key, refreshAction);
        }
        public void Show(object key, Window window, Action<Window> refreshAction)
        {
            _ownerWindows.TryGetValue(key, out var windowConfig);
            if (windowConfig == null)
            {
                _ownerWindows[key] = new WindowConfig() { Factory = (obj) => window };
            }
            ActiveWindow(key, refreshAction);
        }
        public void Show<T>(object key, Action<Window> refreshAction) where T : Window, new()
        {
            _ownerWindows.TryGetValue(key, out var windowConfig);
            if (windowConfig == null)
            {
                _ownerWindows[key] = new WindowConfig() { Factory = (obj) => new T() };
            }
            ActiveWindow(key, refreshAction);
        }
        public void Show<T>(Action<Window> refreshAction) where T : Window, new()
        {
            var key = typeof(T);
            _ownerWindows.TryGetValue(key, out var windowConfig);
            if (windowConfig == null)
            {
                _ownerWindows[key] = new WindowConfig() { Factory = (obj) => new T() };
            }
            ActiveWindow(key, refreshAction);
        }
        private bool ActiveWindow(object input, Action<Window> refreshAction)
        {
            _ownerWindows.TryGetValue(input, out WindowConfig windowConfig);
            if (windowConfig == null)
                return false;
            if (windowConfig.Window == null)
            {
                var win = windowConfig.Factory?.Invoke(input);
                if (win == null)
                    return false;
                windowConfig.Window = win;
                SingletonWindowsManager.SetKeyFlag(win, input);
                #region 关闭窗体触发
                win.Closing += Window_Closing;
                #endregion
            }
            if (windowConfig.Window != null)
            {
                refreshAction?.Invoke(windowConfig.Window);
                if (windowConfig.Window.WindowState == WindowState.Minimized)
                {
                    windowConfig.Window.WindowState = WindowState.Normal;
                }
                windowConfig.Window.Show();
                windowConfig.Window.Activate();
            }
            return true;
        }
        /// <summary>
        /// 关闭窗体
        /// </summary>
        public void Clear()
        {
            List<object> removeKeys = new List<object>();
            foreach (var keyValue in _ownerWindows.ToList())
            {
                if (keyValue.Value.Window == null)
                {
                    removeKeys.Add(keyValue.Key);
                    continue;
                }
                else
                {
                    SingletonWindowsManager.SetInterruptClosing(keyValue.Value.Window, false);
                    keyValue.Value.Window.Close();
                }
            }
            foreach (var removeKey in removeKeys)
            {
                _ownerWindows.Remove(removeKey);
            }
        }
        /// <summary>
        /// 关闭指定键值的窗体
        /// </summary>
        /// <param name="keys"></param>
        public void Clear(IEnumerable<object> keys)
        {
            if (keys == null)
                return;
            List<WindowConfig> realClosedWindows = new List<WindowConfig>();
            List<WindowConfig> tempClosedWindows = new List<WindowConfig>();
            List<object> removeKeys = new List<object>();
            foreach (var keyWindow in _ownerWindows)
            {
                if (keyWindow.Value == null)
                    continue;
                if (keys.Contains(keyWindow.Key))
                {
                    if (keyWindow.Value.Window == null)
                    {
                        removeKeys.Add(keyWindow.Key);
                    }
                    else
                    {
                        realClosedWindows.Add(keyWindow.Value);
                    }
                }
                else
                {
                    tempClosedWindows.Add(keyWindow.Value);
                }
            }
            foreach (var removeKey in removeKeys)
            {
                _ownerWindows.Remove(removeKey);
            }
            foreach (var window in realClosedWindows)
            {
                if (window.Window == null)
                    continue;
                SingletonWindowsManager.SetInterruptClosing(window.Window, false);
                window.Window?.Close();
            }
            foreach (var window in tempClosedWindows)
            {
                SingletonWindowsManager.SetInterruptClosing(window.Window, true);
                window.Window?.Close();
            }
        }

        /// <summary>
        /// 关闭除了指定的key值之外的所有窗体
        /// </summary>
        /// <param name="keys"></param>
        public void ClearExcept(IEnumerable<object> keys)
        {
            Clear(_ownerWindows.Keys.Except(keys).ToList());
        }
        public void ClearExcept<T>()
        {
            var type = typeof(T);
            _ownerWindows.TryGetValue(type, out var windowConfig);
            if (windowConfig != null && windowConfig.Window != null)
            {
                SingletonWindowsManager.SetInterruptClosingHidden(windowConfig.Window, false);
            }
            ClearExcept(new List<object> { type });
        }
        private void Window_Closing(object sender, CancelEventArgs e)
        {
            try
            {
                var window = sender as Window;
                if (window == null)
                    return;
                //是否中断关闭功能
                if (SingletonWindowsManager.GetInterruptClosing(window))
                {
                    e.Cancel = true;
                    if (window != null)
                    {
                        if (SingletonWindowsManager.GetInterruptClosingHidden(window))
                        {
                            window.Hide();
                        }
                        SingletonWindowsManager.SetInterruptClosing(window, false);
                    }
                }
                else
                {
                    var key = SingletonWindowsManager.GetKeyFlag(window);
                    if (key != null)
                    {
                        _ownerWindows.Remove(key);
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        #region 内部索引对象
        private class WindowConfig
        {
            public Window Window { get; set; }
            public Func<object, Window> Factory { get; set; }
        }
        #endregion
    }
}
