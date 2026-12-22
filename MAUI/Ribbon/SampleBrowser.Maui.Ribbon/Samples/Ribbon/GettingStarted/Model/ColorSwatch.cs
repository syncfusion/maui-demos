namespace SampleBrowser.Maui.Ribbon.SfRibbon
{
    using System.ComponentModel;
    using System.Runtime.CompilerServices;
    using System.Windows.Input;

    /// <summary>
    /// Represents a color in the drop-down of the highlight color or font color button.
    /// </summary>
    internal class ColorSwatch : INotifyPropertyChanged
    {
        #region Fields

        /// <summary>
        /// Indicates whether the swatch is the current color.
        /// </summary>
        private bool isSelected;

        #endregion

        #region Events

        /// <summary>
        /// Occurs when a property value changes.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the name of the color.
        /// </summary>
        /// <remarks>
        /// The name is also used as the accessible name of the swatch for screen readers.
        /// </remarks>
        public string Name { get; init; } = string.Empty;

        /// <summary>
        /// Gets the color of the swatch.
        /// </summary>
        public Color Color { get; init; } = Colors.Transparent;

        /// <summary>
        /// Gets the command executed when the swatch is tapped.
        /// </summary>
        public ICommand? SelectCommand { get; init; }

        /// <summary>
        /// Gets or sets a value indicating whether the swatch is the current color.
        /// </summary>
        public bool IsSelected
        {
            get => this.isSelected;
            set
            {
                if (this.isSelected != value)
                {
                    this.isSelected = value;
                    this.OnPropertyChanged();
                }
            }
        }

        #endregion

        #region Private methods

        /// <summary>
        /// Raises the <see cref="PropertyChanged"/> event for the specified property.
        /// </summary>
        /// <param name="propertyName">The name of the property that changed.</param>
        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}
