///////////////////////////////////////////////////////////////////////////////   
//文件名称: MatchTree.cs
//文件描述: 匹配树
//创 建 者: xls
//版 本 号：1.0.0.0
////////////////////////////////////////////////////////////////////////////////
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    /// <summary>
    /// 匹配树
    /// </summary>
    public class MatchTree<T>
    {
        public MatchTree(List<List<T>> matches)
        {
            Root = CreateMatchNode(matches);
        }
        public MatchTree()
        {
            Root = new MatchTreeNode<T>();
        }
        public MatchTreeNode<T> Root { get; private set; }

        public void AddMatch(List<T> match)
        {
            AddMatchNode(Root, match);
        }
        #region 匹配相关
        /// <summary>
        /// 配置给定键值（按最短路径匹配，如果输入值的前缀，是某个匹配项，也判定为匹配成功）
        /// </summary>
        /// <param name="keys"></param>
        /// <returns></returns>
        public bool IsMatch(List<T> keys)
        {
            if (keys.Count == 0)
                return false;
            return IsMatch(keys, 0, Root);
        }

        private static bool IsMatch(List<T> keys, int index, MatchTreeNode<T> node)
        {
            if (keys.Count == index)
            {
                //如果走到这一步，必然是前缀全部匹配。放在下面结束也可以
                return node.IsMatch;
            }
            if (node.TryMatch(keys[index], out MatchTreeNode<T> childNode))
            {
                if (childNode.IsMatch)
                {
                    return true;
                }
                return IsMatch(keys, index + 1, childNode);
            }
            return false;
        }
        #endregion


        #region 前缀是否存在
        /// <summary>
        /// 前缀是否存在
        /// </summary>
        /// <param name="keys"></param>
        /// <returns></returns>
        public bool ExistPrefix(List<T> keys)
        {
            if (keys.Count == 0)
                return false;
            return ExistPrefix(keys, 0, Root);
        }
        private static bool ExistPrefix(List<T> keys, int index, MatchTreeNode<T> node)
        {
            if (keys.Count == index)
            {
                //如果走到这一步，必然是前缀全部匹配。放在下面结束也可以
                return true;
            }
            if (node.TryMatch(keys[index], out MatchTreeNode<T> childNode))
            {
                return ExistPrefix(keys, index + 1, childNode);
            }
            return false;
        }
        #endregion
        /// <summary>
        /// 根据匹配源创建匹配字典
        /// </summary>
        /// <param name="matches"></param>
        /// <returns></returns>
        public static MatchTreeNode<T> CreateMatchNode(List<List<T>> matches)
        {
            MatchTreeNode<T> node = new MatchTreeNode<T>();
            foreach (var match in matches)
            {
                AddMatchNode(node, match);
            }
            return node;
        }

        /// <summary>
        /// 增加新匹配节点
        /// </summary>
        /// <param name="root"></param>
        /// <param name="match"></param>
        public static void AddMatchNode(MatchTreeNode<T> root, List<T> match)
        {
            var useNode = root;
            for (int i = 0; i < match.Count; i++)
            {
                var item = match[i];
                if (useNode.TryMatch(item, out MatchTreeNode<T> childNode))
                {
                    useNode = childNode;
                }
                else
                {
                    var newNode = new MatchTreeNode<T>();
                    useNode.Children[item] = newNode;
                    useNode = newNode;
                }
                if (i == match.Count - 1)
                {
                    useNode.IsMatch = true;
                }
            }
        }
    }

    /// <summary>
    /// 匹配树节点
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class MatchTreeNode<T>
    {
        public MatchTreeNode()
        {
            Children = new Dictionary<T, MatchTreeNode<T>>();
        }
        /// <summary>
        /// 子节点
        /// </summary>
        public Dictionary<T, MatchTreeNode<T>> Children { get; private set; }

        /// <summary>
        /// 是否匹配
        /// </summary>
        public bool IsMatch { get; set; }
        /// <summary>
        /// 判断key值是否有匹配项
        /// </summary>
        /// <param name="key"></param>
        /// <param name="chidNode"></param>
        /// <returns></returns>
        public bool TryMatch(T key, out MatchTreeNode<T> chidNode)
        {
            return Children.TryGetValue(key, out chidNode);
        }
    }

}
