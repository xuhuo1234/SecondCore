using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    /// <summary>
    /// 双向字典BidirectionalDictionary;xls:处理一对一关系
    /// </summary>
    public class BiDictionary<K, V>: IEnumerable<KeyValuePair<K, V>>, IEnumerable
    {
        private Dictionary<K, V> m_KeyDic = new Dictionary<K, V>();
        private Dictionary<V, K> m_ValueDic  = new Dictionary<V, K>();
        public BiDictionary()
        {
            KeyDictionary = new DicEnumerable<K, V>(m_KeyDic);
            ValueDictionary = new DicEnumerable<V, K>(m_ValueDic);
        }
        public IEnumerable<K> GetKeys()
        {
           return m_KeyDic.Keys;
        }
        public IEnumerable<K> GetValues()
        {
            return m_ValueDic.Values;
        }
        public bool ContainKey(K key)
        {
            return m_KeyDic.Keys.Contains(key);
        }
        public bool ContainValue(V value)
        {
            return m_ValueDic.Keys.Contains(value);
        }
        public void AddKey(K key, V value)
        {
            m_KeyDic[key] = value;
            m_ValueDic[value] = key;
        }
        public void AddValue(V value, K key)
        {
            AddKey(key, value);
        }

        public void RemoveKey(K key)
        {
            if(TryGetValue(key,out V value))
            {
                m_ValueDic.Remove(value);
            }
            m_KeyDic.Remove(key);
        }
        public void RemoveValue(V value)
        {
            if (TryGetKey(value, out K key))
            {
                m_KeyDic.Remove(key);
            }
            m_ValueDic.Remove(value);
        }
        public bool TryGetValue(K key, out V value)
        {
            return m_KeyDic.TryGetValue(key, out value);
        }
        public bool TryGetKey(V value, out K key)
        {
            return m_ValueDic.TryGetValue(value, out key);
        }
        public  DicEnumerable<K, V> KeyDictionary { get; private set; }
        public DicEnumerable<V,K> ValueDictionary { get; private set; }
        #region 封装类
        public sealed class DicEnumerable<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
        {
            private Dictionary<TKey, TValue> m_Dic;
            public DicEnumerable(Dictionary<TKey, TValue> dic)
            {
                m_Dic = dic;
            }
            public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
            {
                return m_Dic.GetEnumerator();
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return m_Dic.GetEnumerator();
            }
        }
        #endregion

        public IEnumerator<KeyValuePair<K, V>> GetEnumerator()
        {
            return m_KeyDic.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return m_KeyDic.GetEnumerator();
        }
    }
}
