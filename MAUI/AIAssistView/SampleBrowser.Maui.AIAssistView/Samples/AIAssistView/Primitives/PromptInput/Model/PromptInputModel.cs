using System;
using System.Collections.Generic;
using System.Globalization;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>Who produced a transcript entry in the PromptInput sample.</summary>
    public enum PromptChatRole
    {
        User,
        Assistant
    }

    /// <summary>
    /// One transcript entry. A user entry is a request: its text and its attachments are one item,
    /// rendered together on the request side, as SfAIAssistView does for request attachments.
    /// </summary>
    public sealed class PromptChatMessage
    {
        public PromptChatMessage(PromptChatRole role, string text, IList<IPromptAttachment>? attachments = null)
        {
            Role = role;
            Text = text;
            Attachments = attachments ?? new List<IPromptAttachment>();
            Timestamp = DateTime.Now.ToString("HH:mm", CultureInfo.InvariantCulture);
        }

        public PromptChatRole Role { get; }

        public string Text { get; }

        public IList<IPromptAttachment> Attachments { get; }

        public string Timestamp { get; }

        public bool IsUser => Role == PromptChatRole.User;

        public bool HasText => Text.Length > 0;

        public bool HasAttachments => Attachments.Count > 0;
    }
}
