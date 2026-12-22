using System.Globalization;

namespace SampleBrowser.Maui.Scheduler.SfScheduler
{
    /// <summary>
    /// Shows the header title content only when the title text is not empty.
    /// </summary>
    public class TitleVisibilityConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return !string.IsNullOrEmpty(value as string);
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
