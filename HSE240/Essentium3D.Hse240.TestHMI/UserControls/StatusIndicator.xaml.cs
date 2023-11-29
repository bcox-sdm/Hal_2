using System;
using System.Collections.Generic;
using System.ComponentModel;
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

namespace Essentium3D.Hse240.TestHMI.UserControls
{
    /// <summary>
    /// Interaction logic for StatusIndicator.xaml
    /// </summary>
    public partial class StatusIndicator : UserControl, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        /// <summary>
        /// Handles when a property changes
        /// </summary>
        /// <param name="propertyName">The changing property</param>
        internal void NotifyPropertyChanged(String propertyName) =>
           PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public StatusIndicator()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
         "TouchSensor", typeof(bool), typeof(StatusIndicator), new PropertyMetadata(false, OnSensorChanged));

        /// <summary>
        /// Handles a change in the sensor(s)
        /// </summary>
        /// <param name="sender">Who calls the method</param>
        /// <param name="e">Method parameters</param>
        private static void OnSensorChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            StatusIndicator aux = sender as StatusIndicator;
            switch (e.Property.Name)
            {
                case "TouchSensor":
                    if ((bool)e.NewValue)
                        aux.Indicator.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64ff6c"));
                    else
                        aux.Indicator.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#c8ced9"));
                    break;

            }
        }

        public bool TouchSensor
        {
            get
            {
                if (GetValue(TextProperty) == null)
                {
                    return false;
                }
                return (bool)GetValue(TextProperty);
            }
            set
            {
                SetValue(TextProperty, value);

            }
        }
    }
}
