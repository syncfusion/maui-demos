using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Syncfusion.Maui.Scheduler;

namespace SampleBrowser.Maui.Scheduler.SfScheduler
{
    /// <summary>
    /// Represents the view model for the Appointment Style sample.
    /// </summary>
    public class AppointmentStyleViewModel : INotifyPropertyChanged
    {
        private string selectedStyleName;
        private SchedulerAppointmentStyle selectedAppointmentStyle;

        /// <summary>
        /// Gets the header title shown above the timeline resource headers.
        /// </summary>
        public string HeaderTitle => "Team Members";

        /// <summary>
        /// Initializes a new instance of the
        /// <see cref="AppointmentStyleViewModel"/> class.
        /// </summary>
        public AppointmentStyleViewModel()
        {
            this.selectedStyleName = "Indented";
            this.selectedAppointmentStyle =
                SchedulerAppointmentStyle.Indented;

            this.AppointmentStyles =
                new ObservableCollection<string>
                {
                    "Default",
                    "Filled",
                    "Tonal",
                    "Bordered",
                    "Outlined",
                    "Traced",
                    "Indented",
                    "Dashed",
                    "Rounded",
                };

            this.DisplayDate = DateTime.Today.AddHours(9);
            this.Resources = this.CreateResources();
            this.Appointments = this.CreateAppointments();
        }

        /// <summary>
        /// Occurs when a property value changes.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Gets the Scheduler display date.
        /// </summary>
        public DateTime DisplayDate { get; }

        /// <summary>
        /// Gets the Scheduler appointments.
        /// </summary>
        public ObservableCollection<SchedulerAppointment> Appointments
        {
            get;
        }

        /// <summary>
        /// Gets the Scheduler resources.
        /// </summary>
        public ObservableCollection<AppointmentStyleResource> Resources
        {
            get;
        }

        /// <summary>
        /// Gets the available appointment styles.
        /// </summary>
        public ObservableCollection<string> AppointmentStyles
        {
            get;
        }

        /// <summary>
        /// Gets or sets the selected appointment style name.
        /// </summary>
        public string SelectedStyleName
        {
            get => this.selectedStyleName;
            set
            {
                if (this.selectedStyleName == value)
                {
                    return;
                }

                this.selectedStyleName = value;
                this.OnPropertyChanged();

                if (Enum.TryParse(
                    value,
                    true,
                    out SchedulerAppointmentStyle style))
                {
                    this.SelectedAppointmentStyle = style;
                }
            }
        }

        /// <summary>
        /// Gets the selected Scheduler appointment style.
        /// </summary>
        public SchedulerAppointmentStyle SelectedAppointmentStyle
        {
            get => this.selectedAppointmentStyle;
            private set
            {
                if (this.selectedAppointmentStyle == value)
                {
                    return;
                }

                this.selectedAppointmentStyle = value;
                this.OnPropertyChanged();
            }
        }

        /// <summary>
        /// Creates the resources displayed in the Scheduler.
        /// </summary>
        /// <returns>The Scheduler resources.</returns>
        private ObservableCollection<AppointmentStyleResource>
            CreateResources()
        {
            return new ObservableCollection<AppointmentStyleResource>
            {
                new AppointmentStyleResource
                {
                    Id = "1000",
                    Name = "Steeve",
                    ImageName = "people_circle8.png",
                    Background = new SolidColorBrush(
                        Color.FromArgb("#F28B82")),
                    Foreground = Brush.White,
                },
                new AppointmentStyleResource
                {
                    Id = "1001",
                    Name = "Celia",
                    ImageName = "people_circle1.png",
                    Background = new SolidColorBrush(
                        Color.FromArgb("#8CC8F5")),
                    Foreground = Brush.Black,
                },
                new AppointmentStyleResource
                {
                    Id = "1002",
                    Name = "Dan",
                    ImageName = "people_circle12.png",
                    Background = new SolidColorBrush(
                        Color.FromArgb("#A9D6A5")),
                    Foreground = Brush.Black,
                },
                new AppointmentStyleResource
                {
                    Id = "1003",
                    Name = "Emilia",
                    ImageName = "people_circle3.png",
                    Background = new SolidColorBrush(
                        Color.FromArgb("#F7C978")),
                    Foreground = Brush.Black,
                },
                new AppointmentStyleResource
                {
                    Id = "1004",
                    Name = "Gloria",
                    ImageName = "people_circle4.png",
                    Background = new SolidColorBrush(
                        Color.FromArgb("#D2A6D8")),
                    Foreground = Brush.Black,
                },
            };
        }

