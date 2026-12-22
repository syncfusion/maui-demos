namespace SampleBrowser.Maui.Gantt.SfGantt;

public class SortingViewModel
{
	public SortingViewModel()
	{
		Tasks = new List<GanttSampleTask>
		{
			new GanttSampleTask
			{
				Id = 1,
				Name = "Research",
				StartDate = new DateTime(DateTime.Now.Year, 3, 4),
				EndDate = new DateTime(DateTime.Now.Year, 3, 18),
				Progress = 100,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 2, Name = "Audience", StartDate = new DateTime(DateTime.Now.Year, 3, 4), EndDate = new DateTime(DateTime.Now.Year, 3, 8), Progress = 100 },
					new GanttSampleTask { Id = 3, Name = "Competitors", StartDate = new DateTime(DateTime.Now.Year, 3, 4), EndDate = new DateTime(DateTime.Now.Year, 3, 11), Progress = 100 },
					new GanttSampleTask { Id = 4, Name = "Positioning", StartDate = new DateTime(DateTime.Now.Year, 3, 12), EndDate = new DateTime(DateTime.Now.Year, 3, 15), Progress = 100, Predecessors = "2FS,3FS" },
					new GanttSampleTask { Id = 5, Name = "Brief done", StartDate = new DateTime(DateTime.Now.Year, 3, 18), EndDate = new DateTime(DateTime.Now.Year, 3, 18), Progress = 100, Predecessors = "4FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 6,
				Name = "Creative",
				StartDate = new DateTime(DateTime.Now.Year, 3, 18),
				EndDate = new DateTime(DateTime.Now.Year, 4, 17),
				Progress = 70,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 7, Name = "Concepts", StartDate = new DateTime(DateTime.Now.Year, 3, 18), EndDate = new DateTime(DateTime.Now.Year, 3, 25), Progress = 90, Predecessors = "5FS" },
					new GanttSampleTask { Id = 8, Name = "Copy", StartDate = new DateTime(DateTime.Now.Year, 3, 26), EndDate = new DateTime(DateTime.Now.Year, 4, 1), Progress = 80, Predecessors = "7FS" },
					new GanttSampleTask { Id = 9, Name = "Visuals", StartDate = new DateTime(DateTime.Now.Year, 3, 26), EndDate = new DateTime(DateTime.Now.Year, 4, 4), Progress = 70, Predecessors = "7FS" },
					new GanttSampleTask { Id = 10, Name = "Video", StartDate = new DateTime(DateTime.Now.Year, 4, 5), EndDate = new DateTime(DateTime.Now.Year, 4, 17), Progress = 40, Predecessors = "8FS,9FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 11,
				Name = "Channels",
				StartDate = new DateTime(DateTime.Now.Year, 3, 26),
				EndDate = new DateTime(DateTime.Now.Year, 4, 25),
				Progress = 30,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 12, Name = "Website", StartDate = new DateTime(DateTime.Now.Year, 3, 26), EndDate = new DateTime(DateTime.Now.Year, 4, 10), Progress = 60, Predecessors = "7FS" },
					new GanttSampleTask { Id = 13, Name = "Email", StartDate = new DateTime(DateTime.Now.Year, 4, 11), EndDate = new DateTime(DateTime.Now.Year, 4, 17), Progress = 30, Predecessors = "12FS" },
					new GanttSampleTask { Id = 14, Name = "Social", StartDate = new DateTime(DateTime.Now.Year, 4, 18), EndDate = new DateTime(DateTime.Now.Year, 4, 25), Progress = 20, Predecessors = "13FS" },
					new GanttSampleTask { Id = 15, Name = "Press", StartDate = new DateTime(DateTime.Now.Year, 4, 18), EndDate = new DateTime(DateTime.Now.Year, 4, 23), Progress = 10, Predecessors = "13FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 16,
				Name = "Launch",
				StartDate = new DateTime(DateTime.Now.Year, 4, 26),
				EndDate = new DateTime(DateTime.Now.Year, 5, 9),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 17, Name = "Dry run", StartDate = new DateTime(DateTime.Now.Year, 4, 26), EndDate = new DateTime(DateTime.Now.Year, 4, 29), Predecessors = "14FS,15FS" },
					new GanttSampleTask { Id = 18, Name = "Go live", StartDate = new DateTime(DateTime.Now.Year, 4, 30), EndDate = new DateTime(DateTime.Now.Year, 4, 30), Predecessors = "17FS", IsMilestone = true },
					new GanttSampleTask { Id = 19, Name = "Report", StartDate = new DateTime(DateTime.Now.Year, 4, 30), EndDate = new DateTime(DateTime.Now.Year, 5, 9), Predecessors = "18FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 20,
				Name = "Measure",
				StartDate = new DateTime(DateTime.Now.Year, 4, 26),
				EndDate = new DateTime(DateTime.Now.Year, 5, 17),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 21, Name = "Tracking", StartDate = new DateTime(DateTime.Now.Year, 4, 26), EndDate = new DateTime(DateTime.Now.Year, 4, 30), Predecessors = "14FS,15FS" },
					new GanttSampleTask { Id = 22, Name = "Weekly report", StartDate = new DateTime(DateTime.Now.Year, 5, 1), EndDate = new DateTime(DateTime.Now.Year, 5, 7), Predecessors = "21FS" },
					new GanttSampleTask { Id = 23, Name = "Budget check", StartDate = new DateTime(DateTime.Now.Year, 5, 1), EndDate = new DateTime(DateTime.Now.Year, 5, 3), Predecessors = "21FS" },
					new GanttSampleTask { Id = 24, Name = "A/B tests", StartDate = new DateTime(DateTime.Now.Year, 5, 8), EndDate = new DateTime(DateTime.Now.Year, 5, 17), Predecessors = "22FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 25,
				Name = "Follow-up",
				StartDate = new DateTime(DateTime.Now.Year, 5, 8),
				EndDate = new DateTime(DateTime.Now.Year, 5, 31),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 26, Name = "Leads", StartDate = new DateTime(DateTime.Now.Year, 5, 8), EndDate = new DateTime(DateTime.Now.Year, 5, 15), Predecessors = "22FS" },
					new GanttSampleTask { Id = 27, Name = "Nurture", StartDate = new DateTime(DateTime.Now.Year, 5, 16), EndDate = new DateTime(DateTime.Now.Year, 5, 27), Predecessors = "26FS" },
					new GanttSampleTask { Id = 28, Name = "Wrap report", StartDate = new DateTime(DateTime.Now.Year, 5, 28), EndDate = new DateTime(DateTime.Now.Year, 5, 30), Predecessors = "27FS" },
					new GanttSampleTask { Id = 29, Name = "Closed", StartDate = new DateTime(DateTime.Now.Year, 5, 31), EndDate = new DateTime(DateTime.Now.Year, 5, 31), Predecessors = "28FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 30,
				Name = "Partners",
				StartDate = new DateTime(DateTime.Now.Year, 3, 26),
				EndDate = new DateTime(DateTime.Now.Year, 4, 17),
				Progress = 23,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 31, Name = "Outreach", StartDate = new DateTime(DateTime.Now.Year, 3, 26), EndDate = new DateTime(DateTime.Now.Year, 4, 1), Progress = 40, Predecessors = "7FS" },
					new GanttSampleTask { Id = 32, Name = "Contracts", StartDate = new DateTime(DateTime.Now.Year, 4, 2), EndDate = new DateTime(DateTime.Now.Year, 4, 9), Progress = 20, Predecessors = "31FS" },
					new GanttSampleTask { Id = 33, Name = "Co-posts", StartDate = new DateTime(DateTime.Now.Year, 4, 10), EndDate = new DateTime(DateTime.Now.Year, 4, 17), Progress = 10, Predecessors = "32FS" },
				},
			},
		};
	}

	public IList<GanttSampleTask> Tasks { get; }
}
