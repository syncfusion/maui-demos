using System.Collections.Generic;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>Mock model catalog. Names and descriptions are illustrative only.</summary>
    public static class ModelSelectorMockData
    {
        public static IList<ModelInfo> CreateModels() => new List<ModelInfo>
        {
            new() { Id = "gpt-4", DisplayName = "GPT-4", Provider = "OpenAI", Consumption = "High",
                    Description = "Highest reasoning depth; slower and higher cost." },
            new() { Id = "gpt-4-turbo", DisplayName = "GPT-4 Turbo", Provider = "OpenAI", Consumption = "Medium",
                    Description = "Balanced quality with lower latency and cost." },
            new() { Id = "phi-3", DisplayName = "Phi-3 (small)", Provider = "Microsoft", Consumption = "Low",
                    Description = "Small, fast model suited to on-device or low-cost tasks." },
            new() { Id = "gemini-flash-mock", DisplayName = "Gemini-style Flash (mock)", Provider = "Sample provider", Consumption = "Low",
                    Description = "Mock multimodal model used only to demonstrate switching." },
        };
    }
}
