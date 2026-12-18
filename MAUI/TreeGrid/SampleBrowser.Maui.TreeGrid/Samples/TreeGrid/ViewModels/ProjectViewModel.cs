using SampleBrowser.Maui.Base.Converters;
using System.Collections.ObjectModel;
using System.Reflection;

namespace SampleBrowser.Maui.TreeGrid
{
    public class ProjectViewModel
    {
        private Random _random = new Random(42);

        public ObservableCollection<ProjectInfo> Projects { get; set; }

        public List<string> Owners { get; } = new()
        {
            "Andrew Fuller",
            "Janet Leverling",
            "Nancy Davolio",
            "Margaret Peacock",
            "Steven Buchanan"
        };

        public List<string> Statuses { get; } = new() { "Open", "In Progress", "Testing", "Completed" };

        string[] priorities =
        {
            "High",
            "Medium",
            "Low"
        };

        private readonly Dictionary<string, ImageSource> ownerImages = new();

        private ImageSource GetOwnerImage(string owner)
        {
            if (!ownerImages.TryGetValue(owner, out var image))
            {
                string[] files = { "people_circle5.png", "people_circle8.png", "people_circle0.png", "people_circle1.png", "people_circle12.png" };
                var assembly = typeof(SfImageResourceExtension).GetTypeInfo().Assembly;
                image = ImageSource.FromResource("SampleBrowser.Maui.Base.Resources.Images." + files[ownerImages.Count % files.Length], assembly);
                ownerImages[owner] = image;
            }

            return image;
        }

        private static string GetProjectUrl(string projectName)
        {
            // Wikipedia article title used as the hyperlink cell text; the behavior appends it to the wiki URL.
            return projectName switch
            {
                "E-Commerce Redesign" => "E-commerce",
                "Mobile Authentication" => "Authentication",
                "Cloud Migration" => "Cloud_computing",
                "Dashboard Enhancement" => "Dashboard_(business)",
                "Analytics Engine" => "Analytics",
                "API Gateway" => "API_management",
                "Database Optimization" => "Database_tuning",
                "Component Library" => "Library_(computing)",
                "Payment Gateway" => "Payment_gateway",
                "User Onboarding" => "Onboarding",
                "Performance Monitoring" => "Application_performance_management",
                "Security Audit" => "Information_security_audit",
                "Data Backup" => "Backup",
                "3rd Party Integration" => "System_integration",
                "Email Service" => "Email",
                "Multi-language Support" => "Internationalization_and_localization",
                "Admin Panel Overhaul" => "Control_panel_(software)",
                "Search Upgrade" => "Search_engine",
                "Mobile Responsive" => "Responsive_web_design",
                "Testing Suite" => "Test_suite",
                "Dev Documentation" => "Software_documentation",
                "Infrastructure Scaling" => "Scalability",
                "ML Pipeline" => "Machine_learning",
                "Dark Mode" => "Light-on-dark_color_scheme",
                "Accessibility" => "Accessibility",
                "Rate Limiting" => "Rate_limiting",
                "Cache Optimization" => "Cache_(computing)",
                "Log Aggregation" => "Log_management",
                "Disaster Recovery" => "Disaster_recovery",
                "DevOps Pipeline" => "DevOps",
                _ => "Project_management"
            };
        }

        private ObservableCollection<object>? treeGridSelectedItem;

        public ProjectViewModel()
        {
            Projects = GenerateProjects();
            this.TreeGridSelectedItems = new ObservableCollection<object>();
            this.TreeGridSelectedItems!.Add(this.Projects[0]);
            this.TreeGridSelectedItems!.Add(this.Projects[1]);
            this.TreeGridSelectedItems!.Add(this.Projects[3]);
        }

