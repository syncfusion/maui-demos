using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Scheduler;
using Syncfusion.Maui.Sliders;
using System.Collections.ObjectModel;

namespace SampleBrowser.Maui.Scheduler.SfScheduler
{
    public partial class CellRightAndBottomPadding : SampleView
    {
        public CellRightAndBottomPadding()
        {
            InitializeComponent();

            Scheduler.AppointmentsSource = GetAppointments();

            ViewPicker.SelectedItem = "Week";

            ViewPicker.SelectionChanged += ViewPicker_SelectionChanged;

            UpdatePaddingControlVisibility();
        }

        private void ViewPicker_SelectionChanged(
            object? sender,
            Syncfusion.Maui.Inputs.SelectionChangedEventArgs e)
        {
            Scheduler.View = ViewPicker.SelectedItem?.ToString() switch
            {
                "Day" => SchedulerView.Day,
                "Week" => SchedulerView.Week,
                "WorkWeek" => SchedulerView.WorkWeek,
                "TimelineDay" => SchedulerView.TimelineDay,
                "TimelineWeek" => SchedulerView.TimelineWeek,
                "TimelineWorkWeek" => SchedulerView.TimelineWorkWeek,
                "TimelineMonth" => SchedulerView.TimelineMonth,
                _ => SchedulerView.Week
            };

            UpdatePaddingControlVisibility();
        }

        private void RightPaddingSlider_ValueChanged(object? sender, SliderValueChangedEventArgs e)
        {
            double padding = Math.Round(e.NewValue);

            RightPaddingValueLabel.Text = padding.ToString("0");

            Scheduler.DaysView.CellRightPadding = padding;
        }

        private void BottomPaddingSlider_ValueChanged(object? sender, SliderValueChangedEventArgs e)
        {
            double padding = Math.Round(e.NewValue);

            BottomPaddingValueLabel.Text = padding.ToString("0");

            Scheduler.TimelineView.CellBottomPadding = padding;
        }

        private void UpdatePaddingControlVisibility()
        {
            bool isTimelineView =
                Scheduler.View == SchedulerView.TimelineDay ||
                Scheduler.View == SchedulerView.TimelineWeek ||
                Scheduler.View == SchedulerView.TimelineWorkWeek ||
                Scheduler.View == SchedulerView.TimelineMonth;

            RightPaddingLayout.IsVisible = !isTimelineView;
            BottomPaddingLayout.IsVisible = isTimelineView;
        }

        private ObservableCollection<SchedulerAppointment> GetAppointments()
        {
            DateTime today = DateTime.Today;
            DateTime startDate = today.AddMonths(-1);
            DateTime endDate = today.AddMonths(1);

            Random random = new Random(42);

            string[] subjects =
            {
        "Team Meeting",
        "Project Review",
        "Client Discussion",
        "Design Review",
        "Development",
        "Testing",
        "Documentation",
        "Sprint Planning",
        "Product Demo",
        "Release Review",
        "Customer Call",
        "Bug Verification",
        "Build Validation",
        "Code Review",
        "Status Update",
        "Requirement Analysis"
    };

            Color[] colors =
            {
        Colors.MediumPurple,
        Colors.CornflowerBlue,
        Colors.SeaGreen,
        Colors.Orange,
        Colors.IndianRed,
        Colors.Teal,
        Colors.SlateBlue,
        Colors.DarkOrange,
        Colors.RoyalBlue,
        Colors.ForestGreen,
        Colors.DeepPink,
        Colors.DarkCyan
    };

            var appointments =
                new ObservableCollection<SchedulerAppointment>();

            int dayIndex = 0;

            // Generates appointments from one month before today
            // through one month after today, including both dates.
            for (DateTime date = startDate;
                 date <= endDate;
                 date = date.AddDays(1))
            {
                // Every fourth day contains four same-time appointments.
                // The appointments stack vertically in Timeline views.
                if (dayIndex % 4 == 0)
                {
                    int commonStartHour = random.Next(9, 14);

                    DateTime commonStartTime =
                        date.AddHours(commonStartHour);

                    DateTime commonEndTime =
                        commonStartTime.AddHours(2);

                    for (int index = 0; index < 4; index++)
                    {
                        int stackedSubjectIndex =
                            (dayIndex + index) % subjects.Length;

                        int stackedColorIndex =
                            (dayIndex + index) % colors.Length;

                        appointments.Add(new SchedulerAppointment
                        {
                            Subject = subjects[stackedSubjectIndex],
                            StartTime = commonStartTime,
                            EndTime = commonEndTime,
                            Background = colors[stackedColorIndex]
                        });
                    }
                }
                else
                {
                    // Add one appointment to every remaining day.
                    int startHour = random.Next(9, 16);
                    int startMinute =
                        random.Next(0, 2) == 0 ? 0 : 30;

                    int durationMinutes =
                        random.Next(2, 5) * 30;

                    int subjectIndex =
                        random.Next(subjects.Length);

                    int colorIndex =
                        random.Next(colors.Length);

                    DateTime startTime =
                        date.AddHours(startHour)
                            .AddMinutes(startMinute);

                    DateTime endTime =
                        startTime.AddMinutes(durationMinutes);

                    appointments.Add(new SchedulerAppointment
                    {
                        Subject = subjects[subjectIndex],
                        StartTime = startTime,
                        EndTime = endTime,
                        Background = colors[colorIndex]
                    });
                }

                dayIndex++;
            }

            return appointments;
        }

    }
}