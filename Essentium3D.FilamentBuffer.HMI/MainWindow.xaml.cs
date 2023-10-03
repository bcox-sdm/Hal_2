using Essentium3D.SmartFeeder.Enums;
using Essentium3D.SmartFeeder.HMI.ViewModel;
using Essentium3D.SmartFeeder.Models;
using Microsoft.AspNetCore.Authentication.OAuth.Claims;
using Stateless.Graph;
using System;
using System.Collections.Generic;
using System.IO;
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

namespace Essentium3D.SmartFeeder.HMI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowVM();
            Closing += Main_Windows_Closing;

            // Create a FileStream with mode CreateNew  
            FileStream stream = new FileStream("StateMachineDiagram.txt", FileMode.Create);
            // Create a StreamWriter from FileStream  
            using (StreamWriter writer = new StreamWriter(stream))
            {
                writer.WriteLine("http://www.webgraphviz.com/");

                CanisterState ReportState = CanisterState.Empty;
                writer.WriteLine($"{UmlDotGraph.Format(new CanisterStateMachine(0, (s) => true, (s) => true, ref ReportState).GetInfo())}");

            }


        }

#nullable disable
        private void Main_Windows_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (e != null)
            {
                ((MainWindowVM)DataContext).SmartFeeder.Disconnect();
                ((MainWindowVM)DataContext).SmartFeeder.Dispose();
            }
        }
#nullable restore
    }
}
