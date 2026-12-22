namespace SampleBrowser.Maui.Scheduler.SfScheduler
{
    using Microsoft.Maui.Controls;
    using SampleBrowser.Maui.Base;
    using Syncfusion.Maui.Buttons;
    using Syncfusion.Maui.Scheduler;

    internal class ResourceViewBehavior : Behavior<SampleView>
    {
        /// <summary>
        /// the scheduler object.
        /// </summary>
        private SfScheduler? scheduler;

        private SfSwitch? stickyResourceSwitch;

        private void OnSchedulerLoaded(object? sender, EventArgs e)
        {
            if (this.scheduler == null)
            {
                return;
            }

            this.scheduler.Loaded -= this.OnSchedulerLoaded;
            if (this.stickyResourceSwitch?.IsOn != true)
            {
                this.scheduler.ResourceView.StickyResourceIds?.Clear();
            }
        }

        /// <summary>
        /// Holds the Robert resource (Id "0") at the top when enabled.
        /// </summary>
        private void OnStickyResourceSwitchStateChanged(object? sender, SwitchStateChangedEventArgs e)
        {
            if (this.scheduler?.ResourceView == null)
            {
                return;
            }

            var ids = this.scheduler.ResourceView.StickyResourceIds;
            if (ids == null)
            {
                ids = new System.Collections.ObjectModel.ObservableCollection<object>();
                this.scheduler.ResourceView.StickyResourceIds = ids;
            }

            ids.Clear();
            if (e.NewValue == true)
            {
                ids.Add("0");
            }
        }

        /// <summary>
        /// Begins when the behavior attached to the view 
        /// </summary>
        /// <param name="bindable">bindable value.</param>
        protected override void OnAttachedTo(SampleView bindable)
        {
            base.OnAttachedTo(bindable);
            this.scheduler = bindable.Content.FindByName<SfScheduler>("Scheduler");
            this.scheduler.ViewChanged += this.OnSchedulerViewChanged;
            //// The scheduler creates its sticky header view only when sticky ids exist while the resource header is built.
            //// Seed the id here so the view exists, then clear it after load when the switch is off.
            this.scheduler.Loaded += this.OnSchedulerLoaded;
            this.stickyResourceSwitch = bindable.Content.FindByName<SfSwitch>("stickyResourceSwitch");
            if (this.stickyResourceSwitch != null)
            {
                this.stickyResourceSwitch.StateChanged += this.OnStickyResourceSwitchStateChanged;
            }
        }


        /// <summary>
        /// Invokes on scheduler view type changed.
        /// </summary>
        /// <param name="sender">The scheduler object.</param>
        /// <param name="e">The scheduler view changed event args.</param>
        private void OnSchedulerViewChanged(object? sender, SchedulerViewChangedEventArgs e)
        {
            if (e.OldView == e.NewView || this.scheduler == null)
            {
                return;
            }

            if (e.NewView == SchedulerView.TimelineMonth || e.NewView == SchedulerView.TimelineDay)
            {
                this.scheduler.TimelineView.TimeIntervalWidth = 150;
            }
            else
            {
                if (DeviceInfo.Platform == DevicePlatform.iOS || DeviceInfo.Platform == DevicePlatform.MacCatalyst)
                {
                    this.scheduler.TimelineView.TimeIntervalWidth = 60;
                }
                else
                {
                    this.scheduler.TimelineView.TimeIntervalWidth = 50;
                }
            }
        }

        /// <summary>
        /// Begins when the behavior detaching from the view. 
        /// </summary>
        /// <param name="bindable">bindable value.</param>
        protected override void OnDetachingFrom(SampleView bindable)
        {
            base.OnDetachingFrom(bindable);
            if (this.stickyResourceSwitch != null)
            {
                this.stickyResourceSwitch.StateChanged -= this.OnStickyResourceSwitchStateChanged;
                this.stickyResourceSwitch = null;
            }

            if (this.scheduler != null)
            {
                this.scheduler.ViewChanged -= this.OnSchedulerViewChanged;
                this.scheduler = null;
            }
        }
    }
}
