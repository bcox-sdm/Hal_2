using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Essentium3D.DeD.TestHMI.Converters
{
    [ValueConversion(typeof(bool), typeof(Brush))]
    public class BoolToColorConverter : IValueConverter
    {
        private static SolidColorBrush color = new SolidColorBrush(Color.FromArgb(0xff, 0x2B, 0x6D, 0xB6));

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var source = (bool)value;
            if (source)
                return parameter;
            else
                return color;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