        /// <summary>
        /// Creates appointments for every day in the previous,
        /// current, and upcoming months.
        /// </summary>
        /// <returns>The Scheduler appointments.</returns>
        private ObservableCollection<SchedulerAppointment>
            CreateAppointments()
        {
            var appointments =
                new ObservableCollection<SchedulerAppointment>();

            string[][] subjects =
            {
                new[]
                {
                    "Planning",
                    "Design review",
                    "Architecture",
                    "Project review",
                },
                new[]
                {
                    "Sprint planning",
                    "Client call",
                    "Product demo",
                    "Team sync",
                },
                new[]
                {
                    "Workshop",
                    "Retro",
                    "Code review",
                    "Stand-up",
                },
                new[]
                {
                    "Onboarding",
                    "QA session",
                    "Training",
                    "Documentation",
                },
                new[]
                {
                    "Support",
                    "Release",
                    "Deployment",
                    "Status update",
                },
            };

            string[] resourceColors =
            {
                "#F28B82",
                "#8CC8F5",
                "#A9D6A5",
                "#F7C978",
                "#D2A6D8",
            };

            (double Start, double Duration)[][] appointmentSlots =
            {
                new[]
                {
                    (8.0, 2.0),
                    (11.0, 2.0),
                },
                new[]
                {
                    (9.0, 2.5),
                    (13.0, 1.5),
                },
                new[]
                {
                    (9.0, 3.0),
                    (14.0, 2.0),
                },
                new[]
                {
                    (10.0, 2.0),
                    (13.0, 2.0),
                },
                new[]
                {
                    (9.0, 3.0),
                    (15.0, 2.0),
                },
            };

            DateTime currentMonth =
                new DateTime(
                    DateTime.Today.Year,
                    DateTime.Today.Month,
                    1);

            DateTime firstDate =
                currentMonth.AddMonths(-1);

            DateTime lastDate =
                currentMonth
                    .AddMonths(2)
                    .AddDays(-1);

            int dayIndex = 0;

            for (DateTime date = firstDate;
                date <= lastDate;
                date = date.AddDays(1))
            {
                for (int resourceIndex = 0;
                    resourceIndex < this.Resources.Count;
                    resourceIndex++)
                {
                    (double Start, double Duration)[] slots =
                        appointmentSlots[resourceIndex];

                    int appointmentCount =
                        (dayIndex + resourceIndex) % 4 == 0
                            ? 1
                            : 2;

                    for (int slotIndex = 0;
                        slotIndex < appointmentCount;
                        slotIndex++)
                    {
                        (double Start, double Duration) slot =
                            slots[slotIndex];

                        double timeVariation =
                            (dayIndex +
                                resourceIndex +
                                slotIndex) %
                            3 == 0
                                ? 0.5
                                : 0;

                        DateTime startTime =
                            date.AddHours(
                                slot.Start + timeVariation);

                        DateTime endTime =
                            startTime.AddHours(slot.Duration);

                        string[] resourceSubjects =
                            subjects[resourceIndex];

                        int subjectIndex =
                            (dayIndex +
                                resourceIndex +
                                slotIndex) %
                            resourceSubjects.Length;

                        this.AddAppointment(
                            appointments,
                            resourceSubjects[subjectIndex],
                            startTime,
                            endTime,
                            resourceColors[resourceIndex],
                            this.Resources[resourceIndex].Id);
                    }
                }

                dayIndex++;
            }

            return appointments;
        }

        /// <summary>
        /// Adds an appointment to the supplied collection.
        /// </summary>
        /// <param name="appointments">
        /// The appointment collection.
        /// </param>
        /// <param name="subject">
        /// The appointment subject.
        /// </param>
        /// <param name="startTime">
        /// The appointment start time.
        /// </param>
        /// <param name="endTime">
        /// The appointment end time.
        /// </param>
        /// <param name="color">
        /// The appointment background color.
        /// </param>
        /// <param name="resourceId">
        /// The resource identifier.
        /// </param>
        private void AddAppointment(
            ObservableCollection<SchedulerAppointment> appointments,
            string subject,
            DateTime startTime,
            DateTime endTime,
            string color,
            object resourceId)
        {
            appointments.Add(
                new SchedulerAppointment
                {
                    Subject = subject,
                    StartTime = startTime,
                    EndTime = endTime,
                    Background =
                        new SolidColorBrush(
                            Color.FromArgb(color)),
                    ResourceIds =
                        new ObservableCollection<object>
                        {
                            resourceId,
                        },
                });
        }

        /// <summary>
        /// Raises the PropertyChanged event.
        /// </summary>
        /// <param name="propertyName">
        /// The changed property name.
        /// </param>
        private void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            this.PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }

    /// <summary>
    /// Represents a resource in the Appointment Style sample.
    /// </summary>
    public class AppointmentStyleResource
    {
        /// <summary>
        /// Gets or sets the resource identifier.
        /// </summary>
        public object Id { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the resource name.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the resource image name.
        /// </summary>
        public string ImageName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the resource background.
        /// </summary>
        public Brush Background { get; set; } = Brush.Transparent;

        /// <summary>
        /// Gets or sets the resource foreground.
        /// </summary>
        public Brush Foreground { get; set; } = Brush.Black;
    }
}