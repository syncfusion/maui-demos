using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Scheduler;
using Syncfusion.Maui.Sliders;

namespace SampleBrowser.Maui.Scheduler.SfScheduler
{
    /// <summary>
    /// Interaction logic for TimelineViews.xaml
    /// </summary>
    public partial class TimelineViews : SampleView
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TimelineViews" /> class.
        /// </summary>
        public TimelineViews()
        {
            InitializeComponent();
        }

        private void OnAppointmentHeightValueChanged(object? sender, SliderValueChangedEventArgs e)
        {
            if (sender is not SfSlider slider)
            {
                return;
            }

            double appointmentHeight = Math.Round(slider.Value);

            this.appointmentHeightValueLabel.Text =
                appointmentHeight.ToString("0");

            this.Scheduler.TimelineView.AppointmentHeight =
                appointmentHeight;
        }

        private void OnViewChanged(object? sender, SchedulerViewChangedEventArgs args)
        {
            if (args.OldView == args.NewView)
            {
                return;
            }

            if (args.NewView == SchedulerView.TimelineMonth || args.NewView == SchedulerView.TimelineDay)
            {
                Scheduler.TimelineView.TimeIntervalWidth = 150;
            }
            else
            {
                if (DeviceInfo.Platform == DevicePlatform.iOS || DeviceInfo.Platform == DevicePlatform.MacCatalyst)
                {
                    this.Scheduler.TimelineView.TimeIntervalWidth = 60;
                }
                else
                {
                    this.Scheduler.TimelineView.TimeIntervalWidth = 50;
                }
            }
        }
    }
}
