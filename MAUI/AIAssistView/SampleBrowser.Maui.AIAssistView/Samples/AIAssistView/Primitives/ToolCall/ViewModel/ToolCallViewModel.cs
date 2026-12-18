using System.Threading.Tasks;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Plays the agent's tool calls one after another in a single ToolCallCardView. Each call goes
    /// from Pending to Running, then to Completed, or to Failed with an error and a retry option.
    /// </summary>
    public class ToolCallViewModel : PrimitiveViewModelBase
    {
        private AssistToolCallPartItem? currentTool;
        private bool isCardVisible;

        public ToolCallViewModel()
        {
            _ = RunToolCallsAsync();
        }

        /// <summary>The tool call shown by the card. Bound to the card through a behavior.</summary>
        public AssistToolCallPartItem? CurrentTool
        {
            get => currentTool;
            private set => SetProperty(ref currentTool, value);
        }

        /// <summary>False until the delayed start, so the card appears after a short pause.</summary>
        public bool IsCardVisible
        {
            get => isCardVisible;
            private set => SetProperty(ref isCardVisible, value);
        }

        private async Task RunToolCallsAsync()
        {
            await Task.Delay(1500);
            IsCardVisible = true;

            foreach (ToolScenario tool in ToolCallMockData.Tools)
            {
                AssistToolCallPartItem part = ToolCallMockData.CreatePart(tool);
                CurrentTool = part;
                await Task.Delay(900);

                part.State = ToolCallCardState.Running;
                await Task.Delay(1400);

                part.DurationText = "1.4 s";
                if (tool.ErrorMessage is null)
                {
                    part.ResultText = tool.ResultText;
                    part.State = ToolCallCardState.Completed;
                }
                else
                {
                    part.ErrorMessage = tool.ErrorMessage;
                    part.AllowRetry = true;
                    part.State = ToolCallCardState.Failed;
                }

                await Task.Delay(1800);
            }
        }
    }
}
