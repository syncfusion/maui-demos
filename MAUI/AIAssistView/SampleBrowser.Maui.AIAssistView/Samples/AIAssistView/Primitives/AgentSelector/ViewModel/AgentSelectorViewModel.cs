using System.Collections.ObjectModel;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Supplies the agent roster to SfAgentSelector and keeps the active agent. The selector
    /// writes <see cref="SelectedAgent"/> through a two-way binding.
    /// </summary>
    public class AgentSelectorViewModel : PrimitiveViewModelBase
    {
        private AssistAgent? selectedAgent;

        public AgentSelectorViewModel()
        {
            Agents = new ObservableCollection<AssistAgent>(AgentSelectorMockData.CreateAgents());
            SelectedAgent = Agents[0];
        }

        public ObservableCollection<AssistAgent> Agents { get; }

        public AssistAgent? SelectedAgent
        {
            get => selectedAgent;
            set => SetProperty(ref selectedAgent, value);
        }
    }
}
