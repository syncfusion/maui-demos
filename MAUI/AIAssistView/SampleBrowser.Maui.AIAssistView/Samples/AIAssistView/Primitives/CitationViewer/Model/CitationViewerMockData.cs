using System.Collections.Generic;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Markdown answer for the viewer, and the sources for the citation chip. The sources are the
    /// same links that appear in the Markdown, so the source preview lists what the answer cites.
    /// </summary>
    public static class CitationViewerMockData
    {
        public const string AnswerMarkdown = """
            # Exploring Modern Development Resources

Staying current with modern application development requires a mix of framework knowledge, AI integration, web technologies, and developer tooling. The resources below provide guidance across these areas.

## 1. Building Cross-Platform Applications with .NET MAUI

Developers can use .NET MAUI to build native applications for Android, iOS, Windows, and macOS from a single codebase. The documentation covers controls, layouts, data binding, navigation, and platform-specific customization.

**Reference:** [.NET MAUI Controls Documentation](https://learn.microsoft.com/en-us/dotnet/maui/user-interface/controls/?view=net-maui-11.0)

---

## 2. Understanding Asynchronous Programming in JavaScript

Modern web applications rely heavily on asynchronous operations. JavaScript Promises provide a structured way to handle asynchronous tasks such as API requests, file operations, and background processing.

**Reference:** [JavaScript Promise Reference](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Promise)

------

## 3. Accelerating Development with AI

AI-powered applications are becoming a core part of modern software experiences. Developers can explore APIs, models, and implementation patterns for building intelligent assistants and generative AI features.

**Reference:** [OpenAI Platform Documentation](https://platform.openai.com/docs)---
""";

public static IList<Syncfusion.Maui.AIAssistView.SourceInfo> CreateSources() => new List<Syncfusion.Maui.AIAssistView.SourceInfo>
{
    new()
    {
        Url = "https://learn.microsoft.com/en-us/dotnet/maui/user-interface/controls/?view=net-maui-11.0"
    },
    new()
    {
        Url = "https://platform.openai.com/docs"
    },
    new()
    {
        Url = "https://github.com/"
    },
    new()
    {
        Url = "https://help.syncfusion.com/"
    },
    new()
    {
        Url = "https://azure.microsoft.com/en-us/products/ai-services"
    }
};


    }
}
