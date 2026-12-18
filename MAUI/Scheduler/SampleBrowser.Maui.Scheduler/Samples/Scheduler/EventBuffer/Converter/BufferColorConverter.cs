using System.Globalization;
using Syncfusion.Maui.Scheduler;

namespace SampleBrowser.Maui.Scheduler.SfScheduler
{
    /// <summary>
    /// Returns a lighter tint of the owning appointment color for the buffer band.
    /// </summary>
    public class BufferColorConverter : IValueConverter
    {
        private const float Lightness = 0.6f;

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            Color source = Colors.LightGray;
            if (value is SchedulerBufferInfo info && info.Appointment != null)
            {
                if (info.Appointment.Background is SolidColorBrush appointmentBrush)
                {
                    source = appointmentBrush.Color;
                }
                else if (info.Appointment.DataItem is Procedure procedure && procedure.Background is SolidColorBrush procedureBrush)
                {
                    source = procedureBrush.Color;
                }
            }

            Color tint = new Color(
                source.Red + ((1f - source.Red) * Lightness),
                source.Green + ((1f - source.Green) * Lightness),
                source.Blue + ((1f - source.Blue) * Lightness));

            return targetType == typeof(Brush) ? new SolidColorBrush(tint) : tint;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
