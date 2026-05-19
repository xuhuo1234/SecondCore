using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    /// <summary>
    /// 多值字典
    /// </summary>
    public class MultiDictionary<KEY,VALUE>:Dictionary<KEY,List<VALUE>>
    {
        /// <summary>
        /// 获取指定键值的Values（如果键值不存在，返回Null）
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public List<VALUE> Get(KEY key)
        {
            TryGetValue(key, out List<VALUE> values);
            return values;
        }
        /// <summary>
        /// 获取或者创建指定键值的集合
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public List<VALUE> GetOrCreate(KEY key)
        {
            TryGetValue(key, out List<VALUE> values);
            if(values==null)
            {
                values = new List<VALUE>();
                this[key] = values;
            }
            return values;
        }

        /// <summary>
        /// 覆盖修改指定键值的集合
        /// </summary>
        /// <param name="key"></param>
        /// <param name="values"></param>
        public void Put(KEY key,List<VALUE> values)
        {
            this[key] = values;
        }
        /// <summary>
        /// 给指定key值追加值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void AppendValue(KEY key, VALUE value)
        {
            var list = GetOrCreate(key);
            list.Add(value);
        }
        /// <summary>
        /// 给给定key值追加值集合
        /// </summary>
        /// <param name="key"></param>
        /// <param name="values"></param>
        public void AppendValues(KEY key, IEnumerable<VALUE> values)
        {
            var list = GetOrCreate(key);
            list.AddRange(values);
        }
        /// <summary>
        /// 指定键 是否含有值
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool ContainValue(KEY key)
        {
            var value = Get(key);
            return value != null && value.Count > 0;
        }
    }
}
