namespace SampleBrowser.Maui.Scheduler.SfScheduler
{
    using System;
    using Microsoft.Maui.Controls;
    using System.Collections.Generic;
    using SampleBrowser.Maui.Base;
    using Syncfusion.Maui.Buttons;
    using Syncfusion.Maui.Inputs;
    using Syncfusion.Maui.Scheduler;

    /// <summary>
    /// Getting started Behavior class
    /// </summary>
    internal class GettingStartedBehavior : Behavior<SampleView>
    {
        /// <summary>
        /// schedule initialize
        /// </summary>
        private SfScheduler? scheduler;

        /// <summary>
        /// The customized order applied when the "Customizable View Order" switch is on.
        /// The scheduler appends any missing entries from <see cref="SfScheduler.AllowedViews"/> in enum
        /// order, so this list only needs to cover the entries whose position should change
        /// from the default.
        /// </summary>
        private static readonly IList<SchedulerViews> CustomAllowedViewOrder = new List<SchedulerViews>
        {
            SchedulerViews.Month,
            SchedulerViews.Agenda,
            SchedulerViews.TimelineDay,
            SchedulerViews.TimelineWeek,
            SchedulerViews.TimelineWorkWeek,
            SchedulerViews.TimelineMonth,
            SchedulerViews.Week,
            SchedulerViews.WorkWeek,
        };

        /// <summary>
        /// The visible days switch.
        /// </summary>
        private SfSwitch? visibleDaysSwitch;

        /// <summary>
        /// The currenttime indicator switch.
        /// </summary>
        private SfSwitch? currentTimeIndicatorSwitch;

        /// <summary>
        /// The show current time label switch.
        /// </summary>
        private SfSwitch? showTimeSwitch;

        /// <summary>
        /// The show indicator on previous dates switch.
        /// </summary>
        private SfSwitch? showPreviousDatesSwitch;

        /// <summary>
        /// The indicator on top switch.
        /// </summary>
        private SfSwitch? onTopSwitch;

        /// <summary>
        /// The show time grid.
        /// </summary>
        private Grid? showTimeGrid;

        /// <summary>
        /// The show previous dates grid.
        /// </summary>
        private Grid? showPreviousDatesGrid;

        /// <summary>
        /// The on top grid.
        /// </summary>
        private Grid? onTopGrid;

        /// <summary>
        /// The weekNumber switch.
        /// </summary>
        private SfSwitch? weekNumberSwitch;

        /// <summary>
        /// The allow view navigation switch
        /// </summary>
        private SfSwitch? allowViewNavigationSwitch;

        /// <summary>
        /// The datePickerButton switch.
        /// </summary>
        private SfSwitch? datePickerButtonSwitch;

        /// <summary>
        /// The show all day switch.
        /// </summary>
        private SfSwitch? showAllDaySwitch;

        /// <summary>
        /// The allowed view order switch.
        /// </summary>
        private SfSwitch? allowedViewOrderSwitch;

        /// <summary>
        /// The navigation direction Picker
        /// </summary>
        private SfComboBox? navigationDirectionPicker;

        /// <summary>
        /// The visible days grid.
        /// </summary>
        private Grid? visibleDaysGrid;

        /// <summary>
        /// The current time indicator grid.
        /// </summary>
        private Grid? currentTimeIndicatorGrid;

        /// <summary>
        /// The navigation direction grid
        /// </summary>
        private Grid? NavigationGrid;

        /// <summary>
        /// The week number grid.
        /// </summary>
        private Grid? weekNumberGrid;

        /// <summary>
        /// The date picker button grid.
        /// </summary>
        private Grid? datePickerButtonGrid;

        /// <summary>
        /// The trailing dates grid.
        /// </summary>
        private Grid? trailingDatesGrid;

        /// <summary>
        /// The trailing dates switch.
        /// </summary>
        private SfSwitch? trailingDatesSwitch;

        /// <summary>
        /// The show all day grid.
        /// </summary>
        private Grid? showAllDayGrid;

