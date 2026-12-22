namespace SampleBrowser.Maui.Gantt.SfGantt;

public class SelectionViewModel
{
	public SelectionViewModel()
	{
		Tasks = new List<GanttSampleTask>
		{
			new GanttSampleTask
			{
				Id = 1,
				Name = "Idea",
				StartDate = new DateTime(DateTime.Now.Year, 5, 6),
				EndDate = new DateTime(DateTime.Now.Year, 5, 21),
				Progress = 100,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 2, Name = "Survey", StartDate = new DateTime(DateTime.Now.Year, 5, 6), EndDate = new DateTime(DateTime.Now.Year, 5, 10), Progress = 100 },
					new GanttSampleTask { Id = 3, Name = "Interviews", StartDate = new DateTime(DateTime.Now.Year, 5, 6), EndDate = new DateTime(DateTime.Now.Year, 5, 14), Progress = 100 },
					new GanttSampleTask { Id = 4, Name = "Concept", StartDate = new DateTime(DateTime.Now.Year, 5, 15), EndDate = new DateTime(DateTime.Now.Year, 5, 20), Progress = 100, Predecessors = "2FS,3FS" },
					new GanttSampleTask { Id = 5, Name = "Green light", StartDate = new DateTime(DateTime.Now.Year, 5, 21), EndDate = new DateTime(DateTime.Now.Year, 5, 21), Progress = 100, Predecessors = "4FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 6,
				Name = "Prototype",
				StartDate = new DateTime(DateTime.Now.Year, 5, 21),
				EndDate = new DateTime(DateTime.Now.Year, 6, 19),
				Progress = 78,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 7, Name = "Sketches", StartDate = new DateTime(DateTime.Now.Year, 5, 21), EndDate = new DateTime(DateTime.Now.Year, 5, 24), Progress = 100, Predecessors = "5FS" },
					new GanttSampleTask { Id = 8, Name = "3D model", StartDate = new DateTime(DateTime.Now.Year, 5, 27), EndDate = new DateTime(DateTime.Now.Year, 6, 3), Progress = 90, Predecessors = "7FS" },
					new GanttSampleTask { Id = 9, Name = "Mock-up", StartDate = new DateTime(DateTime.Now.Year, 6, 4), EndDate = new DateTime(DateTime.Now.Year, 6, 12), Progress = 70, Predecessors = "8FS" },
					new GanttSampleTask { Id = 10, Name = "User test", StartDate = new DateTime(DateTime.Now.Year, 6, 13), EndDate = new DateTime(DateTime.Now.Year, 6, 19), Progress = 50, Predecessors = "9FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 11,
				Name = "Sourcing",
				StartDate = new DateTime(DateTime.Now.Year, 5, 27),
				EndDate = new DateTime(DateTime.Now.Year, 6, 20),
				Progress = 40,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 12, Name = "Suppliers", StartDate = new DateTime(DateTime.Now.Year, 5, 27), EndDate = new DateTime(DateTime.Now.Year, 6, 5), Progress = 60, Predecessors = "7FS" },
					new GanttSampleTask { Id = 13, Name = "Quotes", StartDate = new DateTime(DateTime.Now.Year, 6, 6), EndDate = new DateTime(DateTime.Now.Year, 6, 12), Progress = 40, Predecessors = "12FS" },
					new GanttSampleTask { Id = 14, Name = "Contracts", StartDate = new DateTime(DateTime.Now.Year, 6, 13), EndDate = new DateTime(DateTime.Now.Year, 6, 20), Progress = 20, Predecessors = "13FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 15,
				Name = "Production",
				StartDate = new DateTime(DateTime.Now.Year, 6, 21),
				EndDate = new DateTime(DateTime.Now.Year, 7, 22),
				Progress = 2,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 16, Name = "Tooling", StartDate = new DateTime(DateTime.Now.Year, 6, 21), EndDate = new DateTime(DateTime.Now.Year, 7, 4), Progress = 10, Predecessors = "14FS,10FS" },
					new GanttSampleTask { Id = 17, Name = "Pilot run", StartDate = new DateTime(DateTime.Now.Year, 7, 5), EndDate = new DateTime(DateTime.Now.Year, 7, 12), Predecessors = "16FS" },
					new GanttSampleTask { Id = 18, Name = "QA", StartDate = new DateTime(DateTime.Now.Year, 7, 15), EndDate = new DateTime(DateTime.Now.Year, 7, 19), Predecessors = "17FS" },
					new GanttSampleTask { Id = 19, Name = "Ship", StartDate = new DateTime(DateTime.Now.Year, 7, 22), EndDate = new DateTime(DateTime.Now.Year, 7, 22), Predecessors = "18FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 20,
				Name = "Launch",
				StartDate = new DateTime(DateTime.Now.Year, 7, 15),
				EndDate = new DateTime(DateTime.Now.Year, 7, 31),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 21, Name = "Packaging", StartDate = new DateTime(DateTime.Now.Year, 7, 15), EndDate = new DateTime(DateTime.Now.Year, 7, 24), Predecessors = "17FS" },
					new GanttSampleTask { Id = 22, Name = "Press kit", StartDate = new DateTime(DateTime.Now.Year, 7, 23), EndDate = new DateTime(DateTime.Now.Year, 7, 29), Predecessors = "18FS" },
					new GanttSampleTask { Id = 23, Name = "Retail setup", StartDate = new DateTime(DateTime.Now.Year, 7, 22), EndDate = new DateTime(DateTime.Now.Year, 7, 30), Predecessors = "19FS" },
					new GanttSampleTask { Id = 24, Name = "On shelf", StartDate = new DateTime(DateTime.Now.Year, 7, 31), EndDate = new DateTime(DateTime.Now.Year, 7, 31), Predecessors = "23FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 25,
				Name = "After sales",
				StartDate = new DateTime(DateTime.Now.Year, 7, 31),
				EndDate = new DateTime(DateTime.Now.Year, 8, 26),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 26, Name = "Support", StartDate = new DateTime(DateTime.Now.Year, 7, 31), EndDate = new DateTime(DateTime.Now.Year, 8, 7), Predecessors = "24FS" },
					new GanttSampleTask { Id = 27, Name = "Feedback", StartDate = new DateTime(DateTime.Now.Year, 7, 31), EndDate = new DateTime(DateTime.Now.Year, 8, 13), Predecessors = "24FS" },
					new GanttSampleTask { Id = 28, Name = "Version 2", StartDate = new DateTime(DateTime.Now.Year, 8, 14), EndDate = new DateTime(DateTime.Now.Year, 8, 21), Predecessors = "27FS" },
					new GanttSampleTask { Id = 29, Name = "Review", StartDate = new DateTime(DateTime.Now.Year, 8, 22), EndDate = new DateTime(DateTime.Now.Year, 8, 26), Predecessors = "28FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 30,
				Name = "Compliance",
				StartDate = new DateTime(DateTime.Now.Year, 6, 4),
				EndDate = new DateTime(DateTime.Now.Year, 6, 21),
				Progress = 20,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 31, Name = "Standards", StartDate = new DateTime(DateTime.Now.Year, 6, 4), EndDate = new DateTime(DateTime.Now.Year, 6, 10), Progress = 40, Predecessors = "8FS" },
					new GanttSampleTask { Id = 32, Name = "Lab tests", StartDate = new DateTime(DateTime.Now.Year, 6, 13), EndDate = new DateTime(DateTime.Now.Year, 6, 20), Progress = 20, Predecessors = "31FS" },
					new GanttSampleTask { Id = 33, Name = "Certificate", StartDate = new DateTime(DateTime.Now.Year, 6, 21), EndDate = new DateTime(DateTime.Now.Year, 6, 21), Predecessors = "32FS", IsMilestone = true },
				},
			},
		};
	}

	public IList<GanttSampleTask> Tasks { get; }
}
