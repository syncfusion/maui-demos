namespace SampleBrowser.Maui.Scheduler.SfScheduler
{
    using System;
    using Microsoft.Maui.Controls;
    using SampleBrowser.Maui.Base;
    using Syncfusion.Maui.Buttons;
    using Syncfusion.Maui.Inputs;
    using Syncfusion.Maui.Scheduler;

    /// <summary>
    /// Appointment editor Behavior class
    /// </summary>
    internal class AppointmentEditorBehavior : Behavior<SampleView>
    {
        /// <summary>
        /// schedule initialize
        /// </summary>
        private SfScheduler? scheduler;

        /// <summary>
        /// The appointment edit mode picker
        /// </summary>
        private SfComboBox? appointmentEditorModePicker;

        /// <summary>
        /// The editor validation enable switch.
        /// </summary>
        private SfSwitch? editorValidationSwitch;

        /// <inheritdoc/>
        protected override void OnAttachedTo(SampleView bindable)
        {
            base.OnAttachedTo(bindable);

            this.scheduler = bindable.Content.FindByName<SfScheduler>("Scheduler");
            this.appointmentEditorModePicker = bindable.Content.FindByName<SfComboBox>("AppointmentEditorModePicker");
            this.editorValidationSwitch = bindable.Content.FindByName<SfSwitch>("EditorValidationSwitch");

            if (this.appointmentEditorModePicker != null)
            {
                this.appointmentEditorModePicker.SelectionChanged += OnAppointmentEditorModeChanged;
            }

            if (this.editorValidationSwitch != null)
            {
                this.editorValidationSwitch.StateChanged += OnEditorValidationSwitchStateChanged;
            }
        }

        /// <summary>
        /// Method for editor validation switch state changed.
        /// </summary>
        /// <param name="sender">return the object</param>
        /// <param name="e">Event Args</param>
        private void OnEditorValidationSwitchStateChanged(object? sender, SwitchStateChangedEventArgs e)
        {
            if (this.scheduler == null || e.NewValue == null)
            {
                return;
            }

            this.scheduler.EditorValidation = e.NewValue.Value
                ? BuildEditorValidation()
                : null;
        }

        /// <summary>
        /// Builds the validation object graph used when the switch is on.
        /// </summary>
        /// <returns>The configured <see cref="SchedulerAppointmentEditorValidation"/>.</returns>
        private static SchedulerAppointmentEditorValidation BuildEditorValidation()
        {
            return new SchedulerAppointmentEditorValidation
            {
                EndTimeBeforeStartTimeErrorMessage = "Please select an end time that is after the start time.",
                Subject = new SchedulerFieldValidationRule
                {
                    IsRequired = true,
                    RequiredErrorMessage = "Please enter an appointment title.",
                },
                Location = new SchedulerFieldValidationRule
                {
                    IsRequired = true,
                    RequiredErrorMessage = "Please enter the appointment location.",
                },
                Description = new SchedulerFieldValidationRule
                {
                    IsRequired = true,
                    RequiredErrorMessage = "Please provide an appointment description.",
                    MinLength = 5,
                    MaxLength = 10,
                },
            };
        }

        /// <summary>
        /// Method for appointment editor mode picker changed
        /// </summary>
        /// <param name="sender">return the object</param>
        /// <param name="e">Event Args</param>
        private void OnAppointmentEditorModeChanged(object? sender, Syncfusion.Maui.Inputs.SelectionChangedEventArgs e)
        {
            if (this.scheduler == null || this.appointmentEditorModePicker == null)
            {
                return;
            }

            var selectedEditorMode = this.appointmentEditorModePicker.SelectedItem?.ToString();

            if (selectedEditorMode == "Add")
            {
                this.scheduler.AppointmentEditorMode = AppointmentEditorMode.Add;
            }
            else if (selectedEditorMode == "Edit")
            {
                this.scheduler.AppointmentEditorMode = AppointmentEditorMode.Edit;
            }
            else if (selectedEditorMode == "None")
            {
                this.scheduler.AppointmentEditorMode = AppointmentEditorMode.None;
            }
            else
            {
                this.scheduler.AppointmentEditorMode = AppointmentEditorMode.Add | AppointmentEditorMode.Edit;
            }
        }

        /// <inheritdoc/>
        protected override void OnDetachingFrom(SampleView bindable)
        {
            base.OnDetachingFrom(bindable);

            if (this.editorValidationSwitch != null)
            {
                this.editorValidationSwitch.StateChanged -= OnEditorValidationSwitchStateChanged;
                this.editorValidationSwitch = null;
            }

            if (this.appointmentEditorModePicker != null)
            {
                this.appointmentEditorModePicker.SelectionChanged -= OnAppointmentEditorModeChanged;
                this.appointmentEditorModePicker = null;
            }

            if (this.scheduler != null)
            {
                this.scheduler = null;
            }
        }
    }
}