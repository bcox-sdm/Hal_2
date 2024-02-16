using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using System.Windows.Controls;
using System.Windows.Input;

namespace Essentium3D.DeD.TestHMI.UserControls
{
    /// <summary>
    /// Interaction logic for Movement.xaml
    /// </summary>
    public partial class Movement : UserControl
    {
        public Movement()
        {
            InitializeComponent();
        }

        private void ExtruderDistance_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var list = sender as ListBox;
            if (list != null)
            {
                string s = list.SelectedValue.ToString();
            }
        }
    }
}
