using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace SecondCore.Controls
{
    public class CommandOptions
    {
        public static readonly DependencyProperty CommandProperty =
         DependencyProperty.RegisterAttached("Command", typeof(ICommand), typeof(CommandOptions),
             new PropertyMetadata(null));
        public static ICommand GetCommand(DependencyObject obj)
        {
            return (ICommand)obj.GetValue(CommandProperty);
        }
        public static void SetCommand(DependencyObject obj, ICommand value)
        {
            obj.SetValue(CommandProperty, value);
        }
    }
}
