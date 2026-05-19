using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    /// <summary>
    /// 关联对象一对一
    /// </summary>
    /// <typeparam name="B"></typeparam>
    /// <typeparam name="D"></typeparam>
    public class Relation<B,D>
    {
        public Relation()
        { }
        public Relation(B basic, B reference)
        {
            Base = basic;
            Reference = reference;
        }
       
        public string Id { get; set; }
        /// <summary>
        /// 基础对象
        /// </summary>
        public B Base { get;  set; }
        /// <summary>
        /// 关联对象
        /// </summary>
        public B Reference { get;  set; }

        /// <summary>
        /// 具体关联数据
        /// </summary>
        public D LinkData { get; set; }

        /// <summary>
        /// 附加信息
        /// </summary>
        public object Tag { get; set; }

        /// <summary>
        /// 获取另一项
        /// </summary>
        /// <param name="input"></param>
        /// <param name="equal"></param>
        /// <returns></returns>
        public B GetAnother(B input, Func<B,B,bool> equal)
        {
            if(!equal(Base,input))
            {
                return Base;
            }
            if (!equal(Reference, input))
            {
                return Reference;
            }
            return default(B);
        }
    }
}
