using Essentium3D.Hse240.TestHMI.Models;
using Essentium3D.Hse240.TestHMI.ViewModels;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Essentium3D.Hse240.TestHMI.Views
{
    /// <summary>
    /// Interaction logic for AboutPage.xaml
    /// </summary>
    public partial class AboutPage : Page
    {
        public AboutPage()
        {
            InitializeComponent();
            this.DataContext = ViewModelStorage.MainViewModel;
            ViewModelStorage.MainViewModel.UpdateVersions();
        }



        /// <summary>
        /// Handles the mouse double click on configuration file
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void treeViewConfig_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
           
            try
            {
                var mainItem = (TreeViewItem)sender;

                lbTest.Content = mainItem.Header;
                if (mainItem.Items.Count > 0)
                {
                    foreach (TreeViewItem item in mainItem.Items)
                    {
                        if(item.Tag != null)
                        {
                            Process.Start("notepad", item.Tag.ToString());
                        }
                    }
                }
                else
                {
                    Process.Start("notepad", mainItem.Tag.ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening file\n {ex}");
            }

        }

        private void treeViewConfig_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {

            lbTest.Content = "SelectedItemChange";
        }

        private void TreeViewItem_MouseEnter(object sender, MouseEventArgs e)
        {

            TreeViewItem item = sender as TreeViewItem;
            if (item == e.OriginalSource)
            {
                lbTest.Content = item.Header;
                Console.WriteLine(item.Items.Count);
            }
            else
            {
                lbTest.Content = item.Header;
                Console.WriteLine(item.Header);
                Console.WriteLine(item.Items.Count);
            }
        }

        private void TreeViewItem_Selected(object sender, RoutedEventArgs e)
        {
            TreeViewItem item = sender as TreeViewItem;
            if (item == e.OriginalSource)
            {
                lbTest.Content = item.Header;
                Console.WriteLine(item.Items.Count);
            }
            else
            {
                Console.WriteLine("Parent of selected");
                Console.WriteLine(item.Header);
                Console.WriteLine(item.Items.Count);
            }
        }
    }
}
