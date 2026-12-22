namespace SampleBrowser.Maui.Scheduler.SfScheduler
{
    /// <summary>
    /// Represents a hospital department shown as a Scheduler resource.
    /// </summary>
    public class Department
    {
        public string Name { get; set; } = string.Empty;

        public object? Id { get; set; }

        public Brush Background { get; set; } = Brush.Transparent;

        public Brush Foreground { get; set; } = Brush.White;

        public string ImageName { get; set; } = string.Empty;
    }
}
