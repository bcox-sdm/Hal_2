using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Essentium3D.DeD.TestHMI.Converters
{
    [ValueConversion(typeof(int), typeof(Brush))]
    public class IntToYellowBlueConverter : IValueConverter
    {
        private static SolidColorBrush color = new SolidColorBrush(Color.FromArgb(0xff, 0x2B, 0x6D, 0xB6));
        private static SolidColorBrush yellow = new SolidColorBrush(Colors.Yellow);

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var source = (int)value;
            if (int.TryParse((string)parameter, out int desired))
            {
                return source == desired ? yellow : color;
            }
            else
                return color;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
