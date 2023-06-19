using CommonApp;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Essentium3D.Hse240.TestHMI.UserControls.Notifications
{
    /// <summary>
    /// Interaction logic for NotificationContainer.xaml
    /// </summary>
    public partial class NotificationContainer : UserControl, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
        public NotificationContainer()
        {
            InitializeComponent();
            
        }

        public static readonly DependencyProperty NotificationsProperty = DependencyProperty.Register(
                                                "Notifications", typeof(List<Notification>),typeof(NotificationContainer), new PropertyMetadata(null, OnPropertyChangedCallBack));
        public List<Notification> Notifications
        {
            get => (List<Notification>)GetValue(NotificationsProperty);
            set => SetValue(NotificationsProperty, value);
        }

        private static void OnPropertyChangedCallBack(
           DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            NotificationContainer aux = sender as NotificationContainer;
            if (e.NewValue is null)
            {
                return;
            }
            aux.Notifications = (List<Notification>)e.NewValue;
            aux.OnPropertyChanged("Notifications");
        }
    }
}
