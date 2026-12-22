namespace SampleBrowser.Maui.Gantt.SfGantt;

public class SplitterViewModel
{
	public SplitterViewModel()
	{
		Tasks = new List<GanttSampleTask>
		{
			new GanttSampleTask
			{
				Id = 1,
				Name = "Proposal",
				StartDate = new DateTime(DateTime.Now.Year, 9, 9),
				EndDate = new DateTime(DateTime.Now.Year, 9, 25),
				Progress = 74,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 2, Name = "Question", StartDate = new DateTime(DateTime.Now.Year, 9, 9), EndDate = new DateTime(DateTime.Now.Year, 9, 11), Progress = 100 },
					new GanttSampleTask { Id = 3, Name = "Review", StartDate = new DateTime(DateTime.Now.Year, 9, 12), EndDate = new DateTime(DateTime.Now.Year, 9, 18), Progress = 83, Predecessors = "2FS" },
					new GanttSampleTask { Id = 4, Name = "Method", StartDate = new DateTime(DateTime.Now.Year, 9, 19), EndDate = new DateTime(DateTime.Now.Year, 9, 24), Progress = 66, Predecessors = "3FS" },
					new GanttSampleTask { Id = 5, Name = "Funded", StartDate = new DateTime(DateTime.Now.Year, 9, 25), EndDate = new DateTime(DateTime.Now.Year, 9, 25), Progress = 49, Predecessors = "4FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 6,
				Name = "Setup",
				StartDate = new DateTime(DateTime.Now.Year, 9, 25),
				EndDate = new DateTime(DateTime.Now.Year, 10, 23),
				Progress = 44,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 7, Name = "Space", StartDate = new DateTime(DateTime.Now.Year, 9, 25), EndDate = new DateTime(DateTime.Now.Year, 10, 1), Progress = 78, Predecessors = "5FS" },
					new GanttSampleTask { Id = 8, Name = "Equipment", StartDate = new DateTime(DateTime.Now.Year, 10, 2), EndDate = new DateTime(DateTime.Now.Year, 10, 7), Progress = 61, Predecessors = "7FS" },
					new GanttSampleTask { Id = 9, Name = "Safety", StartDate = new DateTime(DateTime.Now.Year, 10, 8), EndDate = new DateTime(DateTime.Now.Year, 10, 15), Progress = 44, Predecessors = "8FS" },
					new GanttSampleTask { Id = 10, Name = "Staff", StartDate = new DateTime(DateTime.Now.Year, 10, 16), EndDate = new DateTime(DateTime.Now.Year, 10, 17), Progress = 27, Predecessors = "9FS" },
					new GanttSampleTask { Id = 11, Name = "Pilot", StartDate = new DateTime(DateTime.Now.Year, 10, 18), EndDate = new DateTime(DateTime.Now.Year, 10, 23), Progress = 10, Predecessors = "10FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 12,
				Name = "Samples",
				StartDate = new DateTime(DateTime.Now.Year, 10, 24),
				EndDate = new DateTime(DateTime.Now.Year, 11, 14),
				Progress = 30,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 13, Name = "Collect", StartDate = new DateTime(DateTime.Now.Year, 10, 24), EndDate = new DateTime(DateTime.Now.Year, 10, 29), Progress = 56, Predecessors = "11FS" },
					new GanttSampleTask { Id = 14, Name = "Label", StartDate = new DateTime(DateTime.Now.Year, 10, 30), EndDate = new DateTime(DateTime.Now.Year, 11, 6), Progress = 39, Predecessors = "13FS" },
					new GanttSampleTask { Id = 15, Name = "Store", StartDate = new DateTime(DateTime.Now.Year, 11, 7), EndDate = new DateTime(DateTime.Now.Year, 11, 8), Progress = 22, Predecessors = "14FS" },
					new GanttSampleTask { Id = 16, Name = "Prepare", StartDate = new DateTime(DateTime.Now.Year, 11, 11), EndDate = new DateTime(DateTime.Now.Year, 11, 14), Progress = 5, Predecessors = "15FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 17,
				Name = "Runs",
				StartDate = new DateTime(DateTime.Now.Year, 11, 15),
				EndDate = new DateTime(DateTime.Now.Year, 12, 12),
				Progress = 10,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 18, Name = "Run one", StartDate = new DateTime(DateTime.Now.Year, 11, 15), EndDate = new DateTime(DateTime.Now.Year, 11, 22), Progress = 34, Predecessors = "16FS" },
					new GanttSampleTask { Id = 19, Name = "Run two", StartDate = new DateTime(DateTime.Now.Year, 11, 25), EndDate = new DateTime(DateTime.Now.Year, 11, 26), Progress = 17, Predecessors = "18FS" },
					new GanttSampleTask { Id = 20, Name = "Run three", StartDate = new DateTime(DateTime.Now.Year, 11, 27), EndDate = new DateTime(DateTime.Now.Year, 12, 2), Predecessors = "19FS" },
					new GanttSampleTask { Id = 21, Name = "Repeat", StartDate = new DateTime(DateTime.Now.Year, 12, 3), EndDate = new DateTime(DateTime.Now.Year, 12, 9), Predecessors = "20FS" },
					new GanttSampleTask { Id = 22, Name = "Control", StartDate = new DateTime(DateTime.Now.Year, 12, 10), EndDate = new DateTime(DateTime.Now.Year, 12, 12), Predecessors = "21FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 23,
				Name = "Analysis",
				StartDate = new DateTime(DateTime.Now.Year, 12, 13),
				EndDate = new DateTime(DateTime.Now.Year + 1, 1, 1),
				Progress = 3,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 24, Name = "Clean", StartDate = new DateTime(DateTime.Now.Year, 12, 13), EndDate = new DateTime(DateTime.Now.Year, 12, 16), Progress = 12, Predecessors = "22FS" },
					new GanttSampleTask { Id = 25, Name = "Model", StartDate = new DateTime(DateTime.Now.Year, 12, 17), EndDate = new DateTime(DateTime.Now.Year, 12, 20), Predecessors = "24FS" },
					new GanttSampleTask { Id = 26, Name = "Charts", StartDate = new DateTime(DateTime.Now.Year, 12, 23), EndDate = new DateTime(DateTime.Now.Year, 12, 27), Predecessors = "25FS" },
					new GanttSampleTask { Id = 27, Name = "Peer check", StartDate = new DateTime(DateTime.Now.Year, 12, 30), EndDate = new DateTime(DateTime.Now.Year + 1, 1, 1), Predecessors = "26FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 28,
				Name = "Paper",
				StartDate = new DateTime(DateTime.Now.Year + 1, 1, 2),
				EndDate = new DateTime(DateTime.Now.Year + 1, 1, 20),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 29, Name = "Outline", StartDate = new DateTime(DateTime.Now.Year + 1, 1, 2), EndDate = new DateTime(DateTime.Now.Year + 1, 1, 7), Predecessors = "27FS" },
					new GanttSampleTask { Id = 30, Name = "Draft", StartDate = new DateTime(DateTime.Now.Year + 1, 1, 8), EndDate = new DateTime(DateTime.Now.Year + 1, 1, 14), Predecessors = "29FS" },
					new GanttSampleTask { Id = 31, Name = "Edit", StartDate = new DateTime(DateTime.Now.Year + 1, 1, 15), EndDate = new DateTime(DateTime.Now.Year + 1, 1, 17), Predecessors = "30FS" },
					new GanttSampleTask { Id = 32, Name = "Submit", StartDate = new DateTime(DateTime.Now.Year + 1, 1, 20), EndDate = new DateTime(DateTime.Now.Year + 1, 1, 20), Predecessors = "31FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 33,
				Name = "Share",
				StartDate = new DateTime(DateTime.Now.Year + 1, 1, 20),
				EndDate = new DateTime(DateTime.Now.Year + 1, 2, 10),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 34, Name = "Poster", StartDate = new DateTime(DateTime.Now.Year + 1, 1, 20), EndDate = new DateTime(DateTime.Now.Year + 1, 1, 24), Predecessors = "32FS" },
					new GanttSampleTask { Id = 35, Name = "Talk", StartDate = new DateTime(DateTime.Now.Year + 1, 1, 27), EndDate = new DateTime(DateTime.Now.Year + 1, 1, 29), Predecessors = "34FS" },
					new GanttSampleTask { Id = 36, Name = "Dataset", StartDate = new DateTime(DateTime.Now.Year + 1, 1, 30), EndDate = new DateTime(DateTime.Now.Year + 1, 2, 3), Predecessors = "35FS" },
					new GanttSampleTask { Id = 37, Name = "Closed", StartDate = new DateTime(DateTime.Now.Year + 1, 2, 4), EndDate = new DateTime(DateTime.Now.Year + 1, 2, 10), Predecessors = "36FS" },
				},
			},
		};
	}

	public IList<GanttSampleTask> Tasks { get; }
}
