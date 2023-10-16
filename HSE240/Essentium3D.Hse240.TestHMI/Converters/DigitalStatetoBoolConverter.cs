using System;
using System.Globalization;
using System.Windows.Data;
using Common.Events;

namespace Essentium3D.Hse240.TestHMI.Converters
{
    [ValueConversion(typeof(eDigitalState), typeof(bool))]
    public class DigitalStateToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var source = (eDigitalState)value;
            return (source == eDigitalState.True);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var source = (bool)value;
            return (source ? eDigitalState.True : eDigitalState.False);
        }
    }
}
