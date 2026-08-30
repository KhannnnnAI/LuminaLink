using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace ui_avalonia.Converters
{
    /// <summary>
    /// Converter to return DrawingGroup directly for use in DrawingPresenter.
    /// This enables the GeometryDrawing inside the DrawingGroup to participate in the visual tree
    /// and correctly resolve {DynamicResource TextPrimary} bindings.
    /// </summary>
    public class ResourceKeyToDrawingConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string key && !string.IsNullOrWhiteSpace(key))
            {
                return SvgConvert.GetLogo(key);
            }
            return null;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
