namespace SampleBrowser.Maui.Gantt.SfGantt;

public class ColumnReorderViewModel
{
	public ColumnReorderViewModel()
	{
		Tasks = new List<GanttSampleTask>
		{
			new GanttSampleTask
			{
				Id = 1,
				Name = "Study design",
				StartDate = new DateTime(DateTime.Now.Year, 7, 15),
				EndDate = new DateTime(DateTime.Now.Year, 7, 31),
				Progress = 74,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 2, Name = "Protocol", StartDate = new DateTime(DateTime.Now.Year, 7, 15), EndDate = new DateTime(DateTime.Now.Year, 7, 17), Progress = 100 },
					new GanttSampleTask { Id = 3, Name = "Ethics", StartDate = new DateTime(DateTime.Now.Year, 7, 18), EndDate = new DateTime(DateTime.Now.Year, 7, 24), Progress = 83, Predecessors = "2FS" },
					new GanttSampleTask { Id = 4, Name = "Sites", StartDate = new DateTime(DateTime.Now.Year, 7, 25), EndDate = new DateTime(DateTime.Now.Year, 7, 30), Progress = 66, Predecessors = "3FS" },
					new GanttSampleTask { Id = 5, Name = "Approved", StartDate = new DateTime(DateTime.Now.Year, 7, 31), EndDate = new DateTime(DateTime.Now.Year, 7, 31), Progress = 49, Predecessors = "4FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 6,
				Name = "Recruit",
				StartDate = new DateTime(DateTime.Now.Year, 7, 31),
				EndDate = new DateTime(DateTime.Now.Year, 8, 23),
				Progress = 44,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 7, Name = "Ads", StartDate = new DateTime(DateTime.Now.Year, 7, 31), EndDate = new DateTime(DateTime.Now.Year, 8, 6), Progress = 78, Predecessors = "5FS" },
					new GanttSampleTask { Id = 8, Name = "Screening", StartDate = new DateTime(DateTime.Now.Year, 8, 7), EndDate = new DateTime(DateTime.Now.Year, 8, 12), Progress = 61, Predecessors = "7FS" },
					new GanttSampleTask { Id = 9, Name = "Consent", StartDate = new DateTime(DateTime.Now.Year, 8, 13), EndDate = new DateTime(DateTime.Now.Year, 8, 20), Progress = 44, Predecessors = "8FS" },
					new GanttSampleTask { Id = 10, Name = "Enrol", StartDate = new DateTime(DateTime.Now.Year, 8, 21), EndDate = new DateTime(DateTime.Now.Year, 8, 22), Progress = 27, Predecessors = "9FS" },
					new GanttSampleTask { Id = 11, Name = "Full cohort", StartDate = new DateTime(DateTime.Now.Year, 8, 23), EndDate = new DateTime(DateTime.Now.Year, 8, 23), Progress = 10, Predecessors = "10FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 12,
				Name = "Phase one",
				StartDate = new DateTime(DateTime.Now.Year, 8, 23),
				EndDate = new DateTime(DateTime.Now.Year, 9, 20),
				Progress = 24,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 13, Name = "Baseline", StartDate = new DateTime(DateTime.Now.Year, 8, 23), EndDate = new DateTime(DateTime.Now.Year, 8, 28), Progress = 56, Predecessors = "11FS" },
					new GanttSampleTask { Id = 14, Name = "Dose A", StartDate = new DateTime(DateTime.Now.Year, 8, 29), EndDate = new DateTime(DateTime.Now.Year, 9, 5), Progress = 39, Predecessors = "13FS" },
					new GanttSampleTask { Id = 15, Name = "Dose B", StartDate = new DateTime(DateTime.Now.Year, 9, 6), EndDate = new DateTime(DateTime.Now.Year, 9, 9), Progress = 22, Predecessors = "14FS" },
					new GanttSampleTask { Id = 16, Name = "Checks", StartDate = new DateTime(DateTime.Now.Year, 9, 10), EndDate = new DateTime(DateTime.Now.Year, 9, 13), Progress = 5, Predecessors = "15FS" },
					new GanttSampleTask { Id = 17, Name = "Interim", StartDate = new DateTime(DateTime.Now.Year, 9, 16), EndDate = new DateTime(DateTime.Now.Year, 9, 20), Predecessors = "16FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 18,
				Name = "Phase two",
				StartDate = new DateTime(DateTime.Now.Year, 9, 23),
				EndDate = new DateTime(DateTime.Now.Year, 10, 15),
				Progress = 13,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 19, Name = "Follow-up", StartDate = new DateTime(DateTime.Now.Year, 9, 23), EndDate = new DateTime(DateTime.Now.Year, 9, 30), Progress = 34, Predecessors = "17FS" },
					new GanttSampleTask { Id = 20, Name = "Labs", StartDate = new DateTime(DateTime.Now.Year, 10, 1), EndDate = new DateTime(DateTime.Now.Year, 10, 2), Progress = 17, Predecessors = "19FS" },
					new GanttSampleTask { Id = 21, Name = "Imaging", StartDate = new DateTime(DateTime.Now.Year, 10, 3), EndDate = new DateTime(DateTime.Now.Year, 10, 8), Predecessors = "20FS" },
					new GanttSampleTask { Id = 22, Name = "Visits", StartDate = new DateTime(DateTime.Now.Year, 10, 9), EndDate = new DateTime(DateTime.Now.Year, 10, 15), Predecessors = "21FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 23,
				Name = "Data",
				StartDate = new DateTime(DateTime.Now.Year, 10, 16),
				EndDate = new DateTime(DateTime.Now.Year, 10, 28),
				Progress = 3,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 24, Name = "Entry", StartDate = new DateTime(DateTime.Now.Year, 10, 16), EndDate = new DateTime(DateTime.Now.Year, 10, 17), Progress = 12, Predecessors = "22FS" },
					new GanttSampleTask { Id = 25, Name = "Cleaning", StartDate = new DateTime(DateTime.Now.Year, 10, 18), EndDate = new DateTime(DateTime.Now.Year, 10, 23), Predecessors = "24FS" },
					new GanttSampleTask { Id = 26, Name = "Lock", StartDate = new DateTime(DateTime.Now.Year, 10, 24), EndDate = new DateTime(DateTime.Now.Year, 10, 24), Predecessors = "25FS", IsMilestone = true },
					new GanttSampleTask { Id = 27, Name = "Stats", StartDate = new DateTime(DateTime.Now.Year, 10, 24), EndDate = new DateTime(DateTime.Now.Year, 10, 28), Predecessors = "26FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 28,
				Name = "Report",
				StartDate = new DateTime(DateTime.Now.Year, 10, 29),
				EndDate = new DateTime(DateTime.Now.Year, 11, 18),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 29, Name = "Draft", StartDate = new DateTime(DateTime.Now.Year, 10, 29), EndDate = new DateTime(DateTime.Now.Year, 11, 1), Predecessors = "27FS" },
					new GanttSampleTask { Id = 30, Name = "Review", StartDate = new DateTime(DateTime.Now.Year, 11, 4), EndDate = new DateTime(DateTime.Now.Year, 11, 8), Predecessors = "29FS" },
					new GanttSampleTask { Id = 31, Name = "Submit", StartDate = new DateTime(DateTime.Now.Year, 11, 11), EndDate = new DateTime(DateTime.Now.Year, 11, 13), Predecessors = "30FS" },
					new GanttSampleTask { Id = 32, Name = "Publish", StartDate = new DateTime(DateTime.Now.Year, 11, 14), EndDate = new DateTime(DateTime.Now.Year, 11, 18), Predecessors = "31FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 33,
				Name = "Close",
				StartDate = new DateTime(DateTime.Now.Year, 11, 19),
				EndDate = new DateTime(DateTime.Now.Year, 12, 4),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 34, Name = "Archive", StartDate = new DateTime(DateTime.Now.Year, 11, 19), EndDate = new DateTime(DateTime.Now.Year, 11, 25), Predecessors = "32FS" },
					new GanttSampleTask { Id = 35, Name = "Thank you", StartDate = new DateTime(DateTime.Now.Year, 11, 26), EndDate = new DateTime(DateTime.Now.Year, 11, 28), Predecessors = "34FS" },
					new GanttSampleTask { Id = 36, Name = "Audit", StartDate = new DateTime(DateTime.Now.Year, 11, 29), EndDate = new DateTime(DateTime.Now.Year, 12, 3), Predecessors = "35FS" },
					new GanttSampleTask { Id = 37, Name = "Closed", StartDate = new DateTime(DateTime.Now.Year, 12, 4), EndDate = new DateTime(DateTime.Now.Year, 12, 4), Predecessors = "36FS", IsMilestone = true },
				},
			},
		};
	}

	public IList<GanttSampleTask> Tasks { get; }
}
