using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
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
    /// Manages commands, topics, suggestions, and AI-generated responses for the assist view.
    /// </summary>
    public partial class TopicCommandMentionViewModel : INotifyPropertyChanged
    {
        /// <summary>
        /// Provides Azure AI response generation services.
        /// </summary>
        private readonly AzureAIService azureAIService;

        /// <summary>
        /// Stores all conversation messages displayed in the assist view.
        /// </summary>
        private ObservableCollection<IAssistItem> messages;

        /// <summary>
        /// Stores the available topic mentions.
        /// </summary>
        private ObservableCollection<TopicItem> topics;

        /// <summary>
        /// Stores the supported slash commands.
        /// </summary>
        private ObservableCollection<PromptCommand> promptCommands;

        /// <summary>
        /// Stores the starter suggestions shown before user interaction.
        /// </summary>
        private ObservableCollection<ISuggestion> starterSuggestions;

        /// <summary>
        /// Stores contextual follow-up suggestions displayed after a response.
        /// </summary>
        private ObservableCollection<ISuggestion>? footerSuggestions;

        /// <summary>
        /// Represents the AI assistant profile used for responses.
        /// </summary>
        private Profile assistProfile;

        /// <summary>
        /// Specifies the header text displayed above the input area.
        /// </summary>
        private string headerText = "Type / for commands or # for topics";

        /// <summary>
        /// Indicates whether the current response generation has been cancelled.
        /// </summary>
        private bool cancelResponse;

        /// <summary>
        /// Stores the most recent user request used for retry operations.
        /// </summary>
        private IAssistItem? lastRequestItem;

        /// <summary>
        /// Initializes a new instance of the <see cref="TopicCommandMentionViewModel"/> class.
        /// </summary>
        public TopicCommandMentionViewModel()
        {
            this.azureAIService = new AzureAIService();
            this.messages = new ObservableCollection<IAssistItem>();
            this.topics = TopicCommandMentionRepository.CreateTopics();
            this.promptCommands = TopicCommandMentionRepository.CreatePromptCommands();
            this.starterSuggestions = TopicCommandMentionRepository.CreateStarterSuggestions();
            this.assistProfile = new Profile
            {
                Name = "Workspace Assistant",
                Avatar = new FontImageSource
                {
                    Glyph = "\ue7e1",
                    FontFamily = "MauiSampleFontIcon",
                    Size = 16,
                    Color = Colors.CornflowerBlue,
                },
            };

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
        /// Gets or sets the currently active slash command resolved from the user input.
        /// </summary>
        /// <remarks>
        /// This command is used when generating responses and follow-up suggestions.
        /// </remarks>
        public PromptCommand? ActiveCommand { get; set; }

        /// <summary>
        /// Gets the command that processes user requests and generates AI responses.
        /// </summary>
        public ICommand AssistViewRequestCommand { get; }

        /// <summary>
        /// Gets the command that copies the selected response content to the clipboard.
        /// </summary>
        public ICommand CopyCommand { get; }

        /// <summary>
        /// Gets the command that regenerates the most recent AI response.
        /// </summary>
        public ICommand RetryCommand { get; }

        /// <summary>
        /// Gets the command that stops the current response generation operation.
        /// </summary>
        public ICommand StopRespondingCommand { get; }

        /// <summary>
        /// Gets or sets the collection of messages displayed in the assist conversation.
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
        /// Gets or sets the collection of available topics that can be referenced using mentions.
        /// </summary>
        public ObservableCollection<TopicItem> Topics
        {
            get => this.topics;
            set
            {
                if (this.topics != value)
                {
                    this.topics = value;
                    this.RaisePropertyChanged(nameof(this.Topics));
                }
            }
        }

        /// <summary>
        /// Gets or sets the collection of supported slash commands available in the assist view.
        /// </summary>
        public ObservableCollection<PromptCommand> PromptCommands
        {
            get => this.promptCommands;
            set
            {
                if (this.promptCommands != value)
                {
                    this.promptCommands = value;
                    this.RaisePropertyChanged(nameof(this.PromptCommands));
                }
            }
        }

        /// <summary>
        /// Gets or sets the starter suggestions displayed when the conversation begins.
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
        /// Gets or sets the contextual follow-up suggestions displayed after a response is generated.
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
        /// Gets or sets the header text displayed in the assist input area.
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
        /// Gets the regular expression used to strip HTML tags and non-breaking space entities.
        /// </summary>
        /// <returns>A regular expression that matches HTML tags and <c>&amp;nbsp;</c> entities.</returns>
        [GeneratedRegex("<.*?>|&nbsp;")]
        private static partial Regex StripHtmlRegex();

        /// <summary>
        /// Processes a user request and initiates response generation.
        /// </summary>
        /// <param name="parameter">
        /// The request event arguments containing the user message.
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
        /// Regenerates a response for the most recent user request.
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
        /// Copies the specified assist item content to the system clipboard.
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

            string plainText = StripHtmlRegex().Replace(item.Text.Replace("<br>", Environment.NewLine), string.Empty);
            _ = Clipboard.SetTextAsync(plainText);
        }

        /// <summary>
        /// Stops the current response generation process and adds a cancellation message.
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
        /// Generates an AI response based on the specified request item,
        /// resolved command, and detected topic mentions.
        /// </summary>
        /// <param name="request">
        /// The user request for which a response should be generated.
        /// </param>
        /// <returns>
        /// A task representing the asynchronous response generation operation.
        /// </returns>
        private async Task GenerateResponseAsync(IAssistItem request)
        {
            this.cancelResponse = false;

            var (resolvedCommand, matchedTopics) = TopicCommandMentionRepository.ResolveMentions(request.Text, this.ActiveCommand, this.Topics, this.PromptCommands);

            string trimmedText = (request.Text ?? string.Empty).TrimStart();
            bool isUnknownCommand = trimmedText.StartsWith("/", StringComparison.Ordinal) && !this.PromptCommands.Any(c =>
                string.Equals(trimmedText.Split(' ')[0], "/" + c.Name, StringComparison.OrdinalIgnoreCase));

            if (isUnknownCommand || (resolvedCommand == null && matchedTopics.Count == 0))
            {
                await Task.Delay(700).ConfigureAwait(true);
                if (this.cancelResponse)
                {
                    this.cancelResponse = false;
                    return;
                }

                this.Messages.Add(new AssistItem
                {
                    Text = isUnknownCommand
                        ? "Sorry, I don't recognize that command. Type / to see the available commands."
                        : "Sorry, I couldn't understand that request. Use / to pick a command and # to mention a topic.",
                    RequestItem = request,
                    Profile = this.AssistProfile,
                    ShowAssistItemFooter = false,
                });
                this.FooterSuggestions = null;
                return;
            }

            string responseText = await TopicCommandMentionRepository.BuildResponseAsync(this.azureAIService, request.Text ?? string.Empty, resolvedCommand, matchedTopics).ConfigureAwait(true);

            if (!this.cancelResponse)
            {
                var responseItem = new AssistItem
                {
                    Text = responseText,
                    RequestItem = request,
                    Profile = this.AssistProfile,
                    IsStreamingEnabled = true,
                };

                this.Messages.Add(responseItem);
                this.FooterSuggestions = TopicCommandMentionRepository.GetFollowUpSuggestions(resolvedCommand, matchedTopics);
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