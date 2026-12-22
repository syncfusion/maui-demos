using System.Globalization;

namespace SampleBrowser.Maui.Scheduler.SfScheduler
{
    /// <summary>
    /// Converts the Scheduler buffer duration into minutes.
    /// </summary>
    public class BufferDurationConverter : IValueConverter
    {
        public object Convert(
            object? value,
            Type targetType,
            object? parameter,
            CultureInfo culture)
        {
            if (value is TimeSpan timeSpan)
            {
                return $"{timeSpan.TotalMinutes:0} min";
            }

            if (value is int integerMinutes)
            {
                return $"{integerMinutes} min";
            }

            if (value is double doubleMinutes)
            {
                return $"{doubleMinutes:0} min";
            }

            if (value is float floatMinutes)
            {
                return $"{floatMinutes:0} min";
            }

            return string.Empty;
        }

        public object ConvertBack(
            object? value,
            Type targetType,
            object? parameter,
            CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}