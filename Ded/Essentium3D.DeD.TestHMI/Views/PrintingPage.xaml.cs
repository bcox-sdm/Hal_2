using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using Essentium3D.DeD.TestHMI.ViewModels;
using Microsoft.Win32;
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

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog();

            // Set the properties of the dialog
            openFileDialog.Title = "Select Gcode or NC file";
            openFileDialog.Filter = "Gcode Files (*.gcode)|*.gcode|NC Files (*.nc)|*.nc";
            openFileDialog.Multiselect = false;

            // Show the dialog and process the result
            if (openFileDialog.ShowDialog() == true)
            {
                // Get the selected file path
                string filePath = openFileDialog.FileName;
                CommonEvents.Processor.AddTask(new TaskEvent<StringArgs>(this, AppEvents.SelectFile, new StringArgs() { S = filePath }));
            }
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