        private ObservableCollection<ProjectInfo> GenerateProjects()
        {
            var projects = new ObservableCollection<ProjectInfo>();

            string[] projectNames =
            {
                "E-Commerce Redesign",
                "Mobile Authentication",
                "Cloud Migration",
                "Dashboard Enhancement",
                "Analytics Engine",
                "API Gateway",
                "Database Optimization",
                "Component Library",
                "Payment Gateway",
                "User Onboarding",
                "Performance Monitoring",
                "Security Audit",
                "Data Backup",
                "3rd Party Integration",
                "Email Service",
                "Multi-language Support",
                "Admin Panel Overhaul",
                "Search Upgrade",
                "Mobile Responsive",
                "Testing Suite",
                "Dev Documentation",
                "Infrastructure Scaling",
                "ML Pipeline",
                "Dark Mode",
                "Accessibility",
                "Rate Limiting",
                "Cache Optimization",
                "Log Aggregation",
                "Disaster Recovery",
                "DevOps Pipeline"
            };

            string[] owners =
            {
            "Andrew Fuller",
            "Janet Leverling",
            "Nancy Davolio",
            "Margaret Peacock",
            "Steven Buchanan"
        };

            string[] statuses =
            {
            "Open",
            "In Progress",
            "Completed",
            "Testing"
        };


            var today = DateTime.Today;

            for (int i = 0; i < projectNames.Length; i++)
            {
                // Randomize status
                string parentStatus = statuses[_random.Next(statuses.Length)];

                // Keep parent and task start dates in the past.
                var startDate = today.AddDays(-_random.Next(30, 365));

                string parentPriority = priorities[_random.Next(priorities.Length)];

                var parent = new ProjectInfo
                {
                    Id = $"PRJ-{101 + i}",
                    Name = projectNames[i],
                    Description = $"{projectNames[i]} - end to end planning, delivery and release of all the related work items for the quarter.",
                    Owner = owners[_random.Next(owners.Length)],
                    Status = parentStatus,
                    ProjectUrl = GetProjectUrl(projectNames[i]),
                    Priority = parentPriority,
                    StartDate = startDate,
                    Progress = 0,
                    IsCompleted = false
                };

                int taskCount = _random.Next(2, 6);

                for (int j = 1; j <= taskCount; j++)
                {
                    // If parent is Completed, all children must be Completed
                    string taskStatus = parentStatus == "Completed"
                        ? "Completed"
                        : statuses[_random.Next(statuses.Length)];

                    int taskProgress = taskStatus switch
                    {
                        "Completed" => 100,
                        "In Progress" => _random.Next(40, 80),
                        "Testing" => _random.Next(75, 99),
                        "Open" => _random.Next(0, 25),
                        _ => _random.Next(0, 100)
                    };

                    string taskPriority;

                    switch (parentPriority)
                    {
                        case "High":
                            taskPriority = _random.Next(2) == 0
                                ? "High"
                                : "Medium";
                            break;

                        case "Medium":
                            taskPriority = _random.Next(2) == 0
                                ? "Medium"
                                : "Low";
                            break;

                        default: // Low
                            taskPriority = _random.Next(2) == 0
                                ? "Low"
                                : "Medium";
                            break;
                    }

                    var task = new ProjectInfo
                    {
                        Id = $"PRJ-{101 + i}",
                        Name = $"Phase {j}: {GetTaskName(j)}",
                        Description = $"{GetTaskName(j)} for {projectNames[i]}" + (j % 2 == 0 ? " including detailed review, sign-off and documentation updates." : "."),
                        Owner = owners[_random.Next(owners.Length)],
                        ProjectUrl = GetProjectUrl(projectNames[i]),
                        Priority = taskPriority,
                        Status = taskStatus,
                        Progress = taskProgress,
                        IsCompleted = taskProgress == 100,
                        StartDate = startDate.AddDays(_random.Next(1, 30))
                    };

                    parent.Tasks.Add(task);
                }

                parent.Progress = (int)parent.Tasks.Average(t => t.Progress);
                parent.IsCompleted = parent.Progress == 100;

                // Parent Priority = Highest Child Priority
                int highestPriority = parent.Tasks.Max(t => GetPriorityRank(t.Priority));
                parent.Priority = GetPriorityFromRank(highestPriority);

                parent.OwnerImage = GetOwnerImage(parent.Owner!);
                foreach (var t in parent.Tasks)
                {
                    t.OwnerImage = GetOwnerImage(t.Owner!);
                }

                projects.Add(parent);
            }

            return projects;
        }

        private int GetPriorityRank(string? priority)
        {
            return priority switch
            {
                "High" => 3,
                "Medium" => 2,
                "Low" => 1,
                _ => 1
            };
        }

        private string GetPriorityFromRank(int rank)
        {
            return rank switch
            {
                3 => "High",
                2 => "Medium",
                _ => "Low"
            };
        }

        private string GetTaskName(int phase)
        {
            return phase switch
            {
                1 => "Requirements",
                2 => "Implementation",
                3 => "Testing & QA",
                4 => "Code Review",
                5 => "Deployment",
                _ => "Miscellaneous"
            };
        }

        public ObservableCollection<object>? TreeGridSelectedItems
        {
            get
            {
                return treeGridSelectedItem;
            }
            set
            {
                this.treeGridSelectedItem = value;
            }
        }
    }
}