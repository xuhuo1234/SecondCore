using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using SecondCore.Utils;

namespace SecondCore.Controls
{
    /// <summary>
    /// CheckBox相关选项控制
    /// </summary>
    public class CheckBoxOptions
    {
        #region 子对象CheckBox控制
        public static readonly DependencyProperty IsWatchChildCheckBoxProperty =
          DependencyProperty.RegisterAttached("IsWatchChildCheckBox", typeof(bool), typeof(CheckBoxOptions), new PropertyMetadata(false
              , OnWatchChanged));
        [AttachedPropertyBrowsableForType(typeof(CheckBox))]
        public static bool GetIsWatchChildCheckBox(DependencyObject dp)
        {
            return (bool)dp.GetValue(IsWatchChildCheckBoxProperty);
        }
        [AttachedPropertyBrowsableForType(typeof(Button))]
        public static void SetIsWatchChildCheckBox(DependencyObject dp, bool value)
        {
            dp.SetValue(IsWatchChildCheckBoxProperty, value);
        }
        public static readonly DependencyProperty CheckBoxContainerProperty =
         DependencyProperty.RegisterAttached("CheckBoxContainer", typeof(UIElement), typeof(CheckBoxOptions), new PropertyMetadata(null, OnWatchChanged));
        [AttachedPropertyBrowsableForType(typeof(CheckBox))]
        public static UIElement GetCheckBoxContainer(DependencyObject dp)
        {
            return (UIElement)dp.GetValue(CheckBoxContainerProperty);
        }
        [AttachedPropertyBrowsableForType(typeof(CheckBox))]
        public static void SetCheckBoxContainer(DependencyObject dp, UIElement value)
        {
            dp.SetValue(CheckBoxContainerProperty, value);
        }
        public static readonly DependencyProperty WatchCheckBoxNamesProperty =
         DependencyProperty.RegisterAttached("WatchCheckBoxNames", typeof(string), typeof(CheckBoxOptions), new PropertyMetadata(null));
        [AttachedPropertyBrowsableForType(typeof(CheckBox))]
        public static string GetWatchCheckBoxNames(DependencyObject dp)
        {
            return (string)dp.GetValue(WatchCheckBoxNamesProperty);
        }
        [AttachedPropertyBrowsableForType(typeof(CheckBox))]
        public static void SetWatchCheckBoxNames(DependencyObject dp, string value)
        {
            dp.SetValue(WatchCheckBoxNamesProperty, value);
        }

        private static DependencyPropertyKey InnerChangedCheckStatePropertyKey = DependencyProperty.RegisterAttachedReadOnly("InnerChangedCheckState", 
            typeof(bool), typeof(CheckBoxOptions), new PropertyMetadata(false));
        private static readonly DependencyPropertyKey SelfWatchEventPropertyKey = DependencyProperty.RegisterAttachedReadOnly("SelfWatchEvent",
         typeof(SelfWatchEventWrapper), typeof(CheckBoxOptions), new PropertyMetadata(null));
        public static SelfWatchEventWrapper GetSelfWatchEvent(DependencyObject obj)
        {
            var caller = (SelfWatchEventWrapper)obj.GetValue(SelfWatchEventPropertyKey.DependencyProperty);
            if (caller == null)
            {
                obj.SetValue(SelfWatchEventPropertyKey, caller = new SelfWatchEventWrapper(obj as CheckBox));
            }
            return caller;
        }
        public static void OnWatchChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            CheckBox checkBox = d as CheckBox;
            if (checkBox == null)
                return;
            if (e.Property == IsWatchChildCheckBoxProperty)
            {
                #region 监视属性发生变化
                var isWatch = (bool)e.NewValue;
                checkBox.Checked -= CheckBox_Checked;
                checkBox.Unchecked -= CheckBox_Unchecked;
                var watcheEvent = GetSelfWatchEvent(checkBox);
                var container = GetCheckBoxContainer(checkBox);
                container?.RemoveHandler(CheckBox.CheckedEvent, new RoutedEventHandler(watcheEvent.CheckedChanged));
                container?.RemoveHandler(CheckBox.UncheckedEvent, new RoutedEventHandler(watcheEvent.CheckedChanged));
                if (isWatch)
                {
                    checkBox.Checked += CheckBox_Checked;
                    checkBox.Unchecked += CheckBox_Unchecked;
                    container?.AddHandler(CheckBox.CheckedEvent, new RoutedEventHandler(watcheEvent.CheckedChanged));
                    container?.AddHandler(CheckBox.UncheckedEvent, new RoutedEventHandler(watcheEvent.CheckedChanged));
                }
                #endregion
            }
            else if (e.Property == CheckBoxContainerProperty)
            {
                var isWatch = GetIsWatchChildCheckBox(checkBox);
                var oldElement = e.OldValue as UIElement;
                var watcheEvent = GetSelfWatchEvent(checkBox);
                oldElement?.RemoveHandler(CheckBox.CheckedEvent, new RoutedEventHandler(watcheEvent.CheckedChanged));
                oldElement?.RemoveHandler(CheckBox.UncheckedEvent, new RoutedEventHandler(watcheEvent.CheckedChanged));
                var newElement = e.NewValue as UIElement;
                if (isWatch && newElement != null)
                {
                    newElement?.AddHandler(CheckBox.CheckedEvent, new RoutedEventHandler(watcheEvent.CheckedChanged));
                    newElement?.AddHandler(CheckBox.UncheckedEvent, new RoutedEventHandler(watcheEvent.CheckedChanged));
                }
            }

        }
        #region 窗体项目维护
        public class SelfWatchEventWrapper
        {
            public SelfWatchEventWrapper(CheckBox checkBox)
            {
                Host = checkBox;
            }

