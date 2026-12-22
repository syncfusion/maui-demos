using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Owns the conversation list, the transcript collection and the layout state.
    /// The ConversationHistoryBehavior fills the transcript when a conversation is chosen;
    /// this ViewModel only reacts to the selection (title, phone panel) and to deletion.
    /// </summary>
    public class ConversationHistoryViewModel : PrimitiveViewModelBase
    {
        private AssistConversationItem? selectedConversation;
        private bool isHistoryVisible;

        public ConversationHistoryViewModel()
        {
            IsPhone = DeviceInfo.Current.Idiom == DeviceIdiom.Phone;
            isHistoryVisible = !IsPhone;

            Conversations = new ObservableCollection<AssistConversationItem>(ConversationHistoryMockData.CreateConversations());
            Messages = new ObservableCollection<IAssistItem>();

            ConversationSelectedCommand = new Command<AssistConversationItem?>(OnConversationSelected);
            ConversationItemDeletedCommand = new Command<AssistConversationItem>(DeleteConversation);
            ToggleHistoryCommand = new Command(() => IsHistoryVisible = !IsHistoryVisible);
        }

        public bool IsPhone { get; }

        /// <summary>Conversation list bound to SfConversationView.</summary>
        public ObservableCollection<AssistConversationItem> Conversations { get; }

        /// <summary>Transcript shown in the CollectionView. Filled by the behavior.</summary>
        public ObservableCollection<IAssistItem> Messages { get; }

        public bool IsHistoryVisible
        {
            get => isHistoryVisible;
            set
            {
                if (SetProperty(ref isHistoryVisible, value))
                {
                    Raise(nameof(IsMessagesVisible));
                }
            }
        }

        /// <summary>On phones the transcript hides while the history panel is open.</summary>
        public bool IsMessagesVisible => !IsPhone || !IsHistoryVisible;

        public string SelectedTitle => selectedConversation?.Title ?? "New chat";

        /// <summary>Receives the selected conversation, or null for a new chat.</summary>
        public ICommand ConversationSelectedCommand { get; }

        public ICommand ConversationItemDeletedCommand { get; }

        public ICommand ToggleHistoryCommand { get; }

        private void OnConversationSelected(AssistConversationItem? item)
        {
            selectedConversation = item;
            Raise(nameof(SelectedTitle));

            // Choosing a conversation on a phone returns focus to the transcript.
            if (IsPhone)
            {
                IsHistoryVisible = false;
            }
        }

        private void DeleteConversation(AssistConversationItem? item)
        {
            if (item is null)
            {
                return;
            }

            Conversations.Remove(item);
            if (ReferenceEquals(selectedConversation, item))
            {
                selectedConversation = null;
                Messages.Clear();
                Raise(nameof(SelectedTitle));
            }
        }
    }
}
