using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace ui_avalonia.Converters
{
    public class IconSizeConverter : IValueConverter
    {
        public static readonly IconSizeConverter Instance = new();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is double fontSize)
            {
                // Add 6 pixels of extra bounds size to prevent clipping of overhanging vector icon bounds
                return fontSize + 6.0;
            }
            return value;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}