using Essentium3D.SmartFeeder.Enums;
using Essentium3D.SmartFeeder.HMI.ViewModel;
using Essentium3D.SmartFeeder.Models;
using Stateless.Graph;
using System.IO;
using System.Windows;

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
