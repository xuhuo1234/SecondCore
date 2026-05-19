using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace SecondCore.Controls
{
    public class PopupOptions
    {
        public class PopupExtensionObject
        {
            private Popup m_Popup;
            public PopupExtensionObject(Popup popup)
            {
                m_Popup = popup;
                m_Popup.Closed += M_Popup_Closed;
            }

            private void M_Popup_Closed(object sender, EventArgs e)
            {
                try
                {
                    var useControl = Mouse.DirectlyOver;
                    TriggerElement = useControl;
                }
                catch (Exception ex)
                {

                }
            }

            public void RunElement_PreviewMouseEnvent(object sender, System.Windows.Input.MouseButtonEventArgs e)
            {
                try
                {
                    if (m_Popup == null)
                        return;
                    if (TriggerElement == sender && !m_Popup.IsOpen)
                    {
                        TriggerElement = null;
                        return;
                    }
                    m_Popup.IsOpen = !m_Popup.IsOpen;
                    //if(m_Popup.IsOpen)
                    //{
                    //    m_Popup.Child?.CaptureMouse();
                    //}
                }
                catch (Exception ex)
                {

                    Debug.WriteLine(ex.Message);
                }
            }
            private IInputElement TriggerElement { get; set; }

        }
        #region Popup扩展对象相关
        private static readonly DependencyPropertyKey ExtensionDataKey =
        DependencyProperty.RegisterAttachedReadOnly("ExtensionData",
                                            typeof(PopupExtensionObject),
                                            typeof(PopupOptions),
                                            new FrameworkPropertyMetadata(null));

        public static readonly DependencyProperty ExtensionDataProperty = ExtensionDataKey.DependencyProperty;

        private static PopupExtensionObject GetExtensionData(DependencyObject obj)
        {
            return obj.GetValue(ExtensionDataProperty) as PopupExtensionObject;
        }
        private static void SetExtensionData(DependencyObject obj, PopupExtensionObject extensionData)
        {
            obj.SetValue(ExtensionDataKey, extensionData);
        }
        public static PopupExtensionObject GetExtensionDataAuto(DependencyObject obj)
        {
            var extension = GetExtensionData(obj);
            if (extension == null)
            {
                extension = new PopupExtensionObject(obj as Popup);
                SetExtensionData(obj, extension);
            }
            return extension;
        }
        #endregion

        /// <summary>
        /// 启动Popup的元素
        /// </summary>
        public static readonly DependencyProperty RunElementProperty =
    DependencyProperty.RegisterAttached("RunElement", typeof(UIElement), typeof(PopupOptions), new PropertyMetadata(null, OnRunElementChanged));
        public static UIElement GetRunElement(DependencyObject dp)
        {
            return (UIElement)dp.GetValue(RunElementProperty);
        }
        public static void SetRunElement(DependencyObject dp, UIElement value)
        {
            dp.SetValue(RunElementProperty, value);
        }
        public static void OnRunElementChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (e.Property != RunElementProperty)
                return;
            var popup = d as Popup;
            if (popup == null)
                return;
            var extension = GetExtensionDataAuto(popup);
            var oldUIElement = e.OldValue as UIElement;
            if (oldUIElement != null)
            {
                oldUIElement.RemoveHandler(UIElement.MouseLeftButtonUpEvent, new MouseButtonEventHandler(extension.RunElement_PreviewMouseEnvent));
                //oldUIElement.PreviewMouseLeftButtonUp -= extension.RunElement_PreviewMouseDown;
            }
            var newUIElement = e.NewValue as UIElement;
            if (newUIElement == null)
                return;
            newUIElement.RemoveHandler(UIElement.MouseLeftButtonUpEvent, new MouseButtonEventHandler(extension.RunElement_PreviewMouseEnvent));
            newUIElement.AddHandler(UIElement.MouseLeftButtonUpEvent, new MouseButtonEventHandler(extension.RunElement_PreviewMouseEnvent), true);
            //newUIElement.PreviewMouseLeftButtonUp += extension.RunElement_PreviewMouseDown;
        }

    }
}
