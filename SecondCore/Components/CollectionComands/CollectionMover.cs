using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Components
{
    ///// <summary>
    ///// 集合移动器
    ///// </summary>
    ///// <typeparam name="T"></typeparam>
    //public class CollectionMover<T>
    //{
    //    private Func<IList<T>> m_SouceFunc;
    //    private IList<T> m_Source;
    //    /// <summary>
    //    /// 固定数据源的形式初始化
    //    /// </summary>
    //    /// <param name="source"></param>
    //    public CollectionMover(IList<T> source)
    //    {
    //        m_Source = source;
    //    }
    //    /// <summary>
    //    /// 动态获取数据源的形式初始化
    //    /// </summary>
    //    /// <param name="sourceFunc"></param>
    //    public CollectionMover(Func<IList<T>> sourceFunc)
    //    {
    //        m_SouceFunc = sourceFunc;
    //    }
    //    /// <summary>
    //    /// 数据源
    //    /// </summary>
    //    public IList<T> Source
    //    {
    //        get
    //        {
    //            return m_Source ?? m_SouceFunc?.Invoke() ?? new List<T>();
    //        }
    //    }
    //    /// <summary>
    //    /// 移动到顶部
    //    /// </summary>
    //    /// <param name="parameter"></param>
    //    public void MoveTop(T parameter)
    //    {
    //        try
    //        {
    //            if (parameter == null)
    //                return;
    //            var index = Source.IndexOf(parameter);
    //            if (index == -1)
    //                return;
    //            Source.RemoveAt(index);
    //            Source.Insert(0, parameter);
    //        }
    //        finally
    //        {

    //            m_callBack?.Invoke(parameter);
    //        }
    //    }
    //    /// <summary>
    //    /// 判断能否移动到顶部
    //    /// </summary>
    //    /// <param name="parameter"></param>
    //    /// <returns></returns>
    //    public bool CanMoveTop(T parameter)
    //    {
    //        if (parameter == null)
    //            return false;
    //        var index = Source.IndexOf(parameter);
    //        if (index == -1)
    //            return false;
    //        return index > 0;
    //    }

    //    /// <summary>
    //    /// 移动到底部
    //    /// </summary>
    //    /// <param name="parameter"></param>
    //    public void MoveBottom(T parameter)
    //    {
    //        try
    //        {
    //            if (parameter == null)
    //                return;
    //            var index = Source.IndexOf(parameter);
    //            if (index == -1 || index == Source.Count - 1)
    //                return;
    //            Source.RemoveAt(index);
    //            Source.Add(parameter);
    //        }
    //        finally
    //        {
    //            m_callBack?.Invoke(parameter);
    //        }
    //    }
    //    /// <summary>
    //    /// 判断能否移动到底部
    //    /// </summary>
    //    /// <param name="parameter"></param>
    //    /// <returns></returns>
    //    public bool CanMoveBottom(T parameter)
    //    {
    //        if (parameter == null)
    //            return false;
    //        var index = Source.IndexOf(parameter);
    //        if (index == -1)
    //            return false;
    //        return index < Source.Count - 1;
    //    }
    //    /// <summary>
    //    /// 向上移动
    //    /// </summary>
    //    /// <param name="parameter"></param>
    //    public void MoveUp(T parameter)
    //    {
    //        try
    //        {
    //            if (parameter == null)
    //                return;
    //            var index = Source.IndexOf(parameter);
    //            if (index <= 0)
    //                return;
    //            var temp = Source[index - 1];
    //            Source[index - 1] = Source[index];
    //            Source[index] = temp;
    //        }
    //        finally
    //        {
    //            m_callBack?.Invoke(parameter);
    //        }
    //    }
    //    /// <summary>
    //    /// 判断能否向上移动
    //    /// </summary>
    //    /// <param name="parameter"></param>
    //    /// <returns></returns>
    //    public bool CanMoveUp(T parameter)
    //    {
    //        if (parameter == null)
    //            return false;
    //        var index = Source.IndexOf(parameter);
    //        if (index == -1)
    //            return false;
    //        return index > 0;
    //    }

    //    /// <summary>
    //    /// 向下移动
    //    /// </summary>
    //    /// <param name="parameter"></param>
    //    public void MoveDown(T parameter)
    //    {
    //        try
    //        {
    //            if (parameter == null)
    //                return;
    //            var index = Source.IndexOf(parameter);
    //            if (index == -1 || index == Source.Count - 1)
    //                return;
    //            var temp = Source[index];
    //            Source[index] = Source[index + 1];
    //            Source[index + 1] = temp;
    //        }
    //        finally
    //        {
    //            m_callBack?.Invoke(parameter);
    //        }
           
    //    }
    //    /// <summary>
    //    /// 判断能否向下移动
    //    /// </summary>
    //    /// <param name="parameter"></param>
    //    /// <returns></returns>
    //    public bool CanMoveDown(T parameter)
    //    {
    //        if (parameter == null)
    //            return false;
    //        var index = Source.IndexOf(parameter);
    //        if (index == -1)
    //            return false;
    //        return index < Source.Count - 1;
    //    }
    //    /// <summary>
    //    /// 更新数据源
    //    /// </summary>
    //    /// <param name="source"></param>
    //    public void UpdateSource(IList<T> source)
    //    {
    //        m_Source = source;
    //    }

    //    private Action<T> m_callBack;
    //    /// <summary>
    //    /// 设置完成操作之后的回调方法
    //    /// </summary>
    //    /// <param name="callBack"></param>
    //    public void SetCallBack(Action<T> callBack)
    //    {
    //        m_callBack = callBack;
    //    }
    //}

    /// <summary>
    /// 集合移动器
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class CollectionMover
    {
        private Func<IList> m_SouceFunc;
        private IList m_Source;
        /// <summary>
        /// 固定数据源的形式初始化
        /// </summary>
        /// <param name="source"></param>
        public CollectionMover(IList source)
        {
            m_Source = source;
        }
        /// <summary>
        /// 动态获取数据源的形式初始化
        /// </summary>
        /// <param name="sourceFunc"></param>
        public CollectionMover(Func<IList> sourceFunc)
        {
            m_SouceFunc = sourceFunc;
        }
        /// <summary>
        /// 数据源
        /// </summary>
        public IList Source
        {
            get
            {
                return m_Source ?? m_SouceFunc?.Invoke() ?? new List<object>();
            }
        }
        /// <summary>
        /// 移动到顶部
        /// </summary>
        /// <param name="parameter"></param>
        public void MoveTop(object parameter)
        {
            try
            {
                if (parameter == null)
                    return;
                var index = Source.IndexOf(parameter);
                if (index == -1)
                    return;
                Source.RemoveAt(index);
                Source.Insert(0, parameter);
            }
            finally
            {

                m_CallBack?.Invoke(parameter);
            }
        }
        /// <summary>
        /// 判断能否移动到顶部
        /// </summary>
        /// <param name="parameter"></param>
        /// <returns></returns>
        public bool CanMoveTop(object parameter)
        {
            if (parameter == null)
                return false;
            var index = Source.IndexOf(parameter);
            if (index == -1)
                return false;
            return index > 0;
        }

        /// <summary>
        /// 移动到底部
        /// </summary>
        /// <param name="parameter"></param>
        public void MoveBottom(object parameter)
        {
            try
            {
                if (parameter == null)
                    return;
                var index = Source.IndexOf(parameter);
                if (index == -1 || index == Source.Count - 1)
                    return;
                Source.RemoveAt(index);
                Source.Add(parameter);
            }
            finally
            {
                m_CallBack?.Invoke(parameter);
            }
        }
        /// <summary>
        /// 判断能否移动到底部
        /// </summary>
        /// <param name="parameter"></param>
        /// <returns></returns>
        public bool CanMoveBottom(object parameter)
        {
            if (parameter == null)
                return false;
            var index = Source.IndexOf(parameter);
            if (index == -1)
                return false;
            return index < Source.Count - 1;
        }
        /// <summary>
        /// 向上移动
        /// </summary>
        /// <param name="parameter"></param>
        public void MoveUp(object parameter)
        {
            try
            {
                if (parameter == null)
                    return;
                var index = Source.IndexOf(parameter);
                if (index <= 0)
                    return;
                var temp = Source[index - 1];
                var cur = Source[index];
                //Source[index - 1] = Source[index];//避免选中状态，在UI的影响调整，赋值顺序
                Source[index] = temp;
                Source[index - 1] = cur;
            }
            finally
            {
                m_CallBack?.Invoke(parameter);
            }
        }
        /// <summary>
        /// 判断能否向上移动
        /// </summary>
        /// <param name="parameter"></param>
        /// <returns></returns>
        public bool CanMoveUp(object parameter)
        {
            if (parameter == null)
                return false;
            var index = Source.IndexOf(parameter);
            if (index == -1)
                return false;
            return index > 0;
        }

        /// <summary>
        /// 向下移动
        /// </summary>
        /// <param name="parameter"></param>
        public void MoveDown(object parameter)
        {
            try
            {
                if (parameter == null)
                    return;
                var index = Source.IndexOf(parameter);
                if (index == -1 || index == Source.Count - 1)
                    return;
                var temp = Source[index];
                Source[index] = Source[index + 1];
                Source[index + 1] = temp;
            }
            finally
            {
                m_CallBack?.Invoke(parameter);
            }

        }
        /// <summary>
        /// 判断能否向下移动
        /// </summary>
        /// <param name="parameter"></param>
        /// <returns></returns>
        public bool CanMoveDown(object parameter)
        {
            if (parameter == null)
                return false;
            var index = Source.IndexOf(parameter);
            if (index == -1)
                return false;
            return index < Source.Count - 1;
        }
        /// <summary>
        /// 更新数据源
        /// </summary>
        /// <param name="source"></param>
        public void UpdateSource(IList source)
        {
            m_Source = source;
        }

        private Action<object> m_CallBack;
        /// <summary>
        /// 设置完成操作之后的回调方法
        /// </summary>
        /// <param name="callBack"></param>
        public void SetCallBack(Action<object> callBack)
        {
            m_CallBack = callBack;
        }
    }


    public class MoveItemContext
    {
        public CollectionMover Mover { get; set; }
        public object HitItem { get; set; }

        public bool CanUse
        {
            get
            {
                return Mover != null && HitItem != null;
            }
        }
        /// <summary>
        /// 移动到顶部
        /// </summary>
        public void MoveTop()
        {
            if (!CanUse)
                return;
            Mover.MoveTop(HitItem);

        }
        /// <summary>
        /// 判断能否移动到顶部
        /// </summary>
        /// <returns></returns>
        public bool CanMoveTop()
        {
            if (!CanUse)
                return false;
            return Mover.CanMoveTop(HitItem);
        }

        /// <summary>
        /// 移动到底部
        /// </summary>
        public void MoveBottom()
        {
            if (!CanUse)
                return;
            Mover.MoveBottom(HitItem);
        }
        /// <summary>
        /// 判断能否移动到底部
        /// </summary>
        /// <returns></returns>
        public bool CanMoveBottom()
        {
            if (!CanUse)
                return false;
            return Mover.CanMoveBottom(HitItem);
        }
        /// <summary>
        /// 向上移动
        /// </summary>
        public void MoveUp()
        {
            if (!CanUse)
                return;
            Mover.MoveUp(HitItem);
        }
        /// <summary>
        /// 判断能否向上移动
        /// </summary>
        /// <returns></returns>
        public bool CanMoveUp()
        {
            if (!CanUse)
                return false;
            return Mover.CanMoveUp(HitItem);
        }

        /// <summary>
        /// 向下移动
        /// </summary>
        public void MoveDown()
        {
            if (!CanUse)
                return;
            Mover.MoveDown(HitItem);
        }
        /// <summary>
        /// 判断能否向下移动
        /// </summary>
        /// <returns></returns>
        public bool CanMoveDown()
        {
            if (!CanUse)
                return false;
            return Mover.CanMoveDown(HitItem);
        }
    }
}