        /// <summary>
        /// Begins when the behavior attached to the view 
        /// </summary>
        /// <param name="bindable">bindable value</param>
        protected override void OnAttachedTo(SampleView bindable)
        {
            base.OnAttachedTo(bindable);

            this.scheduler = bindable.Content.FindByName<SfScheduler>("Scheduler");
            this.visibleDaysSwitch = bindable.FindByName<SfSwitch>("visibleDaysSwitch");
            this.weekNumberSwitch = bindable.Content.FindByName<SfSwitch>("weekNumberSwitch");
            this.currentTimeIndicatorSwitch = bindable.Content.FindByName<SfSwitch>("currentTimeIndicatorSwitch");
            this.showTimeSwitch = bindable.Content.FindByName<SfSwitch>("showTimeSwitch");
            this.showPreviousDatesSwitch = bindable.Content.FindByName<SfSwitch>("showPreviousDatesSwitch");
            this.onTopSwitch = bindable.Content.FindByName<SfSwitch>("onTopSwitch");
            this.showTimeGrid = bindable.Content.FindByName<Grid>("showTimeGrid");
            this.showPreviousDatesGrid = bindable.Content.FindByName<Grid>("showPreviousDatesGrid");
            this.onTopGrid = bindable.Content.FindByName<Grid>("onTopGrid");
            this.allowViewNavigationSwitch = bindable.Content.FindByName<SfSwitch>("allowViewNavigationSwitch");
            this.datePickerButtonSwitch = bindable.Content.FindByName<SfSwitch>("datePickerButtonSwitch");
            this.showAllDaySwitch = bindable.Content.FindByName<SfSwitch>("showAllDaySwitch");

            this.allowedViewOrderSwitch = bindable.Content.FindByName<SfSwitch>("AllowedViewOrderSwitch");
            this.showAllDayGrid = bindable.Content.FindByName<Grid>("showAllDayGrid");
            this.visibleDaysGrid = bindable.Content.FindByName<Grid>("visibleDaysGrid");
            this.visibleDaysGrid = bindable.Content.FindByName<Grid>("visibleDaysGrid");
            this.currentTimeIndicatorGrid = bindable.Content.FindByName<Grid>("currentTimeIndicatorGrid");
            this.NavigationGrid = bindable.Content.FindByName<Grid>("NavigationGrid");
            this.weekNumberGrid = bindable.Content.FindByName<Grid>("weekNumberGrid");
            this.datePickerButtonGrid = bindable.Content.FindByName<Grid>("datePickerButtonGrid");
            this.trailingDatesGrid = bindable.Content.FindByName<Grid>("trailingDatesGrid");
            this.trailingDatesSwitch = bindable.Content.FindByName<SfSwitch>("trailingDatesSwitch");
            this.navigationDirectionPicker = bindable.Content.FindByName<SfComboBox>("NavigationDirectionPicker");

            if (this.currentTimeIndicatorSwitch != null)
            {
                this.currentTimeIndicatorSwitch.StateChanged += OnCurrentTimeIndicatorSwitchStateChanged;
            }

            if (this.showTimeSwitch != null)
            {
                this.showTimeSwitch.StateChanged += OnShowTimeSwitchStateChanged;
            }

            if (this.showPreviousDatesSwitch != null)
            {
                this.showPreviousDatesSwitch.StateChanged += OnShowPreviousDatesSwitchStateChanged;
            }

            if (this.onTopSwitch != null)
            {
                this.onTopSwitch.StateChanged += OnOnTopSwitchStateChanged;
            }

            if (this.weekNumberSwitch != null)
            {
                this.weekNumberSwitch.StateChanged += OnWeekNumberSwitchStateChanged;
            }

            if (this.trailingDatesSwitch != null)
            {
                this.trailingDatesSwitch.StateChanged += OnTrailingDatesSwitchStateChanged;
            }

            if (this.visibleDaysSwitch != null)
            {
                this.visibleDaysSwitch.StateChanged += OnVisibleDaysSwitchStateChanged;
            }

            if (this.allowViewNavigationSwitch != null)
            {
                this.allowViewNavigationSwitch.StateChanged += OnAllowViewNavigationSwitchStateChanged;
            }

            if (this.datePickerButtonSwitch != null)
            {
                this.datePickerButtonSwitch.StateChanged += OnDatePickerButtonSwitchStateChanged;
            }

            if (this.showAllDaySwitch != null)
            {
                this.showAllDaySwitch.StateChanged += OnShowAllDaySwitchStateChanged;
            }

            if (this.allowedViewOrderSwitch != null)
            {
                this.allowedViewOrderSwitch.StateChanged += OnAllowedViewOrderSwitchStateChanged;
            }

            if (this.navigationDirectionPicker != null)
            {
                this.navigationDirectionPicker.SelectionChanged += OnNavigationDirectionChanged;
            }

            if (this.scheduler != null)
            {
                this.scheduler.ViewChanged += OnSchedulerViewChanged;
            }

            this.UpdateCurrentTimeIndicatorOptionsVisibility(
                this.currentTimeIndicatorSwitch?.IsOn == true && this.SupportsCurrentTimeIndicator());

            this.ApplyCurrentTimeIndicatorSettings();
        }

