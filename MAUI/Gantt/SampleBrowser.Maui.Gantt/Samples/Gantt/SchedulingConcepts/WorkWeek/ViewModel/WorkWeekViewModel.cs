namespace SampleBrowser.Maui.Gantt.SfGantt;

public class WorkWeekViewModel
{
	public WorkWeekViewModel()
	{
		Tasks = new List<GanttSampleTask>
		{
			new GanttSampleTask
			{
				Id = 1,
				Name = "Setup",
				StartDate = new DateTime(DateTime.Now.Year, 8, 5),
				EndDate = new DateTime(DateTime.Now.Year, 8, 20),
				Progress = 100,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 2, Name = "Brand", StartDate = new DateTime(DateTime.Now.Year, 8, 5), EndDate = new DateTime(DateTime.Now.Year, 8, 8), Progress = 100 },
					new GanttSampleTask { Id = 3, Name = "Site", StartDate = new DateTime(DateTime.Now.Year, 8, 5), EndDate = new DateTime(DateTime.Now.Year, 8, 12), Progress = 100 },
					new GanttSampleTask { Id = 4, Name = "Tickets", StartDate = new DateTime(DateTime.Now.Year, 8, 13), EndDate = new DateTime(DateTime.Now.Year, 8, 19), Progress = 100, Predecessors = "2FS,3FS" },
					new GanttSampleTask { Id = 5, Name = "Sales open", StartDate = new DateTime(DateTime.Now.Year, 8, 20), EndDate = new DateTime(DateTime.Now.Year, 8, 20), Progress = 100, Predecessors = "4FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 6,
				Name = "Content",
				StartDate = new DateTime(DateTime.Now.Year, 8, 20),
				EndDate = new DateTime(DateTime.Now.Year, 9, 19),
				Progress = 62,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 7, Name = "Call for talks", StartDate = new DateTime(DateTime.Now.Year, 8, 20), EndDate = new DateTime(DateTime.Now.Year, 8, 30), Progress = 90, Predecessors = "5FS" },
					new GanttSampleTask { Id = 8, Name = "Review talks", StartDate = new DateTime(DateTime.Now.Year, 9, 2), EndDate = new DateTime(DateTime.Now.Year, 9, 9), Progress = 70, Predecessors = "7FS" },
					new GanttSampleTask { Id = 9, Name = "Schedule", StartDate = new DateTime(DateTime.Now.Year, 9, 10), EndDate = new DateTime(DateTime.Now.Year, 9, 13), Progress = 50, Predecessors = "8FS" },
					new GanttSampleTask { Id = 10, Name = "Workshops", StartDate = new DateTime(DateTime.Now.Year, 9, 10), EndDate = new DateTime(DateTime.Now.Year, 9, 19), Progress = 40, Predecessors = "8FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 11,
				Name = "Promotion",
				StartDate = new DateTime(DateTime.Now.Year, 8, 20),
				EndDate = new DateTime(DateTime.Now.Year, 9, 17),
				Progress = 40,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 12, Name = "Ads", StartDate = new DateTime(DateTime.Now.Year, 8, 20), EndDate = new DateTime(DateTime.Now.Year, 9, 9), Progress = 60, Predecessors = "5FS" },
					new GanttSampleTask { Id = 13, Name = "Partners", StartDate = new DateTime(DateTime.Now.Year, 8, 20), EndDate = new DateTime(DateTime.Now.Year, 9, 4), Progress = 40, Predecessors = "5FS" },
					new GanttSampleTask { Id = 14, Name = "Newsletter", StartDate = new DateTime(DateTime.Now.Year, 9, 10), EndDate = new DateTime(DateTime.Now.Year, 9, 17), Progress = 20, Predecessors = "12FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 15,
				Name = "Delivery",
				StartDate = new DateTime(DateTime.Now.Year, 9, 20),
				EndDate = new DateTime(DateTime.Now.Year, 10, 1),
				Progress = 3,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 16, Name = "Registration", StartDate = new DateTime(DateTime.Now.Year, 9, 20), EndDate = new DateTime(DateTime.Now.Year, 9, 24), Progress = 10, Predecessors = "9FS,10FS" },
					new GanttSampleTask { Id = 17, Name = "Main day", StartDate = new DateTime(DateTime.Now.Year, 9, 25), EndDate = new DateTime(DateTime.Now.Year, 9, 25), Predecessors = "16FS", IsMilestone = true },
					new GanttSampleTask { Id = 18, Name = "Survey", StartDate = new DateTime(DateTime.Now.Year, 9, 25), EndDate = new DateTime(DateTime.Now.Year, 10, 1), Predecessors = "17FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 19,
				Name = "After event",
				StartDate = new DateTime(DateTime.Now.Year, 10, 2),
				EndDate = new DateTime(DateTime.Now.Year, 10, 17),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 20, Name = "Thank you", StartDate = new DateTime(DateTime.Now.Year, 10, 2), EndDate = new DateTime(DateTime.Now.Year, 10, 3), Predecessors = "18FS" },
					new GanttSampleTask { Id = 21, Name = "Videos", StartDate = new DateTime(DateTime.Now.Year, 10, 2), EndDate = new DateTime(DateTime.Now.Year, 10, 11), Predecessors = "18FS" },
					new GanttSampleTask { Id = 22, Name = "Invoices", StartDate = new DateTime(DateTime.Now.Year, 10, 4), EndDate = new DateTime(DateTime.Now.Year, 10, 10), Predecessors = "20FS" },
					new GanttSampleTask { Id = 23, Name = "Report", StartDate = new DateTime(DateTime.Now.Year, 10, 14), EndDate = new DateTime(DateTime.Now.Year, 10, 17), Predecessors = "21FS,22FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 24,
				Name = "Plan next",
				StartDate = new DateTime(DateTime.Now.Year, 10, 18),
				EndDate = new DateTime(DateTime.Now.Year, 11, 1),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 25, Name = "Lessons", StartDate = new DateTime(DateTime.Now.Year, 10, 18), EndDate = new DateTime(DateTime.Now.Year, 10, 22), Predecessors = "23FS" },
					new GanttSampleTask { Id = 26, Name = "Venue", StartDate = new DateTime(DateTime.Now.Year, 10, 23), EndDate = new DateTime(DateTime.Now.Year, 10, 29), Predecessors = "25FS" },
					new GanttSampleTask { Id = 27, Name = "Dates", StartDate = new DateTime(DateTime.Now.Year, 10, 30), EndDate = new DateTime(DateTime.Now.Year, 10, 31), Predecessors = "26FS" },
					new GanttSampleTask { Id = 28, Name = "Announce", StartDate = new DateTime(DateTime.Now.Year, 11, 1), EndDate = new DateTime(DateTime.Now.Year, 11, 1), Predecessors = "27FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 29,
				Name = "Sponsors",
				StartDate = new DateTime(DateTime.Now.Year, 8, 20),
				EndDate = new DateTime(DateTime.Now.Year, 9, 4),
				Progress = 50,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 30, Name = "Prospects", StartDate = new DateTime(DateTime.Now.Year, 8, 20), EndDate = new DateTime(DateTime.Now.Year, 8, 27), Progress = 70, Predecessors = "5FS" },
					new GanttSampleTask { Id = 31, Name = "Packages", StartDate = new DateTime(DateTime.Now.Year, 8, 28), EndDate = new DateTime(DateTime.Now.Year, 9, 3), Progress = 50, Predecessors = "30FS" },
					new GanttSampleTask { Id = 32, Name = "Signed", StartDate = new DateTime(DateTime.Now.Year, 9, 4), EndDate = new DateTime(DateTime.Now.Year, 9, 4), Progress = 30, Predecessors = "31FS", IsMilestone = true },
				},
			},
		};
	}

	public IList<GanttSampleTask> Tasks { get; }
}
