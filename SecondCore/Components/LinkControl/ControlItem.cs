using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SecondCore.Data;

namespace SecondCore.Components
{
    #region 说明
    /*
     * 理论上，对象控制的元素，不会反过来控制自身数据，这样就造成了循环
     * 难点：方法数据如何流转。有框架是为了开发规范
     * 
     * 设计：
     * 问题1：无论是controlBy中的action,还是Control中的action都是针对的 controlId 的action。
     * 所以这个id是一个传入函数，至少还要有一个其他的参数
     * 问题2：将Action变成一个类，就成了命令模式里面的Invoker。到后期，可以通过简单的配置文件直接生成操控对象
     * 
     * 问题3：建立关系图谱，抽象调用关系
     * 通过广度遍历，找到操作对象
     */
    #endregion
    public interface IControlAction<T>
    {
        void Execute(string id, string controlId,T context);
    }
    /// <summary>
    /// 控制动作信息类
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ControlAction<T> : IControlAction<T>
    {
        #region 构造函数
        public ControlAction()
        { }
        /// <summary>
        /// 初始化控制动作，控制对象id,被控制对象id
        /// </summary>
        /// <param name="action"></param>
        public ControlAction(Action<string, string, T> action)
        {
            CoreAction = action;
        } 
        #endregion
        /// <summary>
        /// 执行控制逻辑
        /// </summary>
        /// <param name="id">控制源Id</param>
        /// <param name="controlId">控制目标Id</param>
        /// <param name="context"></param>
        public void Execute(string id, string controlId, T context)
        {
            CoreAction?.Invoke(id, controlId, context);
        }
        public Action<string, string, T> CoreAction { get; set; }
    }
    #region 逆向关系管理
    /// <summary>
    /// 控制动作边集信息（方便逻辑代码调用）
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ControlActionEdges<T>
    {
        private List<ActionEdge<T>> m_ActionEdges;
        #region 构造函数
        public ControlActionEdges(List<ActionEdge<T>> actionEdges)
        {
            m_ActionEdges = actionEdges;
        }
        #endregion
        public void Execute(string id, T context)
        {
            if (m_ActionEdges == null)
                return;
            foreach (var actionEdge in m_ActionEdges)
            {
                var controledByItem = actionEdge.ControledByItem;
                if (controledByItem == null || controledByItem.Id != id)
                    continue;
                var controlItem = actionEdge.ControlItem;
                if (controlItem == null)
                    continue;
                if (controledByItem.Action != null)
                {
                    controledByItem.Action.Execute(id, controlItem.Id, context);
                    continue;
                }
                //如果当前执行为null,且允许回退，则回退到基础设置
                if (controledByItem.FallbackExecuteDefault)
                {
                    controlItem.DefaultAction?.Execute(id, controlItem.Id, context);
                }
            }
        }
    }
    /// <summary>
    /// 控制管理器
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ControlManager<T>
    {
        #region 控制器管理：
        /*
         * 控制器可以根据控制项的设计，生成方法执行对象
         */
        #endregion
        public ControlManager(IEnumerable<ControlItem<T>> controlItems)
        {
            ControlItems = new ReadOnlyCollection<ControlItem<T>>(controlItems.ToList());
            BuildControlGraph();
        }
        /// <summary>
        /// 关联受控对象
        /// </summary>
        public ReadOnlyCollection<ControlItem<T>> ControlItems { get; private set; }

        /// <summary>
        /// 执行关联事件
        /// </summary>
        /// <param name="id"></param>
        /// <param name="context"></param>
        public void Execute(string id, T context)
        {
            ControlActionEdges<T> edges = GetRefAction(id);
            edges?.Execute(id, context);
        }
        /// <summary>
        /// 关联事件
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private ControlActionEdges<T> GetRefAction(string id)
        {
            //广度遍历构建对象联动信息
            #region 在缓存中查找action
            if (m_Action.TryGetValue(id, out ControlActionEdges<T> refAction))
            {
                return refAction;
            }
            #endregion
            #region 缓存没有时，进行创建
            var useEdges = GetRefActionEdges(id);
            ControlActionEdges<T> action = null;
            if (useEdges.Count != 0)
            {
                action = new ControlActionEdges<T>(useEdges);
            }
            m_Action[id] = action;
            #endregion
            return action;
        }
        /// <summary>
        /// 获取自身影响的id信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public List<string> GetOutIds(string id)
        {
            List<string> ids = new List<string>();
            Queue<string> startEqueue = new Queue<string>();
            startEqueue.Enqueue(id);
            while (startEqueue.Count != 0)
            {
                var useId = startEqueue.Dequeue();
                var nexts = m_DicNext.GetValue(useId) ?? new List<string>();
                foreach (var next in nexts)
                {
                    startEqueue.Enqueue(next);
                    ids.Add(next);
                }
            }
            return ids.Distinct().ToList();
        }
        /// <summary>
        /// 获取影响自身的id集合
        /// </summary>
        /// <param name="id"></param>
        /// <returns>父节点信息</returns>
        public List<string> GetInIds(string id)
        {
            List<string> ids = new List<string>();
            Queue<string> startEqueue = new Queue<string>();
            startEqueue.Enqueue(id);
            while (startEqueue.Count != 0)
            {
                var useId = startEqueue.Dequeue();
                var nexts = m_DicPre.GetValue(useId) ?? new List<string>();
                foreach (var next in nexts)
                {
                    startEqueue.Enqueue(next);
                    ids.Add(next);
                }
            }
            return ids.Distinct().ToList();
        }
        #region 建立关系图谱
        Dictionary<string, ControlActionEdges<T>> m_Action = new Dictionary<string, ControlActionEdges<T>>();
        private Dictionary<string, ActionEdge<T>> m_Edges = new Dictionary<string, ActionEdge<T>>();
        private MultiDictionary<string, string> m_DicNext = new MultiDictionary<string, string>();
        private MultiDictionary<string, string> m_DicPre = new MultiDictionary<string, string>();
        /// <summary>
        /// 创建图关系
        /// </summary>
        private void BuildControlGraph()
        {
            HashSet<string> hasIds = new HashSet<string>();
            foreach (var controlItem in ControlItems)
            {
                var controledByItems = controlItem.GetControledByItems();
                foreach (var controledByItem in controledByItems)
                {
                    ActionEdge<T> edge = new ActionEdge<T>(controledByItem.Id, controlItem.Id, controlItem);
                    if (hasIds.Contains(edge.Id))
                        continue;
                    m_Edges[edge.Id] = edge;
                    m_DicNext.AppendValue(controledByItem.Id, controlItem.Id);
                    m_DicPre.AppendValue(controlItem.Id, controledByItem.Id);
                }
            }
        }

        private List<ActionEdge<T>> GetRefActionEdges(string id)
        {
            List<ActionEdge<T>> useEdges = new List<ActionEdge<T>>();
            Queue<string> startEqueue = new Queue<string>();
            startEqueue.Enqueue(id);

            while (startEqueue.Count != 0)
            {
                var useId = startEqueue.Dequeue();
                var nexts = m_DicNext.GetValue(useId) ?? new List<string>();
                foreach (var next in nexts)
                {
                    string tempId = ActionEdge<T>.CreateId(useId, next);
                    m_Edges.TryGetValue(tempId, out ActionEdge<T> actionEdge);
                    if (actionEdge != null)
                    {
                        useEdges.Add(actionEdge);
                    }
                    startEqueue.Enqueue(next);
                }
            }
            return useEdges;
        }
        #endregion

        #region 起控制作用的Id
        /// <summary>
        /// 获取所有起控制作用的Id
        /// </summary>
        /// <returns></returns>
        public IEnumerable<string> GetAllControlIds()
        {
            return m_DicNext.Keys.OfType<string>();
        }
        /// <summary>
        /// 是否是起控制作用的id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool IsControlId(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return false;
            return m_DicNext.ContainsKey(id);
        }
        #endregion
    }
    /// <summary>
    /// 动作边
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ActionEdge<T>
    {
        public ActionEdge(string start, string end, ControlItem<T> endItem)
        {
            Start = start;
            End = end;
            Id = CreateId(start, end);
            ControlItem = endItem;
            ControledByItem = endItem.GetControledByItem(start);
        }
        public static string CreateId(string start, string end)
        {
            return start + "_" + end;
        }
        public string Start { get; private set; }
        public string End { get; private set; }
        /// <summary>
        /// 动作Id
        /// </summary>
        public string Id { get; private set; }
        /// <summary>
        /// 动作关联信息
        /// </summary>
        public ControlItem<T> ControlItem { get; private set; }
        /// <summary>
        /// 动作控制
        /// </summary>
        public ControledByItem<T> ControledByItem { get; private set; }
    }
    /// <summary>
    /// 控制项
    /// </summary>
    public class ControlItem<T>
    {
        public ControlItem(string id)
        {
            Id = id;
        }
        /// <summary>
        /// 控制Id
        /// </summary>
        public string Id { get; set; }

        #region 控制项关联信息
        private Dictionary<string, ControledByItem<T>> m_ControledByItems = new Dictionary<string, ControledByItem<T>>();

        public bool Put(ControledByItem<T> item)
        {
            if (Id == item.Id)
                return false;
            m_ControledByItems[item.Id] = item;
            return true;
        }
        public ControledByItem<T> GetControledByItem(string id)
        {
            m_ControledByItems.TryGetValue(id, out ControledByItem<T> item);
            return item;
        }
        public List<ControledByItem<T>> GetControledByItems()
        {
            return m_ControledByItems.Values.ToList();
        }
        #endregion
        /// <summary>
        /// 默认命令
        /// </summary>
        public IControlAction<T> DefaultAction { get; set; }
    }

    /// <summary>
    /// 被指定的条目控制
    /// </summary>
    public class ControledByItem<T>
    {
        public ControledByItem(string id)
        {
            Id = id;
        }
        /// <summary>
        /// 控制发出id
        /// </summary>
        public string Id { get; set; }

        //数据发生变化时候，进行什么操作
        public IControlAction<T> Action { get; set; }
        /// <summary>
        /// action为null时，是否回退执行默认配置;默认为true
        /// </summary>
        public bool FallbackExecuteDefault { get; set; } = true;
    }
    #endregion

    #region 正向关系控制类

    public class ControllingManager<T>
    {
        public ControllingManager(IEnumerable<ControllingItem<T>> controlItems)
        {
            ControlItems = new ReadOnlyCollection<ControllingItem<T>>(controlItems.ToList());
            BuildControlGraph();
        }
        /// <summary>
        /// 关联受控对象
        /// </summary>
        public ReadOnlyCollection<ControllingItem<T>> ControlItems { get; private set; }
        private MultiDictionary<string, ControllingItem<T>> m_DicControlItems = new MultiDictionary<string, ControllingItem<T>>();
        private void BuildControlGraph()
        {
            foreach (var controlItem in ControlItems)
            {
                m_DicControlItems.AppendValue(controlItem.Id, controlItem);
            }
        }
        /// <summary>
        /// 执行关联事件
        /// </summary>
        /// <param name="id"></param>
        /// <param name="context"></param>
        public void Execute(string id, T context)
        {
            var controllingItems = m_DicControlItems.Get(id) ?? new List<ControllingItem<T>>();
            foreach (var controllingItem in controllingItems)
            {
                if (controllingItem == null || controllingItem.Id != id)
                    continue;
                var controlledItems = controllingItem.GetControledItems();
                foreach (var controlledItem in controlledItems)
                {
                    if (controlledItem.Action != null)
                    {
                        controlledItem.Action.Execute(id, controlledItem.Id, context);
                        continue;
                    }
                    if (controlledItem.FallbackExecuteDefault)
                    {
                        //多个ControllingItem的默认执行是否要合并。（暂时合并处理
                        controllingItems.ForEach(c => c?.DefaultAction?.Execute(id, controlledItem.Id, context));
                    }
                }

            }
        }

        #region 节点相关信息
        /// <summary>
        /// 获取所有起控制作用的Id
        /// </summary>
        /// <returns></returns>
        public IEnumerable<string> GetAllControlIds()
        {
            return m_DicControlItems.Keys.OfType<string>();
        }
        /// <summary>
        /// 是否是起控制作用的id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool IsControlId(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return false;
            return m_DicControlItems.ContainsKey(id);
        }
        #endregion
    }

    /// <summary>
    /// 控制发出的元素
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ControllingItem<T>
    {
        public ControllingItem(string id)
        {
            Id = id;
        }
        /// <summary>
        /// 控制发出Id
        /// </summary>
        public string Id { get; set; }

        #region 控制项关联信息
        private Dictionary<string, ControlledItem<T>> m_ControledByItems = new Dictionary<string, ControlledItem<T>>();

        public bool Put(ControlledItem<T> item)
        {
            if (Id == item.Id)
                return false;
            m_ControledByItems[item.Id] = item;
            return true;
        }
        public ControlledItem<T> GetControledItem(string id)
        {
            m_ControledByItems.TryGetValue(id, out ControlledItem<T> item);
            return item;
        }
        public List<ControlledItem<T>> GetControledItems()
        {
            return m_ControledByItems.Values.ToList();
        }
        #endregion
        /// <summary>
        /// 默认命令
        /// </summary>
        public IControlAction<T> DefaultAction { get; set; }
    }
    /// <summary>
    /// 被控制的元素
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ControlledItem<T>
    {
        public ControlledItem(string id)
        {
            Id = id;
        }
        /// <summary>
        /// 被控制的id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 被触发时触发的操作
        /// </summary>
        public IControlAction<T> Action { get; set; }
        /// <summary>
        /// action为null时，是否回退执行默认配置;默认为true
        /// </summary>
        public bool FallbackExecuteDefault { get; set; } = true;
    }
    #endregion
}
