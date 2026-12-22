namespace SampleBrowser.Maui.Ribbon.SfRibbon
{
    using System.Collections.ObjectModel;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;
    using System.Windows.Input;

    /// <summary>
    /// Represents the view model of the getting started sample of the ribbon.
    /// </summary>
    internal class GettingStartedViewModel : INotifyPropertyChanged
    {
        #region Fields

        /// <summary>
        /// The text displayed in the command log before any command is executed.
        /// </summary>
        private const string EmptyLogText = "Activate a ribbon command to see it here.";

        /// <summary>
        /// Holds the text displayed in the command log.
        /// </summary>
        private string commandLogText = EmptyLogText;

        /// <summary>
        /// Holds the current highlight color.
        /// </summary>
        private Color? selectedHighlight;

        /// <summary>
        /// Indicates whether the highlight color drop-down is open.
        /// </summary>
        private bool isHighlightOpen;

        /// <summary>
        /// Holds the current font color.
        /// </summary>
        private Color? selectedFontColor;

        /// <summary>
        /// Indicates whether the font color drop-down is open.
        /// </summary>
        private bool isFontColorOpen;

        /// <summary>
        /// Indicates whether the theme colors section is expanded.
        /// </summary>
        private bool isThemeColorsExpanded = true;

        /// <summary>
        /// Indicates whether the standard colors section is expanded.
        /// </summary>
        private bool isStandardColorsExpanded = true;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="GettingStartedViewModel"/> class.
        /// </summary>
        public GettingStartedViewModel()
        {
            this.CommandLog = new ObservableCollection<string>();
            this.ButtonCommand = new Command<string>(parameter =>
            {
                this.AddLog(parameter ?? string.Empty);
            });

            // Highlight
            this.SelectHighlightCommand = new Command<ColorSwatch>(swatch =>
            {
                if (swatch == null)
                {
                    return;
                }

                foreach (ColorSwatch item in this.HighlightColors)
                {
                    item.IsSelected = item == swatch;
                }

                this.SelectedHighlight = swatch.Color;
                this.IsHighlightOpen = false;
                this.AddLog($"Highlight: {swatch.Name}");
            });

            this.ClearHighlightCommand = new Command(() =>
            {
                foreach (ColorSwatch item in this.HighlightColors)
                {
                    item.IsSelected = false;
                }

                this.SelectedHighlight = null;
                this.IsHighlightOpen = false;
                this.AddLog("Highlight: None");
            });

            // Font color
            this.SelectFontColorCommand = new Command<ColorSwatch>(swatch =>
            {
                if (swatch == null)
                {
                    return;
                }

                foreach (ColorSwatch item in this.ThemeColors)
                {
                    item.IsSelected = item == swatch;
                }

                foreach (ColorSwatch item in this.StandardColors)
                {
                    item.IsSelected = item == swatch;
                }

                this.SelectedFontColor = swatch.Color;
                this.IsFontColorOpen = false;
                this.AddLog($"Font color: {swatch.Name}");
            });

            this.ToggleThemeColorsCommand = new Command(() => this.IsThemeColorsExpanded = !this.IsThemeColorsExpanded);
            this.ToggleStandardColorsCommand = new Command(() => this.IsStandardColorsExpanded = !this.IsStandardColorsExpanded);

            this.CreateHighlightColors();
            this.CreateFontColors();
        }

        #endregion

        #region Events

        /// <summary>
        /// Occurs when a property value changes.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        #endregion

        #region Command log

        /// <summary>
        /// Gets the collection of executed ribbon commands.
        /// </summary>
        public ObservableCollection<string> CommandLog { get; }

        /// <summary>
        /// Gets or sets the text displayed in the command log.
        /// </summary>
        public string CommandLogText
        {
            get => this.commandLogText;
            set
            {
                if (this.commandLogText != value)
                {
                    this.commandLogText = value;
                    this.OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Gets the command executed by the ribbon buttons.
        /// </summary>
        /// <remarks>
        /// The command parameter is added to the command log.
        /// </remarks>
        public Command<string> ButtonCommand { get; }

        #endregion

        #region Highlight

        /// <summary>
        /// Gets the collection of colors displayed in the highlight color drop-down.
        /// </summary>
        public ObservableCollection<ColorSwatch> HighlightColors { get; } = new ObservableCollection<ColorSwatch>();

        /// <summary>
        /// Gets the command that applies a highlight color.
        /// </summary>
        public ICommand SelectHighlightCommand { get; }

        /// <summary>
        /// Gets the command that removes the highlight color.
        /// </summary>
        public ICommand ClearHighlightCommand { get; }

        /// <summary>
        /// Gets or sets the current highlight color.
        /// </summary>
        public Color? SelectedHighlight
        {
            get => this.selectedHighlight;
            set
            {
                if (this.selectedHighlight != value)
                {
                    this.selectedHighlight = value;
                    this.OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the highlight color drop-down is open.
        /// </summary>
        public bool IsHighlightOpen
        {
            get => this.isHighlightOpen;
            set
            {
                if (this.isHighlightOpen != value)
                {
                    this.isHighlightOpen = value;
                    this.OnPropertyChanged();
                }
            }
        }

        #endregion

        #region Font color

        /// <summary>
        /// Gets the collection of theme colors displayed in the font color drop-down.
        /// </summary>
        public ObservableCollection<ColorSwatch> ThemeColors { get; } = new ObservableCollection<ColorSwatch>();

        /// <summary>
        /// Gets the collection of standard colors displayed in the font color drop-down.
        /// </summary>
        public ObservableCollection<ColorSwatch> StandardColors { get; } = new ObservableCollection<ColorSwatch>();

        /// <summary>
        /// Gets the command that applies a font color.
        /// </summary>
        public ICommand SelectFontColorCommand { get; }

        /// <summary>
        /// Gets the command that expands or collapses the theme colors section.
        /// </summary>
        public ICommand ToggleThemeColorsCommand { get; }

        /// <summary>
        /// Gets the command that expands or collapses the standard colors section.
        /// </summary>
        public ICommand ToggleStandardColorsCommand { get; }

        /// <summary>
        /// Gets or sets the current font color.
        /// </summary>
        public Color? SelectedFontColor
        {
            get => this.selectedFontColor;
            set
            {
                if (this.selectedFontColor != value)
                {
                    this.selectedFontColor = value;
                    this.OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the font color drop-down is open.
        /// </summary>
        public bool IsFontColorOpen
        {
            get => this.isFontColorOpen;
            set
            {
                if (this.isFontColorOpen != value)
                {
                    this.isFontColorOpen = value;
                    this.OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the theme colors section is expanded.
        /// </summary>
        public bool IsThemeColorsExpanded
        {
            get => this.isThemeColorsExpanded;
            set
            {
                if (this.isThemeColorsExpanded != value)
                {
                    this.isThemeColorsExpanded = value;
                    this.OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the standard colors section is expanded.
        /// </summary>
        public bool IsStandardColorsExpanded
        {
            get => this.isStandardColorsExpanded;
            set
            {
                if (this.isStandardColorsExpanded != value)
                {
                    this.isStandardColorsExpanded = value;
                    this.OnPropertyChanged();
                }
            }
        }

        #endregion

        #region Protected methods

        /// <summary>
        /// Raises the <see cref="PropertyChanged"/> event for the specified property.
        /// </summary>
        /// <param name="propertyName">The name of the property that changed. It is supplied automatically by the caller.</param>
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion

        #region Private methods

        /// <summary>
        /// Adds the specified entry to the command log, and updates the command log text.
        /// </summary>
        /// <param name="entry">The entry to add.</param>
        internal void AddLog(string entry)
        {
            this.CommandLog.Add(entry);
            this.CommandLogText = string.Join(Environment.NewLine, this.CommandLog);
        }

        /// <summary>
        /// Creates the colors of the highlight color drop-down, and selects the first color.
        /// </summary>
        private void CreateHighlightColors()
        {
            (string Name, string Hex)[] palette =
            {
                ("Red", "#F21B1B"), ("Orange", "#FF9800"), ("Yellow", "#FFE500"), ("Green", "#1ED42E"),
                ("Turquoise", "#00E1F0"), ("Blue", "#1F2BFF"), ("Violet", "#B52BFF"), ("Magenta", "#E91ED8"),
            };

            foreach ((string name, string hex) in palette)
            {
                this.HighlightColors.Add(new ColorSwatch
                {
                    Name = name,
                    Color = Color.FromArgb(hex),
                    SelectCommand = this.SelectHighlightCommand,
                });
            }

            this.HighlightColors[0].IsSelected = true;
            this.selectedHighlight = this.HighlightColors[0].Color;
        }

        /// <summary>
        /// Creates the theme and standard colors of the font color drop-down, and selects the first theme color.
        /// </summary>
        private void CreateFontColors()
        {
            // Row 1: base, Row 2: lighter 70%, Row 3: lighter 40%, Row 4: darker 30%
            (string Name, string Hex)[] theme =
            {
                ("Black", "#1D1B20"), ("Purple", "#6750A4"), ("Rose", "#7D5260"), ("Red", "#B3261E"), ("Orange", "#E65100"), ("Gold", "#F9A825"), ("Green", "#2E7D32"), ("Blue", "#1565C0"),
                ("Black, Lighter 70%", "#BBBBBC"), ("Purple, Lighter 70%", "#D1CAE4"), ("Rose, Lighter 70%", "#D8CBCF"), ("Red, Lighter 70%", "#E8BEBC"), ("Orange, Lighter 70%", "#F8CBB2"), ("Gold, Lighter 70%", "#FDE5BE"), ("Green, Lighter 70%", "#C0D8C2"), ("Blue, Lighter 70%", "#B9D1EC"),
                ("Black, Lighter 40%", "#777679"), ("Purple, Lighter 40%", "#A496C8"), ("Rose, Lighter 40%", "#B197A0"), ("Red, Lighter 40%", "#D17D78"), ("Orange, Lighter 40%", "#F09766"), ("Gold, Lighter 40%", "#FBCB7C"), ("Green, Lighter 40%", "#82B184"), ("Blue, Lighter 40%", "#73A3D9"),
                ("Black, Darker 30%", "#141316"), ("Purple, Darker 30%", "#483873"), ("Rose, Darker 30%", "#583943"), ("Red, Darker 30%", "#7D1B15"), ("Orange, Darker 30%", "#A13900"), ("Gold, Darker 30%", "#AE761A"), ("Green, Darker 30%", "#205823"), ("Blue, Darker 30%", "#0F4786"),
            };

            foreach ((string name, string hex) in theme)
            {
                this.ThemeColors.Add(new ColorSwatch
                {
                    Name = name,
                    Color = Color.FromArgb(hex),
                    SelectCommand = this.SelectFontColorCommand,
                });
            }

            (string Name, string Hex)[] standard =
            {
                ("Dark red", "#C00000"), ("Red", "#FF0000"), ("Orange", "#FFC000"), ("Yellow", "#FFFF00"),
                ("Green", "#00B050"), ("Light blue", "#00B0F0"), ("Blue", "#0070C0"), ("Purple", "#7030A0"),
            };

            foreach ((string name, string hex) in standard)
            {
                this.StandardColors.Add(new ColorSwatch
                {
                    Name = name,
                    Color = Color.FromArgb(hex),
                    SelectCommand = this.SelectFontColorCommand,
                });
            }

            this.ThemeColors[0].IsSelected = true;
            this.selectedFontColor = this.ThemeColors[0].Color;
        }

        #endregion
    }
}
