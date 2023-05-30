using Essentium3D.DesktopApps.Domain;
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
    /// Interaction logic for NotificationView.xaml
    /// </summary>
    public partial class NotificationView : UserControl
    {
        public NotificationView()
        {
            InitializeComponent();
            
        }

        public static readonly DependencyProperty NotificationProperty = DependencyProperty.Register(
                                                "Notification", typeof(Notification), typeof(NotificationView), new UIPropertyMetadata(null, OnPropertyChangedCallBack));
        public Notification Notification
        {
            get => (Notification)GetValue(NotificationProperty);
            set => SetValue(NotificationProperty, value);
        }


        private static void OnPropertyChangedCallBack(
           DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            NotificationView aux = sender as NotificationView;
            if (e.NewValue is null)
            {
                return;
            }
            aux.ValidateType(e.NewValue as Notification);
        }

        private void ValidateType(Notification notification)
        {
            btn_Action.Visibility = Visibility.Visible;
            if (notification.Type == NotificationType.Information)
            {
                btn_Action.Visibility = Visibility.Collapsed;
            }

        }

        public ICommand OkCommand => _OkCommand;
        private DelegateCommand _OkCommand;


        public async Task OkMethod(object obj)
        {
            
        }

        private void btn_Action_Click(object sender, RoutedEventArgs e)
        {
            btn_Action.Visibility = Visibility.Collapsed;
            if (this.Notification is null)
            {
                return;
            }
            if (this.Notification.Action is not null) {
                this.Notification.Action();
            }
        }
    }
}