        /// <summary>
        /// Method for visible days swicth toggle changed.
        /// </summary>
        /// <param name="sender">return the object</param>
        /// <param name="e">Event Args</param>
        private void OnVisibleDaysSwitchStateChanged(object? sender, SwitchStateChangedEventArgs e)
        {
            if (this.scheduler == null)
            {
                return;
            } 
            
            if (e.NewValue == true)
            {
                this.scheduler.DaysView.NumberOfVisibleDays = 3;
                this.scheduler.TimelineView.NumberOfVisibleDays = 3;
            }
            else
            {
                this.scheduler.DaysView.NumberOfVisibleDays = -1;
                this.scheduler.TimelineView.NumberOfVisibleDays = -1;
            }
        }

        /// <summary>
        /// Method for allowed view order switch state changed.
        /// </summary>
        /// <param name="sender">return the object</param>
        /// <param name="e">Event Args</param>
        private void OnAllowedViewOrderSwitchStateChanged(object? sender, SwitchStateChangedEventArgs e)
        {
            if (this.scheduler == null || e.NewValue == null)
            {
                return;
            }

            this.scheduler.AllowedViewOrder = e.NewValue.Value
                ? new List<SchedulerViews>(CustomAllowedViewOrder)
                : null;
        }

        /// <summary>
        /// Method for scheduler view changed.
        /// </summary>
        /// <param name="sender">return the object</param>
        /// <param name="e">Event Args</param>
        private void OnSchedulerViewChanged(object? sender, SchedulerViewChangedEventArgs e)
        {
            if (this.NavigationGrid == null)
            {
                return;
            }

            if (e.NewView == SchedulerView.Month)
            {
                NavigationGrid.IsVisible = true;
            }
            else
            {
                NavigationGrid. IsVisible = false;
            }

            if (e.NewView == SchedulerView.Month)
            {
                if (this.visibleDaysGrid != null)
                {
                    this.visibleDaysGrid.IsVisible = false;
                }

                if (this.currentTimeIndicatorGrid != null)
                {
                    this.currentTimeIndicatorGrid.IsVisible = false;
                }

                if (this.showTimeGrid != null)
                {
                    this.showTimeGrid.IsVisible = false;
                }

                if (this.showPreviousDatesGrid != null)
                {
                    this.showPreviousDatesGrid.IsVisible = false;
                }

                if (this.onTopGrid != null)
                {
                    this.onTopGrid.IsVisible = false;
                }

                if (this.weekNumberGrid != null)
                {
                    this.weekNumberGrid.IsVisible = true;
                }

                if (this.trailingDatesGrid != null)
                {
                    this.trailingDatesGrid.IsVisible = true;
                }

                if (this.datePickerButtonGrid != null)
                {
                    this.datePickerButtonGrid.IsVisible = true;
                }

                if (this.showAllDayGrid != null)
                {
                    this.showAllDayGrid.IsVisible = false;
                }
            }
            else if (e.NewView == SchedulerView.Day ||
                e.NewView == SchedulerView.Week ||
                e.NewView == SchedulerView.WorkWeek ||
                e.NewView == SchedulerView.TimelineDay ||
                e.NewView == SchedulerView.TimelineWeek ||
                e.NewView == SchedulerView.TimelineWorkWeek)
            {
                this.IsVisiblePropertyView(true);
            }
            else
            {
                this.IsVisiblePropertyView(false);
            }
        }

