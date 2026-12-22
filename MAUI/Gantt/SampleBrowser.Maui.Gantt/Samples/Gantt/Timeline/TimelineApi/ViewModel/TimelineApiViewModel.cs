namespace SampleBrowser.Maui.Gantt.SfGantt;

public class TimelineApiViewModel
{
	public TimelineApiViewModel()
	{
		Tasks = new List<GanttSampleTask>
		{
			new GanttSampleTask
			{
				Id = 1,
				Name = "Assess",
				StartDate = new DateTime(DateTime.Now.Year, 6, 10),
				EndDate = new DateTime(DateTime.Now.Year, 6, 26),
				Progress = 74,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 2, Name = "Inventory", StartDate = new DateTime(DateTime.Now.Year, 6, 10), EndDate = new DateTime(DateTime.Now.Year, 6, 12), Progress = 100 },
					new GanttSampleTask { Id = 3, Name = "Dependencies", StartDate = new DateTime(DateTime.Now.Year, 6, 13), EndDate = new DateTime(DateTime.Now.Year, 6, 19), Progress = 83, Predecessors = "2FS" },
					new GanttSampleTask { Id = 4, Name = "Risks", StartDate = new DateTime(DateTime.Now.Year, 6, 20), EndDate = new DateTime(DateTime.Now.Year, 6, 25), Progress = 66, Predecessors = "3FS" },
					new GanttSampleTask { Id = 5, Name = "Plan signed", StartDate = new DateTime(DateTime.Now.Year, 6, 26), EndDate = new DateTime(DateTime.Now.Year, 6, 26), Progress = 49, Predecessors = "4FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 6,
				Name = "Network",
				StartDate = new DateTime(DateTime.Now.Year, 6, 26),
				EndDate = new DateTime(DateTime.Now.Year, 7, 24),
				Progress = 44,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 7, Name = "Cabling", StartDate = new DateTime(DateTime.Now.Year, 6, 26), EndDate = new DateTime(DateTime.Now.Year, 7, 2), Progress = 78, Predecessors = "5FS" },
					new GanttSampleTask { Id = 8, Name = "Switches", StartDate = new DateTime(DateTime.Now.Year, 7, 3), EndDate = new DateTime(DateTime.Now.Year, 7, 8), Progress = 61, Predecessors = "7FS" },
					new GanttSampleTask { Id = 9, Name = "Firewall", StartDate = new DateTime(DateTime.Now.Year, 7, 9), EndDate = new DateTime(DateTime.Now.Year, 7, 16), Progress = 44, Predecessors = "8FS" },
					new GanttSampleTask { Id = 10, Name = "Links", StartDate = new DateTime(DateTime.Now.Year, 7, 17), EndDate = new DateTime(DateTime.Now.Year, 7, 18), Progress = 27, Predecessors = "9FS" },
					new GanttSampleTask { Id = 11, Name = "Failover", StartDate = new DateTime(DateTime.Now.Year, 7, 19), EndDate = new DateTime(DateTime.Now.Year, 7, 24), Progress = 10, Predecessors = "10FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 12,
				Name = "Servers",
				StartDate = new DateTime(DateTime.Now.Year, 7, 25),
				EndDate = new DateTime(DateTime.Now.Year, 8, 22),
				Progress = 24,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 13, Name = "Racks", StartDate = new DateTime(DateTime.Now.Year, 7, 25), EndDate = new DateTime(DateTime.Now.Year, 7, 30), Progress = 56, Predecessors = "11FS" },
					new GanttSampleTask { Id = 14, Name = "Imaging", StartDate = new DateTime(DateTime.Now.Year, 7, 31), EndDate = new DateTime(DateTime.Now.Year, 8, 7), Progress = 39, Predecessors = "13FS" },
					new GanttSampleTask { Id = 15, Name = "Storage", StartDate = new DateTime(DateTime.Now.Year, 8, 8), EndDate = new DateTime(DateTime.Now.Year, 8, 9), Progress = 22, Predecessors = "14FS" },
					new GanttSampleTask { Id = 16, Name = "Backups", StartDate = new DateTime(DateTime.Now.Year, 8, 12), EndDate = new DateTime(DateTime.Now.Year, 8, 15), Progress = 5, Predecessors = "15FS" },
					new GanttSampleTask { Id = 17, Name = "Burn-in", StartDate = new DateTime(DateTime.Now.Year, 8, 16), EndDate = new DateTime(DateTime.Now.Year, 8, 22), Predecessors = "16FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 18,
				Name = "Migrate",
				StartDate = new DateTime(DateTime.Now.Year, 8, 23),
				EndDate = new DateTime(DateTime.Now.Year, 9, 17),
				Progress = 10,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 19, Name = "Pilot", StartDate = new DateTime(DateTime.Now.Year, 8, 23), EndDate = new DateTime(DateTime.Now.Year, 8, 30), Progress = 34, Predecessors = "17FS" },
					new GanttSampleTask { Id = 20, Name = "Wave one", StartDate = new DateTime(DateTime.Now.Year, 9, 2), EndDate = new DateTime(DateTime.Now.Year, 9, 3), Progress = 17, Predecessors = "19FS" },
					new GanttSampleTask { Id = 21, Name = "Wave two", StartDate = new DateTime(DateTime.Now.Year, 9, 4), EndDate = new DateTime(DateTime.Now.Year, 9, 9), Predecessors = "20FS" },
					new GanttSampleTask { Id = 22, Name = "Wave three", StartDate = new DateTime(DateTime.Now.Year, 9, 10), EndDate = new DateTime(DateTime.Now.Year, 9, 16), Predecessors = "21FS" },
					new GanttSampleTask { Id = 23, Name = "Cutover", StartDate = new DateTime(DateTime.Now.Year, 9, 17), EndDate = new DateTime(DateTime.Now.Year, 9, 17), Predecessors = "22FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 24,
				Name = "Verify",
				StartDate = new DateTime(DateTime.Now.Year, 9, 17),
				EndDate = new DateTime(DateTime.Now.Year, 10, 4),
				Progress = 3,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 25, Name = "Smoke tests", StartDate = new DateTime(DateTime.Now.Year, 9, 17), EndDate = new DateTime(DateTime.Now.Year, 9, 18), Progress = 12, Predecessors = "23FS" },
					new GanttSampleTask { Id = 26, Name = "Load tests", StartDate = new DateTime(DateTime.Now.Year, 9, 19), EndDate = new DateTime(DateTime.Now.Year, 9, 24), Predecessors = "25FS" },
					new GanttSampleTask { Id = 27, Name = "Security", StartDate = new DateTime(DateTime.Now.Year, 9, 25), EndDate = new DateTime(DateTime.Now.Year, 10, 1), Predecessors = "26FS" },
					new GanttSampleTask { Id = 28, Name = "Sign-off", StartDate = new DateTime(DateTime.Now.Year, 10, 2), EndDate = new DateTime(DateTime.Now.Year, 10, 4), Predecessors = "27FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 29,
				Name = "Decommission",
				StartDate = new DateTime(DateTime.Now.Year, 10, 7),
				EndDate = new DateTime(DateTime.Now.Year, 10, 25),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 30, Name = "Wipe", StartDate = new DateTime(DateTime.Now.Year, 10, 7), EndDate = new DateTime(DateTime.Now.Year, 10, 10), Predecessors = "28FS" },
					new GanttSampleTask { Id = 31, Name = "Remove", StartDate = new DateTime(DateTime.Now.Year, 10, 11), EndDate = new DateTime(DateTime.Now.Year, 10, 17), Predecessors = "30FS" },
					new GanttSampleTask { Id = 32, Name = "Recycle", StartDate = new DateTime(DateTime.Now.Year, 10, 18), EndDate = new DateTime(DateTime.Now.Year, 10, 22), Predecessors = "31FS" },
					new GanttSampleTask { Id = 33, Name = "Close site", StartDate = new DateTime(DateTime.Now.Year, 10, 23), EndDate = new DateTime(DateTime.Now.Year, 10, 25), Predecessors = "32FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 34,
				Name = "Ops",
				StartDate = new DateTime(DateTime.Now.Year, 10, 28),
				EndDate = new DateTime(DateTime.Now.Year, 11, 18),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 35, Name = "Runbooks", StartDate = new DateTime(DateTime.Now.Year, 10, 28), EndDate = new DateTime(DateTime.Now.Year, 11, 1), Predecessors = "33FS" },
					new GanttSampleTask { Id = 36, Name = "Training", StartDate = new DateTime(DateTime.Now.Year, 11, 4), EndDate = new DateTime(DateTime.Now.Year, 11, 6), Predecessors = "35FS" },
					new GanttSampleTask { Id = 37, Name = "Monitoring", StartDate = new DateTime(DateTime.Now.Year, 11, 7), EndDate = new DateTime(DateTime.Now.Year, 11, 11), Predecessors = "36FS" },
					new GanttSampleTask { Id = 38, Name = "Review", StartDate = new DateTime(DateTime.Now.Year, 11, 12), EndDate = new DateTime(DateTime.Now.Year, 11, 18), Predecessors = "37FS" },
				},
			},
		};
	}

	public IList<GanttSampleTask> Tasks { get; }
}
