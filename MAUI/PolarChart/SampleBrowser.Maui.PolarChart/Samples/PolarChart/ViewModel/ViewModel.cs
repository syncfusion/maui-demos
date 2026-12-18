using System.Collections.ObjectModel;

namespace SampleBrowser.Maui.PolarChart.SfPolarChart
{
    public class ViewModel : BaseViewModel
    {
        public string[] SeriesType => new string[] { "Area", "Line" };
        public string[] IsClosed => new string[] { "True", "False" };
        public string[] PolarAngle => new string[] { "0", "90", "180", "270" };
        public ObservableCollection<ChartDataModel> CorporateData { get; set; }
        public ObservableCollection<ChartDataModel> PlantDetails { get; set; }
        public ObservableCollection<ChartDataModel> ExpenditureData { get; set; }
        public ObservableCollection<ChartDataModel> HealthData { get; set; }
        public ObservableCollection<ChartDataModel> WindSpeedData { get; set; }
        public ObservableCollection<EnergyConsumptionModel> EnergyConsumptionData { get; set; }

        public ViewModel()
        {
            // Polar Area
            PlantDetails = new ObservableCollection<ChartDataModel>()
            {
                 
#if ANDROID || IOS
                  new ChartDataModel(){ Category = "N", Value1 = 80, Value2 = 63, Value3 = 42},
                  new ChartDataModel(){ Category = "NE", Value1 = 85, Value2 = 70, Value3 = 40},
                  new ChartDataModel(){ Category = "E", Value1 = 78 , Value2 = 45, Value3 = 25},
                  new ChartDataModel(){ Category = "SE", Value1 = 90 , Value2 = 70, Value3 = 40},
                  new ChartDataModel(){ Category = "S", Value1 = 78 , Value2 = 47, Value3 = 20},
                  new ChartDataModel(){ Category = "SW", Value1 = 83 , Value2 = 65, Value3 = 45},
                  new ChartDataModel(){ Category = "W", Value1 = 79 , Value2 = 58, Value3 = 40},
                  new ChartDataModel(){ Category = "NW", Value1 = 88 , Value2 = 73, Value3 = 28},
#else
                  new ChartDataModel(){ Category = "North", Value1 = 80, Value2 = 63, Value3 = 42},
                  new ChartDataModel(){ Category = "NorthEast", Value1 = 85, Value2 = 70, Value3 = 40},
                  new ChartDataModel(){ Category = "East", Value1 = 78 , Value2 = 45, Value3 = 25},
                  new ChartDataModel(){ Category = "SouthEast", Value1 = 90 , Value2 = 70, Value3 = 40},
                  new ChartDataModel(){ Category = "South", Value1 = 78 , Value2 = 47, Value3 = 20},
                  new ChartDataModel(){ Category = "SouthWest", Value1 = 83 , Value2 = 65, Value3 = 45},
                  new ChartDataModel(){ Category = "West", Value1 = 79 , Value2 = 58, Value3 = 40},
                  new ChartDataModel(){ Category = "NorthWest", Value1 = 88 , Value2 = 73, Value3 = 28},
#endif
            };

            // Polar Line
            CorporateData = new ObservableCollection<ChartDataModel>()
            {
#if ANDROID || IOS
                  new ChartDataModel() { Category = "Quality", Value1 = 80, Value2=62, Value3=70},
                  new ChartDataModel() { Category = "Service", Value1 = 78, Value2=68, Value3=60},
                  new ChartDataModel() { Category = "Delivery", Value1 = 75, Value2=70, Value3=65},
                  new ChartDataModel() { Category = "UX", Value1 = 72, Value2=85, Value3=63},
                  new ChartDataModel() { Category = "Innovation", Value1 = 70, Value2=69, Value3=79},
#else
                  new ChartDataModel() { Category = "Product Quality", Value1 = 80, Value2=62, Value3=70},
                  new ChartDataModel() { Category = "Customer Service", Value1 = 78, Value2=68, Value3=60},
                  new ChartDataModel() { Category = "Delivery Speed", Value1 = 75, Value2=70, Value3=65},
                  new ChartDataModel() { Category = "User Experience", Value1 = 72, Value2=85, Value3=63},
                  new ChartDataModel() { Category = "Innovation", Value1 = 70, Value2=69, Value3=79},
#endif
            };

            // Polar Column - Wind Speed
            WindSpeedData = new ObservableCollection<ChartDataModel>()
            {
                new ChartDataModel() { Category = "N", Value1 = 41.76, Value2 = 45.10 },
                new ChartDataModel() { Category = "NE", Value1 = 34.56, Value2 = 37.30 },
                new ChartDataModel() { Category = "E", Value1 = 52.56, Value2 = 57.20 },
                new ChartDataModel() { Category = "SE", Value1 = 42.41, Value2 = 46.00 },
                new ChartDataModel() { Category = "S", Value1 = 39.60, Value2 = 42.80  },
                new ChartDataModel() { Category = "SW", Value1 = 33.12, Value2 = 35.80 },
                new ChartDataModel() { Category = "W", Value1 = 47.52, Value2 = 51.70 },
                new ChartDataModel() { Category = "NW", Value1 = 44.28, Value2 = 48.10 },
            };

            // Polar Stacking Column
            EnergyConsumptionData = new ObservableCollection<EnergyConsumptionModel>()
            {
                new() { Month = "Jan", Residential = 165, Commercial = 195, Industrial = 310, Agricultural = 68 },
                new() { Month = "Feb", Residential = 158, Commercial = 188, Industrial = 305, Agricultural = 71 },
                new() { Month = "Mar", Residential = 162, Commercial = 205, Industrial = 318, Agricultural = 79 },
                new() { Month = "Apr", Residential = 176, Commercial = 225, Industrial = 335, Agricultural = 95 },
                new() { Month = "May", Residential = 201, Commercial = 248, Industrial = 362, Agricultural = 116 },
                new() { Month = "Jun", Residential = 228, Commercial = 275, Industrial = 388, Agricultural = 142 },
                new() { Month = "Jul", Residential = 242, Commercial = 291, Industrial = 401, Agricultural = 151 },
                new() { Month = "Aug", Residential = 237, Commercial = 284, Industrial = 396, Agricultural = 148 },
                new() { Month = "Sep", Residential = 219, Commercial = 263, Industrial = 381, Agricultural = 132 },
                new() { Month = "Oct", Residential = 194, Commercial = 236, Industrial = 354, Agricultural = 108 },
                new() { Month = "Nov", Residential = 178, Commercial = 214, Industrial = 332, Agricultural = 87 },
                new() { Month = "Dec", Residential = 171, Commercial = 202, Industrial = 321, Agricultural = 76 }
        };

        // Tooltip
        ExpenditureData = new ObservableCollection<ChartDataModel>()
            {
                new ChartDataModel() { Category = "Travel", Value1 = 25, Value2 = 15 },
                new ChartDataModel() { Category = "Medical", Value1 = 17, Value2 = 28 },
                new ChartDataModel() { Category = "Food", Value1 = 18, Value2 = 15 },
                new ChartDataModel() { Category = "Shopping", Value1 = 25, Value2 = 17 },
                new ChartDataModel() { Category = "Savings", Value1 = 15, Value2 = 25 },
            };

            // DataLabel
            HealthData = new ObservableCollection<ChartDataModel>()
            {
                new ChartDataModel() { Category = "Inflammation", Value1 = 100, Value2 = 53},
                new ChartDataModel() { Category = "Immunity", Value1 = 100, Value2 = 60},
                new ChartDataModel() { Category = "Gut & Digestion", Value1 = 100, Value2 = 75},
                new ChartDataModel() { Category = "Microbiome", Value1 = 100, Value2 = 82 },
                new ChartDataModel() { Category = "Stress", Value1 = 100, Value2 = 40},
                new ChartDataModel() { Category = "Sleep", Value1 = 100, Value2 = 68},
                new ChartDataModel() { Category = "Nutrition", Value1 = 100, Value2 = 72},
                new ChartDataModel() { Category = "Detoxification", Value1 = 100, Value2 = 60},
            };
        }
    }
}