using System.Collections.ObjectModel;

namespace SampleBrowser.Maui.Scheduler.SfScheduler
{
    /// <summary>
    /// Represents a scheduled procedure with buffer minutes
    /// before and after the procedure.
    /// </summary>
    public class Procedure
    {
        public string EventName { get; set; } = string.Empty;

        public DateTime From { get; set; }

        public DateTime To { get; set; }

        public Brush Background { get; set; } =
            Brush.Transparent;

        /// <summary>
        /// Gets or sets the buffer duration before the
        /// appointment, in minutes.
        /// </summary>
        public int BufferBefore { get; set; }

        /// <summary>
        /// Gets or sets the buffer duration after the
        /// appointment, in minutes.
        /// </summary>
        public int BufferAfter { get; set; }

        public ObservableCollection<object> Resources { get; set; } =
            new ObservableCollection<object>();
    }
}