        /// <summary>
        /// Method for navigation direction picker changed
        /// </summary>
        /// <param name="sender">return the object</param>
        /// <param name="e">Event Args</param>
        private void OnNavigationDirectionChanged(object? sender, Syncfusion.Maui.Inputs.SelectionChangedEventArgs e)
        {
            if (this.scheduler == null || this.navigationDirectionPicker == null)
            {
                return;
            }

            var selectedDirection = this.navigationDirectionPicker.SelectedItem?.ToString();

            if (selectedDirection == "Vertical")
            {
                this.scheduler.MonthView.NavigationDirection = SchedulerMonthNavigationDirection.Vertical;
            }
            else if (selectedDirection == "Horizontal")
            {
                this.scheduler.MonthView.NavigationDirection = SchedulerMonthNavigationDirection.Horizontal;
            }
        }

        /// <summary>
        /// Method to handle property view visible or not based on the scheduler view.
        /// </summary>
        /// <param name="isVisible">The bool value</param>
        private void IsVisiblePropertyView(bool isVisible)
        {
            if (this.visibleDaysGrid != null)
            {
                this.visibleDaysGrid.IsVisible = isVisible;
            }

            if (this.currentTimeIndicatorGrid != null)
            {
                this.currentTimeIndicatorGrid.IsVisible = isVisible;
            }

            // The current time indicator sub-options stay hidden while the
            // "Show current time indicator" switch is off.
            bool showCurrentTimeOptions = this.currentTimeIndicatorSwitch?.IsOn == true;

            if (this.showTimeGrid != null)
            {
                this.showTimeGrid.IsVisible = isVisible && showCurrentTimeOptions;
            }

            if (this.showPreviousDatesGrid != null)
            {
                this.showPreviousDatesGrid.IsVisible = isVisible && showCurrentTimeOptions;
            }

            if (this.onTopGrid != null)
            {
                this.onTopGrid.IsVisible = isVisible && showCurrentTimeOptions;
            }

            if (this.weekNumberGrid != null)
            {
                this.weekNumberGrid.IsVisible = isVisible;
            }

            if (this.trailingDatesGrid != null)
            {
                this.trailingDatesGrid.IsVisible = false;
            }

            if (this.datePickerButtonGrid != null)
            {
                this.datePickerButtonGrid.IsVisible = isVisible;
            }

            if (this.showAllDayGrid != null)
            {
                this.showAllDayGrid.IsVisible = isVisible;
            }
        }

        /// <summary>
        /// Method for allow view navigation swicth toggle changed.
        /// </summary>
        /// <param name="sender">return the object</param>
        /// <param name="e">Event Args</param>
        private void OnAllowViewNavigationSwitchStateChanged(object? sender, SwitchStateChangedEventArgs e)
        {
            if (this.scheduler != null && e.NewValue.HasValue)
            {
                this.scheduler.AllowViewNavigation = e.NewValue.Value;
            }
        }

        /// <summary>
        /// Method for week numer swicth toggle changed.
        /// </summary>
        /// <param name="sender">return the object</param>
        /// <param name="e">Event Args</param>
        private void OnWeekNumberSwitchStateChanged(object? sender, SwitchStateChangedEventArgs e)
        {
            if (this.scheduler != null && e.NewValue != null)
            {
                this.scheduler.ShowWeekNumber = e.NewValue.Value;
            }
        }

        /// <summary>
        /// Method for date picker button switch toggle changed.
        /// </summary>
        /// <param name="sender">Return the object</param>
        /// <param name="e">Event Args</param>
        private void OnDatePickerButtonSwitchStateChanged(object? sender, SwitchStateChangedEventArgs e)
        {
            if (this.scheduler !=null && e.NewValue != null)
            {
                this.scheduler.ShowDatePickerButton = e.NewValue.Value;
            }
        }

        /// <summary>
        /// Method for trailing dates swicth toggle changed.
        /// </summary>
        /// <param name="sender">return the object</param>
        /// <param name="e">Event Args</param>
        private void OnTrailingDatesSwitchStateChanged(object? sender, SwitchStateChangedEventArgs e)
        {
            if (this.scheduler != null && e.NewValue != null)
            {
                this.scheduler.MonthView.ShowLeadingAndTrailingDates = e.NewValue.Value;
            }
        }

