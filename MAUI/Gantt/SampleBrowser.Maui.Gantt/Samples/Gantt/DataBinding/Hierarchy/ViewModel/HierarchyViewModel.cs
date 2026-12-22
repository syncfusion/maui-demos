namespace SampleBrowser.Maui.Gantt.SfGantt;

public class HierarchyViewModel
{
	public HierarchyViewModel()
	{
		Tasks = new List<GanttSampleTask>
		{
			new GanttSampleTask
			{
				Id = 1,
				Name = "Prepare",
				StartDate = new DateTime(DateTime.Now.Year, 6, 3),
				EndDate = new DateTime(DateTime.Now.Year, 6, 18),
				Progress = 100,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 2, Name = "Inventory", StartDate = new DateTime(DateTime.Now.Year, 6, 3), EndDate = new DateTime(DateTime.Now.Year, 6, 10), Progress = 100 },
					new GanttSampleTask { Id = 3, Name = "Move plan", StartDate = new DateTime(DateTime.Now.Year, 6, 3), EndDate = new DateTime(DateTime.Now.Year, 6, 12), Progress = 100 },
					new GanttSampleTask { Id = 4, Name = "Staff briefing", StartDate = new DateTime(DateTime.Now.Year, 6, 13), EndDate = new DateTime(DateTime.Now.Year, 6, 17), Progress = 100, Predecessors = "3FS" },
					new GanttSampleTask { Id = 5, Name = "Plan ready", StartDate = new DateTime(DateTime.Now.Year, 6, 18), EndDate = new DateTime(DateTime.Now.Year, 6, 18), Progress = 100, Predecessors = "4FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 6,
				Name = "Move",
				StartDate = new DateTime(DateTime.Now.Year, 6, 18),
				EndDate = new DateTime(DateTime.Now.Year, 7, 4),
				Progress = 52,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 7, Name = "Ward A", StartDate = new DateTime(DateTime.Now.Year, 6, 18), EndDate = new DateTime(DateTime.Now.Year, 6, 21), Progress = 80, Predecessors = "5FS" },
					new GanttSampleTask { Id = 8, Name = "Ward B", StartDate = new DateTime(DateTime.Now.Year, 6, 24), EndDate = new DateTime(DateTime.Now.Year, 6, 27), Progress = 60, Predecessors = "7FS" },
					new GanttSampleTask { Id = 9, Name = "Surgery", StartDate = new DateTime(DateTime.Now.Year, 6, 28), EndDate = new DateTime(DateTime.Now.Year, 7, 4), Progress = 40, Predecessors = "8FS" },
					new GanttSampleTask { Id = 10, Name = "Pharmacy", StartDate = new DateTime(DateTime.Now.Year, 6, 28), EndDate = new DateTime(DateTime.Now.Year, 7, 2), Progress = 30, Predecessors = "8FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 11,
				Name = "Setup",
				StartDate = new DateTime(DateTime.Now.Year, 6, 18),
				EndDate = new DateTime(DateTime.Now.Year, 7, 18),
				Progress = 37,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 12, Name = "IT network", StartDate = new DateTime(DateTime.Now.Year, 6, 18), EndDate = new DateTime(DateTime.Now.Year, 7, 1), Progress = 70, Predecessors = "5FS" },
					new GanttSampleTask { Id = 13, Name = "Equipment", StartDate = new DateTime(DateTime.Now.Year, 7, 5), EndDate = new DateTime(DateTime.Now.Year, 7, 12), Progress = 30, Predecessors = "9FS,10FS" },
					new GanttSampleTask { Id = 14, Name = "Safety check", StartDate = new DateTime(DateTime.Now.Year, 7, 15), EndDate = new DateTime(DateTime.Now.Year, 7, 18), Progress = 10, Predecessors = "13FS,12FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 15,
				Name = "Open",
				StartDate = new DateTime(DateTime.Now.Year, 7, 19),
				EndDate = new DateTime(DateTime.Now.Year, 7, 30),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 16, Name = "Trial day", StartDate = new DateTime(DateTime.Now.Year, 7, 19), EndDate = new DateTime(DateTime.Now.Year, 7, 22), Predecessors = "14FS" },
					new GanttSampleTask { Id = 17, Name = "Opening", StartDate = new DateTime(DateTime.Now.Year, 7, 23), EndDate = new DateTime(DateTime.Now.Year, 7, 23), Predecessors = "16FS", IsMilestone = true },
					new GanttSampleTask { Id = 18, Name = "Review", StartDate = new DateTime(DateTime.Now.Year, 7, 23), EndDate = new DateTime(DateTime.Now.Year, 7, 30), Predecessors = "17FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 19,
				Name = "Operate",
				StartDate = new DateTime(DateTime.Now.Year, 7, 23),
				EndDate = new DateTime(DateTime.Now.Year, 8, 7),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 20, Name = "Day one", StartDate = new DateTime(DateTime.Now.Year, 7, 23), EndDate = new DateTime(DateTime.Now.Year, 7, 23), Predecessors = "17FS" },
					new GanttSampleTask { Id = 21, Name = "Night shift", StartDate = new DateTime(DateTime.Now.Year, 7, 24), EndDate = new DateTime(DateTime.Now.Year, 7, 30), Predecessors = "20FS" },
					new GanttSampleTask { Id = 22, Name = "Supply check", StartDate = new DateTime(DateTime.Now.Year, 7, 24), EndDate = new DateTime(DateTime.Now.Year, 7, 31), Predecessors = "20FS" },
					new GanttSampleTask { Id = 23, Name = "Fix list", StartDate = new DateTime(DateTime.Now.Year, 8, 1), EndDate = new DateTime(DateTime.Now.Year, 8, 7), Predecessors = "22FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 24,
				Name = "Close old site",
				StartDate = new DateTime(DateTime.Now.Year, 7, 23),
				EndDate = new DateTime(DateTime.Now.Year, 8, 14),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 25, Name = "Empty wards", StartDate = new DateTime(DateTime.Now.Year, 7, 23), EndDate = new DateTime(DateTime.Now.Year, 8, 1), Predecessors = "17FS" },
					new GanttSampleTask { Id = 26, Name = "Hand keys", StartDate = new DateTime(DateTime.Now.Year, 8, 2), EndDate = new DateTime(DateTime.Now.Year, 8, 5), Predecessors = "25FS" },
					new GanttSampleTask { Id = 27, Name = "Sell", StartDate = new DateTime(DateTime.Now.Year, 8, 6), EndDate = new DateTime(DateTime.Now.Year, 8, 13), Predecessors = "26FS" },
					new GanttSampleTask { Id = 28, Name = "Done", StartDate = new DateTime(DateTime.Now.Year, 8, 14), EndDate = new DateTime(DateTime.Now.Year, 8, 14), Predecessors = "27FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 29,
				Name = "Training",
				StartDate = new DateTime(DateTime.Now.Year, 6, 18),
				EndDate = new DateTime(DateTime.Now.Year, 7, 9),
				Progress = 40,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 30, Name = "Doctors", StartDate = new DateTime(DateTime.Now.Year, 6, 18), EndDate = new DateTime(DateTime.Now.Year, 6, 21), Progress = 60, Predecessors = "5FS" },
					new GanttSampleTask { Id = 31, Name = "Nurses", StartDate = new DateTime(DateTime.Now.Year, 6, 18), EndDate = new DateTime(DateTime.Now.Year, 6, 24), Progress = 50, Predecessors = "5FS" },
					new GanttSampleTask { Id = 32, Name = "Drills", StartDate = new DateTime(DateTime.Now.Year, 7, 5), EndDate = new DateTime(DateTime.Now.Year, 7, 9), Progress = 10, Predecessors = "30FS,31FS" },
				},
			},
		};
	}

	public IList<GanttSampleTask> Tasks { get; }
}
