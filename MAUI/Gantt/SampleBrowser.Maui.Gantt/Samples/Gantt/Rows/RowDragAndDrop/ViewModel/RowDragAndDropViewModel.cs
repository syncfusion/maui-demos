namespace SampleBrowser.Maui.Gantt.SfGantt;

public class RowDragAndDropViewModel
{
	public RowDragAndDropViewModel()
	{
		Tasks = new List<GanttSampleTask>
		{
			new GanttSampleTask
			{
				Id = 1,
				Name = "Discovery",
				StartDate = new DateTime(DateTime.Now.Year, 10, 7),
				EndDate = new DateTime(DateTime.Now.Year, 10, 23),
				Progress = 74,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 2, Name = "Interviews", StartDate = new DateTime(DateTime.Now.Year, 10, 7), EndDate = new DateTime(DateTime.Now.Year, 10, 9), Progress = 100 },
					new GanttSampleTask { Id = 3, Name = "Journey map", StartDate = new DateTime(DateTime.Now.Year, 10, 10), EndDate = new DateTime(DateTime.Now.Year, 10, 16), Progress = 83, Predecessors = "2FS" },
					new GanttSampleTask { Id = 4, Name = "Needs", StartDate = new DateTime(DateTime.Now.Year, 10, 17), EndDate = new DateTime(DateTime.Now.Year, 10, 22), Progress = 66, Predecessors = "3FS" },
					new GanttSampleTask { Id = 5, Name = "Scope", StartDate = new DateTime(DateTime.Now.Year, 10, 23), EndDate = new DateTime(DateTime.Now.Year, 10, 23), Progress = 49, Predecessors = "4FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 6,
				Name = "Design",
				StartDate = new DateTime(DateTime.Now.Year, 10, 23),
				EndDate = new DateTime(DateTime.Now.Year, 11, 14),
				Progress = 52,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 7, Name = "Flows", StartDate = new DateTime(DateTime.Now.Year, 10, 23), EndDate = new DateTime(DateTime.Now.Year, 10, 29), Progress = 78, Predecessors = "5FS" },
					new GanttSampleTask { Id = 8, Name = "Prototype", StartDate = new DateTime(DateTime.Now.Year, 10, 30), EndDate = new DateTime(DateTime.Now.Year, 11, 4), Progress = 61, Predecessors = "7FS" },
					new GanttSampleTask { Id = 9, Name = "Usability", StartDate = new DateTime(DateTime.Now.Year, 11, 5), EndDate = new DateTime(DateTime.Now.Year, 11, 12), Progress = 44, Predecessors = "8FS" },
					new GanttSampleTask { Id = 10, Name = "Sign-off", StartDate = new DateTime(DateTime.Now.Year, 11, 13), EndDate = new DateTime(DateTime.Now.Year, 11, 14), Progress = 27, Predecessors = "9FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 11,
				Name = "Core build",
				StartDate = new DateTime(DateTime.Now.Year, 11, 15),
				EndDate = new DateTime(DateTime.Now.Year, 12, 13),
				Progress = 24,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 12, Name = "Accounts", StartDate = new DateTime(DateTime.Now.Year, 11, 15), EndDate = new DateTime(DateTime.Now.Year, 11, 20), Progress = 56, Predecessors = "10FS" },
					new GanttSampleTask { Id = 13, Name = "Payments", StartDate = new DateTime(DateTime.Now.Year, 11, 21), EndDate = new DateTime(DateTime.Now.Year, 11, 28), Progress = 39, Predecessors = "12FS" },
					new GanttSampleTask { Id = 14, Name = "Cards", StartDate = new DateTime(DateTime.Now.Year, 11, 29), EndDate = new DateTime(DateTime.Now.Year, 12, 2), Progress = 22, Predecessors = "13FS" },
					new GanttSampleTask { Id = 15, Name = "Alerts", StartDate = new DateTime(DateTime.Now.Year, 12, 3), EndDate = new DateTime(DateTime.Now.Year, 12, 6), Progress = 5, Predecessors = "14FS" },
					new GanttSampleTask { Id = 16, Name = "Limits", StartDate = new DateTime(DateTime.Now.Year, 12, 9), EndDate = new DateTime(DateTime.Now.Year, 12, 13), Predecessors = "15FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 17,
				Name = "Security",
				StartDate = new DateTime(DateTime.Now.Year, 12, 16),
				EndDate = new DateTime(DateTime.Now.Year + 1, 1, 1),
				Progress = 13,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 18, Name = "Threat model", StartDate = new DateTime(DateTime.Now.Year, 12, 16), EndDate = new DateTime(DateTime.Now.Year, 12, 23), Progress = 34, Predecessors = "16FS" },
					new GanttSampleTask { Id = 19, Name = "Pen test", StartDate = new DateTime(DateTime.Now.Year, 12, 24), EndDate = new DateTime(DateTime.Now.Year, 12, 25), Progress = 17, Predecessors = "18FS" },
					new GanttSampleTask { Id = 20, Name = "Fixes", StartDate = new DateTime(DateTime.Now.Year, 12, 26), EndDate = new DateTime(DateTime.Now.Year, 12, 31), Predecessors = "19FS" },
					new GanttSampleTask { Id = 21, Name = "Approval", StartDate = new DateTime(DateTime.Now.Year + 1, 1, 1), EndDate = new DateTime(DateTime.Now.Year + 1, 1, 1), Predecessors = "20FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 22,
				Name = "Pilot",
				StartDate = new DateTime(DateTime.Now.Year + 1, 1, 1),
				EndDate = new DateTime(DateTime.Now.Year + 1, 1, 20),
				Progress = 3,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 23, Name = "Staff trial", StartDate = new DateTime(DateTime.Now.Year + 1, 1, 1), EndDate = new DateTime(DateTime.Now.Year + 1, 1, 2), Progress = 12, Predecessors = "21FS" },
					new GanttSampleTask { Id = 24, Name = "Beta users", StartDate = new DateTime(DateTime.Now.Year + 1, 1, 3), EndDate = new DateTime(DateTime.Now.Year + 1, 1, 8), Predecessors = "23FS" },
					new GanttSampleTask { Id = 25, Name = "Support", StartDate = new DateTime(DateTime.Now.Year + 1, 1, 9), EndDate = new DateTime(DateTime.Now.Year + 1, 1, 15), Predecessors = "24FS" },
					new GanttSampleTask { Id = 26, Name = "Metrics", StartDate = new DateTime(DateTime.Now.Year + 1, 1, 16), EndDate = new DateTime(DateTime.Now.Year + 1, 1, 20), Predecessors = "25FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 27,
				Name = "Rollout",
				StartDate = new DateTime(DateTime.Now.Year + 1, 1, 21),
				EndDate = new DateTime(DateTime.Now.Year + 1, 2, 6),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 28, Name = "Region one", StartDate = new DateTime(DateTime.Now.Year + 1, 1, 21), EndDate = new DateTime(DateTime.Now.Year + 1, 1, 24), Predecessors = "26FS" },
					new GanttSampleTask { Id = 29, Name = "Region two", StartDate = new DateTime(DateTime.Now.Year + 1, 1, 27), EndDate = new DateTime(DateTime.Now.Year + 1, 1, 31), Predecessors = "28FS" },
					new GanttSampleTask { Id = 30, Name = "Region three", StartDate = new DateTime(DateTime.Now.Year + 1, 2, 3), EndDate = new DateTime(DateTime.Now.Year + 1, 2, 5), Predecessors = "29FS" },
					new GanttSampleTask { Id = 31, Name = "Complete", StartDate = new DateTime(DateTime.Now.Year + 1, 2, 6), EndDate = new DateTime(DateTime.Now.Year + 1, 2, 6), Predecessors = "30FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 32,
				Name = "Run",
				StartDate = new DateTime(DateTime.Now.Year + 1, 2, 6),
				EndDate = new DateTime(DateTime.Now.Year + 1, 2, 27),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 33, Name = "Tuning", StartDate = new DateTime(DateTime.Now.Year + 1, 2, 6), EndDate = new DateTime(DateTime.Now.Year + 1, 2, 12), Predecessors = "31FS" },
					new GanttSampleTask { Id = 34, Name = "Reports", StartDate = new DateTime(DateTime.Now.Year + 1, 2, 13), EndDate = new DateTime(DateTime.Now.Year + 1, 2, 17), Predecessors = "33FS" },
					new GanttSampleTask { Id = 35, Name = "Training", StartDate = new DateTime(DateTime.Now.Year + 1, 2, 18), EndDate = new DateTime(DateTime.Now.Year + 1, 2, 20), Predecessors = "34FS" },
					new GanttSampleTask { Id = 36, Name = "Handover", StartDate = new DateTime(DateTime.Now.Year + 1, 2, 21), EndDate = new DateTime(DateTime.Now.Year + 1, 2, 27), Predecessors = "35FS" },
				},
			},
		};
	}

	public IList<GanttSampleTask> Tasks { get; }
}
