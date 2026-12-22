namespace SampleBrowser.Maui.Gantt.SfGantt;

public class SchedulingModeViewModel
{
	public SchedulingModeViewModel()
	{
		Tasks = new List<GanttSampleTask>
		{
			new GanttSampleTask
			{
				Id = 1,
				Name = "Scoping",
				StartDate = new DateTime(DateTime.Now.Year, 7, 1),
				EndDate = new DateTime(DateTime.Now.Year, 7, 15),
				Progress = 100,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 2, Name = "Kickoff", StartDate = new DateTime(DateTime.Now.Year, 7, 1), EndDate = new DateTime(DateTime.Now.Year, 7, 2), Progress = 100 },
					new GanttSampleTask { Id = 3, Name = "Risk map", StartDate = new DateTime(DateTime.Now.Year, 7, 3), EndDate = new DateTime(DateTime.Now.Year, 7, 9), Progress = 100, Predecessors = "2FS" },
					new GanttSampleTask { Id = 4, Name = "Audit plan", StartDate = new DateTime(DateTime.Now.Year, 7, 10), EndDate = new DateTime(DateTime.Now.Year, 7, 12), Progress = 100, Predecessors = "3FS" },
					new GanttSampleTask { Id = 5, Name = "Plan agreed", StartDate = new DateTime(DateTime.Now.Year, 7, 15), EndDate = new DateTime(DateTime.Now.Year, 7, 15), Progress = 100, Predecessors = "4FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 6,
				Name = "Fieldwork",
				StartDate = new DateTime(DateTime.Now.Year, 7, 15),
				EndDate = new DateTime(DateTime.Now.Year, 8, 6),
				Progress = 62,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 7, Name = "Finance", StartDate = new DateTime(DateTime.Now.Year, 7, 15), EndDate = new DateTime(DateTime.Now.Year, 7, 24), Progress = 90, Predecessors = "5FS" },
					new GanttSampleTask { Id = 8, Name = "Operations", StartDate = new DateTime(DateTime.Now.Year, 7, 15), EndDate = new DateTime(DateTime.Now.Year, 7, 26), Progress = 70, Predecessors = "5FS" },
					new GanttSampleTask { Id = 9, Name = "IT systems", StartDate = new DateTime(DateTime.Now.Year, 7, 15), EndDate = new DateTime(DateTime.Now.Year, 7, 30), Progress = 60, Predecessors = "5FS", IsManual = true  },
					new GanttSampleTask { Id = 10, Name = "Interviews", StartDate = new DateTime(DateTime.Now.Year, 7, 31), EndDate = new DateTime(DateTime.Now.Year, 8, 6), Progress = 30, Predecessors = "7FS,8FS,9FS", IsManual = true },
				},
			},
			new GanttSampleTask
			{
				Id = 11,
				Name = "Reporting",
				StartDate = new DateTime(DateTime.Now.Year, 8, 7),
				EndDate = new DateTime(DateTime.Now.Year, 8, 28),
				Progress = 8,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 12, Name = "Findings", StartDate = new DateTime(DateTime.Now.Year, 8, 7), EndDate = new DateTime(DateTime.Now.Year, 8, 13), Progress = 20, Predecessors = "10FS" },
					new GanttSampleTask { Id = 13, Name = "Draft", StartDate = new DateTime(DateTime.Now.Year, 8, 14), EndDate = new DateTime(DateTime.Now.Year, 8, 21), Progress = 10, Predecessors = "12FS" },
					new GanttSampleTask { Id = 14, Name = "Review", StartDate = new DateTime(DateTime.Now.Year, 8, 22), EndDate = new DateTime(DateTime.Now.Year, 8, 27), Predecessors = "13FS" , IsManual = true},
					new GanttSampleTask { Id = 15, Name = "Final report", StartDate = new DateTime(DateTime.Now.Year, 8, 28), EndDate = new DateTime(DateTime.Now.Year, 8, 28), Predecessors = "14FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 16,
				Name = "Follow-up",
				StartDate = new DateTime(DateTime.Now.Year, 8, 28),
				EndDate = new DateTime(DateTime.Now.Year, 9, 11),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 17, Name = "Actions", StartDate = new DateTime(DateTime.Now.Year, 8, 28), EndDate = new DateTime(DateTime.Now.Year, 9, 4), Predecessors = "15FS" },
					new GanttSampleTask { Id = 18, Name = "Re-check", StartDate = new DateTime(DateTime.Now.Year, 9, 5), EndDate = new DateTime(DateTime.Now.Year, 9, 11), Predecessors = "17FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 19,
				Name = "Close",
				StartDate = new DateTime(DateTime.Now.Year, 9, 13),
				EndDate = new DateTime(DateTime.Now.Year, 9, 23),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 20, Name = "Sign-off", StartDate = new DateTime(DateTime.Now.Year, 9, 13), EndDate = new DateTime(DateTime.Now.Year, 9, 16), Predecessors = "18FS", IsManual = true },
					new GanttSampleTask { Id = 21, Name = "Archive", StartDate = new DateTime(DateTime.Now.Year, 9, 17), EndDate = new DateTime(DateTime.Now.Year, 9, 19), Predecessors = "20FS" },
					new GanttSampleTask { Id = 22, Name = "Lessons", StartDate = new DateTime(DateTime.Now.Year, 9, 17), EndDate = new DateTime(DateTime.Now.Year, 9, 20), Predecessors = "20FS" },
					new GanttSampleTask { Id = 23, Name = "Closed", StartDate = new DateTime(DateTime.Now.Year, 9, 23), EndDate = new DateTime(DateTime.Now.Year, 9, 23), Predecessors = "22FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 24,
				Name = "Prepare next",
				StartDate = new DateTime(DateTime.Now.Year, 9, 23),
				EndDate = new DateTime(DateTime.Now.Year, 10, 7),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 25, Name = "Next plan", StartDate = new DateTime(DateTime.Now.Year, 9, 23), EndDate = new DateTime(DateTime.Now.Year, 9, 27), Predecessors = "23FS", IsManual = true },
					new GanttSampleTask { Id = 26, Name = "Training", StartDate = new DateTime(DateTime.Now.Year, 9, 30), EndDate = new DateTime(DateTime.Now.Year, 10, 3), Predecessors = "25FS" },
					new GanttSampleTask { Id = 27, Name = "Tools", StartDate = new DateTime(DateTime.Now.Year, 9, 30), EndDate = new DateTime(DateTime.Now.Year, 10, 7), Predecessors = "25FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 28,
				Name = "Quality",
				StartDate = new DateTime(DateTime.Now.Year, 7, 31),
				EndDate = new DateTime(DateTime.Now.Year, 8, 26),
				Progress = 13,
				IsManual = true,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 29, Name = "Peer review", StartDate = new DateTime(DateTime.Now.Year, 8, 14), EndDate = new DateTime(DateTime.Now.Year, 8, 19), Progress = 10, Predecessors = "12FS" },
					new GanttSampleTask { Id = 30, Name = "Sampling", StartDate = new DateTime(DateTime.Now.Year, 7, 31), EndDate = new DateTime(DateTime.Now.Year, 8, 7), Progress = 30, Predecessors = "7FS", IsManual = true },
					new GanttSampleTask { Id = 31, Name = "Recheck", StartDate = new DateTime(DateTime.Now.Year, 8, 22), EndDate = new DateTime(DateTime.Now.Year, 8, 26), Predecessors = "29FS" },
				},
			},
		};
	}

	public IList<GanttSampleTask> Tasks { get; }
}
