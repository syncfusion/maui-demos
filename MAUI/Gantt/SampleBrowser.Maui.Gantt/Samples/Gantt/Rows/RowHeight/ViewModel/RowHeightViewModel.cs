namespace SampleBrowser.Maui.Gantt.SfGantt;

public class RowHeightViewModel
{
	public RowHeightViewModel()
	{
		Tasks = new List<GanttSampleTask>
		{
			new GanttSampleTask
			{
				Id = 1,
				Name = "Concept",
				StartDate = new DateTime(DateTime.Now.Year, 4, 1),
				EndDate = new DateTime(DateTime.Now.Year, 4, 12),
				Progress = 100,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 2, Name = "Goals", StartDate = new DateTime(DateTime.Now.Year, 4, 1), EndDate = new DateTime(DateTime.Now.Year, 4, 3), Progress = 100 },
					new GanttSampleTask { Id = 3, Name = "Budget", StartDate = new DateTime(DateTime.Now.Year, 4, 4), EndDate = new DateTime(DateTime.Now.Year, 4, 9), Progress = 100, Predecessors = "2FS" },
					new GanttSampleTask { Id = 4, Name = "Venue", StartDate = new DateTime(DateTime.Now.Year, 4, 4), EndDate = new DateTime(DateTime.Now.Year, 4, 11), Progress = 100, Predecessors = "2FS" },
					new GanttSampleTask { Id = 5, Name = "Date set", StartDate = new DateTime(DateTime.Now.Year, 4, 12), EndDate = new DateTime(DateTime.Now.Year, 4, 12), Progress = 100, Predecessors = "4FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 6,
				Name = "Program",
				StartDate = new DateTime(DateTime.Now.Year, 4, 12),
				EndDate = new DateTime(DateTime.Now.Year, 5, 8),
				Progress = 52,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 7, Name = "Speakers", StartDate = new DateTime(DateTime.Now.Year, 4, 12), EndDate = new DateTime(DateTime.Now.Year, 4, 25), Progress = 80, Predecessors = "5FS" },
					new GanttSampleTask { Id = 8, Name = "Agenda", StartDate = new DateTime(DateTime.Now.Year, 4, 26), EndDate = new DateTime(DateTime.Now.Year, 5, 1), Progress = 60, Predecessors = "7FS" },
					new GanttSampleTask { Id = 9, Name = "Sponsors", StartDate = new DateTime(DateTime.Now.Year, 4, 12), EndDate = new DateTime(DateTime.Now.Year, 5, 1), Progress = 50, Predecessors = "5FS" },
					new GanttSampleTask { Id = 10, Name = "Print", StartDate = new DateTime(DateTime.Now.Year, 5, 2), EndDate = new DateTime(DateTime.Now.Year, 5, 8), Progress = 20, Predecessors = "8FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 11,
				Name = "Logistics",
				StartDate = new DateTime(DateTime.Now.Year, 5, 2),
				EndDate = new DateTime(DateTime.Now.Year, 5, 21),
				Progress = 12,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 12, Name = "Catering", StartDate = new DateTime(DateTime.Now.Year, 5, 2), EndDate = new DateTime(DateTime.Now.Year, 5, 9), Progress = 30, Predecessors = "8FS" },
					new GanttSampleTask { Id = 13, Name = "Travel", StartDate = new DateTime(DateTime.Now.Year, 5, 2), EndDate = new DateTime(DateTime.Now.Year, 5, 13), Progress = 20, Predecessors = "8FS" },
					new GanttSampleTask { Id = 14, Name = "Stage", StartDate = new DateTime(DateTime.Now.Year, 5, 14), EndDate = new DateTime(DateTime.Now.Year, 5, 17), Predecessors = "13FS" },
					new GanttSampleTask { Id = 15, Name = "Rehearsal", StartDate = new DateTime(DateTime.Now.Year, 5, 20), EndDate = new DateTime(DateTime.Now.Year, 5, 21), Predecessors = "14FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 16,
				Name = "Event",
				StartDate = new DateTime(DateTime.Now.Year, 5, 22),
				EndDate = new DateTime(DateTime.Now.Year, 5, 31),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 17, Name = "Doors open", StartDate = new DateTime(DateTime.Now.Year, 5, 22), EndDate = new DateTime(DateTime.Now.Year, 5, 22), Predecessors = "15FS", IsMilestone = true },
					new GanttSampleTask { Id = 18, Name = "Sessions", StartDate = new DateTime(DateTime.Now.Year, 5, 22), EndDate = new DateTime(DateTime.Now.Year, 5, 24), Predecessors = "17FS" },
					new GanttSampleTask { Id = 19, Name = "Wrap up", StartDate = new DateTime(DateTime.Now.Year, 5, 27), EndDate = new DateTime(DateTime.Now.Year, 5, 31), Predecessors = "18FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 20,
				Name = "Wrap-up",
				StartDate = new DateTime(DateTime.Now.Year, 6, 3),
				EndDate = new DateTime(DateTime.Now.Year, 6, 17),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 21, Name = "Thank you", StartDate = new DateTime(DateTime.Now.Year, 6, 3), EndDate = new DateTime(DateTime.Now.Year, 6, 5), Predecessors = "19FS" },
					new GanttSampleTask { Id = 22, Name = "Invoices", StartDate = new DateTime(DateTime.Now.Year, 6, 3), EndDate = new DateTime(DateTime.Now.Year, 6, 7), Predecessors = "19FS" },
					new GanttSampleTask { Id = 23, Name = "Survey", StartDate = new DateTime(DateTime.Now.Year, 6, 6), EndDate = new DateTime(DateTime.Now.Year, 6, 11), Predecessors = "21FS" },
					new GanttSampleTask { Id = 24, Name = "Report", StartDate = new DateTime(DateTime.Now.Year, 6, 12), EndDate = new DateTime(DateTime.Now.Year, 6, 17), Predecessors = "23FS,22FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 25,
				Name = "Planning ahead",
				StartDate = new DateTime(DateTime.Now.Year, 6, 18),
				EndDate = new DateTime(DateTime.Now.Year, 7, 1),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 26, Name = "Lessons", StartDate = new DateTime(DateTime.Now.Year, 6, 18), EndDate = new DateTime(DateTime.Now.Year, 6, 20), Predecessors = "24FS" },
					new GanttSampleTask { Id = 27, Name = "Next year", StartDate = new DateTime(DateTime.Now.Year, 6, 21), EndDate = new DateTime(DateTime.Now.Year, 6, 26), Predecessors = "26FS" },
					new GanttSampleTask { Id = 28, Name = "Archive", StartDate = new DateTime(DateTime.Now.Year, 6, 27), EndDate = new DateTime(DateTime.Now.Year, 6, 28), Predecessors = "27FS" },
					new GanttSampleTask { Id = 29, Name = "Closed", StartDate = new DateTime(DateTime.Now.Year, 7, 1), EndDate = new DateTime(DateTime.Now.Year, 7, 1), Predecessors = "28FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 30,
				Name = "Safety",
				StartDate = new DateTime(DateTime.Now.Year, 5, 2),
				EndDate = new DateTime(DateTime.Now.Year, 5, 16),
				Progress = 17,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 31, Name = "Risk check", StartDate = new DateTime(DateTime.Now.Year, 5, 2), EndDate = new DateTime(DateTime.Now.Year, 5, 6), Progress = 30, Predecessors = "8FS" },
					new GanttSampleTask { Id = 32, Name = "Permits", StartDate = new DateTime(DateTime.Now.Year, 5, 7), EndDate = new DateTime(DateTime.Now.Year, 5, 13), Progress = 20, Predecessors = "31FS" },
					new GanttSampleTask { Id = 33, Name = "First aid", StartDate = new DateTime(DateTime.Now.Year, 5, 14), EndDate = new DateTime(DateTime.Now.Year, 5, 16), Predecessors = "32FS" },
				},
			},
		};
	}

	public IList<GanttSampleTask> Tasks { get; }
}
