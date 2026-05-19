using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    #region 对象设计
    /* 0、属性值Value,是CacheProperty自己内部计算，还是外部计算给CacheProperty赋值？
     * A0、
     * 1、返回的Value是使用属性还是使用属性？
     * A1、
     * 2、若非自动计算，这个初始化似乎并购没有什么意义
     * A2、初始化标志的作用，是判断，再没有初始化的前提下，去做一下自动计算
     * 
     * 最主要目的是创建和使用分开
     * 
     * 缓存管理Property应该只是属性描述，而不应该带有具体值
     */
    #endregion
    public class CacheProperty1<T>
    {
        /// <summary>
        /// 初始化完成（可修改，意味着可以重新计算）
        /// </summary>
        public bool InitedValue { get; set; } = false;
        private T m_Value;
        /// <summary>
        /// 值
        /// </summary>
        public T Value
        {
            get
            {
                return m_Value;
            }
        }
        #region 获取属性
        public T GetValue(Func<T> fun)
        {
            SetValue(m_Value = fun.Invoke());
            return Value;
        }
        public T GetValue<I>(Func<I,T> fun,I input)
        {
            SetValue(m_Value = fun.Invoke(input));
            return Value;
        }
        public void SetValue(T value)
        {
            InitedValue = true;
            m_Value = value;
        }
        #endregion
    }
    /// <summary>
    /// 缓存属性,带输入值的
    /// </summary>
    /// <typeparam name="T">返回值</typeparam>
    /// <typeparam name="I">输入值</typeparam>
    public class CacheProperty<T,I>
    {
        #region 为什么是这个顺序
        //<T,I>;和下面的<T> 保持一致，如果有泛型第一个则代表返回值
        #endregion
        public CacheProperty(Func<I, T> fun, I input)
        {
            m_ValueFactory = fun ?? throw new ArgumentNullException(nameof(fun));
            m_Input = input;
        }
        private Func<I, T> m_ValueFactory;
        private I m_Input;

        /// <summary>
        /// 初始化完成
        /// </summary>
        public bool InitedValue { get; set; } = false;
        /// <summary>
        /// 关联值
        /// </summary>
        private T m_Value;
        /// <summary>
        /// 值
        /// </summary>
        public T Value
        {
            get
            {
                if (!InitedValue)
                {
                    m_Value = m_ValueFactory(m_Input);
                    InitedValue = true;
                }
                return m_Value;
            }
        }
    }
    /// <summary>
    /// 缓存属性
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class CacheProperty<T>
    {
        public CacheProperty(Func<T> fun)
        {
            m_ValueFactory = fun ?? throw new ArgumentNullException(nameof(fun));
            m_LazyFactory = CreateLayzFanctory();
        }
        private Func<T> m_ValueFactory;
        private Lazy<T> m_LazyFactory;
        private Lazy<T> CreateLayzFanctory()
        {
            return new Lazy<T>(m_ValueFactory);
        }
        /// <summary>
        /// 初始化完成（可修改，意味着可以重新计算）
        /// </summary>
        public bool InitedValue { get; set; } = false;
        /// <summary>
        /// 值
        /// </summary>
        public T Value
        {
            get
            {
                if(!InitedValue)
                {
                    m_LazyFactory= CreateLayzFanctory();
                    InitedValue = true;
                }
               return m_LazyFactory.Value;
            }
        }
    }

    
}
