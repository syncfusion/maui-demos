namespace SampleBrowser.Maui.Scheduler.SfScheduler
{
    using SampleBrowser.Maui.Base;
    using Syncfusion.Maui.Buttons;
    using Syncfusion.Maui.Scheduler;
    using Syncfusion.Maui.Sliders;
    using Scheduler = Syncfusion.Maui.Scheduler.SfScheduler;

    internal class DragAndDropBehavior : Behavior<SampleView>
    {
        private Scheduler? scheduler;

        private List<SfRadioButton>? radioButtons;

        private int selectedIndex = 1;

        /// <inheritdoc/>
        protected override void OnAttachedTo(SampleView sampleView)
        {
            base.OnAttachedTo(sampleView);

            this.scheduler = sampleView.Content.FindByName<SfScheduler>("dragAndDrop");
            this.radioButtons = new List<SfRadioButton>
            {
                sampleView.Content.FindByName<SfRadioButton>("option1"),
                sampleView.Content.FindByName<SfRadioButton>("option2"),
                sampleView.Content.FindByName<SfRadioButton>("option3")
            };

            if (this.scheduler != null)
            {
                this.scheduler.DaysView.TimeInterval = new TimeSpan(0, 30, 0);

                this.scheduler.DaysView.TimeFormat = "HH:mm";

                scheduler.AppointmentDrop += OnSchedulerAppointmentDrop;
            }

            if (this.radioButtons != null)
            {
                foreach (var item in this.radioButtons)
                {
                    item.StateChanged += OnRadioButtonStateChanged;
                }
            }
        }

        private void OnRadioButtonStateChanged(object? sender, StateChangedEventArgs e)
        {
            var radioButtonText = (sender as SfRadioButton)?.Text;

            if (scheduler == null || e.IsChecked != true)
            {
                return;
            }

            if (string.Equals(radioButtonText, "Default"))
            {
                this.selectedIndex = 0;
            }
            else if (string.Equals(radioButtonText, "15 minutes"))
            {
                this.selectedIndex = 1;
            }
            else if (string.Equals(radioButtonText, "30 minutes"))
            {
                this.selectedIndex = 2;
            }
        }

        private void OnSchedulerAppointmentDrop(object? sender, AppointmentDropEventArgs e)
        {
            if (scheduler != null && scheduler.View != SchedulerView.Month)
            {
                if (selectedIndex == 1)
                {
                    var dropTime = e.DropTime.Minute % 15;
                    e.DropTime = e.DropTime.AddMinutes(-dropTime + (dropTime <= 8 ? 0 : 15));
                }
                else if (selectedIndex == 2)
                {
                    var dropTime = e.DropTime.Minute % 30;
                    e.DropTime = e.DropTime.AddMinutes(-dropTime + (dropTime <= 15 ? 0 : 30));
                }
            }
        }

        /// <inheritdoc/>
        protected override void OnDetachingFrom(SampleView sampleView)
        {
            base.OnDetachingFrom(sampleView);

            if (this.scheduler != null)
            {
                scheduler.AppointmentDrop -= OnSchedulerAppointmentDrop;
            }

            if (this.radioButtons != null)
            {
                foreach (var item in this.radioButtons)
                {
                    item.StateChanged -= OnRadioButtonStateChanged;
                }

                this.radioButtons = null;
            }
        }
    }
}