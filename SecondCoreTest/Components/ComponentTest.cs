using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using SecondCore.Components;
using SecondCore.Controls;
namespace SecondCoreTest.Components
{
    public class ComponentTest
    {
        private static SingletonWindow<SingletonWin> SingletonWindow = new SingletonWindow<SingletonWin>();
        [CommandMeta("SingletonWindow", category: "test")]
        public static void TestSingletonWindow()
        {
            SingletonWindow.Show(()=>new SingletonWin("初始"), win =>win.Content="刷新了");
        }
        public class SingletonWin : Window
        {
            public SingletonWin(string content)
            {
                this.Content = content;
            }
        }
    }

   
}