        /// <summary>
        /// Method for show all day switch toggle changed.
        /// </summary>
        /// <param name="sender">return the object</param>
        /// <param name="e">Event Args</param>
        private void OnShowAllDaySwitchStateChanged(object? sender, SwitchStateChangedEventArgs e)
        {
            if (this.scheduler != null && e.NewValue != null)
            {
                this.scheduler.DaysView.ShowAllDay = e.NewValue.Value;
            }
        }

        /// <summary>
        /// Method for current timeindicator swicth toggle changed.
        /// </summary>
        /// <param name="sender">return the object</param>
        /// <param name="e">Event Args</param>
        private void OnCurrentTimeIndicatorSwitchStateChanged(object? sender, SwitchStateChangedEventArgs e)
        {
            if (this.scheduler != null && e.NewValue != null)
            {
                this.scheduler.DaysView.ShowCurrentTimeIndicator = e.NewValue.Value;
                this.scheduler.TimelineView.ShowCurrentTimeIndicator = e.NewValue.Value;

                this.UpdateCurrentTimeIndicatorOptionsVisibility(
                    e.NewValue.Value && this.SupportsCurrentTimeIndicator());
            }
        }

        /// <summary>
        /// Applies the current time indicator sub-option switch states to the
        /// scheduler, so the option panel and the scheduler start in agreement.
        /// </summary>
        private void ApplyCurrentTimeIndicatorSettings()
        {
            if (this.scheduler == null)
            {
                return;
            }

            this.scheduler.CurrentTimeIndicatorSettings.ShowTime = this.showTimeSwitch?.IsOn == true;
            this.scheduler.CurrentTimeIndicatorSettings.ShowPreviousDates = this.showPreviousDatesSwitch?.IsOn == true;
            this.scheduler.CurrentTimeIndicatorSettings.OnTop = this.onTopSwitch?.IsOn == true;
        }

        /// <summary>
        /// Checks whether the current scheduler view shows the current time
        /// indicator options.
        /// </summary>
        /// <returns>The bool value</returns>
        private bool SupportsCurrentTimeIndicator()
        {
            if (this.scheduler == null)
            {
                return false;
            }

            return this.scheduler.View == SchedulerView.Day ||
                this.scheduler.View == SchedulerView.Week ||
                this.scheduler.View == SchedulerView.WorkWeek ||
                this.scheduler.View == SchedulerView.TimelineDay ||
                this.scheduler.View == SchedulerView.TimelineWeek ||
                this.scheduler.View == SchedulerView.TimelineWorkWeek;
        }

        /// <summary>
        /// Shows or hides the current time indicator sub-options based on the
        /// state of the "Show current time indicator" switch.
        /// </summary>
        /// <param name="isVisible">The bool value</param>
        private void UpdateCurrentTimeIndicatorOptionsVisibility(bool isVisible)
        {
            if (this.showTimeGrid != null)
            {
                this.showTimeGrid.IsVisible = isVisible;
            }

            if (this.showPreviousDatesGrid != null)
            {
                this.showPreviousDatesGrid.IsVisible = isVisible;
            }

            if (this.onTopGrid != null)
            {
                this.onTopGrid.IsVisible = isVisible;
            }
        }

        /// <summary>
        /// Method for show current time label switch toggle changed.
        /// </summary>
        /// <param name="sender">return the object</param>
        /// <param name="e">Event Args</param>
        private void OnShowTimeSwitchStateChanged(object? sender, SwitchStateChangedEventArgs e)
        {
            if (this.scheduler != null && e.NewValue != null)
            {
                this.scheduler.CurrentTimeIndicatorSettings.ShowTime = e.NewValue.Value;
            }
        }

        /// <summary>
        /// Method for show indicator on previous dates switch toggle changed.
        /// </summary>
        /// <param name="sender">return the object</param>
        /// <param name="e">Event Args</param>
        private void OnShowPreviousDatesSwitchStateChanged(object? sender, SwitchStateChangedEventArgs e)
        {
            if (this.scheduler != null && e.NewValue != null)
            {
                this.scheduler.CurrentTimeIndicatorSettings.ShowPreviousDates = e.NewValue.Value;
            }
        }

