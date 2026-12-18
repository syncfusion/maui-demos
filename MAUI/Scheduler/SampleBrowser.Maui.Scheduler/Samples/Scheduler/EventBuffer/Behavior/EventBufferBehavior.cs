namespace SampleBrowser.Maui.Scheduler.SfScheduler
{
    using Microsoft.Maui.Controls;
    using SampleBrowser.Maui.Base;
    using Syncfusion.Maui.Scheduler;

    /// <summary>
    /// Hides the resource header title ("Operating Rooms / Surgery Suites") in the Day view.
    /// </summary>
    internal class EventBufferBehavior : Behavior<SampleView>
    {
        private SfScheduler? scheduler;

        private string? headerTitle;

        protected override void OnAttachedTo(SampleView bindable)
        {
            base.OnAttachedTo(bindable);
            this.scheduler = bindable.Content.FindByName<SfScheduler>("Scheduler");
            if (this.scheduler == null)
            {
                return;
            }

            this.headerTitle = this.scheduler.ResourceView?.HeaderTitle;
            this.scheduler.ViewChanged += this.OnSchedulerViewChanged;
            this.UpdateHeaderTitle(this.scheduler.View);
        }

        protected override void OnDetachingFrom(SampleView bindable)
        {
            base.OnDetachingFrom(bindable);
            if (this.scheduler != null)
            {
                this.scheduler.ViewChanged -= this.OnSchedulerViewChanged;
                this.scheduler = null;
            }
        }

        private void OnSchedulerViewChanged(object? sender, SchedulerViewChangedEventArgs e)
        {
            this.UpdateHeaderTitle(e.NewView);
        }

        private void UpdateHeaderTitle(SchedulerView view)
        {
            if (this.scheduler?.ResourceView == null)
            {
                return;
            }

            this.scheduler.ResourceView.HeaderTitle = view == SchedulerView.Day ? string.Empty : this.headerTitle;
        }
    }
}
