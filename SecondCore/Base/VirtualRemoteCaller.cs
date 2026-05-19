using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
namespace SecondCore
{
    /// <summary>
    /// 虚拟远程调用
    /// </summary>
    public class VirtualRemoteCaller
    {
        private readonly Dictionary<object, List<object>> m_Souce = new Dictionary<object, List<object>>(0);
        /// <summary>
        /// 注册远程操作
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public bool Regist(object key, object value)
        {
            if (value == null)
                return false;
            m_Souce.TryGetValue(key, out List<object> subValues);
            if (subValues == null)
            {
                subValues = new List<object>();
                m_Souce[key] = subValues;
            }
            bool isUpdated = false;
            for (int i = 0; i < subValues.Count; i++)
            {
                var existValue = subValues[i];
                if (existValue == null)
                    continue;
                if (existValue.GetType() == value.GetType())
                {
                    subValues[i] = value;
                    isUpdated = true;
                    break;
                }
            }
            if (!isUpdated)
            {
                subValues.Add(value);
            }
            return true;
        }
        /// <summary>
        /// 移除指定key值的调用对象
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool Remove(object key, object value)
        {
            m_Souce.TryGetValue(key, out List<object> subValues);
            if (subValues == null)
            {
                return false;
            }
            return subValues.Remove(value);
        }
        /// <summary>
        /// 根据判定方法移除指定key的调用对象
        /// </summary>
        /// <param name="key"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public bool Remove(object key, Predicate<object> predicate)
        {
            m_Souce.TryGetValue(key, out List<object> subValues);
            if (subValues == null)
            {
                return false;
            }
            return subValues.RemoveAll(predicate) > 0;
        }
        /// <summary>
        /// 获取远程对象
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public object Get(object key)
        {
            m_Souce.TryGetValue(key, out List<object> subValues);
            if (subValues == null)
            {
                return null;
            }
            return subValues.FirstOrDefault();
        }
        /// <summary>
        /// 获取远程对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        public T Get<T>(object key)
        {
            m_Souce.TryGetValue(key, out List<object> subValues);
            if (subValues == null)
            {
                return default(T);
            }
            var type = typeof(T);
            var f = subValues.FirstOrDefault(v => type == v.GetType());
            return (T)(f ?? subValues.FirstOrDefault(v => v != null && type.IsAssignableFrom(v?.GetType())));
        }
    }

    /// <summary>
    /// 虚拟远程调用扩展
    /// </summary>
    public static class VirtualRemoteCallerUtils
    {

        #region 只读附加属性，为了调用方便
        /// <summary>
        /// 窗体对象虚拟远程调用
        /// </summary>
        private static readonly DependencyPropertyKey RemoteCallerPropertyKey = DependencyProperty.RegisterAttachedReadOnly("RemoteCaller",
          typeof(VirtualRemoteCaller), typeof(VirtualRemoteCallerUtils), new PropertyMetadata(null));
        public static DependencyProperty RemoteCallerProperty = RemoteCallerPropertyKey.DependencyProperty;
        public static VirtualRemoteCaller GetRemoteCaller(this DependencyObject obj)
        {
            var caller = (VirtualRemoteCaller)obj.GetValue(RemoteCallerProperty);
            if (caller == null)
            {
                obj.SetValue(RemoteCallerPropertyKey, caller = new VirtualRemoteCaller());
            }
            return caller;
        }
        #endregion
        #region 静态方法封装
        public static void Regist(this DependencyObject host, object key, object value)
        {
            var caller = host.GetRemoteCaller();
            caller.Regist(key, value);
        }
        public static bool Remove(this DependencyObject host, object key, object value)
        {
            var caller = host.GetRemoteCaller();
            return caller.Remove(key, value);
        }
        public static bool Remove(this DependencyObject host, object key, Predicate<object> predicate)
        {
            var caller = host.GetRemoteCaller();
            return caller.Remove(key, predicate);
        }
        public static object Get(this DependencyObject host, object key)
        {
            var caller = host.GetRemoteCaller();
            return caller.Get(key);
        }
        public static T Get<T>(this DependencyObject host, object key)
        {
            var caller = host.GetRemoteCaller();
            return caller.Get<T>(key);
        }

        #region 默认窗体为key值的情况
        public static void Regist(this DependencyObject host, object value)
        {
            host.Regist(host, value);
        }
        public static bool Remove(this DependencyObject host, object value)
        {
            return host.Remove(host, value);
        }
        public static bool Remove(this DependencyObject host, Predicate<object> predicate)
        {
            return host.Remove(host, predicate);
        }
        public static object Get(this DependencyObject host)
        {
            return host.Get(host);
        }
        public static T Get<T>(this DependencyObject host)
        {
            return host.Get<T>(host);
        }
        #endregion
        #endregion
    }
}
