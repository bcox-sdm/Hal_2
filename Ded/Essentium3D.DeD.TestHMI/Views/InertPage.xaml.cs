using Common.GatedEvents;
using Essentium3D.DeD.TestHMI.ViewModels;
using System.Windows.Controls;

namespace Essentium3D.DeD.TestHMI.Views
{
    /// <summary>
    /// Interaction logic for Page1.xaml
    /// </summary>
    public partial class InertPage : Page, IDescribe
    {
        public InertPage()
        {
            InitializeComponent();
            this.DataContext = ViewModelStorage.MainViewModel;
        }
        public string Describe()
        {
            return "InertPage";
        }

    }
}
