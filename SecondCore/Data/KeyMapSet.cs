using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    /// <summary>
    /// 键值映射集合
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class KeyMapSet<T> where T : class
    {
        private Dictionary<string, T> m_Data = new Dictionary<string, T>();
        public KeyMapSet()
        {

        }
        public KeyMapSet(List<T> items, Func<T, string> keySelect)
        {
            AppendData(this, items, keySelect);
        }
        public KeyMapSet(Func<string, T> generator)
        {
            Generator = generator;
        }
        #region 方法封装
        public T GetItem(string key)
        {
            m_Data.TryGetValue(key, out T value);
            return value;
        }
        public void AddItem(string key, T item)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentNullException(nameof(key));
            m_Data[key] = item;
        }
        public bool TryGetItem(string key, out T item)
        {
            return m_Data.TryGetValue(key, out item);
        }

        public bool ContainKey(string key)
        {
            return m_Data.ContainsKey(key);
        }
        public T GetOrCreateItem(string key, Func<string, T> generator)
        {
            if (!m_Data.TryGetValue(key, out T item))
            {
                if (generator == null)
                    return default(T);
                item = generator.Invoke(key);
                AddItem(key, item);
            }
            return item;
        }
        public T GetOrCreateItem(string key)
        {
            return GetOrCreateItem(key, Generator);
        }
        /// <summary>
        /// 获取所有项
        /// </summary>
        /// <returns></returns>
        public IEnumerable<T> GetAllItems()
        {
            return this.m_Data.Values;
        }
        #endregion
        public Func<string, T> Generator { get; set; }
        public static KeyMapSet<T> AppendData(KeyMapSet<T> data, List<T> items, Func<T, string> keySelect)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));
            if (keySelect == null)
                throw new ArgumentNullException(nameof(keySelect));
            data = data ?? new KeyMapSet<T>();
            var tempKeySelect = keySelect;
            foreach (var item in items)
            {
                var key = tempKeySelect.Invoke(item);
                if (string.IsNullOrWhiteSpace(key))
                    continue;
                data.m_Data[key] = item;
            }
            return data;
        }

        public static KeyMapSet<T> CreateData(List<T> items, Func<T, string> keySelect)
        {
            return AppendData(new KeyMapSet<T>(), items, keySelect);
        }
    }
}
