using System.Globalization;
using System.Windows.Data;

namespace Essentium3D.DeD.TestHMI.Converters
{
    [ValueConversion(typeof(int), typeof(bool))]
    public class IntToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var source = (int)value;
            if (int.TryParse((string)parameter, out int desired))
            {
                return source == desired;
            }
            else
                return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
