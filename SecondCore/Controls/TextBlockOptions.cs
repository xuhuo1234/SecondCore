using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace SecondCore.Controls
{
    public class TextBlockOptions
    {
        /// <summary>
        /// 计算trimming附加值。表示实际文本大于（控件实际长度-这个附加值）时，判断可以Trimming
        /// </summary>
        public static readonly DependencyProperty CalcTrimmingAdditionValueProperty = DependencyProperty.RegisterAttached("CalcTrimmingAdditionValue",
            typeof(double), typeof(TextBlockOptions), new PropertyMetadata(0.0, null));
        public static double GetCalcTrimmingAdditionValue(DependencyObject obj)
        {
            return (double)obj.GetValue(CalcTrimmingAdditionValueProperty);
        }
        public static void SetCalcTrimmingAdditionValue(DependencyObject obj, double value)
        {
            obj.SetValue(CalcTrimmingAdditionValueProperty, value);
        }

        private static readonly DependencyPropertyKey IsTextTrimmingKey =
            DependencyProperty.RegisterAttachedReadOnly("IsTextTrimming",
                                                typeof(bool),
                                                typeof(TextBlockOptions),
                                                new FrameworkPropertyMetadata(false, null, new CoerceValueCallback(CalculateIsTextTrimming)));

        public static readonly DependencyProperty IsTextTrimmingProperty =
            IsTextTrimmingKey.DependencyProperty;

        public static bool GetIsTextTrimming(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsTextTrimmingProperty);
        }

        private static object CalculateIsTextTrimming(DependencyObject item, object value)
        {
            try
            {
                var textBlock = item as TextBlock;
                if (textBlock == null || textBlock.TextWrapping != TextWrapping.NoWrap)
                    return false;
                var textWidth = GetTextDisplayWidth(textBlock);
                var useWidth = textBlock.ActualWidth - textBlock.Padding.Left - textBlock.Padding.Right;
                //暂时用5修正一下
                if (textWidth > useWidth - GetCalcTrimmingAdditionValue(textBlock))
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        private static double GetTextDisplayWidth(TextBlock textBlock)
        {
            return GetTextDisplayWidth(textBlock.Text?.ToString() ?? string.Empty, textBlock.FontFamily, textBlock.FontStyle, textBlock.FontWeight, textBlock.FontStretch, textBlock.FontSize);
        }
        private static double GetTextDisplayWidth(string str, FontFamily fontFamily, FontStyle fontStyle, FontWeight fontWeight, FontStretch fontStretch, double FontSize)
        {
            //FormattedText 文本格式计算文本长度
            var formattedText = new FormattedText(
                                str,
                                CultureInfo.CurrentUICulture,
                                FlowDirection.LeftToRight,
                                new Typeface(fontFamily, fontStyle, fontWeight, fontStretch),
                                FontSize,
                                Brushes.Black
                                );
            Size size = new Size(formattedText.Width, formattedText.Height);
            return size.Width;
        }

        static TextBlockOptions()
        {
            EventManager.RegisterClassHandler(typeof(TextBlock), TextBlock.MouseEnterEvent, new RoutedEventHandler(OnMouseTransition), true);

        }




        static void OnMouseTransition(object sender, RoutedEventArgs args)
        {
            lock (IsTextTrimmingKey)
            {
                //var textblock = sender as TextBlock
                //textblock.InvalidateProperty(IsMouseDirectlyOverItemProperty);

                DependencyObject currentPosition = Mouse.DirectlyOver as DependencyObject;
                if (currentPosition != null)
                {
                    currentPosition.InvalidateProperty(IsTextTrimmingProperty);

                }
            }
        }
    }
}
