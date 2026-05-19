using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    /// <summary>
    /// 扩展属性Extend-Property
    /// </summary>
    public class EProperty
    {
        /// <summary>
        /// 构建扩展属性
        /// </summary>
        /// <param name="name"></param>
        public EProperty(string name)
        {
            Name = name;
        }
        /// <summary>
        /// 属性名称
        /// </summary>
        public string Name { get;private set; }
        /// <summary>
        /// 当前值是否有效
        /// </summary>
        public bool IsValid { get; set; }
        /// <summary>
        /// 当前值是否发生变化
        /// </summary>
        public bool IsChanged { get; private set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }
    }
    /// <summary>
    /// 扩展属性集合
    /// </summary>
    public class EProperties
    {
        private Dictionary<string, EProperty> m_SourceInformations = new Dictionary<string, EProperty>();

        public EProperty this[string propertyName]
        {
            get
            {
                m_SourceInformations.TryGetValue(propertyName, out EProperty property);
                return property;
            }
        }
        /// <summary>
        /// 修改扩展属性信息
        /// </summary>
        /// <param name="property"></param>
        public void Put(EProperty property)
        {
            m_SourceInformations[property.Name] = property;
        }
        /// <summary>
        /// 移除扩展属性
        /// </summary>
        /// <param name="propertyName"></param>
        public void Revmove(string propertyName)
        {
            m_SourceInformations.Remove(propertyName);
        }
        /// <summary>
        /// 设置对应属性值是否可用
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="isValid"></param>
        public void SetValid(string propertyName,bool isValid)
        {
            if(!m_SourceInformations.TryGetValue(propertyName, out EProperty property))
            {
                property = new EProperty(propertyName);
                Put(property);
            }
            property.IsValid = isValid;
        }
        /// <summary>
        /// 获取属性是否有效，默认为有效
        /// </summary>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        public bool GetValid(string propertyName)
        {
            if (m_SourceInformations.TryGetValue(propertyName, out EProperty property))
            {
               return property.IsValid;
            }
            return true;
        }
        /// <summary>
        /// 是否可用
        /// </summary>
        public bool IsValid
        {
            get
            {
                return !m_SourceInformations.Values.Any(i => !i.IsValid);
            }
        }
    }
    /// <summary>
    /// 可扩展属性接口
    /// </summary>
    public interface ICanExtendProperty
    {
        EProperties Properties { get;}
    }
    #region 测试
    public class TestEPropertyInfo : ICanExtendProperty
    {
        public string Name { get; set; }
        private int m_Age;
        public int Age
        {
            get
            {
                return m_Age;
            }
            set
            {
                m_Age = value;
                if (IsListenEditing)
                {
                    Properties.SetValid(nameof(TestEPropertyInfo.Name), true);
                }
            }
        }
        /// <summary>
        /// 监视编辑
        /// </summary>
        public bool IsListenEditing { get; set; }
        public EProperties Properties { get; set; } = new EProperties();

        public static void Test()
        {
            TestEPropertyInfo testInfo = new TestEPropertyInfo();
            testInfo.Properties.SetValid(nameof(TestEPropertyInfo.Name), false);
        }
    } 
    #endregion
}
