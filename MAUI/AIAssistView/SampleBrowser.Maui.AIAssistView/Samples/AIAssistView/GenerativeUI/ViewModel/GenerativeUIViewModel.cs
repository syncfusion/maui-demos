using System;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Input;
using Syncfusion.Maui.AIAssistView;

#nullable disable
namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// ViewModel of the Generative UI sample. It owns the conversation, answers a request with
    /// either a generative UI block or plain text, and handles the actions the blocks raise.
    /// </summary>
    public class GenerativeUIViewModel
    {
        #region Fields

        /// <summary>
        /// The service that answers a request when the request does not ask for a block.
        /// </summary>
        private readonly AzureAIService azureAIService;

        /// <summary>
        /// Builds the view of every block shown by this sample. It is created when the view attaches.
        /// </summary>
        private GenerativeUiCatalog catalog;

        /// <summary>
        /// The item the current response belongs to.
        /// </summary>
        private IAssistItem requestItem;

        /// <summary>
        /// The view that hosts the blocks, set by the sample page.
        /// </summary>
        private Syncfusion.Maui.AIAssistView.SfAIAssistView assistView;

        /// <summary>
        /// A value indicating whether the current response must be discarded.
        /// </summary>
        private bool cancelResponse;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="GenerativeUIViewModel"/> class.
        /// </summary>
        public GenerativeUIViewModel()
        {
            this.azureAIService = new AzureAIService();
            this.Messages = new ObservableCollection<IAssistItem>();
            this.Suggestions = new ObservableCollection<ISuggestion>();

            foreach (var prompt in GenerativeUiSampleProvider.Prompts)
            {
                this.Suggestions.Add(new AssistSuggestion { Text = prompt });
            }

            this.AssistViewRequestCommand = new Command<object>(ExecuteRequestCommand);
            this.CopyCommand = new Command<object>(ExecuteCopyCommand);
            this.RetryCommand = new Command<object>(ExecuteRetryCommand);
            this.StopRespondingCommand = new Command(ExecuteStopResponding);
            this.UiActionInvokingCommand = new Command<object>(ExecuteUiActionInvoking);
            this.UiActionInvokedCommand = new Command<object>(ExecuteUiActionInvoked);
        }

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets the conversation shown by the view.
        /// </summary>
        public ObservableCollection<IAssistItem> Messages { get; set; }

        /// <summary>
        /// Gets the suggestions shown in the header. Each one starts a request that answers with a block.
        /// </summary>
        public ObservableCollection<ISuggestion> Suggestions { get; set; }

        /// <summary>
        /// Gets the validation options of the blocks. The allow-list holds the types the catalog can render.
        /// </summary>
        public GenerativeUiOptions GenerativeUiOptions { get; } = new GenerativeUiOptions
        {
            IsEnabled = true,
            AllowedTypes = GenerativeUiCatalog.SupportedTypes,
        };

        /// <summary>
        /// Gets the command that answers a request.
        /// </summary>
        public ICommand AssistViewRequestCommand { get; }

        /// <summary>
        /// Gets the command that copies the text of an item.
        /// </summary>
        public ICommand CopyCommand { get; }

        /// <summary>
        /// Gets the command that repeats a request.
        /// </summary>
        public ICommand RetryCommand { get; }

        /// <summary>
        /// Gets the command that ends a response the user stopped.
        /// </summary>
        public ICommand StopRespondingCommand { get; }

        /// <summary>
        /// Gets the command that runs before a block action is dispatched.
        /// </summary>
        public ICommand UiActionInvokingCommand { get; }

        /// <summary>
        /// Gets the command that runs after a block action was dispatched.
        /// </summary>
        public ICommand UiActionInvokedCommand { get; }

        #endregion

        #region Public Methods

        /// <summary>
        /// Connects the view that hosts the blocks.
        /// </summary>
        /// <param name="view">The hosting view.</param>
        /// <remarks>
        /// The catalog needs the view to dispatch block actions through
        /// <see cref="Syncfusion.Maui.AIAssistView.SfAIAssistView.InvokeUiActionAsync"/>, so the page supplies it after load.
        /// </remarks>
        public void Attach(Syncfusion.Maui.AIAssistView.SfAIAssistView view)
        {
            this.assistView = view;
            this.catalog = new GenerativeUiCatalog(view);
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Answers the request carried by <paramref name="obj"/>.
        /// </summary>
        /// <param name="obj">The <see cref="RequestEventArgs"/> of the request.</param>
        private async void ExecuteRequestCommand(object obj)
        {
            this.requestItem = (obj as RequestEventArgs).RequestItem;
            await this.GetResult(this.requestItem).ConfigureAwait(true);
        }

        /// <summary>
        /// Produces the response of a request: a generative UI block when the request asks for one,
        /// otherwise the text answer of the AI service.
        /// </summary>
        /// <param name="inputQuery">The request item.</param>
        private async Task GetResult(object inputQuery)
        {
            await Task.Delay(2000).ConfigureAwait(true);

            if (!(inputQuery is AssistItem request) || this.cancelResponse)
            {
                this.cancelResponse = false;
                return;
            }

            if (GenerativeUiSampleProvider.TryCreateBlock(request.Text, out string title, out GenerativeUiBlockDescription block))
            {
                this.Messages.Add(await this.CreateBlockItemAsync(request, title, block).ConfigureAwait(true));
            }
            else
            {
                var userAIPrompt = this.GetUserAIPrompt(request.Text);
                string response = await this.azureAIService.GetResultsFromAI(request.Text, userAIPrompt).ConfigureAwait(true);
                if (!this.cancelResponse)
                {
                    this.Messages.Add(new AssistItem { Text = response.Replace("\n", "<br>"), RequestItem = inputQuery });
                }
            }

            this.cancelResponse = false;
        }

        /// <summary>
        /// Creates the block item that answers <paramref name="request"/>.
        /// </summary>
        /// <param name="request">The request item.</param>
        /// <param name="title">The title of the block.</param>
        /// <param name="block">The block description.</param>
        /// <returns>The item added to the conversation.</returns>
        private async Task<AssistGenerativeUiItem> CreateBlockItemAsync(AssistItem request, string title, GenerativeUiBlockDescription block)
        {
            string prose = GenerativeUiSampleProvider.OfflineMessage;
            if (AzureBaseService.IsCredentialValid)
            {
                prose = await this.azureAIService.GetResultsFromAI(request.Text, this.GetProsePrompt(request.Text)).ConfigureAwait(true);
            }

            var item = new AssistGenerativeUiItem
            {
                Title = title,
                Prose = prose,
                ContentFactory = this.catalog.Build,
                RequestItem = request,
            };

            // Setting the description last lets the control validate the finished block once.
            item.Description = block;
            return item;
        }

        /// <summary>
        /// Runs before a block action is dispatched. The line set here is recorded in the thread
        /// in place of the values of the block.
        /// </summary>
        /// <param name="obj">The <see cref="UiActionInvokingEventArgs"/> of the action.</param>
        private void ExecuteUiActionInvoking(object obj)
        {
            if (obj is UiActionInvokingEventArgs args)
            {
                string title = string.IsNullOrWhiteSpace(args.Item.Title) ? "view" : args.Item.Title;
                args.SubmissionSummary = $"Submitted the {title}";
            }
        }

        /// <summary>
        /// Runs after a block action was dispatched: the block becomes read-only and the AI replies.
        /// </summary>
        /// <param name="obj">The <see cref="UiActionInvokedEventArgs"/> of the action.</param>
        private async void ExecuteUiActionInvoked(object obj)
        {
            if (!(obj is UiActionInvokedEventArgs args) || this.assistView == null)
            {
                return;
            }

            // CompleteUiAction moves the block from Submitting to Submitted, so its inputs lock.
            this.assistView.CompleteUiAction(args.Item);

            await Task.Delay(600).ConfigureAwait(true);
            this.Messages.Add(new AssistItem { Text = "Thanks, I received your submission and reviewed the values you sent." });
        }

        /// <summary>
        /// Copies the text of an item.
        /// </summary>
        /// <param name="obj">The item to copy.</param>
        private void ExecuteCopyCommand(object obj)
        {
            string text = (obj as AssistItem).Text;
            text = Regex.Replace(text, "<.*?>|&nbsp;", string.Empty);
            Clipboard.SetTextAsync(text);
        }

        /// <summary>
        /// Repeats the request an item answered.
        /// </summary>
        /// <param name="obj">The item to retry.</param>
        private async void ExecuteRetryCommand(object obj)
        {
            if ((obj as AssistItem).RequestItem is IAssistItem item)
            {
                this.requestItem = item;
            }

            await this.GetResult(this.requestItem).ConfigureAwait(true);
        }

        /// <summary>
        /// Ends the response the user stopped.
        /// </summary>
        private void ExecuteStopResponding()
        {
            this.cancelResponse = true;
            this.Messages.Add(new AssistItem { Text = "You canceled the response", ShowAssistItemFooter = false });
        }

        /// <summary>
        /// Builds the instruction that asks the AI service for the line shown above a block.
        /// </summary>
        /// <param name="userPrompt">The request of the user.</param>
        /// <returns>The instruction.</returns>
        private string GetProsePrompt(string userPrompt)
        {
            return $"The user asked: {userPrompt}." +
                   "\nReply with one short sentence that introduces the view you are about to show." +
                   "\nGive the sentence alone, without quotes, headings or lists.";
        }

        /// <summary>
        /// Builds the instruction that asks the AI service for a plain text answer.
        /// </summary>
        /// <param name="userPrompt">The request of the user.</param>
        /// <returns>The instruction.</returns>
        private string GetUserAIPrompt(string userPrompt)
        {
            return $"Given User query: {userPrompt}." +
                   "\nSome conditions need to follow:" +
                   "\nGive heading of the topic and simplified answer in 4 points with numbered format" +
                   "\nGive as string alone" +
                   "\nRemove ** and remove quotes if it is there in the string.";
        }

        #endregion
    }
}
