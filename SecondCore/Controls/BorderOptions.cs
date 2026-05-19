using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using SecondCore.Utils;

namespace SecondCore.Controls
{
    public class BorderOptions
    {
        public static readonly DependencyProperty AttachCornerRadiusProperty =
           DependencyProperty.RegisterAttached("AttachCornerRadius", typeof(CornerRadius), typeof(BorderOptions)
               , new PropertyMetadata(OnAttachCornerRadiusChanged));
        public static CornerRadius GetAttachCornerRadius(DependencyObject obj)
        {
            return (CornerRadius)obj.GetValue(AttachCornerRadiusProperty);
        }

        public static void SetAttachCornerRadius(DependencyObject obj, CornerRadius value)
        {
            obj.SetValue(AttachCornerRadiusProperty, value);
        }

        public static void OnAttachCornerRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var fe = d as FrameworkElement;
            WpfUIUtils. RunLoaded(fe, () =>
            {
                var useBorder = fe.FindVisualChild<Border>();
                if (useBorder != null)
                {
                    useBorder.CornerRadius = (CornerRadius)e.NewValue;
                    useBorder.SnapsToDevicePixels = true;
                }
            });
        }
    }
}
