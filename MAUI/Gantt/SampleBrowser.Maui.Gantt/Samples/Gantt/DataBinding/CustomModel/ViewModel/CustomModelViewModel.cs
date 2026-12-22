namespace SampleBrowser.Maui.Gantt.SfGantt;

public class CustomModelViewModel
{
	public CustomModelViewModel()
	{
		Tasks = new List<ProjectTask>
		{
			new ProjectTask
			{
				TaskId = 1,
				Title = "Admissions",
				From = new DateTime(DateTime.Now.Year, 9, 2),
				To = new DateTime(DateTime.Now.Year, 9, 26),
				Done = 66,
				SubTasks = new List<ProjectTask>
				{
					new ProjectTask { TaskId = 2, Title = "Open forms", From = new DateTime(DateTime.Now.Year, 9, 2), To = new DateTime(DateTime.Now.Year, 9, 4), Done = 100 },
					new ProjectTask { TaskId = 3, Title = "Tours", From = new DateTime(DateTime.Now.Year, 9, 5), To = new DateTime(DateTime.Now.Year, 9, 11), Done = 83, DependsOn = "2FS" },
					new ProjectTask { TaskId = 4, Title = "Interviews", From = new DateTime(DateTime.Now.Year, 9, 12), To = new DateTime(DateTime.Now.Year, 9, 17), Done = 66, DependsOn = "3FS" },
					new ProjectTask { TaskId = 5, Title = "Offers", From = new DateTime(DateTime.Now.Year, 9, 18), To = new DateTime(DateTime.Now.Year, 9, 25), Done = 49, DependsOn = "4FS" },
					new ProjectTask { TaskId = 6, Title = "Roll closed", From = new DateTime(DateTime.Now.Year, 9, 26), To = new DateTime(DateTime.Now.Year, 9, 26), Done = 32, DependsOn = "5FS", IsKeyDate = true },
				},
			},
			new ProjectTask
			{
				TaskId = 7,
				Title = "Staffing",
				From = new DateTime(DateTime.Now.Year, 9, 26),
				To = new DateTime(DateTime.Now.Year, 10, 18),
				Done = 52,
				SubTasks = new List<ProjectTask>
				{
					new ProjectTask { TaskId = 8, Title = "Hire staff", From = new DateTime(DateTime.Now.Year, 9, 26), To = new DateTime(DateTime.Now.Year, 10, 2), Done = 78, DependsOn = "6FS" },
					new ProjectTask { TaskId = 9, Title = "Contracts", From = new DateTime(DateTime.Now.Year, 10, 3), To = new DateTime(DateTime.Now.Year, 10, 8), Done = 61, DependsOn = "8FS" },
					new ProjectTask { TaskId = 10, Title = "Induction", From = new DateTime(DateTime.Now.Year, 10, 9), To = new DateTime(DateTime.Now.Year, 10, 16), Done = 44, DependsOn = "9FS" },
					new ProjectTask { TaskId = 11, Title = "Handbook", From = new DateTime(DateTime.Now.Year, 10, 17), To = new DateTime(DateTime.Now.Year, 10, 18), Done = 27, DependsOn = "10FS" },
				},
			},
			new ProjectTask
			{
				TaskId = 12,
				Title = "Timetable",
				From = new DateTime(DateTime.Now.Year, 10, 21),
				To = new DateTime(DateTime.Now.Year, 11, 6),
				Done = 30,
				SubTasks = new List<ProjectTask>
				{
					new ProjectTask { TaskId = 13, Title = "Subjects", From = new DateTime(DateTime.Now.Year, 10, 21), To = new DateTime(DateTime.Now.Year, 10, 24), Done = 56, DependsOn = "11FS" },
					new ProjectTask { TaskId = 14, Title = "Rooms", From = new DateTime(DateTime.Now.Year, 10, 25), To = new DateTime(DateTime.Now.Year, 11, 1), Done = 39, DependsOn = "13FS" },
					new ProjectTask { TaskId = 15, Title = "Draft", From = new DateTime(DateTime.Now.Year, 11, 4), To = new DateTime(DateTime.Now.Year, 11, 5), Done = 22, DependsOn = "14FS" },
					new ProjectTask { TaskId = 16, Title = "Final plan", From = new DateTime(DateTime.Now.Year, 11, 6), To = new DateTime(DateTime.Now.Year, 11, 6), Done = 5, DependsOn = "15FS", IsKeyDate = true },
				},
			},
			new ProjectTask
			{
				TaskId = 17,
				Title = "Setup",
				From = new DateTime(DateTime.Now.Year, 11, 6),
				To = new DateTime(DateTime.Now.Year, 12, 3),
				Done = 10,
				SubTasks = new List<ProjectTask>
				{
					new ProjectTask { TaskId = 18, Title = "Furniture", From = new DateTime(DateTime.Now.Year, 11, 6), To = new DateTime(DateTime.Now.Year, 11, 13), Done = 34, DependsOn = "16FS" },
					new ProjectTask { TaskId = 19, Title = "Lab kits", From = new DateTime(DateTime.Now.Year, 11, 14), To = new DateTime(DateTime.Now.Year, 11, 15), Done = 17, DependsOn = "18FS" },
					new ProjectTask { TaskId = 20, Title = "Books", From = new DateTime(DateTime.Now.Year, 11, 18), To = new DateTime(DateTime.Now.Year, 11, 21), DependsOn = "19FS" },
					new ProjectTask { TaskId = 21, Title = "Network", From = new DateTime(DateTime.Now.Year, 11, 22), To = new DateTime(DateTime.Now.Year, 11, 28), DependsOn = "20FS" },
					new ProjectTask { TaskId = 22, Title = "Safety", From = new DateTime(DateTime.Now.Year, 11, 29), To = new DateTime(DateTime.Now.Year, 12, 3), DependsOn = "21FS" },
				},
			},
			new ProjectTask
			{
				TaskId = 23,
				Title = "Term one",
				From = new DateTime(DateTime.Now.Year, 12, 4),
				To = new DateTime(DateTime.Now.Year, 12, 23),
				Done = 3,
				SubTasks = new List<ProjectTask>
				{
					new ProjectTask { TaskId = 24, Title = "Welcome", From = new DateTime(DateTime.Now.Year, 12, 4), To = new DateTime(DateTime.Now.Year, 12, 5), Done = 12, DependsOn = "22FS" },
					new ProjectTask { TaskId = 25, Title = "Classes", From = new DateTime(DateTime.Now.Year, 12, 6), To = new DateTime(DateTime.Now.Year, 12, 11), DependsOn = "24FS" },
					new ProjectTask { TaskId = 26, Title = "Tests", From = new DateTime(DateTime.Now.Year, 12, 12), To = new DateTime(DateTime.Now.Year, 12, 18), DependsOn = "25FS" },
					new ProjectTask { TaskId = 27, Title = "Reports", From = new DateTime(DateTime.Now.Year, 12, 19), To = new DateTime(DateTime.Now.Year, 12, 23), DependsOn = "26FS" },
				},
			},
			new ProjectTask
			{
				TaskId = 28,
				Title = "Events",
				From = new DateTime(DateTime.Now.Year, 12, 24),
				To = new DateTime(DateTime.Now.Year + 1, 1, 13),
				SubTasks = new List<ProjectTask>
				{
					new ProjectTask { TaskId = 29, Title = "Sports day", From = new DateTime(DateTime.Now.Year, 12, 24), To = new DateTime(DateTime.Now.Year, 12, 27), DependsOn = "27FS" },
					new ProjectTask { TaskId = 30, Title = "Science fair", From = new DateTime(DateTime.Now.Year, 12, 30), To = new DateTime(DateTime.Now.Year + 1, 1, 3), DependsOn = "29FS" },
					new ProjectTask { TaskId = 31, Title = "Concert", From = new DateTime(DateTime.Now.Year + 1, 1, 6), To = new DateTime(DateTime.Now.Year + 1, 1, 8), DependsOn = "30FS" },
					new ProjectTask { TaskId = 32, Title = "Trips", From = new DateTime(DateTime.Now.Year + 1, 1, 9), To = new DateTime(DateTime.Now.Year + 1, 1, 13), DependsOn = "31FS" },
				},
			},
			new ProjectTask
			{
				TaskId = 33,
				Title = "Review",
				From = new DateTime(DateTime.Now.Year + 1, 1, 14),
				To = new DateTime(DateTime.Now.Year + 1, 1, 29),
				SubTasks = new List<ProjectTask>
				{
					new ProjectTask { TaskId = 34, Title = "Surveys", From = new DateTime(DateTime.Now.Year + 1, 1, 14), To = new DateTime(DateTime.Now.Year + 1, 1, 20), DependsOn = "32FS" },
					new ProjectTask { TaskId = 35, Title = "Audit", From = new DateTime(DateTime.Now.Year + 1, 1, 21), To = new DateTime(DateTime.Now.Year + 1, 1, 23), DependsOn = "34FS" },
					new ProjectTask { TaskId = 36, Title = "Board pack", From = new DateTime(DateTime.Now.Year + 1, 1, 24), To = new DateTime(DateTime.Now.Year + 1, 1, 28), DependsOn = "35FS" },
					new ProjectTask { TaskId = 37, Title = "Term close", From = new DateTime(DateTime.Now.Year + 1, 1, 29), To = new DateTime(DateTime.Now.Year + 1, 1, 29), DependsOn = "36FS", IsKeyDate = true },
				},
			},
		};
	}

	public IList<ProjectTask> Tasks { get; }
}