            public CheckBox Host { get; private set; }
            public void CheckedChanged(object sender, RoutedEventArgs e)
            {
                if (Host == null)
                    return;
                UpdateStateSelf(Host);
            }
        }
        private static void UpdateStateSelf(CheckBox host)
        {
            var boxes = GetLinkCheckBoxes(host);
            try
            {
                host.SetValue(InnerChangedCheckStatePropertyKey, true);
                if(host.IsThreeState)
                {
                    #region 三态逻辑处理
                    if (boxes.Count == 0)
                    {
                        host.IsChecked = null;
                    }
                    else
                    {
                        int checkCount = 0;
                        int unCheckCount = 0;
                        foreach (var box in boxes)
                        {
                            if (box.IsChecked == true)
                            {
                                checkCount++;
                            }
                            else
                            {
                                unCheckCount++;
                            }
                            if (checkCount > 0 && unCheckCount > 0)
                            {
                                host.IsChecked = null;
                                return;
                            }
                        }
                        host.IsChecked = checkCount == boxes.Count;
                    } 
                    #endregion
                }
                else
                {
                    host.IsChecked = boxes.Count != 0 && boxes.All(c => c.IsChecked == true);
                }
               
            }
            finally
            {
                host.SetValue(InnerChangedCheckStatePropertyKey, false);
            }
        }
        #endregion
        #region 子项项目维护

        private static void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            CheckedInfoChanged(sender as CheckBox, false);
        }

        private static void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            CheckedInfoChanged(sender as CheckBox, true);
        }
        #endregion

        private static void CheckedInfoChanged(CheckBox watchHost, bool isChecked)
        {
            if (watchHost == null)
                return;
            if ((bool)watchHost.GetValue(InnerChangedCheckStatePropertyKey.DependencyProperty))
            {
                return;
            }
            var checkBoxes = GetLinkCheckBoxes(watchHost);
            foreach (var checkBox in checkBoxes)
            {
                checkBox.IsChecked = isChecked;
            }
        }
        /// <summary>
        /// 获取关联的CheckBox信息
        /// </summary>
        /// <param name="watchHost"></param>
        /// <returns></returns>
        private static List<CheckBox> GetLinkCheckBoxes(CheckBox watchHost)
        {
            List<CheckBox> result = new List<CheckBox>();
            if (watchHost == null)
                return result;
            var container = GetCheckBoxContainer(watchHost);
            if (container == null)
                return result;
            result = container.FindVisualChildren<CheckBox>();
            var names = GetWatchCheckBoxNames(watchHost);
            if (!string.IsNullOrWhiteSpace(names))
            {
                var useNames = names.Split(';').Select(c => c.Trim()).ToList();
                result = result.Where(c => !string.IsNullOrWhiteSpace(c.Name) && !useNames.Contains(c.Name)).ToList();
            }
            return result.Where(c=>c!=watchHost).ToList();
        }
        #endregion
    }
}
