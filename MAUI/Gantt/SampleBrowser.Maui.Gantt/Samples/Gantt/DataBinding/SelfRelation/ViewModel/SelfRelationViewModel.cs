namespace SampleBrowser.Maui.Gantt.SfGantt;

public class SelfRelationViewModel
{
	public SelfRelationViewModel()
	{
		// Flat records: each task points to its parent through ParentId. The Gantt builds the hierarchy.
		Tasks = new List<SelfRelationTask>
		{
			new SelfRelationTask { Id = 1, ParentId = -1, Name = "Concept", StartDate = new DateTime(DateTime.Now.Year, 2, 12), EndDate = new DateTime(DateTime.Now.Year, 2, 28), Progress = 74 },
			new SelfRelationTask { Id = 2, ParentId = 1, Name = "Menu idea", StartDate = new DateTime(DateTime.Now.Year, 2, 12), EndDate = new DateTime(DateTime.Now.Year, 2, 14), Progress = 100 },
			new SelfRelationTask { Id = 3, ParentId = 1, Name = "Costing", StartDate = new DateTime(DateTime.Now.Year, 2, 15), EndDate = new DateTime(DateTime.Now.Year, 2, 21), Progress = 83, Predecessors = "2FS" },
			new SelfRelationTask { Id = 4, ParentId = 1, Name = "Brand", StartDate = new DateTime(DateTime.Now.Year, 2, 22), EndDate = new DateTime(DateTime.Now.Year, 2, 27), Progress = 66, Predecessors = "3FS" },
			new SelfRelationTask { Id = 5, ParentId = 1, Name = "Concept ok", StartDate = new DateTime(DateTime.Now.Year, 2, 28), EndDate = new DateTime(DateTime.Now.Year, 2, 28), Progress = 49, Predecessors = "4FS", IsMilestone = true },
			new SelfRelationTask { Id = 6, ParentId = -1, Name = "Site", StartDate = new DateTime(DateTime.Now.Year, 2, 28), EndDate = new DateTime(DateTime.Now.Year, 3, 27), Progress = 44 },
			new SelfRelationTask { Id = 7, ParentId = 6, Name = "Lease", StartDate = new DateTime(DateTime.Now.Year, 2, 28), EndDate = new DateTime(DateTime.Now.Year, 3, 5), Progress = 78, Predecessors = "5FS" },
			new SelfRelationTask { Id = 8, ParentId = 6, Name = "Layout", StartDate = new DateTime(DateTime.Now.Year, 3, 6), EndDate = new DateTime(DateTime.Now.Year, 3, 11), Progress = 61, Predecessors = "7FS" },
			new SelfRelationTask { Id = 9, ParentId = 6, Name = "Permits", StartDate = new DateTime(DateTime.Now.Year, 3, 12), EndDate = new DateTime(DateTime.Now.Year, 3, 19), Progress = 44, Predecessors = "8FS" },
			new SelfRelationTask { Id = 10, ParentId = 6, Name = "Fit-out", StartDate = new DateTime(DateTime.Now.Year, 3, 20), EndDate = new DateTime(DateTime.Now.Year, 3, 21), Progress = 27, Predecessors = "9FS" },
			new SelfRelationTask { Id = 11, ParentId = 6, Name = "Inspection", StartDate = new DateTime(DateTime.Now.Year, 3, 22), EndDate = new DateTime(DateTime.Now.Year, 3, 27), Progress = 10, Predecessors = "10FS" },
			new SelfRelationTask { Id = 12, ParentId = -1, Name = "Kitchen", StartDate = new DateTime(DateTime.Now.Year, 3, 28), EndDate = new DateTime(DateTime.Now.Year, 4, 25), Progress = 24 },
			new SelfRelationTask { Id = 13, ParentId = 12, Name = "Ovens", StartDate = new DateTime(DateTime.Now.Year, 3, 28), EndDate = new DateTime(DateTime.Now.Year, 4, 2), Progress = 56, Predecessors = "11FS" },
			new SelfRelationTask { Id = 14, ParentId = 12, Name = "Cold room", StartDate = new DateTime(DateTime.Now.Year, 4, 3), EndDate = new DateTime(DateTime.Now.Year, 4, 10), Progress = 39, Predecessors = "13FS" },
			new SelfRelationTask { Id = 15, ParentId = 12, Name = "Plumbing", StartDate = new DateTime(DateTime.Now.Year, 4, 11), EndDate = new DateTime(DateTime.Now.Year, 4, 12), Progress = 22, Predecessors = "14FS" },
			new SelfRelationTask { Id = 16, ParentId = 12, Name = "Ventilation", StartDate = new DateTime(DateTime.Now.Year, 4, 15), EndDate = new DateTime(DateTime.Now.Year, 4, 18), Progress = 5, Predecessors = "15FS" },
			new SelfRelationTask { Id = 17, ParentId = 12, Name = "Test cook", StartDate = new DateTime(DateTime.Now.Year, 4, 19), EndDate = new DateTime(DateTime.Now.Year, 4, 25), Predecessors = "16FS" },
			new SelfRelationTask { Id = 18, ParentId = -1, Name = "Team", StartDate = new DateTime(DateTime.Now.Year, 4, 26), EndDate = new DateTime(DateTime.Now.Year, 5, 20), Progress = 13 },
			new SelfRelationTask { Id = 19, ParentId = 18, Name = "Chef hire", StartDate = new DateTime(DateTime.Now.Year, 4, 26), EndDate = new DateTime(DateTime.Now.Year, 5, 3), Progress = 34, Predecessors = "17FS" },
			new SelfRelationTask { Id = 20, ParentId = 18, Name = "Servers", StartDate = new DateTime(DateTime.Now.Year, 5, 6), EndDate = new DateTime(DateTime.Now.Year, 5, 7), Progress = 17, Predecessors = "19FS" },
			new SelfRelationTask { Id = 21, ParentId = 18, Name = "Training", StartDate = new DateTime(DateTime.Now.Year, 5, 8), EndDate = new DateTime(DateTime.Now.Year, 5, 13), Predecessors = "20FS" },
			new SelfRelationTask { Id = 22, ParentId = 18, Name = "Tasting", StartDate = new DateTime(DateTime.Now.Year, 5, 14), EndDate = new DateTime(DateTime.Now.Year, 5, 20), Predecessors = "21FS" },
			new SelfRelationTask { Id = 23, ParentId = -1, Name = "Marketing", StartDate = new DateTime(DateTime.Now.Year, 5, 21), EndDate = new DateTime(DateTime.Now.Year, 6, 7), Progress = 3 },
			new SelfRelationTask { Id = 24, ParentId = 23, Name = "Website", StartDate = new DateTime(DateTime.Now.Year, 5, 21), EndDate = new DateTime(DateTime.Now.Year, 5, 22), Progress = 12, Predecessors = "22FS" },
			new SelfRelationTask { Id = 25, ParentId = 23, Name = "Photos", StartDate = new DateTime(DateTime.Now.Year, 5, 23), EndDate = new DateTime(DateTime.Now.Year, 5, 28), Predecessors = "24FS" },
			new SelfRelationTask { Id = 26, ParentId = 23, Name = "Press", StartDate = new DateTime(DateTime.Now.Year, 5, 29), EndDate = new DateTime(DateTime.Now.Year, 6, 4), Predecessors = "25FS" },
			new SelfRelationTask { Id = 27, ParentId = 23, Name = "Soft launch", StartDate = new DateTime(DateTime.Now.Year, 6, 5), EndDate = new DateTime(DateTime.Now.Year, 6, 7), Predecessors = "26FS" },
			new SelfRelationTask { Id = 28, ParentId = -1, Name = "Open", StartDate = new DateTime(DateTime.Now.Year, 6, 10), EndDate = new DateTime(DateTime.Now.Year, 6, 25) },
			new SelfRelationTask { Id = 29, ParentId = 28, Name = "Stock up", StartDate = new DateTime(DateTime.Now.Year, 6, 10), EndDate = new DateTime(DateTime.Now.Year, 6, 13), Predecessors = "27FS" },
			new SelfRelationTask { Id = 30, ParentId = 28, Name = "Rehearsal", StartDate = new DateTime(DateTime.Now.Year, 6, 14), EndDate = new DateTime(DateTime.Now.Year, 6, 20), Predecessors = "29FS" },
			new SelfRelationTask { Id = 31, ParentId = 28, Name = "Grand open", StartDate = new DateTime(DateTime.Now.Year, 6, 21), EndDate = new DateTime(DateTime.Now.Year, 6, 21), Predecessors = "30FS", IsMilestone = true },
			new SelfRelationTask { Id = 32, ParentId = 28, Name = "Feedback", StartDate = new DateTime(DateTime.Now.Year, 6, 21), EndDate = new DateTime(DateTime.Now.Year, 6, 25), Predecessors = "31FS" },
			new SelfRelationTask { Id = 33, ParentId = -1, Name = "Growth", StartDate = new DateTime(DateTime.Now.Year, 6, 26), EndDate = new DateTime(DateTime.Now.Year, 7, 17) },
			new SelfRelationTask { Id = 34, ParentId = 33, Name = "Reviews", StartDate = new DateTime(DateTime.Now.Year, 6, 26), EndDate = new DateTime(DateTime.Now.Year, 7, 2), Predecessors = "32FS" },
			new SelfRelationTask { Id = 35, ParentId = 33, Name = "Menu tweak", StartDate = new DateTime(DateTime.Now.Year, 7, 3), EndDate = new DateTime(DateTime.Now.Year, 7, 5), Predecessors = "34FS" },
			new SelfRelationTask { Id = 36, ParentId = 33, Name = "Events", StartDate = new DateTime(DateTime.Now.Year, 7, 8), EndDate = new DateTime(DateTime.Now.Year, 7, 10), Predecessors = "35FS" },
			new SelfRelationTask { Id = 37, ParentId = 33, Name = "Loyalty", StartDate = new DateTime(DateTime.Now.Year, 7, 11), EndDate = new DateTime(DateTime.Now.Year, 7, 17), Predecessors = "36FS" },
		};
	}

	public IList<SelfRelationTask> Tasks { get; }
}
