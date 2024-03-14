using Common.Events;
using Common.GatedEvents;
using Essentium3D.DeD.TestHMI.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace Essentium3D.DeD.TestHMI.Views
{
    /// <summary>
    /// Interaction logic for InitializingPage.xaml
    /// </summary>
    public partial class InitializingPage : Page, IDescribe
    {
        public InitializingPage()
        {
            InitializeComponent();

            this.DataContext = ViewModelStorage.MainViewModel;
        }

        private void ReInitialize_Click(object sender, RoutedEventArgs e)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<BaseArgs>(this, CommonEvents.SoftInit));
        }

        public string Describe(string Preface = "")					// Describes this model for use in a log file
        {
            return "InitializingPage";
        }
    }
}
