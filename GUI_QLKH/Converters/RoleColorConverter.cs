using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace GUI_QLKH.Converters
{
    public class RoleColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string role)
            {
                if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) || 
                    string.Equals(role, "Quản trị viên", StringComparison.OrdinalIgnoreCase))
                {
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1890FF")); // Blue
                }
                if (string.Equals(role, "Manager", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(role, "Quản lý", StringComparison.OrdinalIgnoreCase))
                {
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#722ED1")); // Purple
                }
            }
            // Staff/Employee default
            return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#52C41A")); // Green
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
