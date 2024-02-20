using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using Essentium3D.DeD.TestHMI.ViewModels;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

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
            CommonEvents.Processor.AddTask(new TaskEvent<BaseArgs>(this, CommonEvents.SoftInit, null,
                                           new TaskEvent<BaseArgs>(this, CommonEvents.Connect)));
        }

        public string Describe(string Preface = "")					// Describes this model for use in a log file
        {
            return "InitializingPage";
        }
    }
}
