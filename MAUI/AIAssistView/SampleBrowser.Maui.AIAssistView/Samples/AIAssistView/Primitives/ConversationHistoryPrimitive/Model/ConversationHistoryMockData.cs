using System;
using System.Collections.Generic;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Mock conversation history. Each conversation carries its own AssistItems
    /// (request and response), which the behavior loads when the conversation is selected.
    /// </summary>
    public static class ConversationHistoryMockData
    {
        public static IList<AssistConversationItem> CreateConversations()
        {
            var today = DateTime.Today;
            return new List<AssistConversationItem>
            {
                Create("Quarterly planning summary", today.AddHours(-2), true,
                    "Summarize the Q3 planning notes into three priorities.",
                    "Priorities: (1) ship the export redesign, (2) cut onboarding time by 30%, (3) stabilize the billing API."),
                Create("Refactor export service", today.AddDays(-1), false,
                    "Suggest a cleaner structure for the export service.",
                    "Split the service into a formatter, a writer and a scheduler. Each part can then be tested in isolation."),
                Create("Customer onboarding email", today.AddDays(-3), false,
                    "Draft a friendly welcome email for new trial users.",
                    "Subject: Welcome aboard! Here are three steps to get your first report running in under ten minutes."),
                Create("Incident review: March outage", today.AddDays(-9), false,
                    "Outline the timeline of the March outage.",
                    "08:12 alert fired, 08:40 cache disabled, 09:05 root cause found, 09:30 service restored."),
            };
        }

        private static AssistConversationItem Create(string title, DateTime when, bool pinned, string prompt, string reply) =>
            new()
            {
                Title = title,
                DateTime = when,
                IsPinned = pinned,
                AssistItems = new List<IAssistItem>
                {
                    new AssistItem { Text = prompt, IsRequested = true },
                    new AssistItem { Text = reply, IsRequested = false },
                },
            };
    }
}
