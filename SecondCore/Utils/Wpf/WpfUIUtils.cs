using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SecondCore.Utils
{
    public class WpfUIUtils
    {
        private class RoutedEventWrapper
        {

            public Action Action { get; set; }
            public void Handle(object sender, RoutedEventArgs e)
            {
                Action?.Invoke();
            }
        }
        public static void RunLoaded(FrameworkElement element, Action action)
        {
            if (element.IsLoaded)
            {
                action?.Invoke();
            }
            else
            {
                RoutedEventWrapper wrapper = new RoutedEventWrapper();
                Action tempAction = () =>
                {
                    element.Loaded -= wrapper.Handle;
                    action?.Invoke();
                };
                wrapper.Action = tempAction;
                element.Loaded += wrapper.Handle;
            }
        }
    }
}
