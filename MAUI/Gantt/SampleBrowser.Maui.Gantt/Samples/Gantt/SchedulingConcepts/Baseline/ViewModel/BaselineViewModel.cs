namespace SampleBrowser.Maui.Gantt.SfGantt;

public class BaselineViewModel
{
	public BaselineViewModel()
	{
		Tasks = new List<GanttSampleTask>
		{
			new GanttSampleTask
			{
				Id = 1,
				Name = "Survey",
				StartDate = new DateTime(DateTime.Now.Year, 3, 18),
				EndDate = new DateTime(DateTime.Now.Year, 4, 3),
				Progress = 74,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 2, Name = "Mapping", StartDate = new DateTime(DateTime.Now.Year, 3, 18), EndDate = new DateTime(DateTime.Now.Year, 3, 20), Progress = 100, BaselineStartDate = new DateTime(DateTime.Now.Year, 3, 19), BaselineEndDate = new DateTime(DateTime.Now.Year, 3, 23) },
					new GanttSampleTask { Id = 3, Name = "Soil tests", StartDate = new DateTime(DateTime.Now.Year, 3, 21), EndDate = new DateTime(DateTime.Now.Year, 3, 27), Progress = 83, Predecessors = "2FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 3, 21), BaselineEndDate = new DateTime(DateTime.Now.Year, 3, 25) },
					new GanttSampleTask { Id = 4, Name = "Impact study", StartDate = new DateTime(DateTime.Now.Year, 3, 28), EndDate = new DateTime(DateTime.Now.Year, 4, 2), Progress = 66, Predecessors = "3FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 3, 28), BaselineEndDate = new DateTime(DateTime.Now.Year, 4, 2) },
					new GanttSampleTask { Id = 5, Name = "Design ok", StartDate = new DateTime(DateTime.Now.Year, 4, 3), EndDate = new DateTime(DateTime.Now.Year, 4, 3), Progress = 49, Predecessors = "4FS", IsMilestone = true, BaselineStartDate = new DateTime(DateTime.Now.Year, 4, 1), BaselineEndDate = new DateTime(DateTime.Now.Year, 4, 2) },
				},
			},
			new GanttSampleTask
			{
				Id = 6,
				Name = "Land",
				StartDate = new DateTime(DateTime.Now.Year, 4, 3),
				EndDate = new DateTime(DateTime.Now.Year, 4, 25),
				Progress = 52,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 7, Name = "Notices", StartDate = new DateTime(DateTime.Now.Year, 4, 3), EndDate = new DateTime(DateTime.Now.Year, 4, 9), Progress = 78, Predecessors = "5FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 4, 3), BaselineEndDate = new DateTime(DateTime.Now.Year, 4, 7) },
					new GanttSampleTask { Id = 8, Name = "Offers", StartDate = new DateTime(DateTime.Now.Year, 4, 10), EndDate = new DateTime(DateTime.Now.Year, 4, 15), Progress = 61, Predecessors = "7FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 4, 10), BaselineEndDate = new DateTime(DateTime.Now.Year, 4, 15) },
					new GanttSampleTask { Id = 9, Name = "Clearing", StartDate = new DateTime(DateTime.Now.Year, 4, 16), EndDate = new DateTime(DateTime.Now.Year, 4, 23), Progress = 44, Predecessors = "8FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 4, 14), BaselineEndDate = new DateTime(DateTime.Now.Year, 4, 22) },
					new GanttSampleTask { Id = 10, Name = "Utilities", StartDate = new DateTime(DateTime.Now.Year, 4, 24), EndDate = new DateTime(DateTime.Now.Year, 4, 25), Progress = 27, Predecessors = "9FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 4, 25), BaselineEndDate = new DateTime(DateTime.Now.Year, 4, 28) },
				},
			},
			new GanttSampleTask
			{
				Id = 11,
				Name = "Earthwork",
				StartDate = new DateTime(DateTime.Now.Year, 4, 26),
				EndDate = new DateTime(DateTime.Now.Year, 5, 24),
				Progress = 24,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 12, Name = "Cutting", StartDate = new DateTime(DateTime.Now.Year, 4, 26), EndDate = new DateTime(DateTime.Now.Year, 5, 1), Progress = 56, Predecessors = "10FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 4, 26), BaselineEndDate = new DateTime(DateTime.Now.Year, 5, 1) },
					new GanttSampleTask { Id = 13, Name = "Filling", StartDate = new DateTime(DateTime.Now.Year, 5, 2), EndDate = new DateTime(DateTime.Now.Year, 5, 9), Progress = 39, Predecessors = "12FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 4, 30), BaselineEndDate = new DateTime(DateTime.Now.Year, 5, 8) },
					new GanttSampleTask { Id = 14, Name = "Compaction", StartDate = new DateTime(DateTime.Now.Year, 5, 10), EndDate = new DateTime(DateTime.Now.Year, 5, 13), Progress = 22, Predecessors = "13FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 5, 11), BaselineEndDate = new DateTime(DateTime.Now.Year, 5, 16) },
					new GanttSampleTask { Id = 15, Name = "Drains", StartDate = new DateTime(DateTime.Now.Year, 5, 14), EndDate = new DateTime(DateTime.Now.Year, 5, 17), Progress = 5, Predecessors = "14FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 5, 14), BaselineEndDate = new DateTime(DateTime.Now.Year, 5, 15) },
					new GanttSampleTask { Id = 16, Name = "Culverts", StartDate = new DateTime(DateTime.Now.Year, 5, 20), EndDate = new DateTime(DateTime.Now.Year, 5, 24), Predecessors = "15FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 5, 20), BaselineEndDate = new DateTime(DateTime.Now.Year, 5, 24) },
				},
			},
			new GanttSampleTask
			{
				Id = 17,
				Name = "Paving",
				StartDate = new DateTime(DateTime.Now.Year, 5, 27),
				EndDate = new DateTime(DateTime.Now.Year, 6, 18),
				Progress = 13,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 18, Name = "Base layer", StartDate = new DateTime(DateTime.Now.Year, 5, 27), EndDate = new DateTime(DateTime.Now.Year, 6, 3), Progress = 34, Predecessors = "16FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 5, 28), BaselineEndDate = new DateTime(DateTime.Now.Year, 6, 6) },
					new GanttSampleTask { Id = 19, Name = "Binder", StartDate = new DateTime(DateTime.Now.Year, 6, 4), EndDate = new DateTime(DateTime.Now.Year, 6, 5), Progress = 17, Predecessors = "18FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 6, 4), BaselineEndDate = new DateTime(DateTime.Now.Year, 6, 3) },
					new GanttSampleTask { Id = 20, Name = "Top coat", StartDate = new DateTime(DateTime.Now.Year, 6, 6), EndDate = new DateTime(DateTime.Now.Year, 6, 11), Predecessors = "19FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 6, 6), BaselineEndDate = new DateTime(DateTime.Now.Year, 6, 11) },
					new GanttSampleTask { Id = 21, Name = "Curbs", StartDate = new DateTime(DateTime.Now.Year, 6, 12), EndDate = new DateTime(DateTime.Now.Year, 6, 18), Predecessors = "20FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 6, 10), BaselineEndDate = new DateTime(DateTime.Now.Year, 6, 17) },
				},
			},
			new GanttSampleTask
			{
				Id = 22,
				Name = "Bridge",
				StartDate = new DateTime(DateTime.Now.Year, 6, 19),
				EndDate = new DateTime(DateTime.Now.Year, 7, 11),
				Progress = 2,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 23, Name = "Piles", StartDate = new DateTime(DateTime.Now.Year, 6, 19), EndDate = new DateTime(DateTime.Now.Year, 6, 20), Progress = 12, Predecessors = "21FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 6, 19), BaselineEndDate = new DateTime(DateTime.Now.Year, 6, 18) },
					new GanttSampleTask { Id = 24, Name = "Pier caps", StartDate = new DateTime(DateTime.Now.Year, 6, 21), EndDate = new DateTime(DateTime.Now.Year, 6, 26), Predecessors = "23FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 6, 21), BaselineEndDate = new DateTime(DateTime.Now.Year, 6, 26) },
					new GanttSampleTask { Id = 25, Name = "Girders", StartDate = new DateTime(DateTime.Now.Year, 6, 27), EndDate = new DateTime(DateTime.Now.Year, 7, 3), Predecessors = "24FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 6, 25), BaselineEndDate = new DateTime(DateTime.Now.Year, 7, 2) },
					new GanttSampleTask { Id = 26, Name = "Deck", StartDate = new DateTime(DateTime.Now.Year, 7, 4), EndDate = new DateTime(DateTime.Now.Year, 7, 8), Predecessors = "25FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 7, 5), BaselineEndDate = new DateTime(DateTime.Now.Year, 7, 11) },
					new GanttSampleTask { Id = 27, Name = "Rails", StartDate = new DateTime(DateTime.Now.Year, 7, 9), EndDate = new DateTime(DateTime.Now.Year, 7, 11), Predecessors = "26FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 7, 9), BaselineEndDate = new DateTime(DateTime.Now.Year, 7, 9) },
				},
			},
			new GanttSampleTask
			{
				Id = 28,
				Name = "Finish",
				StartDate = new DateTime(DateTime.Now.Year, 7, 12),
				EndDate = new DateTime(DateTime.Now.Year, 8, 1),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 29, Name = "Signs", StartDate = new DateTime(DateTime.Now.Year, 7, 12), EndDate = new DateTime(DateTime.Now.Year, 7, 17), Predecessors = "27FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 7, 10), BaselineEndDate = new DateTime(DateTime.Now.Year, 7, 16) },
					new GanttSampleTask { Id = 30, Name = "Lights", StartDate = new DateTime(DateTime.Now.Year, 7, 18), EndDate = new DateTime(DateTime.Now.Year, 7, 24), Predecessors = "29FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 7, 19), BaselineEndDate = new DateTime(DateTime.Now.Year, 7, 27) },
					new GanttSampleTask { Id = 31, Name = "Paint", StartDate = new DateTime(DateTime.Now.Year, 7, 25), EndDate = new DateTime(DateTime.Now.Year, 7, 29), Predecessors = "30FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 7, 25), BaselineEndDate = new DateTime(DateTime.Now.Year, 7, 27) },
					new GanttSampleTask { Id = 32, Name = "Barriers", StartDate = new DateTime(DateTime.Now.Year, 7, 30), EndDate = new DateTime(DateTime.Now.Year, 8, 1), Predecessors = "31FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 7, 30), BaselineEndDate = new DateTime(DateTime.Now.Year, 8, 1) },
				},
			},
			new GanttSampleTask
			{
				Id = 33,
				Name = "Handover",
				StartDate = new DateTime(DateTime.Now.Year, 8, 2),
				EndDate = new DateTime(DateTime.Now.Year, 8, 19),
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 34, Name = "Walk-through", StartDate = new DateTime(DateTime.Now.Year, 8, 2), EndDate = new DateTime(DateTime.Now.Year, 8, 8), Predecessors = "32FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 8, 3), BaselineEndDate = new DateTime(DateTime.Now.Year, 8, 11) },
					new GanttSampleTask { Id = 35, Name = "Fixes", StartDate = new DateTime(DateTime.Now.Year, 8, 9), EndDate = new DateTime(DateTime.Now.Year, 8, 13), Predecessors = "34FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 8, 9), BaselineEndDate = new DateTime(DateTime.Now.Year, 8, 11) },
					new GanttSampleTask { Id = 36, Name = "Reports", StartDate = new DateTime(DateTime.Now.Year, 8, 14), EndDate = new DateTime(DateTime.Now.Year, 8, 16), Predecessors = "35FS", BaselineStartDate = new DateTime(DateTime.Now.Year, 8, 14), BaselineEndDate = new DateTime(DateTime.Now.Year, 8, 16) },
					new GanttSampleTask { Id = 37, Name = "Open road", StartDate = new DateTime(DateTime.Now.Year, 8, 19), EndDate = new DateTime(DateTime.Now.Year, 8, 19), Predecessors = "36FS", IsMilestone = true, BaselineStartDate = new DateTime(DateTime.Now.Year, 8, 17), BaselineEndDate = new DateTime(DateTime.Now.Year, 8, 18) },
				},
			},
		};
	}

	public IList<GanttSampleTask> Tasks { get; }
}
