using Microsoft.Maui.Graphics;
using Syncfusion.Maui.Scheduler;
using System;
using System.Collections.ObjectModel;

namespace SampleBrowser.Maui.Scheduler.SfScheduler
{
    /// <summary>
    /// The render appointments based on time View Model.
    /// </summary>
    public class SchedulerRenderAppointmentsBasedOnTimeViewModel
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="SchedulerRenderAppointmentsBasedOnTimeViewModel" /> class.
        /// </summary>
        public SchedulerRenderAppointmentsBasedOnTimeViewModel()
        {
            this.Events = new ObservableCollection<SchedulerAppointment>();
            this.GenerateAppointments();
            this.DisplayDate = DateTime.Today;
            this.MinDateTime = DateTime.Today.AddMonths(-6);
            this.MaxDateTime = DateTime.Today.AddMonths(6);
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets appointments.
        /// </summary>
        public ObservableCollection<SchedulerAppointment> Events { get; set; }

        /// <summary>
        /// Gets or sets the schedule display date.
        /// </summary>
        public DateTime DisplayDate { get; set; }

        /// <summary>
        /// Gets or sets the schedule min date time.
        /// </summary>
        public DateTime MinDateTime { get; set; }

        /// <summary>
        /// Gets or sets the schedule max date time.
        /// </summary>
        public DateTime MaxDateTime { get; set; }

        #endregion

        #region Method

        /// <summary>
        /// Method to generate the appointments. Every appointment spans at least two days so that
        /// the time based rendering is visible as a bar instead of a dot.
        /// </summary>
        private void GenerateAppointments()
        {
            DateTime today = DateTime.Today;
            DateTime monthStart = new(today.Year, today.Month, 1);

            // Generate a consistent set of multi-day appointments for every visible month,
            // so the sample always has content to showcase while navigating.
            for (int monthOffset = -6; monthOffset <= 6; monthOffset++)
            {
                DateTime month = monthStart.AddMonths(monthOffset);

                // Spans four days and crosses the month boundary, so the start and end
                // days show the fractional clock time endpoints.
                this.AddAppointment(
                    "Conference",
                    month.AddDays(2).AddHours(9),
                    month.AddDays(5).AddHours(17),
                    "#673AB7");

                // Spans three days in the middle of the month.
                this.AddAppointment(
                    "Workshop",
                    month.AddDays(9).AddHours(10),
                    month.AddDays(11).AddHours(16),
                    "#FF9800");

                // Spans two days in the second half of the month.
                this.AddAppointment(
                    "Design sprint",
                    month.AddDays(16).AddHours(9).AddMinutes(30),
                    month.AddDays(18).AddHours(14),
                    "#4CAF50");

                // Spans two days and starts late in the day.
                this.AddAppointment(
                    "Client visit",
                    month.AddDays(22).AddHours(13),
                    month.AddDays(24).AddHours(12),
                    "#0097E6");

                // Spans two days at the end of the month and continues into the next one.
                this.AddAppointment(
                    "Release",
                    month.AddDays(27).AddHours(18),
                    month.AddDays(29).AddHours(11),
                    "#E91E63");

                // Starts at midnight and ends at the end of the day, so the bar runs
                // from the start of the cell to the end of the cell.
                this.AddAppointment(
                    "On-site training",
                    month.AddDays(7),
                    month.AddDays(8).AddHours(23).AddMinutes(59).AddSeconds(59),
                    "#795548");

                // Runs from the start of the day to midday, so the bar starts at the
                // left edge of the cell and stops at the middle.
                this.AddAppointment(
                    "Audit",
                    month.AddDays(14),
                    month.AddDays(15).AddHours(12),
                    "#607D8B");

                // Runs from the start of the day to the end of the day.
                this.AddAppointment(
                    "Sprint",
                    month.AddDays(20),
                    month.AddDays(21).AddHours(23).AddMinutes(59).AddSeconds(59),
                    "#3F51B5");

                // An all-day appointment always covers the entire cell.
                this.AddAppointment(
                    "All day",
                    month.AddDays(12),
                    month.AddDays(12).AddHours(23).AddMinutes(59),
                    "#8BC34A",
                    true);
            }

            // Appointments around today, so the current month always shows content.

            // Runs from the start of the day to the end of the day.
            this.AddAppointment(
                "Company offsite",
                today,
                today.AddDays(1).AddHours(23).AddMinutes(59).AddSeconds(59),
                "#00838F");

            // Starts at midnight and runs until noon.
            this.AddAppointment(
                "Board meeting",
                today.AddDays(2),
                today.AddDays(3).AddHours(12),
                "#455A64");

            this.AddAppointment(
                "Sprint review",
                today.AddDays(-4).AddHours(10),
                today.AddDays(-2).AddHours(15),
                "#00BCD4");

            this.AddAppointment(
                "Product launch",
                today.AddDays(1).AddHours(9),
                today.AddDays(3).AddHours(19),
                "#FF5722");

            this.AddAppointment(
                "Team offsite",
                today.AddDays(5).AddHours(8),
                today.AddDays(7).AddHours(16),
                "#9C27B0");
        }

        /// <summary>
        /// Method to add an appointment to the collection.
        /// </summary>
        /// <param name="subject">The appointment subject.</param>
        /// <param name="startTime">The appointment start time.</param>
        /// <param name="endTime">The appointment end time.</param>
        /// <param name="color">The hex color value of the appointment.</param>
        /// <param name="isAllDay">Whether the appointment is an all-day appointment.</param>
        private void AddAppointment(string subject, DateTime startTime, DateTime endTime, string color, bool isAllDay = false)
        {
            this.Events.Add(new SchedulerAppointment()
            {
                Subject = subject,
                StartTime = startTime,
                EndTime = endTime,
                IsAllDay = isAllDay,
                Background = new SolidColorBrush(Color.FromArgb(color))
            });
        }

        #endregion
    }
}
