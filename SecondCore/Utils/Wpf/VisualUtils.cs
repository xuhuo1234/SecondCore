using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace SecondCore.Utils
{
    public static class VisualUtils
    {
        /// <summary>
        /// 根据逻辑树获取window
        /// </summary>
        /// <param name="frameworkElement"></param>
        /// <returns></returns>
        public static Window FindWindow(this FrameworkElement frameworkElement)
        {
            while (frameworkElement != null)
            {
                if (frameworkElement is Window window)
                    return window;
                frameworkElement = frameworkElement.Parent as FrameworkElement;
            }
            return null;
        }
        /// <summary>
        /// 根据视觉树获取Window
        /// </summary>
        /// <param name="uiElement"></param>
        /// <returns></returns>
        public static Window FindVisualWindow(this UIElement uiElement)
        {
            while (uiElement != null)
            {
                if (uiElement is Window window)
                    return window;
                uiElement = VisualTreeHelper.GetParent(uiElement) as UIElement;
            }
            return null;
        }

        public static T FindVisualParent<T>(this DependencyObject obj,bool checkSelf=true) where T : DependencyObject
        {
            if(!checkSelf)
            {
                obj = VisualTreeHelper.GetParent(obj);
            }
            while (obj != null)
            {
                if (obj is T parent)
                    return parent;
                obj = VisualTreeHelper.GetParent(obj);
            }
            return null;
        }

        public static T FindVisualChild<T>(this DependencyObject obj, bool checkSelf=true) where T : DependencyObject
        {
            if(checkSelf)
            {
                if (obj is T child)
                    return child;
            }
            int count = VisualTreeHelper.GetChildrenCount(obj);
            for (int i = 0; i < count; i++)
            {
                Visual visual = VisualTreeHelper.GetChild(obj, i) as Visual;
                if (visual is T child)
                {
                    return child;
                }
                if (visual != null)
                {
                    child = FindVisualChild<T>(visual, true);
                    if (child != null)
                        return child;
                }
            }
            return null;
        }
        public static List<T> FindVisualChildren<T>(this DependencyObject obj, bool checkSelf=true)
        {
            List<T> result = new List<T>();
            if (checkSelf)
            {
                if (obj is T child)
                    result.Add(child);
            }
            int count = VisualTreeHelper.GetChildrenCount(obj);
            for (int i = 0; i < count; i++)
            {
                Visual visual = VisualTreeHelper.GetChild(obj, i) as Visual;
                if (visual is T child)
                {
                    result.Add(child);
                }
                if (visual != null)
                {
                    var children = FindVisualChildren<T>(visual, true);
                    result.AddRange(children);
                }
            }
            return result;
        }
    }
}
