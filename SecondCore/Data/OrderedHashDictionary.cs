using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{

    /// <summary>
    /// 保持插入顺序且支持哈希索引的字典
    /// </summary>
    /// <typeparam name="TKey">键类型</typeparam>
    /// <typeparam name="TValue">值类型</typeparam>
    public class OrderedHashDictionary<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>
    {
        // 链表，维持顺序
        private readonly LinkedList<KeyValuePair<TKey, TValue>> m_OrderList = new LinkedList<KeyValuePair<TKey, TValue>>();
        // 字典，实现快速索引
        private readonly Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>> m_KeyToNodeMap;

        /// <summary>
        /// 元素数量
        /// </summary>
        public int Count => m_KeyToNodeMap.Count;

        /// <summary>
        /// 初始化有序哈希字典
        /// </summary>
        public OrderedHashDictionary()
        {
            m_KeyToNodeMap = new Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>();
        }

        /// <summary>
        /// 用自定义键比较器初始化
        /// </summary>
        public OrderedHashDictionary(IEqualityComparer<TKey> comparer)
        {
            m_KeyToNodeMap = new Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>(comparer);
        }

        /// <summary>
        /// 添加键值对（保持插入顺序）
        /// </summary>
        /// <exception cref="ArgumentException">键已存在时抛出</exception>
        public void Add(TKey key, TValue value)
        {
            if (m_KeyToNodeMap.ContainsKey(key))
                throw new ArgumentException($"键 '{key}' 已存在", nameof(key));
            var newNode = new LinkedListNode<KeyValuePair<TKey, TValue>>(
                new KeyValuePair<TKey, TValue>(key, value)
            );
            m_OrderList.AddLast(newNode);
            m_KeyToNodeMap.Add(key, newNode);
        }

        /// <summary>
        /// 移除指定键的元素
        /// </summary>
        /// <returns>是否移除成功</returns>
        public bool Remove(TKey key)
        {
            if (!m_KeyToNodeMap.TryGetValue(key, out var node))
                return false;
            m_OrderList.Remove(node);
            m_KeyToNodeMap.Remove(key);
            return true;
        }

        /// <summary>
        /// 尝试获取指定键的值
        /// </summary>
        /// <returns>是否获取成功</returns>
        public bool TryGetValue(TKey key, out TValue value)
        {
            if (m_KeyToNodeMap.TryGetValue(key, out var node))
            {
                value = node.Value.Value;
                return true;
            }
            value = default(TValue);
            return false;
        }

        /// <summary>
        /// 检查是否包含指定键
        /// </summary>
        public bool ContainsKey(TKey key) => m_KeyToNodeMap.ContainsKey(key);

        /// <summary>
        /// 清空所有元素
        /// </summary>
        public void Clear()
        {
            m_OrderList.Clear();
            m_KeyToNodeMap.Clear();
        }

        /// <summary>
        /// 索引器（获取/设置值）
        /// </summary>
        /// <remarks>设置已存在的键时会更新值，并保持原位置；设置新键时等同于Add</remarks>
        public TValue this[TKey key]
        {
            get
            {
                if (TryGetValue(key, out var value))
                    return value;
                throw new KeyNotFoundException($"键 '{key}' 不存在");
            }
            set
            {
                if (m_KeyToNodeMap.TryGetValue(key, out var node))
                {
                    node.Value = new KeyValuePair<TKey, TValue>(key, value);
                }
                else
                {
                    Add(key, value);
                }
            }
        }

        /// <summary>
        /// 获取所有键（按插入顺序）
        /// </summary>
        public IEnumerable<TKey> Keys => m_OrderList.Select(pair => pair.Key);

        /// <summary>
        /// 获取所有值（按插入顺序）
        /// </summary>
        public IEnumerable<TValue> Values => m_OrderList.Select(pair => pair.Value);

        /// <summary>
        /// 按插入顺序遍历键值对
        /// </summary>
        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            foreach (var pair in m_OrderList)
                yield return pair;
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
