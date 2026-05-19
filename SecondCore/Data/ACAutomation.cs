using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    /*
    * AC自动机相关算法实现部分
    */
    public class ACAutomation
    {
        //根节点不存储字符
        private MatchNode m_Root = new MatchNode();
        public ACAutomation(List<string> patterns)
        {
            Init(patterns);
        }
        /// <summary>
        /// 初始化自动机
        /// </summary>
        /// <param name="patterns"></param>
        private void Init(List<string> patterns)
        {
            if (patterns == null)
                return;
            foreach (var pattern in patterns)
            {
                if (string.IsNullOrWhiteSpace(pattern))
                    continue;
                var useNode = m_Root;
                for (int i = 0; i < pattern.Length; i++)
                {
                    var current = pattern[i];
                    var nextNode = useNode.GetNextNode(current);
                    if (nextNode == null)
                    {
                        nextNode = new MatchNode() { Current = current };
                        useNode.Children[current] = (nextNode);
                    }

                    useNode = nextNode;
                    if (i == pattern.Length - 1)
                    {
                        useNode.IsFinal = true;
                    }
                }
            }

            BuildAcFail();
        }
        /// <summary>
        /// 构建失配索引
        /// </summary>
        private void BuildAcFail()
        {
            var inputRoot = m_Root;
            inputRoot.Fail = inputRoot;
            Queue<MatchNode> nodesQueue = new Queue<MatchNode>();
            nodesQueue.Enqueue(inputRoot);
            while (nodesQueue.Count != 0)
            {
                var current = nodesQueue.Dequeue();
                if (current.Current == null)
                {
                    //根节点初始化
                    foreach (var child in current.Children)
                    {
                        child.Value.Fail = current;
                        nodesQueue.Enqueue(child.Value);
                    }
                }
                else
                {
                    foreach (var child in current.Children)
                    {
                        var fail = current.Fail;
                        while (fail != null)
                        {
                            //获取失配节点的信息
                            var nextNode = fail.GetNextNode(child.Key);
                            if (nextNode != null)
                            {
                                child.Value.Fail = nextNode;
                                break;
                            }
                            else
                            {
                                //如果没有找到匹配项，则设置成匹配项，不再递归
                                if (fail.Current == null)
                                {
                                    child.Value.Fail = fail;
                                    break;
                                }
                                //递归查找
                                fail = fail.Fail;
                            }

                        }
                        nodesQueue.Enqueue(child.Value);
                    }
                }
            }
        }
        /// <summary>
        /// 判断是否匹配任一一个模式串
        /// </summary>
        /// <param name="inputMatch"></param>
        /// <returns></returns>
        public bool HasMatch(string inputMatch)
        {
            //inputMatch为空时，表示没有匹配
            if (inputMatch == null)
                return false;
            var current = m_Root;
            for (int i = 0; i < inputMatch.Length; i++)
            {
                var currentChar = inputMatch[i];
                var useNode = current.GetNextNode(currentChar);
                if (useNode != null)
                {
                    if (useNode.IsFinal)
                        return true;
                    current = useNode;
                }
                else
                {
                    do
                    {
                        if (current.Current == null)
                            break;
                        current = current.Fail;
                        useNode = current.GetNextNode(currentChar);
                    } while (useNode == null);
                    if (useNode != null)
                    {
                        current = useNode;
                    }
                }
            }
            return false;
        }
    }
    /// <summary>
    /// 匹配节点信息
    /// </summary>
    public class MatchNode
    {
        /// <summary>
        /// 当前状态节点信息
        /// </summary>
        public char? Current { get; set; }
        /// <summary>
        /// 关联子对象信息
        /// </summary>
        public Dictionary<char, MatchNode> Children { get; private set; } = new Dictionary<char, MatchNode>();
        /// <summary>
        /// 失配节点信息
        /// </summary>
        public MatchNode Fail { get; internal set; }

        /// <summary>
        /// 是否是中态节点信息
        /// </summary>
        public bool IsFinal { get; internal set; }
        #region 公开方法
        /// <summary>
        /// 获取下一个节点信息
        /// </summary>
        /// <param name="inputChar"></param>
        /// <returns></returns>
        public MatchNode GetNextNode(char inputChar)
        {
            Children.TryGetValue(inputChar, out MatchNode node);
            return node;
        }
        /// <summary>
        /// 是否包含下一个节点信息
        /// </summary>
        /// <param name="inputChar"></param>
        /// <returns></returns>
        public bool ContainNextState(char inputChar)
        {
            return Children.ContainsKey(inputChar);
        }
        #endregion

    }
}
