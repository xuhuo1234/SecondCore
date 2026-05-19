/*-------------------------------------------------------------------------
 * 功能描述：CacheItems
 * 作者：xulisong
 * 创建时间： 2019/1/8 18:19:20
 * 版本号：v1.0
 *  -------------------------------------------------------------------------*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    public class CacheItems<KeyT,T> : Dictionary<string, T>
    {
        /*
         * 有的缓存逻辑是可以重用的。不想写重复代码，所以开发此类；
         * 大体有两种情况：
         * 1、集合只加载一次，每次取在集合中获取
         * 2、每次获取对象判断，不存在，则创建对象补充到缓存中，动态添加
         */
        private Func<KeyT, Dictionary<string, T>> m_LoadAllItems;
        private Func<KeyT, Dictionary<string, T>> m_LoadMissItems;
        private Func<KeyT, string> m_CreateKey;
        /// <summary>
        /// 构件缓存集合（延迟到第一个对象调用才开始建在loadAllItems）
        /// </summary>
        /// <param name="loadAllItems">加载全部信息类</param>
        public CacheItems(Func<KeyT, Dictionary<string, T>> loadAllItems):this(loadAllItems,null,null)
        {
        }
        public CacheItems(Func<KeyT, Dictionary<string, T>> loadAllItems, Func<KeyT, string> createKey) : this(loadAllItems, null, createKey)
        {
        }
        public CacheItems(Func<KeyT, Dictionary<string, T>> loadAllItems, Func<KeyT, Dictionary<string, T>> loadMissItems):this(loadAllItems, loadMissItems,null)
        {
        }
        public CacheItems(Func<KeyT, Dictionary<string, T>> loadAllItems, Func<KeyT, Dictionary<string, T>> loadMissItems, Func<KeyT, string> createKey)
        {
            m_LoadAllItems = loadAllItems;
            m_LoadMissItems = loadMissItems;
            m_CreateKey = createKey;
        }
        /// <summary>
        /// 标志数据是否已经加载
        /// </summary>
        public bool IsLoad { get;private set; }
        /// <summary>
        /// 根据key值获取对象
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public T GetItem(KeyT key)
        {
            T result = default(T);
            #region 总条目获取
            if (!IsLoad && m_LoadAllItems != null)
            {
                var allItems = m_LoadAllItems(key);
                foreach (var item in allItems)
                {
                    this[item.Key] = item.Value;
                }
                IsLoad = true;
            }
            #endregion
            #region 生成key值
            string useKey = null;
            if (m_CreateKey == null)
            {
                useKey = key.ToString();
            }
            else
            {
                useKey = m_CreateKey(key);
            }
            #endregion

            #region 获取值
            if (this.TryGetValue(useKey, out result))
            {
                return result;
            }
            if(m_LoadMissItems==null)
            {
                return result;
            }
            #region 加载丢失值重新获取
            var missItems = m_LoadMissItems(key);
            foreach (var item in missItems)
            {
                this[item.Key] = item.Value;
            }
            if (missItems.TryGetValue(useKey, out result))
            {
                return result;
            } 
            #endregion
            #endregion
            return result;
        }

        /// <summary>
        /// 根据原始的字符串key值获取对象
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public T GetItemByOriginKey(string key)
        {
            if (this.TryGetValue(key, out T result))
            {
                return result;
            }
            return result;
        }
    }
}
