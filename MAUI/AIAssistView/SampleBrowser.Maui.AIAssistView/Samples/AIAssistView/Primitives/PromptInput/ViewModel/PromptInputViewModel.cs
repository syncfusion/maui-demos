using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Drives the PromptInput sample. SfPromptInputView sends text and attachments through
    /// <see cref="SendPromptCommand"/>; the ViewModel adds one request entry (text plus attachments)
    /// and simulates the assistant reply.
    /// </summary>
    public class PromptInputViewModel : PrimitiveViewModelBase
    {
        private string inputText = string.Empty;
        private bool isGenerating;
        private CancellationTokenSource? responseCts;

        public PromptInputViewModel()
        {
            Messages = new ObservableCollection<PromptChatMessage> { PromptInputMockData.CreateWelcomeMessage() };
            PendingAttachments = new ObservableCollection<IPromptAttachment>();
            SendPromptCommand = new Command<SendPromptEventArgs>(ExecuteSendPrompt);
            StopRespondingCommand = new Command(StopResponding);
        }

        /// <summary>Transcript shown in the CollectionView above the prompt input.</summary>
        public ObservableCollection<PromptChatMessage> Messages { get; }

        /// <summary>Attachments waiting to be sent with the next prompt.</summary>
        public ObservableCollection<IPromptAttachment> PendingAttachments { get; }

        public string InputText
        {
            get => inputText;
            set => SetProperty(ref inputText, value);
        }

        public bool IsGenerating
        {
            get => isGenerating;
            private set => SetProperty(ref isGenerating, value);
        }

        public ICommand SendPromptCommand { get; }

        public ICommand StopRespondingCommand { get; }

        private async void ExecuteSendPrompt(SendPromptEventArgs? args)
        {
            if (args is null)
            {
                return;
            }

            string text = args.Text.Trim();
            var files = args.Attachments?.ToList() ?? new List<IPromptAttachment>();
            if (text.Length == 0 && files.Count == 0)
            {
                return;
            }

            // One request entry: the text and its attachments travel together.
            Messages.Add(new PromptChatMessage(PromptChatRole.User, text, files));

            InputText = string.Empty;
            PendingAttachments.Clear();
            responseCts = new CancellationTokenSource();
            IsGenerating = true;
            try
            {
                await Task.Delay(700, responseCts.Token);
                Messages.Add(new PromptChatMessage(PromptChatRole.Assistant, PromptInputMockData.GetReply(text, files.Count)));
            }
            catch (TaskCanceledException)
            {
                Messages.Add(new PromptChatMessage(PromptChatRole.Assistant, "Response stopped."));
            }
            finally
            {
                IsGenerating = false;
                responseCts.Dispose();
                responseCts = null;
            }
        }

        private void StopResponding() => responseCts?.Cancel();
    }
}
