using System.Collections.ObjectModel;
using Syncfusion.Maui.Gantt;

namespace SampleBrowser.Maui.Gantt.SfGantt;

public class EventMarkersTask
{
	public int Id { get; set; }
	public string? Name { get; set; } = string.Empty;
	public DateTime StartDate { get; set; }
	public DateTime EndDate { get; set; }
	public double Progress { get; set; }
	public string? Predecessors { get; set; } = string.Empty;
	public bool IsMilestone { get; set; }
	public List<GanttIndicator>? Indicators { get; set; }
	public IList<EventMarkersTask>? Children { get; set; }
}

public class EventMarkersViewModel
{
	public EventMarkersViewModel()
	{
		Tasks = new List<EventMarkersTask>
		{
			new EventMarkersTask
			{
				Id = 1,
				Name = "Script",
				StartDate = new DateTime(DateTime.Now.Year, 4, 8),
				EndDate = new DateTime(DateTime.Now.Year, 4, 24),
				Progress = 74,
				Children = new List<EventMarkersTask>
				{
					new EventMarkersTask { Id = 2, Name = "Treatment", StartDate = new DateTime(DateTime.Now.Year, 4, 8), EndDate = new DateTime(DateTime.Now.Year, 4, 10), Progress = 100 },
					new EventMarkersTask { Id = 3, Name = "Draft", StartDate = new DateTime(DateTime.Now.Year, 4, 11), EndDate = new DateTime(DateTime.Now.Year, 4, 17), Progress = 83, Predecessors = "2FS", Indicators = new List<GanttIndicator> { new GanttIndicator { Date = new DateTime(DateTime.Now.Year, 4, 14), Name = "Review" } } },
					new EventMarkersTask { Id = 4, Name = "Table read", StartDate = new DateTime(DateTime.Now.Year, 4, 18), EndDate = new DateTime(DateTime.Now.Year, 4, 23), Progress = 66, Predecessors = "3FS" },
					new EventMarkersTask { Id = 5, Name = "Locked", StartDate = new DateTime(DateTime.Now.Year, 4, 24), EndDate = new DateTime(DateTime.Now.Year, 4, 24), Progress = 49, Predecessors = "4FS", IsMilestone = true },
				},
			},
			new EventMarkersTask
			{
				Id = 6,
				Name = "Pre-production",
				StartDate = new DateTime(DateTime.Now.Year, 4, 24),
				EndDate = new DateTime(DateTime.Now.Year, 5, 22),
				Progress = 44,
				Children = new List<EventMarkersTask>
				{
					new EventMarkersTask { Id = 7, Name = "Casting", StartDate = new DateTime(DateTime.Now.Year, 4, 24), EndDate = new DateTime(DateTime.Now.Year, 4, 30), Progress = 78, Predecessors = "5FS" },
					new EventMarkersTask { Id = 8, Name = "Locations", StartDate = new DateTime(DateTime.Now.Year, 5, 1), EndDate = new DateTime(DateTime.Now.Year, 5, 6), Progress = 61, Predecessors = "7FS" },
					new EventMarkersTask { Id = 9, Name = "Crew", StartDate = new DateTime(DateTime.Now.Year, 5, 7), EndDate = new DateTime(DateTime.Now.Year, 5, 14), Progress = 44, Predecessors = "8FS", Indicators = new List<GanttIndicator> { new GanttIndicator { Date = new DateTime(DateTime.Now.Year, 5, 10), Name = "Checkpoint" } } },
					new EventMarkersTask { Id = 10, Name = "Budget", StartDate = new DateTime(DateTime.Now.Year, 5, 15), EndDate = new DateTime(DateTime.Now.Year, 5, 16), Progress = 27, Predecessors = "9FS" },
					new EventMarkersTask { Id = 11, Name = "Schedule", StartDate = new DateTime(DateTime.Now.Year, 5, 17), EndDate = new DateTime(DateTime.Now.Year, 5, 22), Progress = 10, Predecessors = "10FS" },
				},
			},
			new EventMarkersTask
			{
				Id = 12,
				Name = "Shoot",
				StartDate = new DateTime(DateTime.Now.Year, 5, 23),
				EndDate = new DateTime(DateTime.Now.Year, 6, 14),
				Progress = 24,
				Children = new List<EventMarkersTask>
				{
					new EventMarkersTask { Id = 13, Name = "Week one", StartDate = new DateTime(DateTime.Now.Year, 5, 23), EndDate = new DateTime(DateTime.Now.Year, 5, 28), Progress = 56, Predecessors = "11FS" },
					new EventMarkersTask { Id = 14, Name = "Week two", StartDate = new DateTime(DateTime.Now.Year, 5, 29), EndDate = new DateTime(DateTime.Now.Year, 6, 5), Progress = 39, Predecessors = "13FS" },
					new EventMarkersTask { Id = 15, Name = "Week three", StartDate = new DateTime(DateTime.Now.Year, 6, 6), EndDate = new DateTime(DateTime.Now.Year, 6, 7), Progress = 22, Predecessors = "14FS", Indicators = new List<GanttIndicator> { new GanttIndicator { Date = new DateTime(DateTime.Now.Year, 6, 7), Name = "Sign-off" } } },
					new EventMarkersTask { Id = 16, Name = "Pickups", StartDate = new DateTime(DateTime.Now.Year, 6, 10), EndDate = new DateTime(DateTime.Now.Year, 6, 13), Progress = 5, Predecessors = "15FS" },
					new EventMarkersTask { Id = 17, Name = "Wrap", StartDate = new DateTime(DateTime.Now.Year, 6, 14), EndDate = new DateTime(DateTime.Now.Year, 6, 14), Predecessors = "16FS", IsMilestone = true },
				},
			},
			new EventMarkersTask
			{
				Id = 18,
				Name = "Edit",
				StartDate = new DateTime(DateTime.Now.Year, 6, 14),
				EndDate = new DateTime(DateTime.Now.Year, 7, 2),
				Progress = 13,
				Children = new List<EventMarkersTask>
				{
					new EventMarkersTask { Id = 19, Name = "Assembly", StartDate = new DateTime(DateTime.Now.Year, 6, 14), EndDate = new DateTime(DateTime.Now.Year, 6, 21), Progress = 34, Predecessors = "17FS" },
					new EventMarkersTask { Id = 20, Name = "Rough cut", StartDate = new DateTime(DateTime.Now.Year, 6, 24), EndDate = new DateTime(DateTime.Now.Year, 6, 25), Progress = 17, Predecessors = "19FS" },
					new EventMarkersTask { Id = 21, Name = "Fine cut", StartDate = new DateTime(DateTime.Now.Year, 6, 26), EndDate = new DateTime(DateTime.Now.Year, 7, 1), Predecessors = "20FS", Indicators = new List<GanttIndicator> { new GanttIndicator { Date = new DateTime(DateTime.Now.Year, 6, 28), Name = "Handover" } } },
					new EventMarkersTask { Id = 22, Name = "Picture lock", StartDate = new DateTime(DateTime.Now.Year, 7, 2), EndDate = new DateTime(DateTime.Now.Year, 7, 2), Predecessors = "21FS", IsMilestone = true },
				},
			},
			new EventMarkersTask
			{
				Id = 23,
				Name = "Sound",
				StartDate = new DateTime(DateTime.Now.Year, 7, 2),
				EndDate = new DateTime(DateTime.Now.Year, 7, 19),
				Progress = 3,
				Children = new List<EventMarkersTask>
				{
					new EventMarkersTask { Id = 24, Name = "Dialogue", StartDate = new DateTime(DateTime.Now.Year, 7, 2), EndDate = new DateTime(DateTime.Now.Year, 7, 3), Progress = 12, Predecessors = "22FS", Indicators = new List<GanttIndicator> { new GanttIndicator { Date = new DateTime(DateTime.Now.Year, 7, 3), Name = "Quality gate" }, new GanttIndicator { Date = new DateTime(DateTime.Now.Year, 7, 5), Name = "Demo" } } },
					new EventMarkersTask { Id = 25, Name = "Foley", StartDate = new DateTime(DateTime.Now.Year, 7, 4), EndDate = new DateTime(DateTime.Now.Year, 7, 9), Predecessors = "24FS" },
					new EventMarkersTask { Id = 26, Name = "Score", StartDate = new DateTime(DateTime.Now.Year, 7, 10), EndDate = new DateTime(DateTime.Now.Year, 7, 16), Predecessors = "25FS" },
					new EventMarkersTask { Id = 27, Name = "Mix", StartDate = new DateTime(DateTime.Now.Year, 7, 17), EndDate = new DateTime(DateTime.Now.Year, 7, 19), Predecessors = "26FS", Indicators = new List<GanttIndicator> { new GanttIndicator { Date = new DateTime(DateTime.Now.Year, 7, 18), Name = "Approval" } } },
				},
			},
			new EventMarkersTask
			{
				Id = 28,
				Name = "Colour",
				StartDate = new DateTime(DateTime.Now.Year, 7, 22),
				EndDate = new DateTime(DateTime.Now.Year, 8, 9),
				Children = new List<EventMarkersTask>
				{
					new EventMarkersTask { Id = 29, Name = "Grade", StartDate = new DateTime(DateTime.Now.Year, 7, 22), EndDate = new DateTime(DateTime.Now.Year, 7, 25), Predecessors = "27FS" },
					new EventMarkersTask { Id = 30, Name = "VFX", StartDate = new DateTime(DateTime.Now.Year, 7, 26), EndDate = new DateTime(DateTime.Now.Year, 8, 1), Predecessors = "29FS", Indicators = new List<GanttIndicator> { new GanttIndicator { Date = new DateTime(DateTime.Now.Year, 7, 29), Name = "Review" }, new GanttIndicator { Date = new DateTime(DateTime.Now.Year, 8, 3), Name = "Checkpoint" } } },
					new EventMarkersTask { Id = 31, Name = "Titles", StartDate = new DateTime(DateTime.Now.Year, 8, 2), EndDate = new DateTime(DateTime.Now.Year, 8, 6), Predecessors = "30FS" },
					new EventMarkersTask { Id = 32, Name = "Master", StartDate = new DateTime(DateTime.Now.Year, 8, 7), EndDate = new DateTime(DateTime.Now.Year, 8, 9), Predecessors = "31FS" },
				},
			},
			new EventMarkersTask
			{
				Id = 33,
				Name = "Release",
				StartDate = new DateTime(DateTime.Now.Year, 8, 12),
				EndDate = new DateTime(DateTime.Now.Year, 8, 27),
				Children = new List<EventMarkersTask>
				{
					new EventMarkersTask { Id = 34, Name = "Trailer", StartDate = new DateTime(DateTime.Now.Year, 8, 12), EndDate = new DateTime(DateTime.Now.Year, 8, 16), Predecessors = "32FS" },
					new EventMarkersTask { Id = 35, Name = "Festival", StartDate = new DateTime(DateTime.Now.Year, 8, 19), EndDate = new DateTime(DateTime.Now.Year, 8, 21), Predecessors = "34FS" },
					new EventMarkersTask { Id = 36, Name = "Delivery", StartDate = new DateTime(DateTime.Now.Year, 8, 22), EndDate = new DateTime(DateTime.Now.Year, 8, 26), Predecessors = "35FS", Indicators = new List<GanttIndicator> { new GanttIndicator { Date = new DateTime(DateTime.Now.Year, 8, 24), Name = "Sign-off" }, new GanttIndicator { Date = new DateTime(DateTime.Now.Year, 8, 28), Name = "Handover" } } },
					new EventMarkersTask { Id = 37, Name = "Premiere", StartDate = new DateTime(DateTime.Now.Year, 8, 27), EndDate = new DateTime(DateTime.Now.Year, 8, 27), Predecessors = "36FS", IsMilestone = true },
				},
			},
		};

		Markers = new ObservableCollection<GanttEventMarker>
		{
			new() { Day = new DateTime(DateTime.Now.Year, 5, 22), Label = "Design freeze" },
			new() { Day = new DateTime(DateTime.Now.Year, 5, 22), Label = "Kick-off review", StrokeColor = Colors.Teal },
			new() { Day = new DateTime(DateTime.Now.Year, 6, 2), Label = "Beta", Top = 60, LabelBackgroundColor = Colors.LightGoldenrodYellow },
			new() { Day = new DateTime(DateTime.Now.Year, 6, 14), Label = "Compliance" },
			new() { Day = new DateTime(DateTime.Now.Year, 6, 29), Label = "Go / no-go" },
			new() { Day = new DateTime(DateTime.Now.Year, 8, 27), Label = "Launch" },
		};
	}

	public IList<EventMarkersTask> Tasks { get; }

	public ObservableCollection<GanttEventMarker> Markers { get; }
}
