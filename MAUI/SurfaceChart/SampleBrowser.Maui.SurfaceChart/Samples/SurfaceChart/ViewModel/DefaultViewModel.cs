using System.Collections.ObjectModel;

namespace SampleBrowser.Maui.SurfaceChart.SfSurfaceChart
{
    public class DefaultViewModel : BaseViewModel
    {
        private string selectedPalette = "Default";
        private ObservableCollection<Brush>? paletteBrushes;

        public List<DataModel> SurfaceData { get; }

        public List<string> SurfaceChartTypes { get; } = new()
        {
            "Wireframe Surface",
            "Surface"        
        };

        public ObservableCollection<string> PaletteNames { get; } = new ObservableCollection<string>
        {
            "Default",
            "Golden Glow",
            "Red Glow",
            "Arctic Blue",
            "Purple Sunset"
        };

        public ObservableCollection<Brush>? PaletteBrushes
        {
            get => paletteBrushes;
            private set
            {
                if (paletteBrushes != value)
                {
                    paletteBrushes = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SelectedPalette
        {
            get => selectedPalette;
            set
            {
                if (selectedPalette != value)
                {
                    selectedPalette = value;
                    OnPropertyChanged();
                    UpdatePalette();
                }
            }
        }

        public DefaultViewModel()
        {
            
            SurfaceData = new List<DataModel>();

            for (int i = 0; i <= 24; i++)
            {
                double x = -3.0 + (i * 0.25);

                for (int j = 0; j <= 24; j++)
                {
                    double z = -3.0 + (j * 0.25);

                    double height =
                        3 * Math.Pow(1 - x, 2) * Math.Exp(-(x * x) - Math.Pow(z + 1, 2))
                        - 10 * ((x / 5) - Math.Pow(x, 3) - Math.Pow(z, 5)) * Math.Exp(-(x * x) - (z * z))
                        - (1.0 / 3.0) * Math.Exp(-Math.Pow(x + 1, 2) - (z * z));

                    SurfaceData.Add(new DataModel(
                        Math.Round(x, 2),
                        Math.Round(height, 5),
                        Math.Round(z, 2)));
                }
            }

            PaletteBrushes = CreateDefaultPalette();

        }


        private void UpdatePalette()
        {
            PaletteBrushes = SelectedPalette switch
            {
                "Golden Glow" => CreateGoldenGlowPalette(),
                "Arctic Blue" => CreateArcticBluePalette(),
                "Purple Sunset" => CreatePurpleSunsetPalette(),
                "Red Glow" => CreateRedGlowPalette(),
                _ => CreateDefaultPalette()
            };
        }

        private static ObservableCollection<Brush> CreateDefaultPalette()
        {
            return new ObservableCollection<Brush>
            {
                new SolidColorBrush(Color.FromArgb("#2C3EC8")),
                new SolidColorBrush(Color.FromArgb("#1FB5D6")),
                new SolidColorBrush(Color.FromArgb("#3CC25A")),
                new SolidColorBrush(Color.FromArgb("#F2D12E")),
                new SolidColorBrush(Color.FromArgb("#E03A2F"))
            };
        }

        private static ObservableCollection<Brush> CreateGoldenGlowPalette()
        {
            return new ObservableCollection<Brush>
            {
                new SolidColorBrush(Color.FromArgb("#3B1F0A")),
                new SolidColorBrush(Color.FromArgb("#6B3A0F")),
                new SolidColorBrush(Color.FromArgb("#9A5B12")),
                new SolidColorBrush(Color.FromArgb("#C98A1B")),
                new SolidColorBrush(Color.FromArgb("#E8B130")),
                new SolidColorBrush(Color.FromArgb("#F5CC4D")),
                new SolidColorBrush(Color.FromArgb("#FADD73")),
                new SolidColorBrush(Color.FromArgb("#FCEBA3")),
                new SolidColorBrush(Color.FromArgb("#FFF6D6"))
            };
        }

        private static ObservableCollection<Brush> CreateArcticBluePalette()
        {
            return new ObservableCollection<Brush>
            {
                new SolidColorBrush(Color.FromArgb("#102A43")),
                new SolidColorBrush(Color.FromArgb("#1D4E89")),
                new SolidColorBrush(Color.FromArgb("#2563A6")),
                new SolidColorBrush(Color.FromArgb("#3182CE")),
                new SolidColorBrush(Color.FromArgb("#4A9FE8")),
                new SolidColorBrush(Color.FromArgb("#73BDF2")),
                new SolidColorBrush(Color.FromArgb("#9DD8F5")),
                new SolidColorBrush(Color.FromArgb("#C7EAFB")),
                new SolidColorBrush(Color.FromArgb("#EAF7FF"))
            };
        }

        private static ObservableCollection<Brush> CreatePurpleSunsetPalette()
        {
            return new ObservableCollection<Brush>
            {
                new SolidColorBrush(Color.FromArgb("#1B1464")),
                new SolidColorBrush(Color.FromArgb("#3F1D8F")),
                new SolidColorBrush(Color.FromArgb("#6A2C9E")),
                new SolidColorBrush(Color.FromArgb("#9C3CA3")),
                new SolidColorBrush(Color.FromArgb("#C94B8E")),
                new SolidColorBrush(Color.FromArgb("#E8606C")),
                new SolidColorBrush(Color.FromArgb("#F57F54")),
                new SolidColorBrush(Color.FromArgb("#FBA84A")),
                new SolidColorBrush(Color.FromArgb("#FFD76B"))
            };
        }

        private static ObservableCollection<Brush> CreateRedGlowPalette()
        {
            return new ObservableCollection<Brush>
            {
                new SolidColorBrush(Color.FromArgb("#FDE4DD")),
                new SolidColorBrush(Color.FromArgb("#F8BDB0")),
                new SolidColorBrush(Color.FromArgb("#F28C7D")),
                new SolidColorBrush(Color.FromArgb("#E85A4F")),
                new SolidColorBrush(Color.FromArgb("#D12A2A")),
                new SolidColorBrush(Color.FromArgb("#A8161F")),
                new SolidColorBrush(Color.FromArgb("#7D1018")),
                new SolidColorBrush(Color.FromArgb("#4F0A12")),
                new SolidColorBrush(Color.FromArgb("#2A0508"))
            };
        }
    }
}