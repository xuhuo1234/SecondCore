using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using SecondCore.Components;
using SecondCore.Controls;

namespace SecondCoreTest.Controls
{
    /// <summary>
    /// WinTreeGrid.xaml 的交互逻辑
    /// </summary>
    [CommandMeta("TreeGrid", category: "test")]
    public partial class WinTreeGrid : Window
    {
        public WinTreeGrid()
        {
            InitializeComponent();
            BindingDataSource();
        }

        private TreeGridCollection m_Collection;
        public void BindingDataSource()
        {
             m_Collection = new TreeGridCollection();
            for (int i = 0; i < 3; i++)
            {
                var treeItem = new TestItem();
                treeItem.Name = i.ToString();
                treeItem.Age = i * 10;
                for (int j = 0; j < 5; j++)
                {
                    var child = new TestItem();
                    child.Name = j.ToString();
                    child.Age = j * 10;
                    treeItem.Nodes.Add(child);
                }

                m_Collection.Add(treeItem);
            }

            //treeGrid.ItemsSource = m_Collection.FlatModel;
            treeGrid.TreeItems = m_Collection;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            m_Collection.Add(new TestItem(){Name="test"});
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            m_Collection[0].Nodes.Add(new TestItem() { Name = "cc" });
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            m_Collection[0].Nodes[0].Nodes.Add(new TestItem() { Name = "kk" });
        }
    }


    public class TestItem : TreeGridItem
    {

        public TestItem()
        {
            IsExpanded = false;
        }
        //public string Name { get; set; }
        public int Age { get; set; }
    }
}
