using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;

namespace SecondCore.Components
{
    /// <summary>
    /// 移动命令
    /// </summary>
    public class MoveCommands
    {
        #region 静态相关
        static MoveCommands()
        {
            MoveTop = new RoutedCommand("置顶", typeof(MoveCommands));
            MoveBottom = new RoutedCommand("置底", typeof(MoveCommands));
            MoveUp = new RoutedCommand("上移", typeof(MoveCommands));
            MoveDown = new RoutedCommand("下移", typeof(MoveCommands));
        }
        /// <summary>
        /// 置顶
        /// </summary>
        public static RoutedCommand MoveTop { get; private set; }
        /// <summary>
        /// 置底
        /// </summary>
        public static RoutedCommand MoveBottom { get; private set; }
        /// <summary>
        /// 上移
        /// </summary>
        public static RoutedCommand MoveUp { get; private set; }
        /// <summary>
        /// 下移
        /// </summary>
        public static RoutedCommand MoveDown { get; private set; }
        #endregion

        #region 静态方法
        /// <summary>
        /// 绑定控件的集合操作
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="control"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        public static CollectionMover BindingCollectionOperator(Control control, IList source)
        {
            CollectionMover collection = new CollectionMover(source);
            control.CommandBindings.Add(new CommandBinding(MoveCommands.MoveTop, (s, e) => collection.MoveTop(e.Parameter), (s, e) => e.CanExecute = collection.CanMoveTop(e.Parameter)));
            control.CommandBindings.Add(new CommandBinding(MoveCommands.MoveBottom, (s, e) => collection.MoveBottom(e.Parameter), (s, e) => e.CanExecute = collection.CanMoveBottom(e.Parameter)));
            control.CommandBindings.Add(new CommandBinding(MoveCommands.MoveUp, (s, e) => collection.MoveUp(e.Parameter), (s, e) => e.CanExecute = collection.CanMoveUp(e.Parameter)));
            control.CommandBindings.Add(new CommandBinding(MoveCommands.MoveDown, (s, e) => collection.MoveDown(e.Parameter), (s, e) => e.CanExecute = collection.CanMoveDown(e.Parameter)));
            control.InputBindings.Add(new KeyBinding(MoveCommands.MoveUp, Key.Up, ModifierKeys.None));
            control.InputBindings.Add(new KeyBinding(MoveCommands.MoveDown, Key.Down, ModifierKeys.None));
            return collection;
        }
        /// <summary>
        /// 绑定控件的集合操作
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="itemsControl"></param>
        /// <param name="callBack"></param>
        /// <returns></returns>
        public static CollectionMover BindingCollectionOperator(ItemsControl itemsControl, Action<object> callBack = null)
        {
            Func<IList> sourceFun = () => itemsControl.ItemsSource as IList;
            CollectionMover collection = new CollectionMover(sourceFun);
            collection.SetCallBack(callBack);
            itemsControl.CommandBindings.Add(new CommandBinding(MoveCommands.MoveTop, (s, e) => collection.MoveTop(e.Parameter), (s, e) => e.CanExecute = collection.CanMoveTop(e.Parameter)));
            itemsControl.CommandBindings.Add(new CommandBinding(MoveCommands.MoveBottom, (s, e) => collection.MoveBottom(e.Parameter), (s, e) => e.CanExecute = collection.CanMoveBottom(e.Parameter)));
            itemsControl.CommandBindings.Add(new CommandBinding(MoveCommands.MoveUp, (s, e) => collection.MoveUp(e.Parameter), (s, e) => e.CanExecute = collection.CanMoveUp(e.Parameter)));
            itemsControl.CommandBindings.Add(new CommandBinding(MoveCommands.MoveDown, (s, e) => collection.MoveDown(e.Parameter), (s, e) => e.CanExecute = collection.CanMoveDown(e.Parameter)));
            itemsControl.InputBindings.Add(new KeyBinding(MoveCommands.MoveUp, Key.Up, ModifierKeys.None));
            itemsControl.InputBindings.Add(new KeyBinding(MoveCommands.MoveDown, Key.Down, ModifierKeys.None));
            return collection;
        }
        #endregion
    }
}
