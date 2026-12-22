using System.Collections.Generic;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>Enterprise-style mock agents. Real agents would come from a service; these are local samples.</summary>
    public static class AgentSelectorMockData
    {
        public static IList<AssistAgent> CreateAgents() => new List<AssistAgent>
        {
            new()
            {
                Name = "Research Agent",
                Role = "Research",
                Model = "GPT-4 Turbo",
                Description = "Gathers and cites sources from approved knowledge bases.",
                Availability = AssistAgentAvailability.Available,
                Capabilities = new List<AssistAgentCapability>
                {
                    new() { Name = "Web search" }, new() { Name = "Citations" }, new() { Name = "Summarization" },
                },
            },
            new()
            {
                Name = "Coding Agent",
                Role = "Engineering",
                Model = "GPT-4",
                Description = "Writes, reviews and explains code in your repository.",
                Availability = AssistAgentAvailability.Busy,
                Capabilities = new List<AssistAgentCapability>
                {
                    new() { Name = "Code review" }, new() { Name = "Refactoring" }, new() { Name = "Unit tests" },
                },
            },
            new()
            {
                Name = "Data Analysis Agent",
                Role = "Analytics",
                Model = "Phi-3",
                Description = "Queries datasets and produces charts with verified numbers.",
                Availability = AssistAgentAvailability.Available,
                Capabilities = new List<AssistAgentCapability>
                {
                    new() { Name = "SQL queries" }, new() { Name = "Charts" }, new() { Name = "Forecasting" },
                },
            },
            new()
            {
                Name = "Document Agent",
                Role = "Operations",
                Model = "GPT-4",
                Description = "Drafts, edits and formats policy and contract documents.",
                Availability = AssistAgentAvailability.Offline,
                Capabilities = new List<AssistAgentCapability>
                {
                    new() { Name = "Drafting" }, new() { Name = "Redlines" }, new() { Name = "Templates" },
                },
            },
        };
    }
}
