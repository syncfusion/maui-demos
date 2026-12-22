namespace SampleBrowser.Maui.Gantt.SfGantt;

public class HolidaysViewModel
{
	public HolidaysViewModel()
	{
		Tasks = new List<GanttSampleTask>
		{
			new GanttSampleTask
			{
				Id = 1,
				Name = "Discovery",
				StartDate = new DateTime(DateTime.Now.Year, 1, 29),
				EndDate = new DateTime(DateTime.Now.Year, 2, 9),
				Progress = 99,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 2, Name = "Workshop", StartDate = new DateTime(DateTime.Now.Year, 1, 29), EndDate = new DateTime(DateTime.Now.Year, 1, 30), Progress = 100 },
					new GanttSampleTask { Id = 3, Name = "Backlog", StartDate = new DateTime(DateTime.Now.Year, 1, 31), EndDate = new DateTime(DateTime.Now.Year, 2, 5), Progress = 100, Predecessors = "2FS" },
					new GanttSampleTask { Id = 4, Name = "Sizing", StartDate = new DateTime(DateTime.Now.Year, 2, 6), EndDate = new DateTime(DateTime.Now.Year, 2, 8), Progress = 95, Predecessors = "3FS" },
					new GanttSampleTask { Id = 5, Name = "Approved", StartDate = new DateTime(DateTime.Now.Year, 2, 9), EndDate = new DateTime(DateTime.Now.Year, 2, 9), Progress = 100, Predecessors = "4FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 6,
				Name = "UX",
				StartDate = new DateTime(DateTime.Now.Year, 2, 9),
				EndDate = new DateTime(DateTime.Now.Year, 2, 27),
				Progress = 86,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 7, Name = "Flows", StartDate = new DateTime(DateTime.Now.Year, 2, 9), EndDate = new DateTime(DateTime.Now.Year, 2, 15), Progress = 100, Predecessors = "5FS" },
					new GanttSampleTask { Id = 8, Name = "Components", StartDate = new DateTime(DateTime.Now.Year, 2, 16), EndDate = new DateTime(DateTime.Now.Year, 2, 23), Progress = 85, Predecessors = "7FS" },
					new GanttSampleTask { Id = 9, Name = "Contracts", StartDate = new DateTime(DateTime.Now.Year, 2, 16), EndDate = new DateTime(DateTime.Now.Year, 2, 22), Progress = 95, Predecessors = "7FS" },
					new GanttSampleTask { Id = 10, Name = "Demo", StartDate = new DateTime(DateTime.Now.Year, 2, 26), EndDate = new DateTime(DateTime.Now.Year, 2, 27), Progress = 65, Predecessors = "8FS,9FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 11,
				Name = "Develop",
				StartDate = new DateTime(DateTime.Now.Year, 2, 28),
				EndDate = new DateTime(DateTime.Now.Year, 4, 3),
				Progress = 39,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 12, Name = "API", StartDate = new DateTime(DateTime.Now.Year, 2, 28), EndDate = new DateTime(DateTime.Now.Year, 3, 19), Progress = 65, Predecessors = "10FS" },
					new GanttSampleTask { Id = 13, Name = "App UI", StartDate = new DateTime(DateTime.Now.Year, 2, 28), EndDate = new DateTime(DateTime.Now.Year, 3, 22), Progress = 55, Predecessors = "10FS" },
					new GanttSampleTask { Id = 14, Name = "Wiring", StartDate = new DateTime(DateTime.Now.Year, 3, 25), EndDate = new DateTime(DateTime.Now.Year, 4, 2), Progress = 35, Predecessors = "12FS,13FS" },
					new GanttSampleTask { Id = 15, Name = "Feature lock", StartDate = new DateTime(DateTime.Now.Year, 4, 3), EndDate = new DateTime(DateTime.Now.Year, 4, 3), Predecessors = "14FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 16,
				Name = "QA",
				StartDate = new DateTime(DateTime.Now.Year, 4, 3),
				EndDate = new DateTime(DateTime.Now.Year, 4, 25),
				Progress = 10,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 17, Name = "QA plan", StartDate = new DateTime(DateTime.Now.Year, 4, 3), EndDate = new DateTime(DateTime.Now.Year, 4, 5), Progress = 25, Predecessors = "15FS" },
					new GanttSampleTask { Id = 18, Name = "Regression", StartDate = new DateTime(DateTime.Now.Year, 4, 8), EndDate = new DateTime(DateTime.Now.Year, 4, 17), Progress = 15, Predecessors = "17FS" },
					new GanttSampleTask { Id = 19, Name = "Load test", StartDate = new DateTime(DateTime.Now.Year, 4, 8), EndDate = new DateTime(DateTime.Now.Year, 4, 15), Predecessors = "17FS" },
					new GanttSampleTask { Id = 20, Name = "Bug fixes", StartDate = new DateTime(DateTime.Now.Year, 4, 18), EndDate = new DateTime(DateTime.Now.Year, 4, 25), Predecessors = "18FS,19FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 21,
				Name = "Launch",
				StartDate = new DateTime(DateTime.Now.Year, 4, 26),
				EndDate = new DateTime(DateTime.Now.Year, 5, 3),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 22, Name = "Beta", StartDate = new DateTime(DateTime.Now.Year, 4, 26), EndDate = new DateTime(DateTime.Now.Year, 4, 30), Predecessors = "20FS" },
					new GanttSampleTask { Id = 23, Name = "Help pages", StartDate = new DateTime(DateTime.Now.Year, 4, 26), EndDate = new DateTime(DateTime.Now.Year, 5, 2), Predecessors = "20FS" },
					new GanttSampleTask { Id = 24, Name = "Store live", StartDate = new DateTime(DateTime.Now.Year, 5, 3), EndDate = new DateTime(DateTime.Now.Year, 5, 3), Predecessors = "22FS,23FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 25,
				Name = "Run",
				StartDate = new DateTime(DateTime.Now.Year, 5, 3),
				EndDate = new DateTime(DateTime.Now.Year, 5, 22),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 26, Name = "Alerts", StartDate = new DateTime(DateTime.Now.Year, 5, 3), EndDate = new DateTime(DateTime.Now.Year, 5, 8), Predecessors = "24FS" },
					new GanttSampleTask { Id = 27, Name = "Patch slot", StartDate = new DateTime(DateTime.Now.Year, 5, 9), EndDate = new DateTime(DateTime.Now.Year, 5, 13), Predecessors = "26FS" },
					new GanttSampleTask { Id = 28, Name = "Reviews", StartDate = new DateTime(DateTime.Now.Year, 5, 9), EndDate = new DateTime(DateTime.Now.Year, 5, 20), Predecessors = "26FS" },
					new GanttSampleTask { Id = 29, Name = "Lessons", StartDate = new DateTime(DateTime.Now.Year, 5, 21), EndDate = new DateTime(DateTime.Now.Year, 5, 22), Predecessors = "28FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 30,
				Name = "Care",
				StartDate = new DateTime(DateTime.Now.Year, 5, 3),
				EndDate = new DateTime(DateTime.Now.Year, 5, 16),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 31, Name = "Playbook", StartDate = new DateTime(DateTime.Now.Year, 5, 3), EndDate = new DateTime(DateTime.Now.Year, 5, 9), Predecessors = "24FS" },
					new GanttSampleTask { Id = 32, Name = "Coaching", StartDate = new DateTime(DateTime.Now.Year, 5, 10), EndDate = new DateTime(DateTime.Now.Year, 5, 15), Predecessors = "31FS" },
					new GanttSampleTask { Id = 33, Name = "Done", StartDate = new DateTime(DateTime.Now.Year, 5, 16), EndDate = new DateTime(DateTime.Now.Year, 5, 16), Predecessors = "32FS", IsMilestone = true },
				},
			},
		};
	}

	public IList<GanttSampleTask> Tasks { get; }
}
