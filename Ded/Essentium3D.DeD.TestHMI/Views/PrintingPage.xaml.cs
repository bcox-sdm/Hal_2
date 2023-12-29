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
    /// Interaction logic for PrintingPage.xaml
    /// </summary>
    public partial class PrintingPage : Page, IDescribe
    {
        public PrintingPage()
        {
            InitializeComponent();
            this.DataContext = ViewModelStorage.MainViewModel;
        }

        private void Print_Click(object sender, RoutedEventArgs e)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<BaseArgs>(this, AppEvents.Print));
        }

        private void Pause_Click(object sender, RoutedEventArgs e)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<BaseArgs>(this, AppEvents.PausePrint));
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<BaseArgs>(this, AppEvents.CancelPrint));
        }

        private void Resume_Click(object sender, RoutedEventArgs e)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<BaseArgs>(this, AppEvents.ResumePrint));
        }

        public string Describe(string Preface)
        {
            return $"{Preface}PrintingPage";
        }
    }
}
