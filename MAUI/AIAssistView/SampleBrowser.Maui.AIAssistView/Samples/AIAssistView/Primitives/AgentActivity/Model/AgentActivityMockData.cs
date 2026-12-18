using System.Text.Json;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>Scripted steps and answer for one simulated agent turn. Mock content only.</summary>
    public static class AgentActivityMockData
    {
        public const string PlanText = "Planning: I need regional sales figures, so I will search the Q2 summary first.";

        public const string SearchResult = "Found the Q2 export summary: EMEA +18%, APAC +9%, Americas +4%.";

        public const string Answer =
            "EMEA grew fastest in Q2, up 18% quarter over quarter. The new partner channel added about 40% of "
            + "new accounts in the region. APAC was next at 9%.";

        public static AssistToolCallPartItem CreateSearchTool() =>
            new(partId: "tool-search", toolCallId: "call-search-1", toolName: "web_search", displayName: "Web search", origin: "service")
            {
                SideEffect = ToolSideEffect.ReadOnly,
                Arguments = JsonDocument.Parse("{\"query\": \"Q2 regional sales growth\", \"maxResults\": 3}").RootElement.Clone(),
                State = ToolCallCardState.Pending,
            };
    }
}
