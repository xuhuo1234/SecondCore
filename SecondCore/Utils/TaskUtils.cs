using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace SecondCore.Utils
{
    public class TaskUtils
    {
        /// <summary>
        /// 单线程启动Task
        /// </summary>
        /// <param name="action"></param>
        /// <param name="isBackground"></param>
        /// <returns></returns>
        public static Task StartSTATask(Action action,bool isBackground)
        {
            var tcs = new TaskCompletionSource<object>();
            var thread = new Thread(() =>
            {
                try
                {
                    var dispatcher = Dispatcher.CurrentDispatcher;
                    SynchronizationContext.SetSynchronizationContext(
                        new DispatcherSynchronizationContext(dispatcher));
                    action();
                    tcs.SetResult(null);
                }
                catch (Exception e)
                {
                    tcs.SetException(e);
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.IsBackground = isBackground;
            thread.Start();
            return tcs.Task;
        }
        /// <summary>
        /// 单线程启动Task
        /// </summary>
        /// <param name="action"></param>
        /// <param name="state"></param>
        /// <param name="isBackground"></param>
        /// <returns></returns>
        public static Task StartSTATask(Action<object> action, object state, bool isBackground)
        {
            var tcs = new TaskCompletionSource<object>();
            var thread = new Thread((use) =>
            {
                try
                {
                    var dispatcher = Dispatcher.CurrentDispatcher;
                    SynchronizationContext.SetSynchronizationContext(
                        new DispatcherSynchronizationContext(dispatcher));
                    action(use);
                    tcs.SetResult(null);
                }
                catch (Exception e)
                {
                    tcs.SetException(e);
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.IsBackground = isBackground;
            thread.Start(state);
            return tcs.Task;
        }

        /// <summary>
        /// 单线程启动Task
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="func"></param>
        /// <param name="isBackground"></param>
        /// <returns></returns>
        public static Task<T> StartSTATask<T>(Func<T> func, bool isBackground)
        {
            var tcs = new TaskCompletionSource<T>();
            var thread = new Thread(() =>
            {
                try
                {
                    var dispatcher = Dispatcher.CurrentDispatcher;
                    SynchronizationContext.SetSynchronizationContext(
                        new DispatcherSynchronizationContext(dispatcher));
                    var result = func();
                    tcs.SetResult(result);
                }
                catch (Exception e)
                {
                    tcs.SetException(e);
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.IsBackground = isBackground;
            thread.Start();
            return tcs.Task;
        }

        /// <summary>
        /// 单线程启动Task
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="func"></param>
        /// <param name="state"></param>
        /// <param name="isBackground"></param>
        /// <returns></returns>
        public static Task<T> StartSTATask<T>(Func<object, T> func, object state, bool isBackground)
        {
            var tcs = new TaskCompletionSource<T>();
            var thread = new Thread((use) =>
            {
                try
                {
                    var dispatcher = Dispatcher.CurrentDispatcher;
                    SynchronizationContext.SetSynchronizationContext(
                        new DispatcherSynchronizationContext(dispatcher));
                    var result = func(use);
                    tcs.SetResult(result);
                }
                catch (Exception e)
                {
                    tcs.SetException(e);
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.IsBackground = isBackground;
            thread.Start(state);
            return tcs.Task;
        }
    }
}