        /// <summary>
        /// Method for indicator on top switch toggle changed.
        /// </summary>
        /// <param name="sender">return the object</param>
        /// <param name="e">Event Args</param>
        private void OnOnTopSwitchStateChanged(object? sender, SwitchStateChangedEventArgs e)
        {
            if (this.scheduler != null && e.NewValue != null)
            {
                this.scheduler.CurrentTimeIndicatorSettings.OnTop = e.NewValue.Value;
            }
        }

        /// <summary>
        /// Begins when the behavior attached to the view 
        /// </summary>
        /// <param name="bindable">bindable value</param>
        protected override void OnDetachingFrom(SampleView bindable)
        {
            base.OnDetachingFrom(bindable);

            if (this.visibleDaysGrid != null)
            {
                this.visibleDaysGrid = null;
            }

            if (this.currentTimeIndicatorGrid != null)
            {
                this.currentTimeIndicatorGrid = null;
            }

            if (this.showTimeGrid != null)
            {
                this.showTimeGrid = null;
            }

            if (this.showPreviousDatesGrid != null)
            {
                this.showPreviousDatesGrid = null;
            }

            if (this.onTopGrid != null)
            {
                this.onTopGrid = null;
            }

            if (this.weekNumberGrid != null)
            {
                this.weekNumberGrid = null;
            }

            if (this.weekNumberSwitch != null)
            {
                this.weekNumberSwitch.StateChanged -= OnWeekNumberSwitchStateChanged;
                this.weekNumberSwitch = null;
            }

            if(this.datePickerButtonGrid != null)
            {
                this.datePickerButtonGrid = null;
            }

            if (this.trailingDatesGrid != null)
            {
                this.trailingDatesGrid = null;
            }

            if (this.trailingDatesSwitch != null)
            {
                this.trailingDatesSwitch.StateChanged -= OnTrailingDatesSwitchStateChanged;
                this.trailingDatesSwitch = null;
            }

            if (this.visibleDaysSwitch != null)
            {
                this.visibleDaysSwitch.StateChanged -= OnVisibleDaysSwitchStateChanged;
                this.visibleDaysSwitch = null;
            }

            if (this.currentTimeIndicatorSwitch != null)
            {
                this.currentTimeIndicatorSwitch.StateChanged -= OnCurrentTimeIndicatorSwitchStateChanged;
                this.currentTimeIndicatorSwitch = null;
            }

            if (this.showTimeSwitch != null)
            {
                this.showTimeSwitch.StateChanged -= OnShowTimeSwitchStateChanged;
                this.showTimeSwitch = null;
            }

            if (this.showPreviousDatesSwitch != null)
            {
                this.showPreviousDatesSwitch.StateChanged -= OnShowPreviousDatesSwitchStateChanged;
                this.showPreviousDatesSwitch = null;
            }

            if (this.onTopSwitch != null)
            {
                this.onTopSwitch.StateChanged -= OnOnTopSwitchStateChanged;
                this.onTopSwitch = null;
            }

            if (this.allowViewNavigationSwitch != null)
            {
                this.allowViewNavigationSwitch.StateChanged -= OnAllowViewNavigationSwitchStateChanged;
                this.allowViewNavigationSwitch = null;
            }

            if (this.navigationDirectionPicker != null)
            {
                this.navigationDirectionPicker.SelectionChanged -= OnNavigationDirectionChanged;
                this.navigationDirectionPicker = null;
            }

            if (this.scheduler != null)
            {
                this.scheduler.ViewChanged -= OnSchedulerViewChanged;
                this.scheduler = null;
            }

            if (this.datePickerButtonSwitch != null)
            {
                this.datePickerButtonSwitch.StateChanged -= OnDatePickerButtonSwitchStateChanged;
                this.datePickerButtonSwitch = null;
            }

            if (this.showAllDaySwitch != null)
            {
                this.showAllDaySwitch.StateChanged -= OnShowAllDaySwitchStateChanged;
                this.showAllDaySwitch = null;
            }

            if (this.allowedViewOrderSwitch != null)
            {
                this.allowedViewOrderSwitch.StateChanged -= OnAllowedViewOrderSwitchStateChanged;
                this.allowedViewOrderSwitch = null;
            }

            if (this.showAllDayGrid != null)
            {
                this.showAllDayGrid = null;
            }
        }
    }
}