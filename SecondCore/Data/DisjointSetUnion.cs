using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    /// <summary>
    /// 并查集类库
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class DisjointSetUnion<T>
    {
        private Dictionary<T, T> m_Parent = new Dictionary<T, T>();
        //表示高度
        private Dictionary<T, int> m_Rank = new Dictionary<T, int>();
        public DisjointSetUnion(List<T> ids)
        {
            for (int i = 0; i < ids.Count; i++)
            {
                m_Parent[ids[i]] = ids[i];
                m_Rank[ids[i]] = 0;
            }
        }
        /// <summary>
        /// 查询当前节点的根节点
        /// </summary>
        /// <param name="inputId"></param>
        /// <returns></returns>
        public T Find(T inputId)
        {
            if (m_Parent.TryGetValue(inputId, out T parentId))
            {
                if (parentId.Equals(inputId))
                {
                    return inputId;
                }
                else
                {
                    return m_Parent[inputId] = Find(parentId);
                }
            }
            return default(T);
        }
        /// <summary>
        /// 合并两个id信息
        /// </summary>
        /// <param name="inputId1"></param>
        /// <param name="inputId2"></param>
        public bool Merge(T inputId1, T inputId2)
        {
            var baseId = Find(inputId1);
            var refId = Find(inputId2);
            if (baseId.Equals(default(T)) || refId.Equals(default(T)))
                return false;
            if (baseId.Equals(refId))
                return false;
            var rank1 = m_Rank[baseId];
            var rank2 = m_Rank[refId];
            //在合并时，总是将具有较小秩的树根指向具有较大
            if (rank1.CompareTo(rank2) < 0)
            {
                m_Parent[baseId] = refId;
            }
            else
            {
                m_Parent[refId] = baseId;
                if (m_Rank[baseId] == m_Rank[refId])
                {
                    m_Rank[baseId] = m_Rank[baseId] + 1;
                }

            }
            return true;
        }
    }
}
