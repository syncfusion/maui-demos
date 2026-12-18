using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Dynamic;
using System.Runtime.CompilerServices;

namespace SampleBrowser.Maui.TreeGrid
{
    public class DynamicViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<dynamic> _employeeDetails = new();

        public DynamicViewModel()
        {
            EmployeeDetails = GetEmployeesDetails_Dynamic();
        }

        public ObservableCollection<dynamic> EmployeeDetails
        {
            get => _employeeDetails;
            set
            {
                if (_employeeDetails != value)
                {
                    _employeeDetails = value;
                    RaisePropertyChanged(nameof(EmployeeDetails));
                }
            }
        }

        public ObservableCollection<dynamic> GetEmployeesDetails_Dynamic(int count = 0)
        {
            var employees = new ObservableCollection<dynamic>();

            var teams = new List<(int ManagerId, string ManagerName, string ManagerDesignation, double ManagerSalary,
                List<(int Id, string Name, string Designation, double Salary)> Reports)>
        {
            (1001, "Robert King", "Engineering Manager", 128000, new()
            {
                (1002, "Andrew Fuller", "Lead Architect", 108000),
                (1003, "Janet Leverling", "Senior Software Engineer", 88000),
                (1004, "Steven Buchanan", "Software Engineer", 74000)
            }),

            (1005, "Nancy Davolio", "Project Manager", 122000, new()
            {
                (1006, "Margaret Peacock", "Scrum Master", 92000),
                (1007, "Michael Suyama", "Business Analyst", 80000)
            }),

            (1008, "Laura Callahan", "Development Lead", 115000, new()
            {
                (1009, "Anne Dodsworth", "Full Stack Developer", 84000),
                (1010, "David Bradley", "Backend Developer", 78000),
                (1011, "Albert Cole", "Frontend Developer", 72000)
            }),

            (1012, "Brenda Clark", "UI/UX Design Lead", 112000, new()
            {
                (1013, "Charles Edwards", "Senior Product Designer", 88000),
                (1014, "Emily Davis", "Visual Designer", 70000)
            }),

            (1015, "Frank Miller", "QA Manager", 110000, new()
            {
                (1016, "Grace Wilson", "Senior QA Automation Engineer", 82000),
                (1017, "Henry Taylor", "QA Engineer", 66000)
            })
        };

            foreach (var team in teams)
            {
                dynamic manager = new ExpandoObject();

                manager.EmployeeID = team.ManagerId;
                manager.EmployeeName = team.ManagerName;
                manager.Designation = team.ManagerDesignation;
                manager.Salary = team.ManagerSalary;
                manager.JoiningDate = DateTime.Today.AddDays(-(team.ManagerId % 365));
                manager.IsActive = team.ManagerId % 2 == 0;
                manager.Department = GetDepartment(team.ManagerId);
                manager.Experience = (team.ManagerId % 15) + 5;
                manager.City = GetCity(team.ManagerId);

                var childEmployees = new ObservableCollection<dynamic>();

                foreach (var report in team.Reports)
                {
                    dynamic child = new ExpandoObject();

                    child.EmployeeID = report.Id;
                    child.EmployeeName = report.Name;
                    child.Designation = report.Designation;
                    child.Salary = report.Salary;
                    child.JoiningDate = DateTime.Today.AddDays(-(report.Id % 365));
                    child.IsActive = report.Id % 2 == 0;
                    child.Department = GetDepartment(report.Id);
                    child.Experience = (report.Id % 10) + 1;
                    child.City = GetCity(report.Id);

                    child.Children = new ObservableCollection<dynamic>();

                    childEmployees.Add(child);
                }

                manager.Children = childEmployees;

                employees.Add(manager);
            }

            return employees;
        }

        private string GetCity(int id)
        {
            string[] cities =
            {
        "New York",
        "Seattle",
        "Chicago",
        "Los Angeles",
        "Boston",
        "Dallas",
        "San Francisco",
        "Austin",
        "Atlanta",
        "Denver"
    };

            return cities[id % cities.Length];
        }

        private string GetDepartment(int id)
        {
            string[] departments =
            {
        "Engineering",
        "QA",
        "Human Resources",
        "Design",
        "Marketing",
        "Finance"
    };

            return departments[id % departments.Length];
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void RaisePropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
