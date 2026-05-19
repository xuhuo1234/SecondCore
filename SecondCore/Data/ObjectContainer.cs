using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    /// <summary>
    /// 对象容器
    /// </summary>
    public class ObjectContainer
    {
        #region 私有对象
        /// <summary>
        /// 扩展对象容器
        /// </summary>
        private Dictionary<string, List<object>> m_ExtendObject = new Dictionary<string, List<object>>(0);
        private List<object> GetSubContainer(string key)
        {
            m_ExtendObject.TryGetValue(key, out List<object> result);
            if (result == null)
            {
                result = new List<object>();
                m_ExtendObject[key] = result;
            }
            return result;
        }
        #endregion


        #region 语义信息
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void SetObject(string key, object obj)
        {
            GetSubContainer(key).Add(obj);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void SetSingleObject(string key, object obj)
        {
            var sub = GetSubContainer(key);
            sub.Clear();
            sub.Add(obj);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void SetObject<T>(T obj)
        {
            SetObject(typeof(T).FullName, obj);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void SetSingleObject<T>(T obj)
        {
            SetSingleObject(typeof(T).FullName, obj);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public object GetObject(string key)
        {
            m_ExtendObject.TryGetValue(key, out List<object> result);
            return result?.LastOrDefault();
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T GetObject<T>(string key)
        {
            return (T)GetObject(key);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T GetObject<T>()
        {
            return GetObject<T>(typeof(T).FullName);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IEnumerable<object> GetObjects(string key)
        {
            m_ExtendObject.TryGetValue(key, out List<object> result);
            return result;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IEnumerable<T> GetObjects<T>(string key)
        {
            return GetObjects(key)?.OfType<T>();
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IEnumerable<T> GetObjects<T>()
        {
            return GetObjects<T>(typeof(T).FullName);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Clear<T>()
        {
            Clear(typeof(T).FullName);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Clear<T>(object useObject)
        {
            m_ExtendObject.TryGetValue(typeof(T).FullName, out List<object> result);
            if (result != null)
            {
                result.Remove(useObject);
            }
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Clear(string key)
        {
            m_ExtendObject.Remove(key);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Clear(string key, object useObject)
        {
            m_ExtendObject.TryGetValue(key, out List<object> result);
            if (result != null)
            {
                result.Remove(useObject);
            }
        }
        #endregion
    }
}
