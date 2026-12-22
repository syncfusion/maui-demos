namespace SampleBrowser.Maui.Gantt.SfGantt;

public class EditingViewModel
{
	public EditingViewModel()
	{
		Tasks = new List<GanttSampleTask>
		{
			new GanttSampleTask
			{
				Id = 1,
				Name = "Planning",
				StartDate = new DateTime(DateTime.Now.Year, 2, 5),
				EndDate = new DateTime(DateTime.Now.Year, 2, 15),
				Progress = 100,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 2, Name = "Permits", StartDate = new DateTime(DateTime.Now.Year, 2, 5), EndDate = new DateTime(DateTime.Now.Year, 2, 14), Progress = 100 },
					new GanttSampleTask { Id = 3, Name = "Survey", StartDate = new DateTime(DateTime.Now.Year, 2, 5), EndDate = new DateTime(DateTime.Now.Year, 2, 8), Progress = 100 },
					new GanttSampleTask { Id = 4, Name = "Budget", StartDate = new DateTime(DateTime.Now.Year, 2, 9), EndDate = new DateTime(DateTime.Now.Year, 2, 14), Progress = 100, Predecessors = "3FS" },
					new GanttSampleTask { Id = 5, Name = "Approved", StartDate = new DateTime(DateTime.Now.Year, 2, 15), EndDate = new DateTime(DateTime.Now.Year, 2, 15), Progress = 100, Predecessors = "2FS,4FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 6,
				Name = "Foundation",
				StartDate = new DateTime(DateTime.Now.Year, 2, 15),
				EndDate = new DateTime(DateTime.Now.Year, 3, 18),
				Progress = 85,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 7, Name = "Excavation", StartDate = new DateTime(DateTime.Now.Year, 2, 15), EndDate = new DateTime(DateTime.Now.Year, 2, 21), Progress = 100, Predecessors = "5FS" },
					new GanttSampleTask { Id = 8, Name = "Footings", StartDate = new DateTime(DateTime.Now.Year, 2, 22), EndDate = new DateTime(DateTime.Now.Year, 2, 28), Progress = 90, Predecessors = "7FS" },
					new GanttSampleTask { Id = 9, Name = "Slab", StartDate = new DateTime(DateTime.Now.Year, 3, 1), EndDate = new DateTime(DateTime.Now.Year, 3, 7), Progress = 80, Predecessors = "8FS" },
					new GanttSampleTask { Id = 10, Name = "Cure", StartDate = new DateTime(DateTime.Now.Year, 3, 8), EndDate = new DateTime(DateTime.Now.Year, 3, 18), Progress = 70, Predecessors = "9FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 11,
				Name = "Structure",
				StartDate = new DateTime(DateTime.Now.Year, 3, 19),
				EndDate = new DateTime(DateTime.Now.Year, 4, 18),
				Progress = 43,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 12, Name = "Framing", StartDate = new DateTime(DateTime.Now.Year, 3, 19), EndDate = new DateTime(DateTime.Now.Year, 4, 3), Progress = 60, Predecessors = "10FS" },
					new GanttSampleTask { Id = 13, Name = "Roof", StartDate = new DateTime(DateTime.Now.Year, 4, 4), EndDate = new DateTime(DateTime.Now.Year, 4, 12), Progress = 40, Predecessors = "12FS" },
					new GanttSampleTask { Id = 14, Name = "Windows", StartDate = new DateTime(DateTime.Now.Year, 4, 15), EndDate = new DateTime(DateTime.Now.Year, 4, 18), Progress = 30, Predecessors = "13FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 15,
				Name = "Systems",
				StartDate = new DateTime(DateTime.Now.Year, 4, 4),
				EndDate = new DateTime(DateTime.Now.Year, 4, 25),
				Progress = 32,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 16, Name = "Plumbing", StartDate = new DateTime(DateTime.Now.Year, 4, 4), EndDate = new DateTime(DateTime.Now.Year, 4, 16), Progress = 40, Predecessors = "12FS" },
					new GanttSampleTask { Id = 17, Name = "Electrical", StartDate = new DateTime(DateTime.Now.Year, 4, 4), EndDate = new DateTime(DateTime.Now.Year, 4, 17), Progress = 35, Predecessors = "12FS" },
					new GanttSampleTask { Id = 18, Name = "HVAC", StartDate = new DateTime(DateTime.Now.Year, 4, 18), EndDate = new DateTime(DateTime.Now.Year, 4, 25), Progress = 20, Predecessors = "16FS,17FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 19,
				Name = "Finish",
				StartDate = new DateTime(DateTime.Now.Year, 4, 26),
				EndDate = new DateTime(DateTime.Now.Year, 5, 23),
				Progress = 2,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 20, Name = "Drywall", StartDate = new DateTime(DateTime.Now.Year, 4, 26), EndDate = new DateTime(DateTime.Now.Year, 5, 7), Progress = 10, Predecessors = "18FS" },
					new GanttSampleTask { Id = 21, Name = "Painting", StartDate = new DateTime(DateTime.Now.Year, 5, 8), EndDate = new DateTime(DateTime.Now.Year, 5, 15), Predecessors = "20FS" },
					new GanttSampleTask { Id = 22, Name = "Flooring", StartDate = new DateTime(DateTime.Now.Year, 5, 16), EndDate = new DateTime(DateTime.Now.Year, 5, 22), Predecessors = "21FS" },
					new GanttSampleTask { Id = 23, Name = "Handover", StartDate = new DateTime(DateTime.Now.Year, 5, 23), EndDate = new DateTime(DateTime.Now.Year, 5, 23), Predecessors = "22FS", IsMilestone = true },
				},
			},
			new GanttSampleTask
			{
				Id = 24,
				Name = "Exterior",
				StartDate = new DateTime(DateTime.Now.Year, 4, 15),
				EndDate = new DateTime(DateTime.Now.Year, 5, 16),
				Progress = 8,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 25, Name = "Siding", StartDate = new DateTime(DateTime.Now.Year, 4, 15), EndDate = new DateTime(DateTime.Now.Year, 4, 24), Progress = 20, Predecessors = "13FS" },
					new GanttSampleTask { Id = 26, Name = "Gutters", StartDate = new DateTime(DateTime.Now.Year, 4, 25), EndDate = new DateTime(DateTime.Now.Year, 4, 29), Progress = 10, Predecessors = "25FS" },
					new GanttSampleTask { Id = 27, Name = "Driveway", StartDate = new DateTime(DateTime.Now.Year, 4, 30), EndDate = new DateTime(DateTime.Now.Year, 5, 6), Predecessors = "26FS" },
					new GanttSampleTask { Id = 28, Name = "Landscaping", StartDate = new DateTime(DateTime.Now.Year, 5, 7), EndDate = new DateTime(DateTime.Now.Year, 5, 16), Predecessors = "27FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 29,
				Name = "Closing",
				StartDate = new DateTime(DateTime.Now.Year, 5, 23),
				EndDate = new DateTime(DateTime.Now.Year, 5, 31),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 30, Name = "Inspection", StartDate = new DateTime(DateTime.Now.Year, 5, 23), EndDate = new DateTime(DateTime.Now.Year, 5, 24), Predecessors = "22FS" },
					new GanttSampleTask { Id = 31, Name = "Fixes", StartDate = new DateTime(DateTime.Now.Year, 5, 27), EndDate = new DateTime(DateTime.Now.Year, 5, 30), Predecessors = "30FS" },
					new GanttSampleTask { Id = 32, Name = "Keys", StartDate = new DateTime(DateTime.Now.Year, 5, 31), EndDate = new DateTime(DateTime.Now.Year, 5, 31), Predecessors = "31FS", IsMilestone = true },
				},
			},
		};
	}

	public IList<GanttSampleTask> Tasks { get; }
}
