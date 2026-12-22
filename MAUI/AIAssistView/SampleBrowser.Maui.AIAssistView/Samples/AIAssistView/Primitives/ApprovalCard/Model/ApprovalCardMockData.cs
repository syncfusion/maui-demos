using System.Collections.Generic;
using System.Text.Json;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>An action the agent wants to take that needs approval before it runs.</summary>
    public sealed class ApprovalScenario
    {
        public ApprovalScenario(string toolName, string displayName, string argumentsJson, string reason,
            ToolSideEffect sideEffect, ApprovalRisk risk, ApprovalPreviewKind previewKind, string? commandText,
            IReadOnlyList<ApprovalAffectedItem> affectedItems, string resultText)
        {
            ToolName = toolName;
            DisplayName = displayName;
            ArgumentsJson = argumentsJson;
            Reason = reason;
            SideEffect = sideEffect;
            Risk = risk;
            PreviewKind = previewKind;
            CommandText = commandText;
            AffectedItems = affectedItems;
            ResultText = resultText;
        }

        public string ToolName { get; }

        public string DisplayName { get; }

        public string ArgumentsJson { get; }

        public string Reason { get; }

        public ToolSideEffect SideEffect { get; }

        public ApprovalRisk Risk { get; }

        public ApprovalPreviewKind PreviewKind { get; }

        public string? CommandText { get; }

        public IReadOnlyList<ApprovalAffectedItem> AffectedItems { get; }

        public string ResultText { get; }
    }

    /// <summary>Mock actions for the approval sample. Nothing is deleted, sent or exported.</summary>
    public static class ApprovalCardMockData
    {
        public static IReadOnlyList<ApprovalScenario> Scenarios { get; } = new List<ApprovalScenario>
        {
            new("delete_file", "Delete file", "{\"path\": \"/reports/2024/draft-v3.docx\", \"includeHistory\": true}",
                "The draft and its history are no longer needed. Deletion cannot be undone.",
                ToolSideEffect.Destructive, ApprovalRisk.High, ApprovalPreviewKind.Json, null,
                new[]
                {
                    new ApprovalAffectedItem("draft-v3.docx", "Current draft", "Target"),
                    new ApprovalAffectedItem("Version history", "4 earlier versions", "Affected"),
                },
                "Deleted 1 file and 4 history versions."),
            new("send_email", "Send email", "{\"to\": \"priya@contoso.example\", \"subject\": \"Your order update\"}",
                "Replies to a customer are sent from your mailbox on your behalf.",
                ToolSideEffect.Write, ApprovalRisk.Medium, ApprovalPreviewKind.Text, null,
                new[] { new ApprovalAffectedItem("priya@contoso.example", "Recipient", "Recipient") },
                "Email sent to priya@contoso.example."),
            new("export_dataset", "Export data", "{\"dataset\": \"customers_q2\", \"format\": \"csv\"}",
                "Exports customer records to a file outside the workspace.",
                ToolSideEffect.Write, ApprovalRisk.Medium, ApprovalPreviewKind.Json, null,
                new[] { new ApprovalAffectedItem("customers_q2", "1,240 rows", "Source") },
                "Exported 1,240 rows to customers_q2.csv."),
            new("call_external_api", "External API access", "{\"endpoint\": \"https://api.example.com/v1/rates\", \"method\": \"GET\"}",
                "The agent calls a third-party service that is outside your network.",
                ToolSideEffect.ReadOnly, ApprovalRisk.Low, ApprovalPreviewKind.Command,
                "curl -X GET https://api.example.com/v1/rates",
                new[] { new ApprovalAffectedItem("api.example.com", "External service", "Endpoint") },
                "Fetched 12 exchange rates."),
        };

        /// <summary>Creates a tool call awaiting approval, with the approval details set from the scenario.</summary>
        public static AssistToolCallPartItem CreatePart(ApprovalScenario scenario)
        {
            var part = new AssistToolCallPartItem(
                partId: "approval-" + scenario.ToolName,
                toolCallId: "call-" + scenario.ToolName,
                toolName: scenario.ToolName,
                displayName: scenario.DisplayName,
                origin: "service")
            {
                SideEffect = scenario.SideEffect,
                IsOpenWorld = scenario.ToolName == "call_external_api",
                Arguments = JsonDocument.Parse(scenario.ArgumentsJson).RootElement.Clone(),
                State = ToolCallCardState.AwaitingApproval,
                ApprovalRisk = scenario.Risk,
                ApprovalReason = scenario.Reason,
                ApprovalAffectedItems = scenario.AffectedItems.Count > 0 ? new List<ApprovalAffectedItem>(scenario.AffectedItems) : null,
                ApprovalPreview = scenario.PreviewKind == ApprovalPreviewKind.Command && scenario.CommandText is not null
                    ? new ApprovalPreview(ApprovalPreviewKind.Command, scenario.CommandText)
                    : new ApprovalPreview(scenario.PreviewKind),
            };

            return part;
        }
    }
}
