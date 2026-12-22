using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Plays one agent turn in real time: a plan, a web-search tool call, then the answer streamed word
    /// by word. Each change publishes a new message snapshot, and the AssistAgentActivityContainerView
    /// re-renders it.
    /// </summary>
    public class AgentActivityViewModel : PrimitiveViewModelBase
    {
        private IAssistItem? activityMessage;
        private bool isActivityVisible;

        public AgentActivityViewModel()
        {
            _ = RunTurnAsync();
        }

        /// <summary>False until the delayed start, so the activity card appears after a short pause.</summary>
        public bool IsActivityVisible
        {
            get => isActivityVisible;
            private set => SetProperty(ref isActivityVisible, value);
        }

        /// <summary>The current agent message. Bound to the activity container through a behavior.</summary>
        public IAssistItem? ActivityMessage
        {
            get => activityMessage;
            private set => SetProperty(ref activityMessage, value);
        }

        private async Task RunTurnAsync()
        {
            await Task.Delay(1500);
            IsActivityVisible = true;

            var parts = new ObservableCollection<AssistMessagePartItem>();
            var plan = new AssistTextPartItem("plan", AgentActivityMockData.PlanText);
            parts.Add(plan);
            Publish(parts);
            await Task.Delay(1200);

            AssistToolCallPartItem tool = AgentActivityMockData.CreateSearchTool();
            parts.Add(tool);
            Publish(parts);
            await Task.Delay(700);

            tool.State = ToolCallCardState.Running;
            Publish(parts);
            await Task.Delay(1400);

            tool.ResultText = AgentActivityMockData.SearchResult;
            tool.DurationText = "1.4 s";
            tool.State = ToolCallCardState.Completed;
            Publish(parts);
            await Task.Delay(600);

            var answer = new AssistTextPartItem("answer", string.Empty);
            parts.Add(answer);
            string text = string.Empty;
            foreach (string word in AgentActivityMockData.Answer.Split(' '))
            {
                text = text.Length == 0 ? word : text + " " + word;
                answer.Text = text;
                Publish(parts);
            }
        }

        private void Publish(ObservableCollection<AssistMessagePartItem> parts)
        {
            ActivityMessage = new AssistItem { Parts = new ObservableCollection<AssistMessagePartItem>(parts) };
        }
    }
}
