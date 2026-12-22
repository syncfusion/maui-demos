using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Syncfusion.Maui.AIAssistView;
using Syncfusion.Maui.Inputs;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Builds the view of a generative UI block from its declarative description and
    /// reports the values the block submits through <see cref="Syncfusion.Maui.AIAssistView.SfAIAssistView.InvokeUiActionAsync"/>.
    /// </summary>
    /// <remarks>
    /// The catalog is the host side of the contract. The control validates the description
    /// and asks for a view, and this class decides what each component type looks like.
    /// A block can only contain the types in <see cref="SupportedTypes"/>, which the sample
    /// passes to <see cref="GenerativeUiOptions.AllowedTypes"/>.
    /// </remarks>
    internal sealed class GenerativeUiCatalog
    {
        #region Constants

        /// <summary>
        /// The component type that lays out its children in a column.
        /// </summary>
        internal const string ColumnType = "Column";

        /// <summary>
        /// The component type that renders a section title.
        /// </summary>
        internal const string HeadingType = "Heading";

        /// <summary>
        /// The component type that renders a paragraph.
        /// </summary>
        internal const string TextType = "Text";

        /// <summary>
        /// The component type that renders a single line text input.
        /// </summary>
        internal const string FieldType = "Field";

        /// <summary>
        /// The component type that renders a drop-down choice.
        /// </summary>
        internal const string ChoiceType = "Choice";

        /// <summary>
        /// The component type that renders a star rating.
        /// </summary>
        internal const string RatingType = "Rating";

        /// <summary>
        /// The component type that renders a labelled value.
        /// </summary>
        internal const string StatType = "Stat";

        /// <summary>
        /// The component type that renders an action button.
        /// </summary>
        internal const string ButtonType = "Button";

        /// <summary>
        /// The component type that renders a horizontal separator.
        /// </summary>
        internal const string DividerType = "Divider";

        #endregion

        #region Fields

        /// <summary>
        /// The hosting view, used to dispatch a block action.
        /// </summary>
        private readonly Syncfusion.Maui.AIAssistView.SfAIAssistView assistView;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="GenerativeUiCatalog"/> class.
        /// </summary>
        /// <param name="assistView">The view that hosts the blocks.</param>
        internal GenerativeUiCatalog(Syncfusion.Maui.AIAssistView.SfAIAssistView assistView)
        {
            this.assistView = assistView;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the component types this catalog can render.
        /// </summary>
        internal static ISet<string> SupportedTypes { get; } = new HashSet<string>(StringComparer.Ordinal)
        {
            ColumnType,
            HeadingType,
            TextType,
            FieldType,
            ChoiceType,
            RatingType,
            StatType,
            ButtonType,
            DividerType,
        };

        #endregion

        #region Internal Methods

        /// <summary>
        /// Creates the view of <paramref name="item"/> and connects its inputs to the item's actions.
        /// </summary>
        /// <param name="item">The block to render.</param>
        /// <returns>The view placed in the block.</returns>
        internal View Build(AssistGenerativeUiItem item)
        {
            var host = new VerticalStackLayout { Spacing = 8 };
            var description = item.Description;
            if (description == null)
            {
                return host;
            }

            var readers = new Dictionary<string, Func<object?>>(StringComparer.OrdinalIgnoreCase);
            var root = FindComponent(description, description.RootId);
            if (root != null)
            {
                this.AddChildren(root, description, host, readers, item);
            }

            return host;
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Finds the instance with the given id.
        /// </summary>
        /// <param name="description">The block.</param>
        /// <param name="id">The instance id.</param>
        /// <returns>The instance, or <c>null</c> when it is not part of the block.</returns>
        private static GenerativeUiComponent? FindComponent(GenerativeUiBlockDescription description, string id)
        {
            foreach (var component in description.Components)
            {
                if (string.Equals(component.Id, id, StringComparison.Ordinal))
                {
                    return component;
                }
            }

            return null;
        }

        /// <summary>
        /// Adds the children of <paramref name="parent"/> to <paramref name="layout"/>.
        /// </summary>
        /// <param name="parent">The instance that owns the children.</param>
        /// <param name="description">The block being rendered.</param>
        /// <param name="layout">The layout that receives the child views.</param>
        /// <param name="readers">The value readers of the block, keyed by data model path.</param>
        /// <param name="item">The block being rendered.</param>
        private void AddChildren(GenerativeUiComponent parent, GenerativeUiBlockDescription description, VerticalStackLayout layout, IDictionary<string, Func<object?>> readers, AssistGenerativeUiItem item)
        {
            foreach (var childId in parent.Children)
            {
                var child = FindComponent(description, childId);
                if (child != null)
                {
                    layout.Children.Add(this.CreateComponent(child, description, readers, item));
                }
            }
        }

        /// <summary>
        /// Creates the view of one instance.
        /// </summary>
        /// <param name="component">The instance to render.</param>
        /// <param name="description">The block being rendered.</param>
        /// <param name="readers">The value readers of the block, keyed by data model path.</param>
        /// <param name="item">The block being rendered.</param>
        /// <returns>The view of the instance.</returns>
        private View CreateComponent(GenerativeUiComponent component, GenerativeUiBlockDescription description, IDictionary<string, Func<object?>> readers, AssistGenerativeUiItem item)
        {
            switch (component.Type)
            {
                case HeadingType:
                    return new Label
                    {
                        Text = component.Text,
                        FontAttributes = FontAttributes.Bold,
                        FontSize = 16,
                    };

                case TextType:
                    return new Label
                    {
                        Text = component.Text,
                        LineBreakMode = LineBreakMode.WordWrap,
                    };

                case DividerType:
                    return new BoxView
                    {
                        HeightRequest = 1,
                        Color = Colors.LightGray,
                        HorizontalOptions = LayoutOptions.Fill,
                    };

                case FieldType:
                    return this.CreateField(component, readers);

                case ChoiceType:
                    return this.CreateChoice(component, readers);

                case RatingType:
                    return this.CreateRating(component, readers);

                case StatType:
                    return CreateStat(component);

                case ButtonType:
                    return this.CreateActionButton(component, readers, item);

                default:
                    var column = new VerticalStackLayout { Spacing = 8 };
                    this.AddChildren(component, description, column, readers, item);
                    return column;
            }
        }

        /// <summary>
        /// Creates a labelled single line text input.
        /// </summary>
        /// <param name="component">The instance to render.</param>
        /// <param name="readers">The value readers of the block.</param>
        /// <returns>The view of the instance.</returns>
        private View CreateField(GenerativeUiComponent component, IDictionary<string, Func<object?>> readers)
        {
            var entry = new Entry { Placeholder = GetString(component, "placeholder") };
            RegisterReader(component, readers, () => entry.Text);
            return Wrap(GetString(component, "label"), entry);
        }

        /// <summary>
        /// Creates a labelled drop-down choice.
        /// </summary>
        /// <param name="component">The instance to render.</param>
        /// <param name="readers">The value readers of the block.</param>
        /// <returns>The view of the instance.</returns>
        private View CreateChoice(GenerativeUiComponent component, IDictionary<string, Func<object?>> readers)
        {
            var comboBox = new SfComboBox { IsEditable = false };
            if (component.Properties.TryGetValue("items", out var items) && items is IEnumerable<string> options)
            {
                comboBox.ItemsSource = options.ToList();
                comboBox.SelectedIndex = 0;
            }

            RegisterReader(component, readers, () => comboBox.SelectedItem ?? comboBox.Text);
            return Wrap(GetString(component, "label"), comboBox);
        }

        /// <summary>
        /// Creates a labelled star rating.
        /// </summary>
        /// <param name="component">The instance to render.</param>
        /// <param name="readers">The value readers of the block.</param>
        /// <returns>The view of the instance.</returns>
        private View CreateRating(GenerativeUiComponent component, IDictionary<string, Func<object?>> readers)
        {
            var rating = new SfRating
            {
                ItemCount = GetInt(component, "count", 5),
                Value = GetInt(component, "value", 3),
            };

            RegisterReader(component, readers, () => rating.Value);
            return Wrap(GetString(component, "label"), rating);
        }

        /// <summary>
        /// Creates a labelled value.
        /// </summary>
        /// <param name="component">The instance to render.</param>
        /// <returns>The view of the instance.</returns>
        private static View CreateStat(GenerativeUiComponent component)
        {
            var grid = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Auto),
                },
            };

            var label = new Label { Text = GetString(component, "label"), LineBreakMode = LineBreakMode.WordWrap };
            var value = new Label { Text = GetString(component, "value"), FontAttributes = FontAttributes.Bold };
            Grid.SetColumn(value, 1);
            grid.Children.Add(label);
            grid.Children.Add(value);
            return grid;
        }

        /// <summary>
        /// Creates the button that submits the block.
        /// </summary>
        /// <param name="component">The instance to render.</param>
        /// <param name="readers">The value readers of the block.</param>
        /// <param name="item">The block being rendered.</param>
        /// <returns>The view of the instance.</returns>
        private View CreateActionButton(GenerativeUiComponent component, IDictionary<string, Func<object?>> readers, AssistGenerativeUiItem item)
        {
            var button = new Button
            {
                Text = GetString(component, "text") ?? "Submit",
                HorizontalOptions = LayoutOptions.Start,
            };

            button.Clicked += async (sender, args) => await this.SubmitAsync(item, GetString(component, "action") ?? "submit", component.Id, readers).ConfigureAwait(true);
            return button;
        }

        /// <summary>
        /// Records how the current value of an input is read when the block is submitted.
        /// </summary>
        /// <param name="component">The instance to read.</param>
        /// <param name="readers">The value readers of the block.</param>
        /// <param name="reader">Reads the current value of the input.</param>
        private static void RegisterReader(GenerativeUiComponent component, IDictionary<string, Func<object?>> readers, Func<object?> reader)
        {
            var path = GetString(component, "path");
            if (!string.IsNullOrWhiteSpace(path))
            {
                readers[path!] = reader;
            }
        }

        /// <summary>
        /// Dispatches the action of a block with the values its inputs currently hold.
        /// </summary>
        /// <param name="item">The block that raised the action.</param>
        /// <param name="actionName">The action the block declared.</param>
        /// <param name="sourceComponentId">The id of the button instance.</param>
        /// <param name="readers">The value readers of the block.</param>
        /// <returns>A task that completes when the action was dispatched.</returns>
        private async Task SubmitAsync(AssistGenerativeUiItem item, string actionName, string sourceComponentId, IDictionary<string, Func<object?>> readers)
        {
            var context = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            foreach (var reader in readers)
            {
                context[reader.Key] = reader.Value();
            }

            await this.assistView.InvokeUiActionAsync(item, actionName, sourceComponentId, context, true).ConfigureAwait(true);
        }

        /// <summary>
        /// Stacks an optional caption above an input.
        /// </summary>
        /// <param name="label">The caption, or <c>null</c> for none.</param>
        /// <param name="input">The input control.</param>
        /// <returns>The view of the instance.</returns>
        private static View Wrap(string? label, View input)
        {
            if (string.IsNullOrWhiteSpace(label))
            {
                return input;
            }

            var stack = new VerticalStackLayout { Spacing = 2 };
            stack.Children.Add(new Label { Text = label, FontSize = 13 });
            stack.Children.Add(input);
            return stack;
        }

        /// <summary>
        /// Reads a string property of an instance.
        /// </summary>
        /// <param name="component">The instance.</param>
        /// <param name="name">The property name.</param>
        /// <returns>The value as text, or <c>null</c> when it is absent.</returns>
        private static string? GetString(GenerativeUiComponent component, string name)
        {
            return component.Properties.TryGetValue(name, out var value) ? value?.ToString() : null;
        }

        /// <summary>
        /// Reads an integer property of an instance.
        /// </summary>
        /// <param name="component">The instance.</param>
        /// <param name="name">The property name.</param>
        /// <param name="fallback">The value used when the property is absent or not a number.</param>
        /// <returns>The value, or <paramref name="fallback"/>.</returns>
        private static int GetInt(GenerativeUiComponent component, string name, int fallback)
        {
            if (component.Properties.TryGetValue(name, out var value) && int.TryParse(value?.ToString(), out int parsed))
            {
                return parsed;
            }

            return fallback;
        }

        #endregion
    }
}
