using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace Essentium3D.Hse240.TestHMI.UserControls.Notifications
{
    /// <summary>
    /// Interaction logic for NotificationContainer.xaml
    /// </summary>
    public partial class NotificationContainer : UserControl
    {
        public NotificationContainer()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty NotificationsProperty = DependencyProperty.Register(
                                                "Notifications", typeof(ObservableCollection<Notification>),typeof(NotificationContainer)  );
        public ObservableCollection<Notification> Notifications
        {
            get => (ObservableCollection<Notification>)GetValue(NotificationsProperty);
            set => SetValue(NotificationsProperty, value);
        }


    }
}
