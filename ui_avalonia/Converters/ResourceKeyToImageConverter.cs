using Avalonia;
using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace ui_avalonia.Converters
{
    /// <summary>
    /// Converter MVVM thuần túy: chỉ tra cứu DrawingGroup từ ResourceDictionary.
    /// Không dùng Skia, không load file, không gây deadlock.
    /// </summary>
    public class ResourceKeyToImageConverter : IValueConverter
    {
        // Fallback icon tĩnh — parse 1 lần duy nhất khi class được load
        private static readonly Geometry FallbackGeometry =
            Geometry.Parse("M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm-1 14.5v-9l6 4.5-6 4.5z");

        private static readonly DrawingImage FallbackImage =
            new() { Drawing = new GeometryDrawing { Geometry = FallbackGeometry, Brush = Brushes.Gray } };

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string key && !string.IsNullOrWhiteSpace(key))
            {
                // Tra cứu DrawingGroup dạng C# compiled tĩnh để đạt hiệu năng 60FPS tuyệt đối
                var dg = SvgConvert.GetLogo(key);
                if (dg != null)
                {
                    return new DrawingImage { Drawing = dg };
                }

                // Nếu không tìm thấy key, trả về fallback tĩnh
                return FallbackImage;
            }

            return null;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
