namespace SampleBrowser.Maui.Gantt.SfGantt;

public class FrozenColumnsViewModel
{
	public FrozenColumnsViewModel()
	{
		Tasks = new List<GanttSampleTask>
		{
			new GanttSampleTask
			{
				Id = 1,
				Name = "Vision",
				StartDate = new DateTime(DateTime.Now.Year, 8, 19),
				EndDate = new DateTime(DateTime.Now.Year, 9, 4),
				Progress = 74,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 2, Name = "Theme", StartDate = new DateTime(DateTime.Now.Year, 8, 19), EndDate = new DateTime(DateTime.Now.Year, 8, 21), Progress = 100 },
					new GanttSampleTask { Id = 3, Name = "Budget", StartDate = new DateTime(DateTime.Now.Year, 8, 22), EndDate = new DateTime(DateTime.Now.Year, 8, 28), Progress = 83, Predecessors = "2FS" },
					new GanttSampleTask { Id = 4, Name = "Dates", StartDate = new DateTime(DateTime.Now.Year, 8, 29), EndDate = new DateTime(DateTime.Now.Year, 9, 3), Progress = 66, Predecessors = "3FS" },
					new GanttSampleTask { Id = 5, Name = "Green light", StartDate = new DateTime(DateTime.Now.Year, 9, 4), EndDate = new DateTime(DateTime.Now.Year, 9, 4), Progress = 49, Predecessors = "4FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 6,
				Name = "Venue",
				StartDate = new DateTime(DateTime.Now.Year, 9, 4),
				EndDate = new DateTime(DateTime.Now.Year, 10, 2),
				Progress = 44,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 7, Name = "Site visit", StartDate = new DateTime(DateTime.Now.Year, 9, 4), EndDate = new DateTime(DateTime.Now.Year, 9, 10), Progress = 78, Predecessors = "5FS" },
					new GanttSampleTask { Id = 8, Name = "Permits", StartDate = new DateTime(DateTime.Now.Year, 9, 11), EndDate = new DateTime(DateTime.Now.Year, 9, 16), Progress = 61, Predecessors = "7FS" },
					new GanttSampleTask { Id = 9, Name = "Layout", StartDate = new DateTime(DateTime.Now.Year, 9, 17), EndDate = new DateTime(DateTime.Now.Year, 9, 24), Progress = 44, Predecessors = "8FS" },
					new GanttSampleTask { Id = 10, Name = "Power", StartDate = new DateTime(DateTime.Now.Year, 9, 25), EndDate = new DateTime(DateTime.Now.Year, 9, 26), Progress = 27, Predecessors = "9FS" },
					new GanttSampleTask { Id = 11, Name = "Water", StartDate = new DateTime(DateTime.Now.Year, 9, 27), EndDate = new DateTime(DateTime.Now.Year, 10, 2), Progress = 10, Predecessors = "10FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 12,
				Name = "Lineup",
				StartDate = new DateTime(DateTime.Now.Year, 10, 3),
				EndDate = new DateTime(DateTime.Now.Year, 10, 24),
				Progress = 30,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 13, Name = "Shortlist", StartDate = new DateTime(DateTime.Now.Year, 10, 3), EndDate = new DateTime(DateTime.Now.Year, 10, 8), Progress = 56, Predecessors = "11FS" },
					new GanttSampleTask { Id = 14, Name = "Offers", StartDate = new DateTime(DateTime.Now.Year, 10, 9), EndDate = new DateTime(DateTime.Now.Year, 10, 16), Progress = 39, Predecessors = "13FS" },
					new GanttSampleTask { Id = 15, Name = "Contracts", StartDate = new DateTime(DateTime.Now.Year, 10, 17), EndDate = new DateTime(DateTime.Now.Year, 10, 18), Progress = 22, Predecessors = "14FS" },
					new GanttSampleTask { Id = 16, Name = "Poster", StartDate = new DateTime(DateTime.Now.Year, 10, 21), EndDate = new DateTime(DateTime.Now.Year, 10, 24), Progress = 5, Predecessors = "15FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 17,
				Name = "Tickets",
				StartDate = new DateTime(DateTime.Now.Year, 10, 25),
				EndDate = new DateTime(DateTime.Now.Year, 11, 18),
				Progress = 13,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 18, Name = "Pricing", StartDate = new DateTime(DateTime.Now.Year, 10, 25), EndDate = new DateTime(DateTime.Now.Year, 11, 1), Progress = 34, Predecessors = "16FS" },
					new GanttSampleTask { Id = 19, Name = "Platform", StartDate = new DateTime(DateTime.Now.Year, 11, 4), EndDate = new DateTime(DateTime.Now.Year, 11, 5), Progress = 17, Predecessors = "18FS" },
					new GanttSampleTask { Id = 20, Name = "Presale", StartDate = new DateTime(DateTime.Now.Year, 11, 6), EndDate = new DateTime(DateTime.Now.Year, 11, 11), Predecessors = "19FS" },
					new GanttSampleTask { Id = 21, Name = "Sales", StartDate = new DateTime(DateTime.Now.Year, 11, 12), EndDate = new DateTime(DateTime.Now.Year, 11, 18), Predecessors = "20FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 22,
				Name = "Build",
				StartDate = new DateTime(DateTime.Now.Year, 11, 19),
				EndDate = new DateTime(DateTime.Now.Year, 12, 11),
				Progress = 2,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 23, Name = "Stages", StartDate = new DateTime(DateTime.Now.Year, 11, 19), EndDate = new DateTime(DateTime.Now.Year, 11, 20), Progress = 12, Predecessors = "21FS" },
					new GanttSampleTask { Id = 24, Name = "Tents", StartDate = new DateTime(DateTime.Now.Year, 11, 21), EndDate = new DateTime(DateTime.Now.Year, 11, 26), Predecessors = "23FS" },
					new GanttSampleTask { Id = 25, Name = "Lighting", StartDate = new DateTime(DateTime.Now.Year, 11, 27), EndDate = new DateTime(DateTime.Now.Year, 12, 3), Predecessors = "24FS" },
					new GanttSampleTask { Id = 26, Name = "Sound", StartDate = new DateTime(DateTime.Now.Year, 12, 4), EndDate = new DateTime(DateTime.Now.Year, 12, 6), Predecessors = "25FS" },
					new GanttSampleTask { Id = 27, Name = "Safety", StartDate = new DateTime(DateTime.Now.Year, 12, 9), EndDate = new DateTime(DateTime.Now.Year, 12, 11), Predecessors = "26FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 28,
				Name = "Show",
				StartDate = new DateTime(DateTime.Now.Year, 12, 12),
				EndDate = new DateTime(DateTime.Now.Year, 12, 30),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 29, Name = "Load in", StartDate = new DateTime(DateTime.Now.Year, 12, 12), EndDate = new DateTime(DateTime.Now.Year, 12, 17), Predecessors = "27FS" },
					new GanttSampleTask { Id = 30, Name = "Soundcheck", StartDate = new DateTime(DateTime.Now.Year, 12, 18), EndDate = new DateTime(DateTime.Now.Year, 12, 24), Predecessors = "29FS" },
					new GanttSampleTask { Id = 31, Name = "Day one", StartDate = new DateTime(DateTime.Now.Year, 12, 25), EndDate = new DateTime(DateTime.Now.Year, 12, 27), Predecessors = "30FS" },
					new GanttSampleTask { Id = 32, Name = "Day two", StartDate = new DateTime(DateTime.Now.Year, 12, 30), EndDate = new DateTime(DateTime.Now.Year, 12, 30), Predecessors = "31FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 33,
				Name = "After",
				StartDate = new DateTime(DateTime.Now.Year, 12, 30),
				EndDate = new DateTime(DateTime.Now.Year + 1, 1, 20),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 34, Name = "Teardown", StartDate = new DateTime(DateTime.Now.Year, 12, 30), EndDate = new DateTime(DateTime.Now.Year + 1, 1, 3), Predecessors = "32FS" },
					new GanttSampleTask { Id = 35, Name = "Cleanup", StartDate = new DateTime(DateTime.Now.Year + 1, 1, 6), EndDate = new DateTime(DateTime.Now.Year + 1, 1, 8), Predecessors = "34FS" },
					new GanttSampleTask { Id = 36, Name = "Settlement", StartDate = new DateTime(DateTime.Now.Year + 1, 1, 9), EndDate = new DateTime(DateTime.Now.Year + 1, 1, 13), Predecessors = "35FS" },
					new GanttSampleTask { Id = 37, Name = "Report", StartDate = new DateTime(DateTime.Now.Year + 1, 1, 14), EndDate = new DateTime(DateTime.Now.Year + 1, 1, 20), Predecessors = "36FS" },
				},
			},
		};
	}

	public IList<GanttSampleTask> Tasks { get; }
}
