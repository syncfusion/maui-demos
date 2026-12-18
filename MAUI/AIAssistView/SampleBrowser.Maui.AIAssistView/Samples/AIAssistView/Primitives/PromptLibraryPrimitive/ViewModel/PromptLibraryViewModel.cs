using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Opens the prompt library in an SfPopup. Choosing a prompt copies its content
    /// into the sample's prompt field and closes the popup.
    /// </summary>
    public class PromptLibraryViewModel : PrimitiveViewModelBase
    {
        private bool isLibraryOpen;
        private string selectedPrompt = "Choose a prompt from the library to see it here.";

        public PromptLibraryViewModel()
        {
            Prompts = new ObservableCollection<PromptItem>(PromptLibraryMockData.CreatePrompts());
            OpenLibraryCommand = new Command(() => IsLibraryOpen = true);
            PromptSelectedCommand = new Command<object>(OnPromptSelected);
        }

        public ObservableCollection<PromptItem> Prompts { get; }

        public bool IsLibraryOpen
        {
            get => isLibraryOpen;
            set => SetProperty(ref isLibraryOpen, value);
        }

        public string SelectedPrompt
        {
            get => selectedPrompt;
            private set => SetProperty(ref selectedPrompt, value);
        }

        public ICommand OpenLibraryCommand { get; }

        public ICommand PromptSelectedCommand { get; }

        private void OnPromptSelected(object? parameter)
        {
            // SfPromptLibrary passes the chosen PromptItem to the command.
            if (parameter is PromptItem prompt)
            {
                SelectedPrompt = prompt.PromptContent;
                IsLibraryOpen = false;
            }
        }
    }
}
