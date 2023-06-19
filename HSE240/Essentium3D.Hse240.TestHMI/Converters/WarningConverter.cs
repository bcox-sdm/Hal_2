using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Essentium3D.Hse240.TestHMI.Converters
{
    [ValueConversion(typeof(Boolean), typeof(Style))]
    public class WarningConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var source = (bool)value;
            if (source)
            {
                return Application.Current.TryFindResource("MaterialDesignRaisedSecondaryButton") as Style;  
            }
            return Application.Current.TryFindResource("MaterialDesignRaisedButton") as Style;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
