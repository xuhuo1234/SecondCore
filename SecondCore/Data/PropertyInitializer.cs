using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    #region 说明
    /*
     * 1、使属性初始化方法，只关心具体的初始化逻辑。不用控制缓存等信息
     */
    #endregion
    /// <summary>
    /// 缓存属性集合.可以初始化传入对象的某个属性值;推荐命名xxInitializer
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class PropertyInitializer<I>
    {
        public PropertyInitializer(Action<I> action, I inputValue)
        {
            m_ValueFactory = action ?? throw new ArgumentNullException(nameof(action));
            m_Input = inputValue;
        }
        private I m_Input;
        private Action<I> m_ValueFactory;
        /// <summary>
        /// 初始化完成（可修改，意味着可以重新计算）
        /// </summary>
        public bool InitedValue { get; set; } = false;
        /// <summary>
        /// 初始化信息
        /// </summary>
        public void Init()
        {
            try
            {
                if (!InitedValue)
                {
                    //避免代码逻辑中出现循环调用.理论上，valueFactory中，对缓存属性，只应该存在赋值操作，不应该存在取值操作。
                    InitedValue = true;
                    m_ValueFactory.Invoke(m_Input);
                } 
            }
            finally
            {
                InitedValue = true;
            }
        }
    }
}
