using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace PiecewiseFunctionApp.Converters
{
    public class AlternatingRowConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (parameter is int index)
            {
                return index % 2 == 0
                    ? new SolidColorBrush(Colors.Transparent)
                    : new SolidColorBrush(Color.Parse("#20FFFFFF"));
            }
            return new SolidColorBrush(Colors.Transparent);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}