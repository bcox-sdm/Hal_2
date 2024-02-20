using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using Essentium3D.DeD.TestHMI.ViewModels;
using System.Windows;
using System.Windows.Controls;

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
            this.DataContext = ViewModelStorage.MainViewModel.PrintingPageVM;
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
