namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>Simulated assistant replies. No network calls are made.</summary>
    public static class PromptInputMockData
    {
        public static PromptChatMessage CreateWelcomeMessage() =>
            new(PromptChatRole.Assistant, "Hi! Type a prompt or attach an image or file with the + button, then press send. Replies are simulated locally.");

        /// <summary>Returns a simulated assistant reply for the prompt and attachment count.</summary>
        public static string GetReply(string prompt, int attachmentCount)
        {
            if (attachmentCount > 0)
            {
                return "I reviewed the attached items. The main points are a 12% quarter-over-quarter revenue increase, "
                     + "two open risks in the rollout plan, and three action items with owners. Want me to draft a summary?";
            }

            if (prompt.Contains("summar", System.StringComparison.OrdinalIgnoreCase))
            {
                return "Summary: the release is on track for Friday. QA has signed off on 42 of 45 cases, and the remaining three are scheduled for tomorrow.";
            }

            return $"Here is a draft for \"{prompt}\": start with the goal, list the two or three inputs that matter, "
                 + "and review the first version with the owner before it goes wider.";
        }
    }
}
