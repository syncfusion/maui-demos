using System.Collections.ObjectModel;

namespace SampleBrowser.Maui.Scheduler.SfScheduler
{
    /// <summary>
    /// View model for the Event Buffer Support sample.
    /// </summary>
    public class EventBufferViewModel
    {
        /// <summary>
        /// Initializes a new instance of the
        /// <see cref="EventBufferViewModel"/> class.
        /// </summary>
        public EventBufferViewModel()
        {
            this.Resources = new ObservableCollection<object>();
            this.Events = new ObservableCollection<Procedure>();
            this.DisplayDate = DateTime.Today.AddHours(9);
            this.InitializeData();
        }

        /// <summary>
        /// Gets the scheduler resources.
        /// </summary>
        public ObservableCollection<object> Resources { get; }

        /// <summary>
        /// Gets the scheduler appointments.
        /// </summary>
        public ObservableCollection<Procedure> Events { get; }

        /// <summary>
        /// Gets or sets the scheduler display date.
        /// </summary>
        public DateTime DisplayDate { get; set; }

        /// <summary>
        /// Gets the resource-view header title.
        /// </summary>
        public string HeaderTitle { get; } = "Operating Rooms";

        private static Brush GetBrush(string hex)
        {
            return new SolidColorBrush(Color.FromArgb(hex));
        }

        private void InitializeData()
        {
            // SfImageSourceConverter resolves these image names
            // from SampleBrowser.Maui.Base.
            (string Id, string Name, string Image, string Color)[] departments =
            {
                ("1", "Cardiology", "eb_heart.png", "#EF4444"),
                ("2", "Orthopedics", "eb_bone.png", "#2563EB"),
                ("3", "Neurology", "eb_brain.png", "#8B5CF6"),
                ("4", "Pediatrics", "eb_baby.png", "#10B981"),
                ("5", "Emergency", "eb_ambulance.png", "#F97316"),
                ("6", "Radiology", "eb_microscope.png", "#0EA5E9"),
            };

            foreach (var department in departments)
            {
                this.Resources.Add(new Department
                {
                    Id = department.Id,
                    Name = department.Name,
                    ImageName = department.Image,
                    Background = GetBrush(department.Color),
                    Foreground = Brush.White,
                });
            }

            // Resource, subject, start, end,
            // buffer before, and buffer after.
            (
                string ResourceId,
                string Subject,
                double Start,
                double End,
                int Before,
                int After
            )[] appointments =
            {
                ("1", "Heart Valve Assessment", 9.25, 10.50, 60, 45),
                ("2", "Bone Fracture Assessment", 9.25, 10.50, 60, 60),
                ("3", "Neurology Workup", 9.25, 10.75, 30, 45),
                ("4", "Immunization Follow-up", 9.25, 10.50, 60, 60),
                ("5", "Acute Care", 9.25, 10.50, 30, 60),
                ("6", "MRI Scan Review", 9.25, 10.50, 60, 45),
                ("1", "Cardiac Stress Test", 14.50, 15.75, 30, 45),
                ("1", "Pacemaker Check-up", 17.50, 18.50, 45, 30),
                ("2", "Knee Replacement", 15.00, 16.50, 60, 45),
                ("2", "Hip Joint Review", 18.00, 18.75, 30, 30),
                ("3", "Brain MRI Review", 14.75, 16.00, 45, 60),
                ("3", "Migraine Consultation", 17.75, 18.75, 30, 45),
                ("4", "Child Wellness Review", 14.50, 15.50, 60, 30),
                ("4", "Vaccination Round", 17.00, 18.25, 45, 60),
                ("5", "Trauma Assessment", 15.25, 16.25, 30, 60),
                ("5", "Emergency Triage", 18.00, 19.00, 45, 30),
                ("6", "CT Scan Analysis", 14.75, 15.75, 45, 60),
                ("6", "X-Ray Evaluation", 17.50, 18.50, 30, 45),
            };

            foreach (var appointment in appointments)
            {
                Department department =
                    (Department)this.Resources.First(
                        resource =>
                            ((Department)resource).Id?.ToString() ==
                            appointment.ResourceId);

                this.Events.Add(new Procedure
                {
                    EventName = appointment.Subject,
                    From = DateTime.Today.AddHours(appointment.Start),
                    To = DateTime.Today.AddHours(appointment.End),
                    Background = department.Background,
                    BufferBefore = appointment.Before,
                    BufferAfter = appointment.After,
                    Resources = new ObservableCollection<object>
                    {
                        appointment.ResourceId,
                    },
                });
            }
        }
    }
}