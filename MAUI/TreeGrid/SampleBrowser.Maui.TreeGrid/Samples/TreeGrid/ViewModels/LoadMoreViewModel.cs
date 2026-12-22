using SampleBrowser.Maui.Base.Converters;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reflection;

namespace SampleBrowser.Maui.TreeGrid
{
    public class LoadMoreViewModel : INotifyPropertyChanged
    {
        #region Fields

        private int employeeID = 1000;
        internal static Random random = new Random(123123);

        private ObservableCollection<EmployeeInfo> personDetails =
            new ObservableCollection<EmployeeInfo>();

        #endregion

        #region Constructor

        public LoadMoreViewModel()
        {
            LoadMoreItems();
        }

        #endregion

        #region Properties

        public ObservableCollection<EmployeeInfo> PersonDetails
        {
            get => personDetails;
            set
            {
                personDetails = value;
                RaisePropertyChanged(nameof(PersonDetails));
            }
        }

        private ObservableCollection<string> cityCollection =
            new ObservableCollection<string>();

        public ObservableCollection<string> CityCollection
        {
            get => cityCollection;
            set
            {
                cityCollection = value;
                RaisePropertyChanged(nameof(CityCollection));
            }
        }

        #endregion

        #region Load More

        internal void LoadMoreItems()
        {
            var newRecords = CreateRootRecords(20);

            foreach (var record in newRecords)
            {
                PersonDetails.Add(record);
            }
        }

        #endregion

        #region Data Generation

        private ObservableCollection<EmployeeInfo> CreateRootRecords(int count)
        {
            var records = new ObservableCollection<EmployeeInfo>();

            var resourceAssembly =
                typeof(SfImageResourceExtension).GetTypeInfo().Assembly;

            for (int i = 0; i < count; i++)
            {
                employeeID++;

                var lastName = names2[random.Next(names2.Length)];

                string imageName =
                    (employeeID % 2 == 0)
                    ? ImageMale[random.Next(ImageMale.Length)]
                    : ImageFemale[random.Next(ImageFemale.Length)];

                var employee = new EmployeeInfo()
                {
                    FirstName = names1[random.Next(names1.Length)],
                    LastName = lastName,
                    Name = (employeeID % 2 == 0)
                        ? CustomersMale[random.Next(CustomersMale.Length)]
                        : CustomersFemale[random.Next(CustomersFemale.Length)],
                    ID = employeeID,
                    CustomerID = lastName,
                    Availability = random.Next(2) == 0,
                    Title = title[random.Next(title.Length)],
                    EmployeeImage = ImageSource.FromResource(
                        "SampleBrowser.Maui.Base.Resources.Images." + imageName,
                        resourceAssembly),
                    MyEyeColor = color[random.Next(color.Length)],
                    Salary = 30000d + random.Next(9) * 10000,
                    City = city[random.Next(city.Length)],
                    Discount = hike[random.Next(hike.Length)],
                    UnitPrice = 30000d + random.Next(9) * 1000,
                    Hike = random.Next(5, 15),
                    ContactNumber = 9991121234 + employeeID,
                    DOJ = new DateTime(
                        random.Next(2008, 2012),
                        random.Next(1, 12),
                        random.Next(1, 28)),
                    JoiningDate = new DateTime(
                        random.Next(2008, 2012),
                        random.Next(1, 12),
                        random.Next(1, 28)),
                    DOB = GenerateRandomDate(),
                    ReportsTo = random.Next(0, 20),
                    OrderDate = GenerateRandomDate().Date,

                    // Small hierarchy for TreeGrid
                    Children = CreateChildRecords(
                        random.Next(2, 5),
                        lastName,
                        resourceAssembly)
                };

                records.Add(employee);
            }

            return records;
        }

        private ObservableCollection<EmployeeInfo> CreateChildRecords(
            int count,
            string lastName,
            Assembly resourceAssembly)
        {
            var children = new ObservableCollection<EmployeeInfo>();

            for (int i = 0; i < count; i++)
            {
                employeeID++;

                string imageName =
                    (employeeID % 2 == 0)
                    ? ImageMale[random.Next(ImageMale.Length)]
                    : ImageFemale[random.Next(ImageFemale.Length)];

                children.Add(new EmployeeInfo()
                {
                    FirstName = names1[random.Next(names1.Length)],
                    LastName = lastName,
                    Name = (employeeID % 2 == 0)
                        ? CustomersMale[random.Next(CustomersMale.Length)]
                        : CustomersFemale[random.Next(CustomersFemale.Length)],
                    ID = employeeID,
                    CustomerID = lastName,
                    Availability = random.Next(2) == 0,
                    Title = title[random.Next(title.Length)],
                    EmployeeImage = ImageSource.FromResource(
                        "SampleBrowser.Maui.Base.Resources.Images." + imageName,
                        resourceAssembly),
                    MyEyeColor = color[random.Next(color.Length)],
                    Salary = 30000d + random.Next(9) * 10000,
                    City = city[random.Next(city.Length)],
                    Discount = hike[random.Next(hike.Length)],
                    UnitPrice = 30000d + random.Next(9) * 1000,
                    Hike = random.Next(5, 15),
                    ContactNumber = 9991121234 + employeeID,
                    DOJ = new DateTime(
                        random.Next(2008, 2012),
                        random.Next(1, 12),
                        random.Next(1, 28)),
                    JoiningDate = new DateTime(
                        random.Next(2008, 2012),
                        random.Next(1, 12),
                        random.Next(1, 28)),
                    DOB = GenerateRandomDate(),
                    ReportsTo = random.Next(0, 20),
                    OrderDate = GenerateRandomDate().Date,
                    Children = new ObservableCollection<EmployeeInfo>()
                });
            }

            return children;
        }

