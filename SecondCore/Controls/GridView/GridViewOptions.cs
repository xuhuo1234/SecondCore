using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace SecondCore.Controls
{
    public class GridViewOptions
    {
        public static readonly DependencyProperty IsVisibleProperty =
            DependencyProperty.RegisterAttached("IsVisible", typeof(bool), typeof(GridViewOptions), new PropertyMetadata(true, OnWidthChanged));
        public static bool GetIsVisible(DependencyObject dp)
        {
            return (bool)dp.GetValue(IsVisibleProperty);
        }
        public static void SetIsVisible(DependencyObject dp, bool value)
        {
            dp.SetValue(IsVisibleProperty, value);
        }
        public static readonly DependencyProperty WidthProperty =
            DependencyProperty.RegisterAttached("Width", typeof(object), typeof(GridViewOptions), new PropertyMetadata(60d, OnWidthChanged));
        public static object GetWidth(DependencyObject dp)
        {
            return (object)dp.GetValue(WidthProperty);
        }
        public static void SetWidth(DependencyObject dp, object value)
        {
            dp.SetValue(WidthProperty, value);
        }
        public static readonly DependencyProperty IsInnerEditingProperty =
            DependencyProperty.RegisterAttached("IsInnerEditing", typeof(bool), typeof(GridViewOptions), new PropertyMetadata(false));
        public static bool GetIsInnerEditing(DependencyObject dp)
        {
            return (bool)dp.GetValue(IsInnerEditingProperty);
        }
        public static void SetIsInnerEditing(DependencyObject dp, bool value)
        {
            dp.SetValue(IsInnerEditingProperty, value);
        }
        public static void OnWidthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (GetIsInnerEditing(d))
                {
                    return;
                }
                //这种局部缓存使用，触发器做比较好
                if (d is GridViewColumn column)
                {
                    var isVisible = GetIsVisible(column);
                    if (isVisible)
                    {
                        column.Width = (double)GetWidth(column);
                    }
                    else
                    {
                        column.Width = 0;
                    }
                }
                else if (d is ColumnDefinition columnDefinition)
                {
                    var isVisible = GetIsVisible(columnDefinition);
                    if (isVisible)
                    {
                        columnDefinition.Width = (GridLength)GetWidth(columnDefinition);
                    }
                    else
                    {
                        try
                        {
                            SetIsInnerEditing(columnDefinition, true);
                            SetWidth(columnDefinition, columnDefinition.Width);
                        }
                        finally
                        {
                            SetIsInnerEditing(columnDefinition, false);
                        }
                        columnDefinition.Width = new GridLength(0);
                    }
                }
            }
            catch (Exception)
            {
            }
        }
    }
}
