using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Syncfusion.Maui.AIAssistView;
using ISuggestion = Syncfusion.Maui.AIAssistView.ISuggestion;
using MauiRequestEventArgs = Syncfusion.Maui.AIAssistView.RequestEventArgs;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// ViewModel for the Mermaid Diagrams and Math Equations sample in
    /// <see cref="SfAIAssistView"/>.
    /// </summary>
    public partial class MermaidAndMathViewModel : INotifyPropertyChanged
    {
        private readonly AzureAIService azureAIService;
        private ObservableCollection<IAssistItem> messages;
        private ObservableCollection<ISuggestion> starterSuggestions;
        private ObservableCollection<ISuggestion>? footerSuggestions;
        private Profile assistProfile;
        private string headerText = "Mermaid Diagrams & Math Equations";
        private bool cancelResponse;
        private IAssistItem? lastRequestItem;

        /// <summary>
        /// Initializes a new instance of the <see cref="MermaidAndMathViewModel"/> class.
        /// </summary>
        public MermaidAndMathViewModel()
        {
            this.azureAIService = new AzureAIService();
            this.assistProfile = new Profile
            {
                Name = "Math & Diagram Assistant",
                Avatar = new FontImageSource
                {
                    Glyph = "\ue7e1",
                    FontFamily = "MauiSampleFontIcon",
                    Size = 16,
                    Color = Colors.CornflowerBlue,
                },
            };

            this.messages = new ObservableCollection<IAssistItem>();
            this.starterSuggestions = MermaidAndMathRepository.CreateStarterSuggestions();

            this.AssistViewRequestCommand = new Command<object>(this.ExecuteRequestCommand);
            this.CopyCommand = new Command<object>(this.ExecuteCopyCommand);
            this.RetryCommand = new Command<object>(this.ExecuteRetryCommand);
            this.StopRespondingCommand = new Command(this.ExecuteStopResponding);
        }

        /// <summary>
        /// Occurs when a property value changes.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Gets the command that processes user requests and generates responses.
        /// </summary>
        public ICommand AssistViewRequestCommand { get; }

        /// <summary>
        /// Gets the command that copies a response to the clipboard.
        /// </summary>
        public ICommand CopyCommand { get; }

        /// <summary>
        /// Gets the command that regenerates the most recent response.
        /// </summary>
        public ICommand RetryCommand { get; }

        /// <summary>
        /// Gets the command that stops the current response generation process.
        /// </summary>
        public ICommand StopRespondingCommand { get; }

        /// <summary>
        /// Gets or sets the collection of conversation messages displayed in the assist view.
        /// </summary>
        public ObservableCollection<IAssistItem> Messages
        {
            get => this.messages;
            set
            {
                if (this.messages != value)
                {
                    this.messages = value;
                    this.RaisePropertyChanged(nameof(this.Messages));
                }
            }
        }

        /// <summary>
        /// Gets or sets the starter suggestions displayed when the sample loads.
        /// </summary>
        public ObservableCollection<ISuggestion> StarterSuggestions
        {
            get => this.starterSuggestions;
            set
            {
                if (this.starterSuggestions != value)
                {
                    this.starterSuggestions = value;
                    this.RaisePropertyChanged(nameof(this.StarterSuggestions));
                }
            }
        }

        /// <summary>
        /// Gets or sets the follow-up suggestions displayed after a response is generated.
        /// </summary>
        public ObservableCollection<ISuggestion>? FooterSuggestions
        {
            get => this.footerSuggestions;
            set
            {
                if (this.footerSuggestions != value)
                {
                    this.footerSuggestions = value;
                    this.RaisePropertyChanged(nameof(this.FooterSuggestions));
                }
            }
        }

        /// <summary>
        /// Gets or sets the profile information used for AI-generated responses.
        /// </summary>
        public Profile AssistProfile
        {
            get => this.assistProfile;
            set
            {
                if (this.assistProfile != value)
                {
                    this.assistProfile = value;
                    this.RaisePropertyChanged(nameof(this.AssistProfile));
                }
            }
        }

        /// <summary>
        /// Gets or sets the header text displayed in the assist view.
        /// </summary>
        public string HeaderText
        {
            get => this.headerText;
            set
            {
                if (this.headerText != value)
                {
                    this.headerText = value;
                    this.RaisePropertyChanged(nameof(this.HeaderText));
                }
            }
        }

        /// <summary>
        /// Creates a regular expression used to remove HTML tags and non-breaking
        /// space entities from copied content.
        /// </summary>
        /// <returns>
        /// A compiled regular expression for stripping HTML markup.
        /// </returns>
        [GeneratedRegex("<.*?>|&nbsp;")]
        private static partial Regex StripHtmlRegex();

        /// <summary>
        /// Processes a user request and initiates response generation.
        /// </summary>
        /// <param name="parameter">
        /// The request event arguments containing the user input.
        /// </param>
        private async void ExecuteRequestCommand(object? parameter)
        {
            if (parameter is not MauiRequestEventArgs args || args.RequestItem == null)
            {
                return;
            }

            this.FooterSuggestions = null;
            this.lastRequestItem = args.RequestItem;
            await this.GenerateResponseAsync(args.RequestItem).ConfigureAwait(true);
        }

        /// <summary>
        /// Regenerates a response for the most recent request.
        /// </summary>
        /// <param name="parameter">
        /// The assist item associated with the retry operation.
        /// </param>
        private async void ExecuteRetryCommand(object? parameter)
        {
            if (parameter is AssistItem assistItem && assistItem.RequestItem is IAssistItem sourceRequest)
            {
                this.lastRequestItem = sourceRequest;
            }

            if (this.lastRequestItem != null)
            {
                this.FooterSuggestions = null;
                await this.GenerateResponseAsync(this.lastRequestItem).ConfigureAwait(true);
            }
        }

        /// <summary>
        /// Copies the specified assist item content to the clipboard.
        /// </summary>
        /// <param name="parameter">
        /// The assist item whose content will be copied.
        /// </param>
        private void ExecuteCopyCommand(object? parameter)
        {
            if (parameter is not IAssistItem item || string.IsNullOrEmpty(item.Text))
            {
                return;
            }

            string plainText = StripHtmlRegex().Replace(item.Text, string.Empty);
            _ = Clipboard.SetTextAsync(plainText);
        }

        /// <summary>
        /// Stops the current response generation operation and adds a cancellation message.
        /// </summary>
        private void ExecuteStopResponding()
        {
            this.cancelResponse = true;
            var cancelledItem = new AssistItem
            {
                Text = "Response generation stopped.",
                ShowAssistItemFooter = false,
                Profile = this.AssistProfile,
            };
            this.Messages.Add(cancelledItem);
        }

        /// <summary>
        /// Generates a Mermaid diagram or mathematical response for the specified request.
        /// </summary>
        /// <param name="request">
        /// The user request item.
        /// </param>
        /// <returns>
        /// A task representing the asynchronous response generation operation.
        /// </returns>
        private async Task GenerateResponseAsync(IAssistItem request)
        {
            this.cancelResponse = false;

            var response = await MermaidAndMathRepository.BuildResponseAsync(this.azureAIService, request.Text ?? string.Empty).ConfigureAwait(true);

            if (!this.cancelResponse)
            {
                var responseItem = new AssistItem
                {
                    Text = response.Text,
                    RequestItem = request,
                    Profile = this.AssistProfile,
                    IsStreamingEnabled = !response.ContainsMermaid,
                };

                this.Messages.Add(responseItem);

                this.FooterSuggestions = MermaidAndMathRepository.GetFollowUpSuggestions(request.Text);
            }

            this.cancelResponse = false;
        }


        /// <summary>
        /// Raises the <see cref="PropertyChanged"/> event for the specified property.
        /// </summary>
        /// <param name="propertyName">
        /// The name of the property that changed.
        /// </param>
        private void RaisePropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
