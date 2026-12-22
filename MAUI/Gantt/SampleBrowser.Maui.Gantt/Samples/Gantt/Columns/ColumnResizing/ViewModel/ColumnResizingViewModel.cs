namespace SampleBrowser.Maui.Gantt.SfGantt;

public class ColumnResizingViewModel
{
	public ColumnResizingViewModel()
	{
		Tasks = new List<GanttSampleTask>
		{
			new GanttSampleTask
			{
				Id = 1,
				Name = "Plan",
				StartDate = new DateTime(DateTime.Now.Year, 5, 13),
				EndDate = new DateTime(DateTime.Now.Year, 5, 29),
				Progress = 74,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 2, Name = "Market scan", StartDate = new DateTime(DateTime.Now.Year, 5, 13), EndDate = new DateTime(DateTime.Now.Year, 5, 15), Progress = 100 },
					new GanttSampleTask { Id = 3, Name = "Site pick", StartDate = new DateTime(DateTime.Now.Year, 5, 16), EndDate = new DateTime(DateTime.Now.Year, 5, 22), Progress = 83, Predecessors = "2FS" },
					new GanttSampleTask { Id = 4, Name = "Budget", StartDate = new DateTime(DateTime.Now.Year, 5, 23), EndDate = new DateTime(DateTime.Now.Year, 5, 28), Progress = 66, Predecessors = "3FS" },
					new GanttSampleTask { Id = 5, Name = "Board ok", StartDate = new DateTime(DateTime.Now.Year, 5, 29), EndDate = new DateTime(DateTime.Now.Year, 5, 29), Progress = 49, Predecessors = "4FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 6,
				Name = "Build",
				StartDate = new DateTime(DateTime.Now.Year, 5, 29),
				EndDate = new DateTime(DateTime.Now.Year, 6, 26),
				Progress = 44,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 7, Name = "Lease", StartDate = new DateTime(DateTime.Now.Year, 5, 29), EndDate = new DateTime(DateTime.Now.Year, 6, 4), Progress = 78, Predecessors = "5FS" },
					new GanttSampleTask { Id = 8, Name = "Design", StartDate = new DateTime(DateTime.Now.Year, 6, 5), EndDate = new DateTime(DateTime.Now.Year, 6, 10), Progress = 61, Predecessors = "7FS" },
					new GanttSampleTask { Id = 9, Name = "Shopfit", StartDate = new DateTime(DateTime.Now.Year, 6, 11), EndDate = new DateTime(DateTime.Now.Year, 6, 18), Progress = 44, Predecessors = "8FS" },
					new GanttSampleTask { Id = 10, Name = "Lighting", StartDate = new DateTime(DateTime.Now.Year, 6, 19), EndDate = new DateTime(DateTime.Now.Year, 6, 20), Progress = 27, Predecessors = "9FS" },
					new GanttSampleTask { Id = 11, Name = "Signage", StartDate = new DateTime(DateTime.Now.Year, 6, 21), EndDate = new DateTime(DateTime.Now.Year, 6, 26), Progress = 10, Predecessors = "10FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 12,
				Name = "Range",
				StartDate = new DateTime(DateTime.Now.Year, 6, 27),
				EndDate = new DateTime(DateTime.Now.Year, 7, 25),
				Progress = 24,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 13, Name = "Suppliers", StartDate = new DateTime(DateTime.Now.Year, 6, 27), EndDate = new DateTime(DateTime.Now.Year, 7, 2), Progress = 56, Predecessors = "11FS" },
					new GanttSampleTask { Id = 14, Name = "Samples", StartDate = new DateTime(DateTime.Now.Year, 7, 3), EndDate = new DateTime(DateTime.Now.Year, 7, 10), Progress = 39, Predecessors = "13FS" },
					new GanttSampleTask { Id = 15, Name = "Pricing", StartDate = new DateTime(DateTime.Now.Year, 7, 11), EndDate = new DateTime(DateTime.Now.Year, 7, 12), Progress = 22, Predecessors = "14FS" },
					new GanttSampleTask { Id = 16, Name = "Orders", StartDate = new DateTime(DateTime.Now.Year, 7, 15), EndDate = new DateTime(DateTime.Now.Year, 7, 18), Progress = 5, Predecessors = "15FS" },
					new GanttSampleTask { Id = 17, Name = "Delivery", StartDate = new DateTime(DateTime.Now.Year, 7, 19), EndDate = new DateTime(DateTime.Now.Year, 7, 25), Predecessors = "16FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 18,
				Name = "Systems",
				StartDate = new DateTime(DateTime.Now.Year, 7, 26),
				EndDate = new DateTime(DateTime.Now.Year, 8, 19),
				Progress = 13,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 19, Name = "Tills", StartDate = new DateTime(DateTime.Now.Year, 7, 26), EndDate = new DateTime(DateTime.Now.Year, 8, 2), Progress = 34, Predecessors = "17FS" },
					new GanttSampleTask { Id = 20, Name = "Stock tool", StartDate = new DateTime(DateTime.Now.Year, 8, 5), EndDate = new DateTime(DateTime.Now.Year, 8, 6), Progress = 17, Predecessors = "19FS" },
					new GanttSampleTask { Id = 21, Name = "Loyalty app", StartDate = new DateTime(DateTime.Now.Year, 8, 7), EndDate = new DateTime(DateTime.Now.Year, 8, 12), Predecessors = "20FS" },
					new GanttSampleTask { Id = 22, Name = "Wi-Fi", StartDate = new DateTime(DateTime.Now.Year, 8, 13), EndDate = new DateTime(DateTime.Now.Year, 8, 19), Predecessors = "21FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 23,
				Name = "People",
				StartDate = new DateTime(DateTime.Now.Year, 8, 20),
				EndDate = new DateTime(DateTime.Now.Year, 9, 6),
				Progress = 3,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 24, Name = "Manager", StartDate = new DateTime(DateTime.Now.Year, 8, 20), EndDate = new DateTime(DateTime.Now.Year, 8, 21), Progress = 12, Predecessors = "22FS" },
					new GanttSampleTask { Id = 25, Name = "Sales staff", StartDate = new DateTime(DateTime.Now.Year, 8, 22), EndDate = new DateTime(DateTime.Now.Year, 8, 27), Predecessors = "24FS" },
					new GanttSampleTask { Id = 26, Name = "Training", StartDate = new DateTime(DateTime.Now.Year, 8, 28), EndDate = new DateTime(DateTime.Now.Year, 9, 3), Predecessors = "25FS" },
					new GanttSampleTask { Id = 27, Name = "Rota", StartDate = new DateTime(DateTime.Now.Year, 9, 4), EndDate = new DateTime(DateTime.Now.Year, 9, 6), Predecessors = "26FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 28,
				Name = "Launch",
				StartDate = new DateTime(DateTime.Now.Year, 9, 9),
				EndDate = new DateTime(DateTime.Now.Year, 9, 24),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 29, Name = "Display", StartDate = new DateTime(DateTime.Now.Year, 9, 9), EndDate = new DateTime(DateTime.Now.Year, 9, 12), Predecessors = "27FS" },
					new GanttSampleTask { Id = 30, Name = "Preview", StartDate = new DateTime(DateTime.Now.Year, 9, 13), EndDate = new DateTime(DateTime.Now.Year, 9, 19), Predecessors = "29FS" },
					new GanttSampleTask { Id = 31, Name = "Opening day", StartDate = new DateTime(DateTime.Now.Year, 9, 20), EndDate = new DateTime(DateTime.Now.Year, 9, 20), Predecessors = "30FS", IsMilestone = true },
					new GanttSampleTask { Id = 32, Name = "Promo", StartDate = new DateTime(DateTime.Now.Year, 9, 20), EndDate = new DateTime(DateTime.Now.Year, 9, 24), Predecessors = "31FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 33,
				Name = "Review",
				StartDate = new DateTime(DateTime.Now.Year, 9, 25),
				EndDate = new DateTime(DateTime.Now.Year, 10, 16),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 34, Name = "Sales check", StartDate = new DateTime(DateTime.Now.Year, 9, 25), EndDate = new DateTime(DateTime.Now.Year, 10, 1), Predecessors = "32FS" },
					new GanttSampleTask { Id = 35, Name = "Staff chat", StartDate = new DateTime(DateTime.Now.Year, 10, 2), EndDate = new DateTime(DateTime.Now.Year, 10, 4), Predecessors = "34FS" },
					new GanttSampleTask { Id = 36, Name = "Range fix", StartDate = new DateTime(DateTime.Now.Year, 10, 7), EndDate = new DateTime(DateTime.Now.Year, 10, 9), Predecessors = "35FS" },
					new GanttSampleTask { Id = 37, Name = "Plan b", StartDate = new DateTime(DateTime.Now.Year, 10, 10), EndDate = new DateTime(DateTime.Now.Year, 10, 16), Predecessors = "36FS" },
				},
			},
		};
	}

	public IList<GanttSampleTask> Tasks { get; }
}
