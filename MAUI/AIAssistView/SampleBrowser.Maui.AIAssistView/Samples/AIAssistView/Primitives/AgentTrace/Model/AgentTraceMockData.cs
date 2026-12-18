using System;
using System.Collections.Generic;
using System.Linq;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// One span of the sample run. Times are illustrative offsets from the start of the run.
    /// </summary>
    public sealed class SpanSpec
    {
        public SpanSpec(string id, string? parentId, AgentTraceSpanKind kind, string name, int startMs, int durationMs)
        {
            Id = id;
            ParentId = parentId;
            Kind = kind;
            Name = name;
            StartMs = startMs;
            DurationMs = durationMs;
        }

        public string Id { get; }

        public string? ParentId { get; }

        public AgentTraceSpanKind Kind { get; }

        public string Name { get; }

        public int StartMs { get; }

        public int DurationMs { get; }

        public string? Detail { get; init; }

        public string? Model { get; init; }

        public long? InputTokens { get; init; }

        public long? OutputTokens { get; init; }

        public decimal? Cost { get; init; }

        public string? ApprovedBy { get; init; }

        public string? TargetAgentName { get; init; }

        public string? InputPreview { get; init; }

        public string? OutputPreview { get; init; }

        /// <summary>
        /// Builds the span with the given status. An unfinished span has no duration.
        /// </summary>
        public AgentTraceSpan ToSpan(AgentTraceStatus status)
        {
            bool finished = status == AgentTraceStatus.Completed;
            return new AgentTraceSpan
            {
                Id = Id,
                ParentId = ParentId,
                Kind = Kind,
                Name = Name,
                Detail = Detail,
                Model = Model,
                Provider = Model == null ? null : "OpenAI",
                Status = status,
                Start = TimeSpan.FromMilliseconds(StartMs),
                Duration = finished ? TimeSpan.FromMilliseconds(DurationMs) : null,
                InputTokens = finished ? InputTokens : null,
                OutputTokens = finished ? OutputTokens : null,
                Cost = finished ? Cost : null,
                IsCostEstimated = false,
                ApprovedBy = ApprovedBy,
                TargetAgentName = TargetAgentName,
                Approval = Kind == AgentTraceSpanKind.Approval && finished ? AgentTraceApprovalState.Approved : null,
                InputPreview = InputPreview,
                OutputPreview = finished ? OutputPreview : null,
            };
        }
    }

    /// <summary>
    /// A completed support run: an agent that answers a refund question, calls a model, looks up the order, asks for
    /// approval, and hands off to a billing agent that calls a model again.
    /// </summary>
    public static class AgentTraceMockData
    {
        public const string Title = "Support agent run";

        public const string UserQuery = "Can I get a refund for order 4471?";

        public static readonly IReadOnlyList<SpanSpec> Spans = new List<SpanSpec>
        {
            new("support", null, AgentTraceSpanKind.Agent, "Support agent", 0, 9200)
            {
                Detail = "Answers the customer's refund question.",
            },
            new("chat-1", "support", AgentTraceSpanKind.Model, "ChatCompletion", 0, 1100)
            {
                Model = "gpt-4o", InputTokens = 812, OutputTokens = 164, Cost = 0.0042m,
                InputPreview = UserQuery, OutputPreview = "Check the policy, then the order.",
            },
            new("search", "support", AgentTraceSpanKind.Retrieval, "search_help_center", 1200, 750)
            {
                Detail = "Finds the refund policy article.",
                InputPreview = "refund policy", OutputPreview = "Refunds within 30 days of delivery.",
            },
            new("lookup", "support", AgentTraceSpanKind.Tool, "lookup_order", 2000, 1200)
            {
                Detail = "Reads the order record.",
                InputPreview = "order 4471", OutputPreview = "Delivered 12 days ago, amount 84.00.",
            },
            new("approve", "support", AgentTraceSpanKind.Approval, "Approve refund", 3200, 3000)
            {
                Detail = "Refund needs a manager check.", ApprovedBy = "Dana Ortiz",
            },
            new("billing", "support", AgentTraceSpanKind.Agent, "Billing agent", 6400, 2700)
            {
                Detail = "Issues the credit and writes the reply.",
            },
            new("chat-2", "billing", AgentTraceSpanKind.Model, "ChatCompletion", 6500, 2600)
            {
                Model = "gpt-4o-mini", InputTokens = 1200, OutputTokens = 310, Cost = 0.0031m,
                InputPreview = "Credit the refund for order 4471.", OutputPreview = "Your refund of 84.00 is on its way.",
            },
        };

        /// <summary>
        /// The duration of the whole run, in milliseconds.
        /// </summary>
        public static int RunDurationMs => Spans.Max(span => span.StartMs + span.DurationMs);

        /// <summary>
        /// The spans in start order, so a replay reveals them the way a live run would.
        /// </summary>
        public static IReadOnlyList<SpanSpec> InStartOrder() => Spans.OrderBy(span => span.StartMs).ToList();
    }
}
