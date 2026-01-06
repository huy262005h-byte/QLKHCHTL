using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace GUI_QLKH.Converters
{
    public class BooleanToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isActive && isActive)
            {
                // Green for Active
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#52C41A")); 
            }
            // Red/Grey for Inactive
            return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF4D4F"));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
