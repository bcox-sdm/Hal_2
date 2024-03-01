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
