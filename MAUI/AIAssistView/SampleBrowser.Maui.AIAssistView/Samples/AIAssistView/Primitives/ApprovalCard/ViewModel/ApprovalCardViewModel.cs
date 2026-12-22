using System.Threading.Tasks;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Shows one approval request at a time in a single ToolApprovalCardView. Each request is
    /// awaiting approval for a few seconds, then the simulation grants it, runs the action and
    /// completes it. No user input is needed.
    /// </summary>
    public class ApprovalCardViewModel : PrimitiveViewModelBase
    {
        private AssistToolCallPartItem? currentRequest;
        private bool isCardVisible;

        public ApprovalCardViewModel()
        {
            _ = RunApprovalsAsync();
        }

        /// <summary>The request shown by the approval card. Bound to the card through a behavior.</summary>
        public AssistToolCallPartItem? CurrentRequest
        {
            get => currentRequest;
            private set => SetProperty(ref currentRequest, value);
        }

        /// <summary>False until the delayed start, so the card appears after a short pause.</summary>
        public bool IsCardVisible
        {
            get => isCardVisible;
            private set => SetProperty(ref isCardVisible, value);
        }

        private async Task RunApprovalsAsync()
        {
            await Task.Delay(1500);
            IsCardVisible = true;

            foreach (ApprovalScenario scenario in ApprovalCardMockData.Scenarios)
            {
                AssistToolCallPartItem request = ApprovalCardMockData.CreatePart(scenario);
                CurrentRequest = request;

                // The request waits for approval, then the simulated approval is granted.
                await Task.Delay(3000);
                request.State = ToolCallCardState.Running;
                await Task.Delay(1200);

                request.ResultText = scenario.ResultText;
                request.State = ToolCallCardState.Completed;
                await Task.Delay(1800);
            }
        }
    }
}
