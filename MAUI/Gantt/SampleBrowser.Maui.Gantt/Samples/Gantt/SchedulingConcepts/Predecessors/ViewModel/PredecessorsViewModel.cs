namespace SampleBrowser.Maui.Gantt.SfGantt;

public class PredecessorsViewModel
{
	public PredecessorsViewModel()
	{
		Tasks = new List<GanttSampleTask>
		{
			new GanttSampleTask
			{
				Id = 1,
				Name = "FS tasks",
				StartDate = new DateTime(DateTime.Now.Year, 9, 2),
				EndDate = new DateTime(DateTime.Now.Year, 10, 8),
				Progress = 38,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 2, Name = "Plan", StartDate = new DateTime(DateTime.Now.Year, 9, 2), EndDate = new DateTime(DateTime.Now.Year, 9, 4), Progress = 100 },
					new GanttSampleTask { Id = 3, Name = "Design", StartDate = new DateTime(DateTime.Now.Year, 9, 5), EndDate = new DateTime(DateTime.Now.Year, 9, 10), Progress = 80, Predecessors = "2FS" },
					new GanttSampleTask { Id = 4, Name = "Build", StartDate = new DateTime(DateTime.Now.Year, 9, 11), EndDate = new DateTime(DateTime.Now.Year, 9, 17), Progress = 60, Predecessors = "3FS" },
					new GanttSampleTask { Id = 5, Name = "Test", StartDate = new DateTime(DateTime.Now.Year, 9, 18), EndDate = new DateTime(DateTime.Now.Year, 9, 23), Progress = 40, Predecessors = "4FS" },
					new GanttSampleTask { Id = 6, Name = "Review", StartDate = new DateTime(DateTime.Now.Year, 9, 24), EndDate = new DateTime(DateTime.Now.Year, 9, 26), Progress = 20, Predecessors = "5FS" },
					new GanttSampleTask { Id = 7, Name = "Fix", StartDate = new DateTime(DateTime.Now.Year, 9, 27), EndDate = new DateTime(DateTime.Now.Year, 10, 1), Progress = 10, Predecessors = "6FS" },
					new GanttSampleTask { Id = 8, Name = "Approve", StartDate = new DateTime(DateTime.Now.Year, 10, 2), EndDate = new DateTime(DateTime.Now.Year, 10, 3), Predecessors = "7FS" },
					new GanttSampleTask { Id = 9, Name = "Release", StartDate = new DateTime(DateTime.Now.Year, 10, 4), EndDate = new DateTime(DateTime.Now.Year, 10, 8), Predecessors = "8FS" },
				},
			},
			new GanttSampleTask
			{
				Id = 10,
				Name = "SS tasks",
				StartDate = new DateTime(DateTime.Now.Year, 9, 2),
				EndDate = new DateTime(DateTime.Now.Year, 9, 26),
				Progress = 38,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 11, Name = "Backend", StartDate = new DateTime(DateTime.Now.Year, 9, 2), EndDate = new DateTime(DateTime.Now.Year, 9, 13), Progress = 100 },
					new GanttSampleTask { Id = 12, Name = "Frontend", StartDate = new DateTime(DateTime.Now.Year, 9, 4), EndDate = new DateTime(DateTime.Now.Year, 9, 16), Progress = 80, Predecessors = "11SS" },
					new GanttSampleTask { Id = 13, Name = "Mobile", StartDate = new DateTime(DateTime.Now.Year, 9, 6), EndDate = new DateTime(DateTime.Now.Year, 9, 17), Progress = 60, Predecessors = "12SS" },
					new GanttSampleTask { Id = 14, Name = "Docs", StartDate = new DateTime(DateTime.Now.Year, 9, 10), EndDate = new DateTime(DateTime.Now.Year, 9, 20), Progress = 40, Predecessors = "13SS" },
					new GanttSampleTask { Id = 15, Name = "Training", StartDate = new DateTime(DateTime.Now.Year, 9, 12), EndDate = new DateTime(DateTime.Now.Year, 9, 20), Progress = 20, Predecessors = "14SS" },
					new GanttSampleTask { Id = 16, Name = "QA", StartDate = new DateTime(DateTime.Now.Year, 9, 16), EndDate = new DateTime(DateTime.Now.Year, 9, 25), Progress = 10, Predecessors = "15SS" },
					new GanttSampleTask { Id = 17, Name = "Support", StartDate = new DateTime(DateTime.Now.Year, 9, 18), EndDate = new DateTime(DateTime.Now.Year, 9, 25), Predecessors = "16SS" },
					new GanttSampleTask { Id = 18, Name = "Rollout", StartDate = new DateTime(DateTime.Now.Year, 9, 20), EndDate = new DateTime(DateTime.Now.Year, 9, 26), Predecessors = "17SS" },
				},
			},
			new GanttSampleTask
			{
				Id = 19,
				Name = "FF tasks",
				StartDate = new DateTime(DateTime.Now.Year, 9, 2),
				EndDate = new DateTime(DateTime.Now.Year, 9, 24),
				Progress = 38,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 20, Name = "Testing", StartDate = new DateTime(DateTime.Now.Year, 9, 2), EndDate = new DateTime(DateTime.Now.Year, 9, 12), Progress = 100 },
					new GanttSampleTask { Id = 21, Name = "Reports", StartDate = new DateTime(DateTime.Now.Year, 9, 3), EndDate = new DateTime(DateTime.Now.Year, 9, 12), Progress = 80, Predecessors = "20FF" },
					new GanttSampleTask { Id = 22, Name = "Cleanup", StartDate = new DateTime(DateTime.Now.Year, 9, 5), EndDate = new DateTime(DateTime.Now.Year, 9, 13), Progress = 60, Predecessors = "21FF" },
					new GanttSampleTask { Id = 23, Name = "Review", StartDate = new DateTime(DateTime.Now.Year, 9, 9), EndDate = new DateTime(DateTime.Now.Year, 9, 16), Progress = 40, Predecessors = "22FF" },
					new GanttSampleTask { Id = 24, Name = "Sign-off", StartDate = new DateTime(DateTime.Now.Year, 9, 11), EndDate = new DateTime(DateTime.Now.Year, 9, 18), Progress = 20, Predecessors = "23FF" },
					new GanttSampleTask { Id = 25, Name = "Archive", StartDate = new DateTime(DateTime.Now.Year, 9, 13), EndDate = new DateTime(DateTime.Now.Year, 9, 19), Progress = 10, Predecessors = "24FF" },
					new GanttSampleTask { Id = 26, Name = "Billing", StartDate = new DateTime(DateTime.Now.Year, 9, 16), EndDate = new DateTime(DateTime.Now.Year, 9, 23), Predecessors = "25FF" },
					new GanttSampleTask { Id = 27, Name = "Audit", StartDate = new DateTime(DateTime.Now.Year, 9, 18), EndDate = new DateTime(DateTime.Now.Year, 9, 24), Predecessors = "26FF" },
				},
			},
			new GanttSampleTask
			{
				Id = 28,
				Name = "SF tasks",
				StartDate = new DateTime(DateTime.Now.Year, 9, 2),
				EndDate = new DateTime(DateTime.Now.Year, 9, 26),
				Progress = 38,
				Children = new List<GanttSampleTask>
				{
					new GanttSampleTask { Id = 29, Name = "New shift", StartDate = new DateTime(DateTime.Now.Year, 9, 12), EndDate = new DateTime(DateTime.Now.Year, 9, 23), Progress = 100 },
					new GanttSampleTask { Id = 30, Name = "Old shift", StartDate = new DateTime(DateTime.Now.Year, 9, 2), EndDate = new DateTime(DateTime.Now.Year, 9, 11), Progress = 80, Predecessors = "29SF" },
					new GanttSampleTask { Id = 31, Name = "Hand-over", StartDate = new DateTime(DateTime.Now.Year, 9, 4), EndDate = new DateTime(DateTime.Now.Year, 9, 13), Progress = 60, Predecessors = "30SF" },
					new GanttSampleTask { Id = 32, Name = "Night", StartDate = new DateTime(DateTime.Now.Year, 9, 16), EndDate = new DateTime(DateTime.Now.Year, 9, 24), Progress = 40, Predecessors = "31SF" },
					new GanttSampleTask { Id = 33, Name = "Day", StartDate = new DateTime(DateTime.Now.Year, 9, 6), EndDate = new DateTime(DateTime.Now.Year, 9, 17), Progress = 20, Predecessors = "32SF" },
					new GanttSampleTask { Id = 34, Name = "Backup", StartDate = new DateTime(DateTime.Now.Year, 9, 18), EndDate = new DateTime(DateTime.Now.Year, 9, 25), Progress = 10, Predecessors = "33SF" },
					new GanttSampleTask { Id = 35, Name = "Standby", StartDate = new DateTime(DateTime.Now.Year, 9, 10), EndDate = new DateTime(DateTime.Now.Year, 9, 18), Predecessors = "34SF" },
					new GanttSampleTask { Id = 36, Name = "Release", StartDate = new DateTime(DateTime.Now.Year, 9, 20), EndDate = new DateTime(DateTime.Now.Year, 9, 26), Predecessors = "35SF" },
				},
			},
		};
	}

	public IList<GanttSampleTask> Tasks { get; }
}
