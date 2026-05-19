using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SecondCore.Components;
using SecondCore.Utils;
namespace SecondCore.Controls
{
    /// <summary>
    /// dataGrid操作选项
    /// </summary>
    public class DataGridOptions
    {
        #region 单击编辑模块
        public static readonly DependencyProperty IsSingleClickEditProperty =
        DependencyProperty.RegisterAttached("IsSingleClickEdit", typeof(bool), typeof(DataGridOptions), new PropertyMetadata(false, OnIsSingleClickEditChanged));
        [AttachedPropertyBrowsableForType(typeof(DataGrid))]
        public static bool GetIsSingleClickEdit(DependencyObject dp)
        {
            return (bool)dp.GetValue(IsSingleClickEditProperty);
        }
        [AttachedPropertyBrowsableForType(typeof(DataGrid))]
        public static void SetIsSingleClickEdit(DependencyObject dp, bool value)
        {
            dp.SetValue(IsSingleClickEditProperty, value);
        }
        public static void OnIsSingleClickEditChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            DataGrid dataGrid = d as DataGrid;
            if (dataGrid == null)
                return;
            var isSingleClickEdit = (bool)e.NewValue;
            dataGrid.PreviewMouseLeftButtonDown -= DataGrid_PreviewMouseLeftButtonDown;
            if (isSingleClickEdit)
            {
                dataGrid.PreviewMouseLeftButtonDown += DataGrid_PreviewMouseLeftButtonDown;
            }
        }
        private static void DataGrid_PreviewMouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            try
            {
                UIElement uiel = e.OriginalSource as UIElement;
                if (uiel == null)
                    return;
                var cell = uiel.FindVisualParent<DataGridCell>();
                if (cell == null)
                    return;
                if (!cell.IsEditing && !cell.IsReadOnly)
                {
                    if (!cell.IsFocused)
                        cell.Focus();
                    DataGrid grid = cell.FindVisualParent<DataGrid>();
                    if (grid != null)
                    {
                        if (grid.SelectionUnit != DataGridSelectionUnit.FullRow)
                        {
                            if (!cell.IsSelected)
                            {
                                cell.IsSelected = true;
                            }
                        }
                        else
                        {
                            DataGridRow row = cell.FindVisualParent<DataGridRow>();
                            if (row != null && !row.IsSelected)
                            {
                                row.IsSelected = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
            }
        }
        #endregion

        #region 控制RowDetailShow
        public static readonly DependencyProperty ControlRowDetailProperty =
        DependencyProperty.RegisterAttached("ControlRowDetail", typeof(bool), typeof(DataGridOptions), new PropertyMetadata(false, OnControlRowDetailChanged));
        [AttachedPropertyBrowsableForType(typeof(DataGrid))]
        public static bool GetControlRowDetail(DependencyObject dp)
        {
            return (bool)dp.GetValue(ControlRowDetailProperty);
        }
        [AttachedPropertyBrowsableForType(typeof(DataGrid))]
        public static void SetControlRowDetail(DependencyObject dp, bool value)
        {
            dp.SetValue(ControlRowDetailProperty, value);
        }
        public static void OnControlRowDetailChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            DataGrid dataGrid = d as DataGrid;
            if (dataGrid == null)
                return;
            var controlRowDetail = (bool)e.NewValue;
            dataGrid.PreviewMouseDoubleClick -= DataGrid_PreviewMouseDoubleClick;
            if (controlRowDetail)
            {
                dataGrid.PreviewMouseDoubleClick += DataGrid_PreviewMouseDoubleClick;
            }
        }

        private static void DataGrid_PreviewMouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            UIElement uiel = e.OriginalSource as UIElement;
            if (uiel == null)
                return;
            var cell = uiel.FindVisualParent<DataGridCell>();
            if (cell == null)
                return;
            DataGridRow row = cell.FindVisualParent<DataGridRow>();
            if (row != null)
            {
                var dataGrid=row.FindVisualParent<DataGrid>();
                if(dataGrid!=null&&GetControlRowDetail(dataGrid))
                {
                    if (row.DetailsVisibility == Visibility.Collapsed || row.DetailsVisibility == Visibility.Hidden)
                    {
                        row.DetailsVisibility = Visibility.Visible;
                    }
                    else
                    {
                        row.DetailsVisibility = Visibility.Collapsed;
                    }
                } 
            }
           
        }
        #endregion


        #region 单击选中条目，触发选中command
        /// <summary>
        /// 是否启用选中命令
        /// </summary>
        public static readonly DependencyProperty UseSelectCommandProperty =
       DependencyProperty.RegisterAttached("UseSelectCommand", typeof(bool), typeof(DataGridOptions), new PropertyMetadata(false, OnUseSelectCommandChanged));
        public static bool GetUseSelectCommand(DependencyObject dp)
        {
            return (bool)dp.GetValue(UseSelectCommandProperty);
        }
        public static void SetUseSelectCommand(DependencyObject dp, bool value)
        {
            dp.SetValue(UseSelectCommandProperty, value);
        }
        public static void OnUseSelectCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            UIElement uiElement = d as UIElement;
            if (uiElement == null)
                return;
            var useSelectCommand = (bool)e.NewValue;
            //触发事件时，可能触发两次如何解决这个问题...
            uiElement.RemoveHandler(DataGridCell.SelectedEvent, new RoutedEventHandler(DataGridCell_Selected));
            //uiElement.RemoveHandler(UIElement.MouseLeftButtonUpEvent, new RoutedEventHandler(Grid_MouseLeftButtonUp));
            if (useSelectCommand)
            {
                uiElement.AddHandler(DataGridCell.SelectedEvent, new RoutedEventHandler(DataGridCell_Selected));
                //uiElement.AddHandler(UIElement.MouseLeftButtonUpEvent, new RoutedEventHandler(Grid_MouseLeftButtonUp));
            }
        }
        private static void DataGridCell_Selected(object sender, RoutedEventArgs e)
        {
            DebounceHanlder.HandleCurrent(() => HitDataGridRow(sender, e.OriginalSource), 600);
            //HitDataGridRow(sender,e.OriginalSource);
        }
        private static void HitDataGridRow(object sender, object uiElement)
        {
            var useElement = uiElement as UIElement;
            if (useElement == null)
            {
                return;
            }
            var dataGridRow = useElement.FindVisualParent<DataGridRow>();
            if (dataGridRow != null)
            {
                var senderElement = sender as UIElement;
                ICommand command = GetSelectCommand(senderElement);
                if(command!=null&&command.CanExecute(dataGridRow.Item))
                {
                    command.Execute(dataGridRow.Item);
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }
        /// <summary>
        /// 选中操作命令
        /// </summary>
        public static readonly DependencyProperty SelectCommandProperty =
    DependencyProperty.RegisterAttached("SelectCommand", typeof(ICommand), typeof(DataGridOptions), new PropertyMetadata(null));
        public static ICommand GetSelectCommand(DependencyObject dp)
        {
            return (ICommand)dp.GetValue(SelectCommandProperty);
        }
        public static void SetSelectCommand(DependencyObject dp, ICommand command)
        {
             dp.SetValue( SelectCommandProperty,command);
        }
        #endregion
        #region DataGrid 空数据设置
        public static readonly DependencyProperty EmptyContentProperty =
       DependencyProperty.RegisterAttached("EmptyContent", typeof(object), typeof(DataGridOptions), new PropertyMetadata(string.Empty));
        [AttachedPropertyBrowsableForType(typeof(DataGrid))]
        public static object GetEmptyContent(DependencyObject dp)
        {
            return (object)dp.GetValue(EmptyContentProperty);
        }
        [AttachedPropertyBrowsableForType(typeof(DataGrid))]
        public static void SetEmptyContent(DependencyObject dp, object value)
        {
            dp.SetValue(EmptyContentProperty, value);
        }
        #endregion

        #region 是否监视Row变化token
        //ChangeToken
        public static readonly DependencyProperty WatchRowChangeTokenProperty =
      DependencyProperty.RegisterAttached("WatchRowChangeToken", typeof(bool), typeof(DataGridOptions), new PropertyMetadata(false, OnWatchRowChangeTokenChanged));
        [AttachedPropertyBrowsableForType(typeof(DataGrid))]
        public static bool GetWatchRowChangeToken(DependencyObject dp)
        {
            return (bool)dp.GetValue(WatchRowChangeTokenProperty);
        }
        [AttachedPropertyBrowsableForType(typeof(DataGrid))]
        public static void SetWatchRowChangeToken(DependencyObject dp, bool value)
        {
            dp.SetValue(WatchRowChangeTokenProperty, value);
        }
        public static void OnWatchRowChangeTokenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            DataGrid dataGrid = d as DataGrid;
            if (dataGrid == null)
                return;
            var watch = (bool)e.NewValue;
            dataGrid.LoadingRow -= DataGrid_LoadingRow;
            dataGrid.UnloadingRow -= DataGrid_UnloadingRow;
            if (watch)
            {
                dataGrid.LoadingRow += DataGrid_LoadingRow;
                dataGrid.UnloadingRow += DataGrid_UnloadingRow;
            }
        }
        private static void DataGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            var dataGrid = sender as DataGrid;
            if (dataGrid == null)
                return;
            var rows = dataGrid.FindVisualChildren<DataGridRow>();
            foreach (var row in rows)
            {
                AdvanceOptions.SetChangeToken(row, new object());
            }
        }
        private static void DataGrid_UnloadingRow(object sender, DataGridRowEventArgs e)
        {
            var dataGrid = sender as DataGrid;
            if (dataGrid == null)
                return;
            var rows = dataGrid.FindVisualChildren<DataGridRow>();
            foreach (var row in rows)
            {
                AdvanceOptions.SetChangeToken(row, new object());
            }
        }
        #endregion
    }
}
