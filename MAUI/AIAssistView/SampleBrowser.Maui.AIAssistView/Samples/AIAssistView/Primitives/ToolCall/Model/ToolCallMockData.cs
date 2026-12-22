using System.Collections.Generic;
using System.Text.Json;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>A tool the mock agent can call, with the arguments it sends and the outcome it returns.</summary>
    public sealed class ToolScenario
    {
        public ToolScenario(string name, string displayName, string argumentsJson, string resultText, ToolSideEffect sideEffect,
            string? errorMessage = null)
        {
            Name = name;
            DisplayName = displayName;
            ArgumentsJson = argumentsJson;
            ResultText = resultText;
            SideEffect = sideEffect;
            ErrorMessage = errorMessage;
        }

        public string Name { get; }

        public string DisplayName { get; }

        public string ArgumentsJson { get; }

        public string ResultText { get; }

        public ToolSideEffect SideEffect { get; }

        /// <summary>Set for a call that fails; the card shows this message and offers a retry.</summary>
        public string? ErrorMessage { get; }
    }

    /// <summary>Mock tools for the ToolCall sample. Nothing is executed; results are canned.</summary>
    public static class ToolCallMockData
    {
        public static IReadOnlyList<ToolScenario> Tools { get; } = new List<ToolScenario>
        {
            new("web_search", "Web Search", "{\"query\": \"MAUI CollectionView performance tips\", \"maxResults\": 3}",
                "1. Use DataTemplate recycling and avoid heavy layouts per item.\n2. Set fixed heights where possible.\n3. Load pages incrementally.",
                ToolSideEffect.ReadOnly),
            new("file_reader", "File Reader", "{\"path\": \"/reports/2024/summary.md\", \"maxBytes\": 4096}",
                "Summary: revenue up 12%. Two open risks: vendor delay and staffing gap in support.",
                ToolSideEffect.ReadOnly),
            new("currency_convert", "Currency Converter", "{\"amount\": 1240, \"from\": \"USD\", \"to\": \"EUR\"}",
                "1,141.80 EUR",
                ToolSideEffect.ReadOnly,
                "Rate service timed out (503). Retry the call."),
            new("calculator", "Calculator", "{\"expression\": \"(1240 * 0.18) + 320\"}",
                "543.2",
                ToolSideEffect.ReadOnly),
            new("weather_lookup", "Weather Lookup", "{\"city\": \"Chennai\", \"units\": \"metric\"}",
                "31 °C, partly cloudy, 70% humidity. Light rain expected after 18:00.",
                ToolSideEffect.ReadOnly),
        };

        /// <summary>Creates a tool call in the Pending state with its arguments attached.</summary>
        public static AssistToolCallPartItem CreatePart(ToolScenario tool)
        {
            return new AssistToolCallPartItem(
                partId: "tool-" + tool.Name,
                toolCallId: "call-" + tool.Name,
                toolName: tool.Name,
                displayName: tool.DisplayName,
                origin: "service")
            {
                SideEffect = tool.SideEffect,
                Arguments = JsonDocument.Parse(tool.ArgumentsJson).RootElement.Clone(),
                State = ToolCallCardState.Pending,
            };
        }
    }
}
