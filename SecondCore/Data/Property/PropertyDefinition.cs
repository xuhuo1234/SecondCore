using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    /// <summary>
    /// 属性定义
    /// </summary>
    public class PropertyDefinition
    {
        /// <summary>
        /// Id
        /// </summary>
        public virtual string Id { get; set; }
        /// <summary>
        /// 定义名称
        /// </summary>
        public virtual string Name { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public virtual string Description { get; set; }

        /// <summary>
        /// 值类型
        /// </summary>
        public virtual Type ValueType { get; set; }

        /// <summary>
        /// 扩展对象
        /// </summary>
        public virtual object ExtendObject { get; set; }

        /// <summary>
        /// 获取扩展对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T GetExtendObject<T>()
        {
            return (T)ExtendObject;
        }
        /// <summary>
        /// 设置扩展对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="extendObject"></param>
        public void SetExtendObject<T>(T extendObject)
        {
            ExtendObject= extendObject;
        }
    }
   
}
