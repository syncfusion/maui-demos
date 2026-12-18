using System.Collections.Generic;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>Realistic prompt categories and prompts for the prompt library sample.</summary>
    public static class PromptLibraryMockData
    {
        public static IList<PromptItem> CreatePrompts() => new List<PromptItem>
        {
            Create("Summarize meeting notes", "Writing",
                "Summarize these meeting notes into decisions, owners and due dates.",
                "Turns raw notes into a short decision log."),
            Create("Draft a customer email", "Writing",
                "Draft a polite, concise email to the customer that explains the delay and the new date.",
                "Writes a clear message for a difficult conversation."),
            Create("Analyze sales trend", "Analysis",
                "Analyze the monthly sales figures. Highlight the three biggest changes and possible causes.",
                "Finds the main movements in a table of numbers."),
            Create("Compare vendor proposals", "Analysis",
                "Compare these vendor proposals on price, SLA, data residency and exit terms in a table.",
                "Builds a side-by-side comparison for a decision."),
            Create("Explain this stack trace", "Engineering",
                "Explain the likely cause of this stack trace and suggest the smallest safe fix.",
                "Points to the root cause in a crash report."),
            Create("Write unit tests", "Engineering",
                "Write unit tests for this method, covering the normal path, edge cases and invalid input.",
                "Generates focused tests for a method."),
            Create("Reply to a support ticket", "Support",
                "Write a reply to this support ticket. Acknowledge the issue, give the steps and offer a follow-up.",
                "Drafts a helpful first response to a customer."),
        };

        private static PromptItem Create(string title, string topic, string content, string description) => new()
        {
            Title = title,
            Topic = topic,
            Section = "Prompt Topics",
            PromptContent = content,
            Description = description,
        };
    }
}
