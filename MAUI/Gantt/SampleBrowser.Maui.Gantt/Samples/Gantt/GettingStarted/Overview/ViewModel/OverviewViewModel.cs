namespace SampleBrowser.Maui.Gantt.SfGantt;

public class OverviewViewModel
{
	public OverviewViewModel()
	{
		Tasks = new List<GanttSampleTask>
		{
			new GanttSampleTask
			{
				Id = 1,
				Name = "Planning",
				StartDate = new DateTime(DateTime.Now.Year, 1, 8),
				EndDate = new DateTime(DateTime.Now.Year, 1, 19),
				Progress = 98,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 2, Name = "Kickoff", StartDate = new DateTime(DateTime.Now.Year, 1, 8), EndDate = new DateTime(DateTime.Now.Year, 1, 9), Progress = 100 },
					new GanttSampleTask { Id = 3, Name = "Scope", StartDate = new DateTime(DateTime.Now.Year, 1, 10), EndDate = new DateTime(DateTime.Now.Year, 1, 15), Progress = 100, Predecessors = "2FS" },
					new GanttSampleTask { Id = 4, Name = "Estimates", StartDate = new DateTime(DateTime.Now.Year, 1, 16), EndDate = new DateTime(DateTime.Now.Year, 1, 18), Progress = 90, Predecessors = "3FS" },
					new GanttSampleTask { Id = 5, Name = "Plan signed", StartDate = new DateTime(DateTime.Now.Year, 1, 19), EndDate = new DateTime(DateTime.Now.Year, 1, 19), Progress = 100, Predecessors = "4FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 6,
				Name = "Design",
				StartDate = new DateTime(DateTime.Now.Year, 1, 19),
				EndDate = new DateTime(DateTime.Now.Year, 2, 6),
				Progress = 82,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 7, Name = "Wireframes", StartDate = new DateTime(DateTime.Now.Year, 1, 19), EndDate = new DateTime(DateTime.Now.Year, 1, 25), Progress = 100, Predecessors = "5FS" },
					new GanttSampleTask { Id = 8, Name = "UI kit", StartDate = new DateTime(DateTime.Now.Year, 1, 26), EndDate = new DateTime(DateTime.Now.Year, 2, 2), Progress = 80, Predecessors = "7FS" },
					new GanttSampleTask { Id = 9, Name = "API design", StartDate = new DateTime(DateTime.Now.Year, 1, 26), EndDate = new DateTime(DateTime.Now.Year, 2, 1), Progress = 90, Predecessors = "7FS" },
					new GanttSampleTask { Id = 10, Name = "Review", StartDate = new DateTime(DateTime.Now.Year, 2, 5), EndDate = new DateTime(DateTime.Now.Year, 2, 6), Progress = 60, Predecessors = "8FS,9FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 11,
				Name = "Build",
				StartDate = new DateTime(DateTime.Now.Year, 2, 7),
				EndDate = new DateTime(DateTime.Now.Year, 3, 13),
				Progress = 35,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 12, Name = "Backend", StartDate = new DateTime(DateTime.Now.Year, 2, 7), EndDate = new DateTime(DateTime.Now.Year, 2, 27), Progress = 60, Predecessors = "10FS" },
					new GanttSampleTask { Id = 13, Name = "Frontend", StartDate = new DateTime(DateTime.Now.Year, 2, 7), EndDate = new DateTime(DateTime.Now.Year, 3, 1), Progress = 50, Predecessors = "10FS" },
					new GanttSampleTask { Id = 14, Name = "Integration", StartDate = new DateTime(DateTime.Now.Year, 3, 4), EndDate = new DateTime(DateTime.Now.Year, 3, 12), Progress = 30, Predecessors = "12FS,13FS" },
					new GanttSampleTask { Id = 15, Name = "Code freeze", StartDate = new DateTime(DateTime.Now.Year, 3, 13), EndDate = new DateTime(DateTime.Now.Year, 3, 13), Predecessors = "14FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 16,
				Name = "Test",
				StartDate = new DateTime(DateTime.Now.Year, 3, 13),
				EndDate = new DateTime(DateTime.Now.Year, 4, 4),
				Progress = 8,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 17, Name = "Test plan", StartDate = new DateTime(DateTime.Now.Year, 3, 13), EndDate = new DateTime(DateTime.Now.Year, 3, 15), Progress = 20, Predecessors = "15FS" },
					new GanttSampleTask { Id = 18, Name = "Functional", StartDate = new DateTime(DateTime.Now.Year, 3, 18), EndDate = new DateTime(DateTime.Now.Year, 3, 27), Progress = 10, Predecessors = "17FS" },
					new GanttSampleTask { Id = 19, Name = "Performance", StartDate = new DateTime(DateTime.Now.Year, 3, 18), EndDate = new DateTime(DateTime.Now.Year, 3, 25), Predecessors = "17FS" },
					new GanttSampleTask { Id = 20, Name = "Fixes", StartDate = new DateTime(DateTime.Now.Year, 3, 28), EndDate = new DateTime(DateTime.Now.Year, 4, 4), Predecessors = "18FS,19FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 21,
				Name = "Release",
				StartDate = new DateTime(DateTime.Now.Year, 4, 5),
				EndDate = new DateTime(DateTime.Now.Year, 4, 12),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 22, Name = "Staging", StartDate = new DateTime(DateTime.Now.Year, 4, 5), EndDate = new DateTime(DateTime.Now.Year, 4, 9), Predecessors = "20FS" },
					new GanttSampleTask { Id = 23, Name = "Docs", StartDate = new DateTime(DateTime.Now.Year, 4, 5), EndDate = new DateTime(DateTime.Now.Year, 4, 11), Predecessors = "20FS" },
					new GanttSampleTask { Id = 24, Name = "Go live", StartDate = new DateTime(DateTime.Now.Year, 4, 12), EndDate = new DateTime(DateTime.Now.Year, 4, 12), Predecessors = "22FS,23FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 25,
				Name = "Operations",
				StartDate = new DateTime(DateTime.Now.Year, 4, 12),
				EndDate = new DateTime(DateTime.Now.Year, 5, 1),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 26, Name = "Monitoring", StartDate = new DateTime(DateTime.Now.Year, 4, 12), EndDate = new DateTime(DateTime.Now.Year, 4, 17), Predecessors = "24FS" },
					new GanttSampleTask { Id = 27, Name = "Hotfix window", StartDate = new DateTime(DateTime.Now.Year, 4, 18), EndDate = new DateTime(DateTime.Now.Year, 4, 22), Predecessors = "26FS" },
					new GanttSampleTask { Id = 28, Name = "Feedback", StartDate = new DateTime(DateTime.Now.Year, 4, 18), EndDate = new DateTime(DateTime.Now.Year, 4, 29), Predecessors = "26FS" },
					new GanttSampleTask { Id = 29, Name = "Retro", StartDate = new DateTime(DateTime.Now.Year, 4, 30), EndDate = new DateTime(DateTime.Now.Year, 5, 1), Predecessors = "28FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 30,
				Name = "Support",
				StartDate = new DateTime(DateTime.Now.Year, 4, 12),
				EndDate = new DateTime(DateTime.Now.Year, 4, 25),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 31, Name = "Runbook", StartDate = new DateTime(DateTime.Now.Year, 4, 12), EndDate = new DateTime(DateTime.Now.Year, 4, 18), Predecessors = "24FS" },
					new GanttSampleTask { Id = 32, Name = "Training", StartDate = new DateTime(DateTime.Now.Year, 4, 19), EndDate = new DateTime(DateTime.Now.Year, 4, 24), Predecessors = "31FS" },
					new GanttSampleTask { Id = 33, Name = "Handover", StartDate = new DateTime(DateTime.Now.Year, 4, 25), EndDate = new DateTime(DateTime.Now.Year, 4, 25), Predecessors = "32FS", IsMilestone = true },
				},
			},
		};
	}

	public IList<GanttSampleTask> Tasks { get; }
}
