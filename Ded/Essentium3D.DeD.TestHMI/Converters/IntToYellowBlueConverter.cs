using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Essentium3D.DeD.TestHMI.Converters
{
    [ValueConversion(typeof(int), typeof(Brush))]
    public class IntToYellowBlueConverter : IValueConverter
    {
        private static Color color = Color.FromArgb(0xff, 0x2B, 0x6D, 0xB6);

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var source = (int)value;
            if (int.TryParse((string) parameter, out int desired))
                return new SolidColorBrush(source == desired ? Colors.Yellow : color);
            else
                return Colors.LightBlue;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
