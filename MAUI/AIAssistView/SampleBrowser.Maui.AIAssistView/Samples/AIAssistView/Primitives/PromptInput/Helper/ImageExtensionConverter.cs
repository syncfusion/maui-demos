using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Returns true when a file extension is an image type. The attachment DataTemplate uses it
    /// to show either the image thumbnail or the file card, so one template serves both kinds.
    /// Pass ConverterParameter=Invert to get the file-card visibility.
    /// </summary>
    public class ImageExtensionConverter : IValueConverter
    {
        private static readonly string[] ImageExtensions = { ".png", ".jpg", ".jpeg", ".gif", ".bmp", ".webp" };

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            bool isImage = value is string extension
                && Array.Exists(ImageExtensions, e => e.Equals(extension, StringComparison.OrdinalIgnoreCase));
            return parameter is "Invert" ? !isImage : isImage;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }
}