        internal DateTime GenerateRandomDate()
        {
            int randInt = random.Next(4000);
            return DateTime.Now.AddDays(-8000 + randInt);
        }

        #endregion

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler? PropertyChanged;

        private void RaisePropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

        #endregion

        #region Collections

        internal string[] city =
        {
            "NewYork",
            "San Francisco",
            "Delhi",
            "Brisbane",
            "Tokyo",
            "Rome",
            "Durban",
            "Canberra",
            "Sydney",
            "London",
            "Manchester",
            "Birmingham",
            "Liverpool",
            "Cardiff",
            "Adelaide",
            "Perth",
            "Zurich",
            "Madrid",
            "Barcelona"
        };

        internal static string[] names1 =
        {
            "George","John","Thomas","James","Andrew","Martin",
            "William","Zachary","Millard","Franklin","Abraham",
            "Ulysses","Rutherford","Chester","Grover","Benjamin",
            "Theodore","Woodrow","Warren","Calvin","Herbert",
            "Franklin","Harry","Dwight","Lyndon","Gerald",
            "Jimmy","Ronald","George","Bill","Barack",
            "Warner","Peter","Larry"
        };

        internal static string[] names2 =
        {
            "Washington","Adams","Jefferson","Madison","Monroe",
            "Jackson","Van Buren","Harrison","Tyler","Polk",
            "Taylor","Fillmore","Pierce","Buchanan","Lincoln",
            "Johnson","Grant","Hayes","Garfield","Arthur",
            "Cleveland","Harrison","McKinley","Roosevelt",
            "Taft","Wilson","Harding","Coolidge","Hoover",
            "Truman","Eisenhower","Kennedy","Johnson",
            "Nixon","Ford","Carter","Reagan","Bush",
            "Clinton","Bush","Obama","Smith","Jones","Stogner"
        };

        internal static double[] hike =
        {
            6,5.5,10,10.2,11,15,6.8,14,7.7,9.5,8.2,16
        };

        internal static string[] color =
        {
            "Red",
            "Blue",
            "Brown",
            "Unknown"
        };

        internal static string[] title =
        {
            "Engineering Manager",
            "Production Manager",
            "Design Engineer",
            "Network Administrator",
            "Stocker",
            "Shipping Clerk",
            "Production Technician",
            "Master Scheduler",
            "Marketing Specialist",
            "Recruiter",
            "Maintenance Supervisor",
            "Marketing Assistant",
            "Tool Designer",
            "Senior Tool Designer",
            "Quality Supervisor",
            "Information Services Manager"
        };

        public string[] ImageMale =
        {
            "people_circle5.png",
            "people_circle8.png",
            "people_circle12.png",
            "people_circle14.png",
            "people_circle18.png",
            "people_circle23.png",
            "people_circle26.png",
            "people_circle27.png"
        };

        public string[] ImageFemale =
        {
            "people_circle0.png",
            "people_circle1.png",
            "people_circle2.png",
            "people_circle3.png",
            "people_circle4.png",
            "people_circle6.png",
            "people_circle7.png",
            "people_circle9.png",
            "people_circle10.png",
            "people_circle11.png",
            "people_circle13.png",
            "people_circle15.png",
            "people_circle16.png",
            "people_circle17.png",
            "people_circle19.png",
            "people_circle20.png",
            "people_circle21.png",
            "people_circle22.png",
            "people_circle24.png",
            "people_circle25.png"
        };

        public string[] CustomersMale =
        {
            "Adams","Owens","Thomas","Doran","Jefferson",
            "Spencer","Vargas","Grimes","Edwards","Stark",
            "Cruise","Fitz","Chief","Blanc","Stone",
            "Williams","Jobs","Holmes"
        };

        public string[] CustomersFemale =
        {
            "Crowley","Waddell","Irvine","Keefe","Ellis",
            "Gable","Mendoza","Rooney","Lane","Landry",
            "Perry","Perez","Newberry","Betts","Fitzgerald"
        };

        #endregion
    }


}