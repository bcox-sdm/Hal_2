using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using Essentium3D.DeD.TestHMI.ViewModels;
using Microsoft.Win32;
using System.Windows.Controls;

namespace Essentium3D.DeD.TestHMI.Views
{
    /// <summary>
    /// Interaction logic for MachineSetupPage.xaml
    /// </summary>
    public partial class MachineSetupPage : Page, IDescribe
    {
        public MachineSetupPage()
        {
            InitializeComponent();
            this.DataContext = ViewModelStorage.MainViewModel;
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

        public string Describe(string Preface)
        {
            return $"{Preface}SetupPage";
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox ThisBox = sender as ComboBox;
            if (ThisBox != null)
            {
                switch (ThisBox.SelectedIndex)
                {
                    case 0:
                        RoundCoupon.Visibility = System.Windows.Visibility.Visible;
                        VerticalPlateCoupon.Visibility = System.Windows.Visibility.Hidden;
                        PlateCoupon.Visibility = System.Windows.Visibility.Hidden;
                        break;
                    case 1:
                        RoundCoupon.Visibility = System.Windows.Visibility.Hidden;
                        VerticalPlateCoupon.Visibility = System.Windows.Visibility.Visible;
                        PlateCoupon.Visibility = System.Windows.Visibility.Hidden;
                        break;
                    case 2:
                        RoundCoupon.Visibility = System.Windows.Visibility.Hidden;
                        VerticalPlateCoupon.Visibility = System.Windows.Visibility.Hidden;
                        PlateCoupon.Visibility = System.Windows.Visibility.Visible;
                        break;
                    default:
                            throw new Exception("Nonexistant coupon selected");
                }
            }
        }
    }
}
