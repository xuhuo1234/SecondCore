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
    /// 变化数据属性
    /// </summary>
    public class ChangeDataProperty
    {
        public object Value { get; set; }
    }
    /// <summary>
    /// 变化数据捕获器
    /// </summary>
    public class ChangeDataCapturer
    {
        /*
         * 1、如果需要记录修改过程值，请修改ChangeDataProperty逻辑
         * 2、
         */
        private ICaptureCondition m_Condtion;
        private ICaptureValueComparer m_EqualityComparer;
        public ChangeDataCapturer(ICaptureCondition condition, ICaptureValueComparer comparer)
        {
            m_Condtion = condition;
            m_EqualityComparer = comparer;
        }
        /// <summary>
        /// 使用捕获功能
        /// </summary>
        public bool UseCapture { get; set; }
        #region 变化数据收集信息
        private readonly Dictionary<string, ChangeDataProperty> m_DicProperties = new Dictionary<string, ChangeDataProperty>();
        public bool HasChanged()
        {
            return m_DicProperties.Count!=0;
        }

        public bool HasChanged(string property)
        {
            return m_DicProperties.ContainsKey(property);
        }

        public bool HasChanged(string property,object nowValue, ICaptureValueComparer comparer)
        {
            var cdp = GetChangeDataProperty(property);
            return cdp != null&& !comparer.IsEquals(cdp.Value,nowValue);
        }
        public bool HasChanged(string property, object nowValue)
        {
            return HasChanged(property, nowValue, m_EqualityComparer);
        }
        public ChangeDataProperty GetChangeDataProperty(string property)
        {
            m_DicProperties.TryGetValue(property, out ChangeDataProperty cdp);
            return cdp;
        }
        /// <summary>
        /// 初始化捕获器
        /// </summary>
        public void Reset()
        {
            m_DicProperties.Clear();
        }
        /// <summary>
        /// 移除捕获属性
        /// </summary>
        /// <param name="property"></param>
        /// <returns></returns>
        public bool RemoveCaptureProperty(string property)
        {
            return m_DicProperties.Remove(property);
        }
        /// <summary>
        /// 捕获对象属性节点
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="property"></param>
        /// <param name="curValue"></param>
        /// <param name="newValue"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Capture(object sender, string property, object curValue,object newValue, ICaptureValueComparer comparer)
        {
            if (!UseCapture)
                return false;

            if (m_Condtion.CanCapture(sender, property))
            {
                var cdp = GetChangeDataProperty(property);
                if (cdp==null&& !comparer.IsEquals(curValue, newValue))
                {
                    cdp = new ChangeDataProperty();
                    m_DicProperties[property] = cdp;
                    cdp.Value = curValue;
                    return true;
                }
                else if(cdp!=null&& comparer.IsEquals(cdp.Value, newValue))
                {
                    RemoveCaptureProperty(property);
                    return true;
                }
            }
            return false;
        }
        /// <summary>
        /// 捕获对象属性节点
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="property"></param>
        /// <param name="curValue"></param>
        /// <param name="newValue"></param>
        /// <returns></returns>
        public bool Capture(object sender, string property, object curValue, object newValue)
        {
            return Capture(sender, property, curValue, newValue, m_EqualityComparer);
        }
        #endregion
    }

    #region 捕获条件
    public interface ICaptureCondition
    {
        bool CanCapture(object sender, string property);
    }
    /// <summary>
    /// 集合捕获条件
    /// </summary>
    public class CollectionCaptureCondition : ICaptureCondition
    {
        private bool m_Include;
        private HashSet<string> m_Properties;
        public CollectionCaptureCondition(bool include, List<string> properties)
        {
            m_Include = include;
            m_Properties = new HashSet<string>(properties ?? throw new ArgumentNullException(nameof(properties)));
        }
        /// <summary>
        /// 捕获任意控制属性
        /// </summary>
        public CollectionCaptureCondition():this(false,new List<string>())
        { }
        public bool CanCapture(object sender, string property)
        {
            if (m_Include)
            {
                return m_Properties.Contains(property);
            }
            else
            {
                return !m_Properties.Contains(property);
            }
        }
    }

    /// <summary>
    /// 表达式捕获条件
    /// </summary>
    public class LambdaCaptureCondition : ICaptureCondition
    {
        private Func<object, string, bool> m_CaptureCondition;
        public LambdaCaptureCondition(Func<object, string, bool> captureCondition)
        {
            m_CaptureCondition = captureCondition ?? throw new ArgumentNullException(nameof(captureCondition));
        }
        public bool CanCapture(object sender, string property)
        {
            return m_CaptureCondition?.Invoke(sender, property) ?? false;
        }
    } 
    #endregion

    #region 对象变化数据捕获器获取模块
    public interface IChangeDataCapturerHost
    {
        ChangeDataCapturer GetChangeDataCapturer();
    }
    /// <summary>
    /// 数据变换捕获工具
    /// </summary>
    public class ChangeDataCapturerUtils
    {
        public static ChangeDataCapturer GetCapturer(object obj)
        {
            if (obj is IChangeDataCapturerHost host)
                return host.GetChangeDataCapturer();
            return GetRefCapturer(obj);
        }

        #region 类型方法缓存
        private static readonly Dictionary<Type, FuncCapturerItem> m_CacheDic = new Dictionary<Type, FuncCapturerItem>();
        private class FuncCapturerItem
        {
            private Func<object,ChangeDataCapturer> m_Capturer;
            public FuncCapturerItem(Func<object, ChangeDataCapturer> func)
            {
                m_Capturer = func;
            }
            public ChangeDataCapturer GetChangeDataCapturer(object sender)
            {
                return m_Capturer.Invoke(sender);
            }
        }
        private static ChangeDataCapturer GetRefCapturer(object obj)
        {
            if (obj == null)
                return null;
            var type = obj.GetType();
            var flag = m_CacheDic.TryGetValue(type, out FuncCapturerItem result);
            if(!flag)
            {
                var useMethod = GetRefCapturerMethod(type);
                if (useMethod != null)
                {
                    //不能通过泛型直接转
                    var source = Expression.Parameter(typeof(Object), "p");
                    var body_objToType = Expression.Convert(source, type);
                    MethodCallExpression realMethod = Expression.Call(body_objToType, useMethod);
                    var useValue = Expression.Convert(realMethod, typeof(ChangeDataCapturer));
                    var func = Expression.Lambda<Func<object,ChangeDataCapturer>>(useValue, source).Compile();
                    m_CacheDic[type] = result=new FuncCapturerItem(func);
                }
                else
                {
                    m_CacheDic[type] = null;
                }
  
            }
            return result?.GetChangeDataCapturer(obj);
        }
       private static MethodInfo GetRefCapturerMethod(Type type)
        {
            MethodInfo useMethod = null;
            var methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
            foreach (var method in methods)
            {
                if (method.Name == "GetChangeDataCapturer" && method.ReturnType == typeof(ChangeDataCapturer) && method.GetParameters().Length == 0)
                {
                    useMethod = method;
                    break;
                }
            }
            return useMethod;
        }
        #endregion
    }
    #endregion

    public interface ICaptureValueComparer
    {
        bool IsEquals(object x, object y);
    }
    public class CaptureValueComparerUtils
    {
        public static  bool IsNotNullEquals(object x, object y)
        {
            if (x.GetType().IsValueType)
            {
                return x.Equals(y);
            }
            else
            {
                return x == y;
            }
        }
        /// <summary>
        /// 尝试比较含空对象
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="isCompleted">是否完成比较</param>
        /// <returns></returns>
        public static bool TryNullEquals(object x, object y,out bool isCompleted)
        {
            isCompleted = true;
            if (x == null && y == null)
                return true;
            if (x == null || y == null)
                return false;
            return isCompleted = false;
        }
    }
    public class CaptureValueComparer : ICaptureValueComparer
    {
        private readonly Dictionary<Type, ICaptureValueComparer> m_UseComparers = new Dictionary<Type, ICaptureValueComparer>();
        public CaptureValueComparer(Dictionary<Type, ICaptureValueComparer> initComparers)
        {
            if (initComparers == null)
                throw new ArgumentNullException(nameof(initComparers));
            foreach (var comparer in initComparers)
            {
                m_UseComparers[comparer.Key] = comparer.Value;
            }
        }
        public CaptureValueComparer()
        {
        }
        public void AddComparer(Type type, ICaptureValueComparer valueComparer)
        {
            m_UseComparers[type] = valueComparer;
        }
        public bool IsEquals(object x, object y)
        {
            var result = CaptureValueComparerUtils.TryNullEquals(x, y, out bool completed);
            if (completed)
                return result;
            var useType = x.GetType();
            m_UseComparers.TryGetValue(useType, out ICaptureValueComparer comparer);
            if (comparer != null)
                return comparer.IsEquals(x, y);
            return CaptureValueComparerUtils.IsNotNullEquals(x,y);
        }

    }


    #region 单值监控数据变化模块
    /// <summary>
    /// 单值变化数据捕获器
    /// </summary>
    public class SingleChangeDataCapturer
    {
        private ICaptureValueComparer m_EqualityComparer;
        public SingleChangeDataCapturer(ICaptureValueComparer comparer)
        {
            m_EqualityComparer = comparer;
        }
        public SingleChangeDataCapturer():this(new CaptureValueComparer())
        {
        }
        /// <summary>
        /// 使用捕获功能
        /// </summary>
        public bool UseCapture { get; set; }
        private ChangeDataProperty m_ChangedProperty;
        #region 变化数据收集信息
        public bool HasChanged()
        {
            return m_ChangedProperty != null;
        }
        public bool HasChanged(object nowValue, ICaptureValueComparer comparer)
        {
            if (comparer == null)
                return false;
            var cdp = m_ChangedProperty;
            return cdp != null && !comparer.IsEquals(cdp.Value, nowValue);
        }
        public bool HasChanged(object nowValue)
        {
            return HasChanged(nowValue, m_EqualityComparer);
        }
        /// <summary>
        /// 初始化捕获器
        /// </summary>
        public void Reset()
        {
            m_ChangedProperty = null;
        }
        /// <summary>
        /// 捕获对象属性节点
        /// </summary>
        /// <param name="curValue"></param>
        /// <param name="newValue"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Capture(object curValue, object newValue, ICaptureValueComparer comparer)
        {
            if (!UseCapture|| comparer==null)
                return false;
            var cdp = m_ChangedProperty;
            if (cdp == null && !comparer.IsEquals(curValue, newValue))
            {
                m_ChangedProperty=cdp = new ChangeDataProperty();
                cdp.Value = curValue;
                return true;
            }
            else if (cdp != null && comparer.IsEquals(cdp.Value, newValue))
            {
                Reset();
                return true;
            }

            return false;
        }
        /// <summary>
        /// 捕获对象属性节点
        /// </summary>
        /// <param name="curValue"></param>
        /// <param name="newValue"></param>
        /// <returns></returns>
        public bool Capture(object curValue, object newValue)
        {
            return Capture(curValue, newValue, m_EqualityComparer);
        }
        #endregion
    }
    #endregion
}
