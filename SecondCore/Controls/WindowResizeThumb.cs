using System;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using SecondCore.Utils;

namespace SecondCore.Controls
{
    public enum ResizeDirection
    {
        None,
        TopLeft,
        Top,
        TopRight,
        Right,
        BottomRight,
        Bottom,
        BottomLeft,
        Left
    }
    /// <summary>
    /// 窗体大小变化(SizeToContent 有值时可能无效）
    /// </summary>
    public class WindowResizeThumb : Thumb
    {
        public static readonly DependencyProperty ResizeDirectionProperty = DependencyProperty.Register("ResizeDirection", typeof(ResizeDirection), typeof(WindowResizeThumb),
                new PropertyMetadata(ResizeDirection.None, PropertyChangedCallback));
        public WindowResizeThumb()
        {
            base.DragDelta += new DragDeltaEventHandler(ResizeThumb_DragDelta);
            this.Cursor = Cursors.SizeNS;
        }
        /// <summary>
        /// 获取拖拽方向
        /// </summary>
        public ResizeDirection ResizeDirection
        {
            get { return (ResizeDirection)GetValue(ResizeDirectionProperty); }
            set { SetValue(ResizeDirectionProperty, value); }
        }
        private static void PropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            WindowResizeThumb wrt = d as WindowResizeThumb;
            if (wrt == null)
                return;
            switch (wrt.ResizeDirection)
            {
                case ResizeDirection.None:
                    break;
                case ResizeDirection.TopLeft:
                    wrt.VerticalAlignment = VerticalAlignment.Top;
                    wrt.HorizontalAlignment = HorizontalAlignment.Left;
                    wrt.Cursor = Cursors.SizeNWSE;
                    break;
                case ResizeDirection.Top:
                    wrt.VerticalAlignment = VerticalAlignment.Top;
                    wrt.HorizontalAlignment = HorizontalAlignment.Stretch;
                    wrt.Cursor = Cursors.SizeNS;
                    break;
                case ResizeDirection.TopRight:
                    wrt.VerticalAlignment = VerticalAlignment.Top;
                    wrt.HorizontalAlignment = HorizontalAlignment.Right;
                    wrt.Cursor = Cursors.SizeNESW;
                    break;
                case ResizeDirection.Right:
                    wrt.VerticalAlignment = VerticalAlignment.Stretch;
                    wrt.HorizontalAlignment = HorizontalAlignment.Right;
                    wrt.Cursor = Cursors.SizeWE;
                    break;
                case ResizeDirection.BottomRight:
                    wrt.VerticalAlignment = VerticalAlignment.Bottom;
                    wrt.HorizontalAlignment = HorizontalAlignment.Right;
                    wrt.Cursor = Cursors.SizeNWSE;
                    break;
                case ResizeDirection.Bottom:
                    wrt.VerticalAlignment = VerticalAlignment.Bottom;
                    wrt.HorizontalAlignment = HorizontalAlignment.Stretch;
                    wrt.Cursor = Cursors.SizeNS;
                    break;
                case ResizeDirection.BottomLeft:
                    wrt.VerticalAlignment = VerticalAlignment.Bottom;
                    wrt.HorizontalAlignment = HorizontalAlignment.Left;
                    wrt.Cursor = Cursors.SizeNESW;
                    break;
                case ResizeDirection.Left:
                    wrt.VerticalAlignment = VerticalAlignment.Stretch;
                    wrt.HorizontalAlignment = HorizontalAlignment.Left;
                    wrt.Cursor = Cursors.SizeWE;
                    break;

            }
        }
        private void ResizeThumb_DragDelta(object sender, DragDeltaEventArgs e)
        {
            Window window = this.FindVisualParent<Window>() as Window;
            var minHeight = 5;
            var minWidth = 5;
            //当为上，左方向时，需要减去变化量
            double oldActualWidth = window.ActualWidth;
            double oldActualHeight = window.ActualHeight;
            switch (this.ResizeDirection)
            {
                case ResizeDirection.None:
                    break;
                case ResizeDirection.TopLeft:

                    window.Width = Math.Max(minWidth, oldActualWidth - e.HorizontalChange);
                    window.Height = Math.Max(minHeight, oldActualHeight - e.VerticalChange);
                    window.Left -= window.ActualWidth - oldActualWidth;
                    window.Top -= window.ActualHeight - oldActualHeight;
                    break;
                case ResizeDirection.Top:
                    window.Height = Math.Max(minHeight, oldActualHeight - e.VerticalChange);
                    window.Top -= window.ActualHeight - oldActualHeight;
                    break;
                case ResizeDirection.TopRight:
                    window.Width = Math.Max(minWidth, oldActualWidth + e.HorizontalChange);
                    window.Height = Math.Max(minHeight, oldActualHeight - e.VerticalChange);
                    window.Top -= window.ActualHeight - oldActualHeight;
                    break;
                case ResizeDirection.Right:
                    window.Width = Math.Max(minWidth, oldActualWidth + e.HorizontalChange);
                    break;
                case ResizeDirection.BottomRight:
                    window.Width = Math.Max(minWidth, oldActualWidth + e.HorizontalChange);
                    window.Height = Math.Max(minHeight, oldActualHeight + e.VerticalChange);
                    break;
                case ResizeDirection.Bottom:
                    window.Height = Math.Max(minHeight, oldActualHeight + e.VerticalChange);
                    window.Left -= window.ActualWidth - oldActualWidth;
                    break;
                case ResizeDirection.BottomLeft:
                    window.Width = Math.Max(minWidth, oldActualWidth - e.HorizontalChange);
                    window.Height = Math.Max(minHeight, oldActualHeight + e.VerticalChange);
                    window.Left -= window.ActualWidth - oldActualWidth;
                    break;
                case ResizeDirection.Left:
                    window.Left += e.HorizontalChange;
                    window.Width = Math.Max(minWidth, oldActualWidth - e.HorizontalChange);
                    break;

            }
        }

    }
}
