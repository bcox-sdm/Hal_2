using Essentium3D.DesktopApps.Domain;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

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
            if ( notification.ActionTaken)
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
            if (this.Notification != null)
            {
                this.Notification.ActionTaken = true;
                btn_Action.Visibility = Visibility.Collapsed;

                if (!this.Notification.Resolved && this.Notification.Action is not null)
                {
                    this.Notification.Action();
                }

                if (this.Notification.Dismiss is not null)
                {
                    this.Notification.Dismiss();
                }
            }
        }
    }
}
