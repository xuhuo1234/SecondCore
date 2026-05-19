using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    /// <summary>
    /// 属性集合
    /// </summary>
    public class PropertySet<P,D> : IEnumerable<P>, IEnumerable where P :Property<D> where D:PropertyDefinition
    {
        /// <summary>
        /// 关联属性
        /// </summary>
        protected Dictionary<string, P> Properties { get; private set; }= new Dictionary<string, P>();
        /// <summary>
        /// 加入或修改属性
        /// </summary>
        /// <param name="property"></param>
        public virtual bool Put(P property)
        {
            if (property == null || property.Id == null)
                return false;
            Properties[property.Id] = property;
            property.OwnerSet = this;
            return true;
        }
        /// <summary>
        /// 加入或修改属性
        /// </summary>
        /// <param name="propertyId"></param>
        ///  <param name="value"></param>
        public virtual P Put(string propertyId,object value)
        {
            var property = this[propertyId];
            if(property==null)
            {
                property = Costructor(propertyId);
                property.Value = value;
                Put(property);
            }
            else
            {
                property.Value = value;
            }
            return property;
        }
        /// <summary>
        /// 获取指定code的参数，如果参数不存在返回null
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public virtual P this[string id]
        {
            get
            {
                if (Properties.TryGetValue(id, out P property))
                {
                    return property;
                }
                return null;
            }
            set
            {
                Properties[id] = value;
            }
        }
        /// <summary>
        /// 获取属性值
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public object GetValue(string id)
        {
            return this[id]?.Value;
        }
        /// <summary>
        /// 设置属性值
        /// </summary>
        /// <param name="id"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool SetValue(string id,object value)
        {
            var property = this[id];
            if (property == null)
                return false;
            property.Value = value;
            return true;
        }
        /// <summary>
        /// 移除属性
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Remove(string id)
        {
            return this.Properties.Remove(id);
        }

        /// <summary>
        /// 属性集是否包含指定属性id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool ContainId(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return false;
            return Properties.ContainsKey(id);
        }
        /// <summary>
        /// 清除数据项
        /// </summary>
        public void Clear()
        {
            Properties.Clear();
        }
        #region 实现迭代器
        IEnumerator IEnumerable.GetEnumerator()
        {
            return Properties.Values.GetEnumerator();
        }

        IEnumerator<P> IEnumerable<P>.GetEnumerator()
        {
            return Properties.Values.GetEnumerator();
        }
        #endregion


        #region 工具方法
        private static Func<string, P> m_Costructor;
        private static Func<string, P> Costructor
        {
            get
            {
                if(m_Costructor==null)
                {
                    m_Costructor = CreateCostructor<P>();
                }
                return m_Costructor;
            }
        }
        /// <summary>
        /// 包装初始化函数
        /// </summary>
        /// <typeparam name="PT"></typeparam>
        /// <returns></returns>
        private static Func<string, PT> CreateCostructor<PT>()
        {
            var useType = typeof(PT);
            var parameterType = typeof(string);
            ConstructorInfo constructor = useType.GetConstructor(new Type[] { parameterType });
            if(constructor==null)
            {
                throw new MissingMemberException("不存在输入参数为string的构造函数");
            }
            var expressions = new List<Expression>();
            var paremeters = new List<ParameterExpression>();
            ParameterExpression parmId = Expression.Parameter(typeof(string), "id"); //参数id
            paremeters.Add(parmId);
            expressions.Add(Expression.New(constructor, paremeters));
            BlockExpression block = Expression.Block(expressions);
            var lambda = Expression.Lambda<Func<string,PT>>(block, parmId);
            return lambda.Compile();
        }
        #endregion

        /// <summary>
        /// 根据定义信息初始化属性集合
        /// </summary>
        /// <param name="definitions"></param>
        public virtual void InitSet(List<D> definitions)
        {
            foreach (var definition in definitions)
            {
                var property=Put(definition.Id, null);
                property.InitDefinition(s => definition);
            }
        }
    }


   
}
