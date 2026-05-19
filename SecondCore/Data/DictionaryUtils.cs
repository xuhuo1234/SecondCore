using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    public static class DictionaryUtils
    {
        /// <summary>
        /// 根据键值获取值
        /// </summary>
        /// <typeparam name="K"></typeparam>
        /// <typeparam name="V"></typeparam>
        /// <param name="dic"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static  V GetValue<K,V>(this IDictionary<K,V> dic,K key)
        {
            if (dic == null)
                return default(V);
            dic.TryGetValue(key, out V value);
            return value;
        }
    }
}
