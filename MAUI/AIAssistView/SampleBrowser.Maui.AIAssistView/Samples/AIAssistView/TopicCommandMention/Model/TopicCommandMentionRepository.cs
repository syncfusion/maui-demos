using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.AI;
using Syncfusion.Maui.AIAssistView;
using ISuggestion = Syncfusion.Maui.AIAssistView.ISuggestion;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Provides sample topics, slash commands, starter suggestions, and mention-aware responses
    /// for the Topic and Command Mention sample.
    /// </summary>
    internal static class TopicCommandMentionRepository
    {
        /// <summary>
        /// Creates the collection of available topic mentions.
        /// </summary>
        /// <returns>
        /// A collection of predefined topics containing descriptions and contextual information.
        /// </returns>
        public static ObservableCollection<TopicItem> CreateTopics()
        {
            return new ObservableCollection<TopicItem>
            {
                new TopicItem
                {
                    Text = "Release Notes",
                    Description = "v4.2 changelog, breaking API changes, and migration notes",
                    Context = "Release v4.2 introduces streaming header animations, read-only SelectedPromptCommand binding, topic mention auto-complete via '#', and slash command auto-complete via '/'. Deprecated AssistItemsBehavior flags will be removed in v5.0. Migration requires targeting .NET 11 MAUI workloads.",
                },
                new TopicItem
                {
                    Text = "Authentication",
                    Description = "OAuth 2.0 PKCE flow, token rotation, and session security",
                    Context = "Authentication uses OAuth 2.0 with PKCE for mobile clients, short-lived 15-minute access tokens, and rotating refresh tokens stored in secure platform keychains. Failed refresh attempts revoke the active token family immediately.",
                },
                new TopicItem
                {
                    Text = "API Rate Limits",
                    Description = "Burst quotas, Retry-After headers, and client backoff",
                    Context = "Public API endpoints enforce a sliding window limit of 120 requests/minute on Standard plans and 600 requests/minute on Enterprise plans. Exceeded requests return HTTP 429 with a Retry-After header; clients should use exponential backoff with jitter.",
                },
                new TopicItem
                {
                    Text = "Database Indexing",
                    Description = "Composite indexes, query plans, and N+1 query reduction",
                    Context = "High-traffic tenant queries require composite indexes ordered by (TenantId, CreatedAt DESC). Replacing lazy-loaded child queries with batched projection queries reduced p95 query latency from 410ms to 38ms.",
                },
                new TopicItem
                {
                    Text = "Accessibility",
                    Description = "WCAG 2.2 AA contrast, focus navigation, and screen readers",
                    Context = "UI components must maintain at least 4.5:1 contrast for body text, 44x44px minimum touch targets on mobile, deterministic keyboard Tab/Enter focus order, and explicit SemanticProperties descriptions on icon-only controls.",
                },
                new TopicItem
                {
                    Text = "Q3 Metrics",
                    Description = "Cohort retention, activation milestones, and net expansion",
                    Context = "Q3 onboarding cohorts reached 74.2% Day-30 retention and 61.3% Day-90 retention, with 112.8% net dollar expansion. Workspaces completing team setup within 48 hours retained 2.1x higher at Day 90.",
                },
                new TopicItem
                {
                    Text = "Customer Onboarding",
                    Description = "Guided workspace setup, sample data, and time-to-value",
                    Context = "The guided onboarding checklist spans 4 milestones: connect data source, invite 2 teammates, configure notification rules, and run first automated report. Average time-to-first-value dropped from 18 minutes to 4.5 minutes.",
                },
            };
        }

        /// <summary>
        /// Creates the collection of supported slash commands.
        /// </summary>
        /// <returns>
        /// A collection of prompt commands used to generate structured responses.
        /// </returns>
        public static ObservableCollection<PromptCommand> CreatePromptCommands()
        {
            return new ObservableCollection<PromptCommand>
            {
                new PromptCommand
                {
                    Name = "summarize",
                    Description = "Enter a #topic or text to condense into key takeaways",
                    Context = "Summarize the referenced topic or content into 3-4 concise bullet points highlighting key facts, metrics, and impact.",
                },
                new PromptCommand
                {
                    Name = "explain",
                    Description = "Ask for a clear, step-by-step explanation of a #topic",
                    Context = "Explain the referenced concept clearly for a cross-functional engineer or product lead, including how it works and why it matters.",
                },
                new PromptCommand
                {
                    Name = "review",
                    Description = "Specify a #topic or change to audit for risks and gaps",
                    Context = "Conduct a structured technical review identifying potential risks, edge cases, security or reliability gaps, and concrete mitigations.",
                },
                new PromptCommand
                {
                    Name = "checklist",
                    Description = "Generate an actionable verification checklist for a #topic",
                    Context = "Produce a practical, numbered verification checklist with clear pass/fail criteria that a team can execute before release.",
                },
                new PromptCommand
                {
                    Name = "compare",
                    Description = "Provide two #topics to compare trade-offs and priorities",
                    Context = "Compare the referenced topics across impact, engineering effort, operational risk, and recommend what to prioritize first.",
                },
                new PromptCommand
                {
                    Name = "draft",
                    Description = "Describe an update or announcement to draft for a #topic",
                    Context = "Draft a crisp, stakeholder-ready update with a clear headline, context summary, and explicit next steps.",
                },
                new PromptCommand
                {
                    Name = "troubleshoot",
                    Description = "Describe a symptom or #topic to diagnose root causes",
                    Context = "Outline the most likely root causes ordered by probability, quick diagnostic checks, and safe remediation steps.",
                },
            };
        }

        /// <summary>
        /// Creates the starter suggestions displayed when the assist view is first loaded.
        /// </summary>
        /// <returns>
        /// A collection of predefined suggestions that guide users on how to use
        /// commands and topic mentions.
        /// </returns>
        public static ObservableCollection<ISuggestion> CreateStarterSuggestions()
        {
            return new ObservableCollection<ISuggestion>
            {
                new AssistSuggestion { Text = "/summarize #Release Notes key updates" },
                new AssistSuggestion { Text = "/review #Authentication token security" },
                new AssistSuggestion { Text = "/checklist #Accessibility before launch" },
                new AssistSuggestion { Text = "/compare #API Rate Limits and #Database Indexing" },
            };
        }

        /// <summary>
        /// Resolves a command and topic mentions from user text.
        /// </summary>
        /// <param name="userText">The user-entered text to evaluate.</param>
        /// <param name="activeCommand">The command to use when the text does not explicitly specify one.</param>
        /// <param name="allTopics">The topics available for mention matching.</param>
        /// <param name="allCommands">The commands available for slash-command matching.</param>
        /// <returns>The resolved command and the topics matched from the user text.</returns>
        public static (PromptCommand? Command, List<TopicItem> Topics) ResolveMentions(string? userText, PromptCommand? activeCommand, IReadOnlyList<TopicItem> allTopics, IReadOnlyList<PromptCommand> allCommands)
        {
            string input = userText ?? string.Empty;
            string trimmed = input.TrimStart();
            PromptCommand? resolvedCommand = null;

            if (trimmed.StartsWith("/", StringComparison.Ordinal))
            {
                int spaceIdx = trimmed.IndexOf(' ');
                string token = (spaceIdx > 1 ? trimmed[1..spaceIdx] : trimmed[1..]).Trim();
                resolvedCommand = allCommands.FirstOrDefault(
                    c => string.Equals(c.Name, token, StringComparison.OrdinalIgnoreCase));
            }

            resolvedCommand ??= activeCommand;

            var matchedTopics = new List<TopicItem>();
            foreach (var topic in allTopics)
            {
                if (!string.IsNullOrWhiteSpace(topic.Text) && input.Contains($"#{topic.Text}", StringComparison.OrdinalIgnoreCase))
                {
                    matchedTopics.Add(topic);
                }
            }

            if (matchedTopics.Count == 0)
            {
                foreach (var topic in allTopics)
                {
                    if (!string.IsNullOrWhiteSpace(topic.Text) && input.Contains(topic.Text, StringComparison.OrdinalIgnoreCase))
                    {
                        matchedTopics.Add(topic);
                    }
                }
            }

            if (matchedTopics.Count == 0)
            {
                string lowered = input.ToLowerInvariant();
                foreach (var topic in allTopics)
                {
                    if (MatchesTopicAlias(GetTopicKey(topic), lowered))
                    {
                        matchedTopics.Add(topic);
                    }
                }
            }

            return (resolvedCommand, matchedTopics);
        }

        /// <summary>
        /// Creates contextual follow-up suggestions based on the resolved command
        /// and matched topics.
        /// </summary>
        /// <param name="resolvedCommand">
        /// The command identified from the user request.
        /// </param>
        /// <param name="matchedTopics">
        /// The topics resolved from the user request.
        /// </param>
        /// <returns>
        /// A collection of follow-up suggestions to continue the conversation.
        /// </returns>
        public static ObservableCollection<ISuggestion> GetFollowUpSuggestions(PromptCommand? resolvedCommand, IReadOnlyList<TopicItem> matchedTopics)
        {
            var suggestions = new ObservableCollection<ISuggestion>();
            string primaryTopic = matchedTopics.Count > 0 ? matchedTopics[0].Text : "Release Notes";
            string secondaryTopic = matchedTopics.Count > 1 ? matchedTopics[1].Text : "Authentication";

            string commandName = resolvedCommand?.Name ?? string.Empty;

            if (!string.Equals(commandName, "summarize", StringComparison.OrdinalIgnoreCase))
            {
                suggestions.Add(new AssistSuggestion { Text = $"/summarize #{primaryTopic}" });
            }

            if (!string.Equals(commandName, "checklist", StringComparison.OrdinalIgnoreCase))
            {
                suggestions.Add(new AssistSuggestion { Text = $"/checklist #{primaryTopic} validation steps" });
            }

            if (!string.Equals(commandName, "compare", StringComparison.OrdinalIgnoreCase))
            {
                suggestions.Add(new AssistSuggestion { Text = $"/compare #{primaryTopic} and #{secondaryTopic}" });
            }

            return suggestions;
        }

        /// <summary>
        /// Generates a response using Azure AI when available, or falls back to
        /// an offline mention-aware response when AI services are unavailable.
        /// </summary>
        /// <param name="azureService">
        /// The Azure AI service used to generate responses.
        /// </param>
        /// <param name="userText">
        /// The original user input.
        /// </param>
        /// <param name="resolvedCommand">
        /// The command resolved from the user input.
        /// </param>
        /// <param name="matchedTopics">
        /// The topics resolved from the user input.
        /// </param>
        /// <returns>
        /// A task that returns the generated response text.
        /// </returns>
        public static async Task<string> BuildResponseAsync(AzureAIService azureService, string userText, PromptCommand? resolvedCommand, IReadOnlyList<TopicItem> matchedTopics)
        {
            if (AzureBaseService.IsCredentialValid && azureService.Client != null)
            {
                try
                {
                    var promptBuilder = new StringBuilder();
                    if (resolvedCommand != null && !string.IsNullOrWhiteSpace(resolvedCommand.Context))
                    {
                        promptBuilder.AppendLine($"Command Instruction (/{resolvedCommand.Name}): {resolvedCommand.Context}");
                    }

                    foreach (var topic in matchedTopics)
                    {
                        promptBuilder.AppendLine($"Topic Context (#{topic.Text}): {topic.Context}");
                    }

                    promptBuilder.AppendLine($"User Request: {userText}");
                    var response = await azureService.Client.GetResponseAsync(promptBuilder.ToString()).ConfigureAwait(true);
                    string text = response.ToString().Trim();
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        return text;
                    }
                }
                catch
                {
                    // Fall back to curated offline mention-aware response below.
                }
            }

            await Task.Delay(700).ConfigureAwait(true);
            return BuildOfflineMentionResponse(userText, resolvedCommand, matchedTopics);
        }

        /// <summary>
        /// Determines whether the specified input contains aliases associated
        /// with a topic identifier.
        /// </summary>
        /// <param name="topicId">
        /// The topic identifier to evaluate.
        /// </param>
        /// <param name="loweredInput">
        /// The normalized user input.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if a matching alias is found; otherwise,
        /// <see langword="false"/>.
        /// </returns>
        private static bool MatchesTopicAlias(string? topicId, string loweredInput)
        {
            return topicId switch
            {
                "release-notes" => loweredInput.Contains("v4.2", StringComparison.Ordinal) || loweredInput.Contains("changelog", StringComparison.Ordinal) || loweredInput.Contains("migration", StringComparison.Ordinal),
                "authentication" => loweredInput.Contains("oauth", StringComparison.Ordinal) || loweredInput.Contains("pkce", StringComparison.Ordinal) || loweredInput.Contains("token", StringComparison.Ordinal) || loweredInput.Contains("auth", StringComparison.Ordinal),
                "api-rate-limits" => loweredInput.Contains("rate limit", StringComparison.Ordinal) || loweredInput.Contains("429", StringComparison.Ordinal) || loweredInput.Contains("quota", StringComparison.Ordinal) || loweredInput.Contains("backoff", StringComparison.Ordinal),
                "database-indexing" => loweredInput.Contains("index", StringComparison.Ordinal) || loweredInput.Contains("n+1", StringComparison.Ordinal) || loweredInput.Contains("latency", StringComparison.Ordinal) || loweredInput.Contains("query", StringComparison.Ordinal),
                "accessibility" => loweredInput.Contains("wcag", StringComparison.Ordinal) || loweredInput.Contains("a11y", StringComparison.Ordinal) || loweredInput.Contains("screen reader", StringComparison.Ordinal) || loweredInput.Contains("contrast", StringComparison.Ordinal),
                "q3-metrics" => loweredInput.Contains("retention", StringComparison.Ordinal) || loweredInput.Contains("expansion", StringComparison.Ordinal) || loweredInput.Contains("cohort", StringComparison.Ordinal),
                "customer-onboarding" => loweredInput.Contains("onboarding", StringComparison.Ordinal) || loweredInput.Contains("time-to-first-value", StringComparison.Ordinal) || loweredInput.Contains("setup", StringComparison.Ordinal),
                _ => false,
            };
        }

        /// <summary>
        /// Removes command and topic mention tokens from the user input and
        /// returns the remaining custom text.
        /// </summary>
        /// <param name="userText">
        /// The original user input.
        /// </param>
        /// <param name="command">
        /// The resolved command.
        /// </param>
        /// <param name="topics">
        /// The resolved topics.
        /// </param>
        /// <returns>
        /// The remaining user text after removing command and topic references.
        /// </returns>
        private static string ExtractRemainingText(string userText, PromptCommand? command, IReadOnlyList<TopicItem> topics)
        {
            string remaining = userText.Trim();
            if (command != null && !string.IsNullOrWhiteSpace(command.Name))
            {
                string prefix = $"/{command.Name}";
                if (remaining.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    remaining = remaining[prefix.Length..].Trim();
                }
            }

            foreach (var topic in topics)
            {
                if (!string.IsNullOrWhiteSpace(topic.Text))
                {
                    remaining = remaining.Replace($"#{topic.Text}", string.Empty, StringComparison.OrdinalIgnoreCase).Trim();
                }
            }

            return remaining;
        }

        /// <summary>
        /// Builds an offline response when Azure AI is unavailable.
        /// </summary>
        /// <param name="userText">
        /// The user input.
        /// </param>
        /// <param name="command">
        /// The resolved command.
        /// </param>
        /// <param name="topics">
        /// The resolved topics.
        /// </param>
        /// <returns>
        /// A formatted response based on the resolved command and topics.
        /// </returns>
        private static string BuildOfflineMentionResponse(string userText, PromptCommand? command, IReadOnlyList<TopicItem> topics)
        {
            string cmdName = command?.Name.ToLowerInvariant() ?? string.Empty;
            string customNotes = ExtractRemainingText(userText, command, topics);

            if (command == null && topics.Count == 0)
            {
                return """
                ### Workspace Assistant Ready
                
                Use **`/` commands** and **`#` topic mentions** together to get structured answers grounded in workspace context:
                
                - **Commands:** `/summarize`, `/explain`, `/review`, `/checklist`, `/compare`, `/draft`, `/troubleshoot`, `/test-cases`
                - **Popular Topics:** `#Release Notes`, `#Authentication`, `#API Rate Limits`, `#Database Indexing`, `#Accessibility`, `#Q3 Metrics`
                
                Try a prompt such as **`/summarize #Release Notes`** or **`/checklist #Authentication`**.
                """;
            }

            if (command == null)
            {
                return BuildTopicOverview(topics);
            }

            return cmdName switch
            {
                "summarize" => BuildSummarizeResponse(topics, customNotes),
                "explain" => BuildExplainResponse(topics, customNotes),
                "review" => BuildReviewResponse(topics, customNotes),
                "checklist" => BuildChecklistResponse(topics),
                "compare" => BuildCompareResponse(topics),
                "draft" => BuildDraftResponse(topics, customNotes),
                "troubleshoot" => BuildTroubleshootResponse(topics, customNotes),
                _ => BuildTopicOverview(topics),
            };
        }

        /// <summary>
        /// Builds an overview response for one or more topics.
        /// </summary>
        /// <param name="topics">
        /// The topics to summarize.
        /// </param>
        /// <returns>
        /// A formatted topic overview.
        /// </returns>
        private static string BuildTopicOverview(IReadOnlyList<TopicItem> topics)
        {
            var sb = new StringBuilder();
            if (topics.Count == 1)
            {
                var topic = topics[0];
                sb.AppendLine($"### {topic.Text}");
                sb.AppendLine();
                sb.AppendLine($"**Scope:** {topic.Description}");
                sb.AppendLine();
                sb.AppendLine(topic.Context);
                sb.AppendLine();
                sb.Append($"_Next step: Try `/summarize #{topic.Text}`, `/checklist #{topic.Text}`, or `/review #{topic.Text}`._");
                return sb.ToString();
            }

            sb.AppendLine("### Workspace Topic Overview");
            sb.AppendLine();
            foreach (var topic in topics)
            {
                sb.AppendLine($"- **{topic.Text}** — {topic.Context}");
            }

            return sb.ToString().TrimEnd();
        }

        /// <summary>
        /// Builds a summary response for the specified topics.
        /// </summary>
        /// <param name="topics">
        /// The topics to summarize.
        /// </param>
        /// <param name="customNotes">
        /// Additional user-provided context.
        /// </param>
        /// <returns>
        /// A formatted summary response.
        /// </returns>
        private static string BuildSummarizeResponse(IReadOnlyList<TopicItem> topics, string customNotes)
        {
            var sb = new StringBuilder();

            if (topics.Count == 0)
            {
                if (!string.IsNullOrWhiteSpace(customNotes))
                {
                    sb.AppendLine("### Summary");
                    sb.AppendLine();
                    sb.AppendLine($"- **Focus:** {customNotes}");
                    sb.AppendLine("- **Core Takeaway:** Captures the primary objective and scope described in your prompt.");
                    sb.AppendLine("- **Recommended Follow-up:** Tag a relevant `#Topic` (such as `#Release Notes` or `#Q3 Metrics`) to pull in verified workspace figures.");
                    return sb.ToString();
                }

                sb.AppendLine("### Workspace Highlights Summary");
                sb.AppendLine();
                sb.AppendLine("- **Release v4.2:** Adds streaming header animations, read-only `SelectedPromptCommand` binding, `#` topic mentions, and `/` slash commands on `.NET 11 MAUI`.");
                sb.AppendLine("- **Authentication & Security:** Enforces OAuth 2.0 PKCE for mobile clients with 15-minute access tokens, keychain-backed rotating refresh tokens, and family revocation.");
                sb.AppendLine("- **Q3 Growth & Retention:** Reached **74.2%** Day-30 retention, **61.3%** Day-90 retention, and **112.8%** net dollar expansion; fast 48-hour team setup drove **2.1x** higher retention.");
                sb.AppendLine();
                sb.Append("_Tip: Mention a `#Topic` such as `/summarize #Release Notes` or `/summarize #Q3 Metrics` to focus on a specific area._");
                return sb.ToString();
            }

            string title = string.Join(", ", topics.Select(t => t.Text));
            sb.AppendLine($"### Summary: {title}");
            sb.AppendLine();
            foreach (var topic in topics)
            {
                foreach (string bullet in GetTopicSummaryBullets(topic))
                {
                    sb.AppendLine($"- {bullet}");
                }
            }

            return sb.ToString().TrimEnd();
        }

        private static string GetTopicKey(TopicItem topic)
        {
            return (topic.Text ?? string.Empty).Trim().ToLowerInvariant().Replace(' ', '-');
        }

        /// <summary>
        /// Retrieves summary bullet points for the specified topic.
        /// </summary>
        /// <param name="topic">
        /// The topic for which summary information is required.
        /// </param>
        /// <returns>
        /// A collection of summary bullet points.
        /// </returns>
        private static IEnumerable<string> GetTopicSummaryBullets(TopicItem topic)
        {
            return GetTopicKey(topic) switch
            {
                "release-notes" => new[]
                {
                    "**New Capabilities:** Streaming header animations, read-only `SelectedPromptCommand` binding, `#` topic autocomplete, and `/` command autocomplete.",
                    "**Breaking & Deprecation Notice:** Deprecated `AssistItemsBehavior` flags are scheduled for removal in v5.0.",
                    "**Platform Requirement:** Applications upgrading to v4.2 must target **.NET 11 MAUI** workloads.",
                },
                "authentication" => new[]
                {
                    "**Sign-In Flow:** Mobile clients authenticate using OAuth 2.0 Authorization Code with PKCE.",
                    "**Token Lifecycle:** Access tokens expire after **15 minutes**; refresh tokens rotate on every use inside platform keychains.",
                    "**Compromise Protection:** Any failed or replayed refresh attempt immediately revokes the entire token family.",
                },
                "api-rate-limits" => new[]
                {
                    "**Plan Quotas:** Sliding window limits allow **120 req/min** (Standard) and **600 req/min** (Enterprise).",
                    "**Throttling Signal:** Burst overages return `HTTP 429` alongside an explicit `Retry-After` header.",
                    "**Client Resilience:** Callers should back off exponentially with jitter rather than retrying immediately.",
                },
                "database-indexing" => new[]
                {
                    "**Index Design:** Tenant-scoped queries require composite `(TenantId, CreatedAt DESC)` indexes.",
                    "**Query Optimization:** Replacing lazy-loaded child queries with batched projections cut **p95 latency from 410ms to 38ms**.",
                },
                "accessibility" => new[]
                {
                    "**Visual Contrast & Touch:** Enforce **4.5:1** minimum text contrast and **44x44px** touch targets on mobile.",
                    "**Assistive Navigation:** Maintain deterministic `Tab`/`Enter` focus order and `SemanticProperties` labels on icon-only controls.",
                },
                "q3-metrics" => new[]
                {
                    "**Retention Performance:** Q3 cohorts achieved **74.2% Day-30** and **61.3% Day-90** retention.",
                    "**Expansion & Activation:** Net dollar expansion reached **112.8%**, and workspaces inviting teammates within **48 hours** retained **2.1x higher**.",
                },
                "customer-onboarding" => new[]
                {
                    "**4-Step Checklist:** Connect a data source, invite 2 teammates, configure notification rules, and run the first automated report.",
                    "**Measured Impact:** Average time-to-first-value improved by **75%** (from **18 min** down to **4.5 min**).",
                },
                _ => new[] { $"**{topic.Text}:** {topic.Context}" },
            };
        }

        /// <summary>
        /// Builds an explanatory response for the specified topics.
        /// </summary>
        /// <param name="topics">
        /// The topics to explain.
        /// </param>
        /// <param name="customNotes">
        /// Additional user-provided context.
        /// </param>
        /// <returns>
        /// A formatted explanation response.
        /// </returns>
        private static string BuildExplainResponse(IReadOnlyList<TopicItem> topics, string customNotes)
        {
            if (topics.Count == 0)
            {
                string subject = string.IsNullOrWhiteSpace(customNotes)
                    ? "how workspace commands and topic mentions work together"
                    : customNotes;

                return $"""
                ### How It Works: {subject}
                
                1. **Select an Intent (`/`):** Typing `/` picks a structured workflow such as `/summarize`, `/review`, or `/checklist`.
                2. **Ground with Context (`#`):** Typing `#` attaches verified workspace knowledge (for example `#Authentication` or `#Release Notes`).
                3. **Generate Actionable Output:** Combining both produces focused, consistent guidance instead of generic responses.
                """;
            }

            var sb = new StringBuilder();
            foreach (var topic in topics)
            {
                sb.AppendLine($"### Understanding {topic.Text}");
                sb.AppendLine();
                sb.AppendLine($"**What it covers:** {topic.Description}");
                sb.AppendLine();
                sb.AppendLine("**How it works in practice:**");
                foreach (string bullet in GetTopicSummaryBullets(topic))
                {
                    sb.AppendLine($"- {bullet}");
                }

                sb.AppendLine();
                sb.AppendLine($"**Why it matters:** Keeps engineering and product decisions aligned around clear standards for {topic.Text.ToLowerInvariant()}.");
                sb.AppendLine();
            }

            return sb.ToString().TrimEnd();
        }

        /// <summary>
        /// Builds a review response that highlights risks, considerations,
        /// and recommendations for the specified topics.
        /// </summary>
        /// <param name="topics">
        /// The topics to review.
        /// </param>
        /// <param name="customNotes">
        /// Additional user-provided context.
        /// </param>
        /// <returns>
        /// A formatted review response.
        /// </returns>
        private static string BuildReviewResponse(IReadOnlyList<TopicItem> topics, string customNotes)
        {
            if (topics.Count == 0)
            {
                string scope = string.IsNullOrWhiteSpace(customNotes) ? "Current Workspace Readiness" : customNotes;
                return $"""
                ### Technical Review: {scope}
                
                **Key Findings:**
                - **Security & Session Hygiene:** Confirm OAuth PKCE verification and refresh-token revocation are enforced on all mobile endpoints.
                - **API & Data Resilience:** Verify HTTP `429` exponential backoff handling and composite query indexing under peak load.
                - **Release Readiness:** Ensure compiler warning gates (`TreatWarningsAsErrors`) and accessibility checks pass before shipping.
                
                _Tip: Add a `#Topic` such as `/review #Authentication` for a domain-specific audit._
                """;
            }

            var sb = new StringBuilder();
            string title = string.Join(", ", topics.Select(t => t.Text));
            sb.AppendLine($"### Technical Review: {title}");
            sb.AppendLine();
            sb.AppendLine("**Baseline Coverage:**");
            foreach (var topic in topics)
            {
                sb.AppendLine($"- **{topic.Text}:** {topic.Context}");
            }

            sb.AppendLine();
            sb.AppendLine("**Risks & Watchouts:**");
            sb.AppendLine("- **Edge-Case Handling:** Verify timeout, invalid payload, and retry limits behave deterministically under load.");
            sb.AppendLine("- **Observability & Rollback:** Confirm structured telemetry alerts and canary rollback criteria are active prior to rollout.");
            return sb.ToString();
        }

        /// <summary>
        /// Builds a verification checklist for the specified topics.
        /// </summary>
        /// <param name="topics">
        /// The topics to validate.
        /// </param>
        /// <returns>
        /// A formatted checklist response.
        /// </returns>
        private static string BuildChecklistResponse(IReadOnlyList<TopicItem> topics)
        {
            var sb = new StringBuilder();
            if (topics.Count == 0)
            {
                sb.AppendLine("### Pre-Release Verification Checklist");
                sb.AppendLine();
                sb.AppendLine("1. **Build & Analyzers:** Confirm zero warnings across Android, iOS, macOS, and Windows targets.");
                sb.AppendLine("2. **Security & Auth:** Verify token expiry, secure storage, and unauthorized access handling.");
                sb.AppendLine("3. **Performance & Limits:** Validate p95 latency targets and HTTP `429` backoff behavior.");
                sb.AppendLine("4. **Accessibility:** Check `4.5:1` contrast, `44x44px` touch targets, and screen reader labels.");
                sb.Append("5. **Sign-Off:** Smoke tests pass in staging and rollback runbook owner is assigned.");
                return sb.ToString();
            }

            string title = string.Join(", ", topics.Select(t => t.Text));
            sb.AppendLine($"### Verification Checklist: {title}");
            sb.AppendLine();
            int step = 1;
            foreach (var topic in topics)
            {
                foreach (string item in GetTopicChecklistItems(topic))
                {
                    sb.AppendLine($"{step++}. {item}");
                }
            }

            sb.Append($"{step}. Record verification results and obtain peer sign-off prior to release.");
            return sb.ToString();
        }

        /// <summary>
        /// Retrieves checklist items associated with the specified topic.
        /// </summary>
        /// <param name="topic">
        /// The topic for which checklist items are required.
        /// </param>
        /// <returns>
        /// A collection of checklist items.
        /// </returns>
        private static IEnumerable<string> GetTopicChecklistItems(TopicItem topic)
        {
            return GetTopicKey(topic) switch
            {
                "accessibility" => new[]
                {
                    "**Color Contrast:** Verify body text and interactive labels meet at least `4.5:1` contrast in light and dark themes.",
                    "**Touch Targets:** Confirm all tappable controls meet the `44x44px` minimum hit area on mobile.",
                    "**Keyboard & Screen Reader:** Test deterministic `Tab`/`Enter` focus order and verify `SemanticProperties` descriptions on icon-only buttons.",
                },
                "authentication" => new[]
                {
                    "**PKCE Challenge:** Confirm `S256` code challenge is validated during every authorization code exchange.",
                    "**Token Storage & Lifetime:** Verify access tokens expire in `15` minutes and refresh tokens reside in secure platform keychains.",
                    "**Revocation Test:** Confirm a replayed or invalid refresh token revokes the active token family immediately.",
                },
                "release-notes" => new[]
                {
                    "**Target Framework:** Verify projects target `.NET 11 MAUI` workloads cleanly.",
                    "**Deprecation Audit:** Confirm deprecated `AssistItemsBehavior` flags are removed or flagged for v5.0 migration.",
                    "**Feature Smoke Test:** Validate `#` topic mentions, `/` slash commands, and streaming header animations.",
                },
                _ => new[]
                {
                    $"**Core Requirement ({topic.Text}):** Verify implementation matches `{topic.Description}`.",
                    $"**Regression & Monitoring:** Confirm telemetry and automated checks cover `{topic.Text}` edge cases.",
                },
            };
        }

        /// <summary>
        /// Builds a comparison response for the specified topics.
        /// </summary>
        /// <param name="topics">
        /// The topics to compare.
        /// </param>
        /// <returns>
        /// A formatted comparison response.
        /// </returns>
        private static string BuildCompareResponse(IReadOnlyList<TopicItem> topics)
        {
            if (topics.Count >= 2)
            {
                var first = topics[0];
                var second = topics[1];
                return $"""
                ### Comparison: {first.Text} vs. {second.Text}
                
                | Dimension | {first.Text} | {second.Text} |
                | :--- | :--- | :--- |
                | **Primary Focus** | {first.Description} | {second.Description} |
                | **Key Benchmark** | {first.Context} | {second.Context} |
                
                **Priority Recommendation:** Address **{first.Text}** first to protect immediate runtime stability and user trust, then schedule **{second.Text}** enhancements in the next sprint cycle.
                """;
            }

            if (topics.Count == 1)
            {
                var topic = topics[0];
                return $"""
                ### Trade-Off Analysis: {topic.Text}
                
                - **Current Baseline:** {topic.Context}
                - **Immediate Impact:** High return on reliability and developer productivity when enforced early.
                - **Recommended Priority:** Keep **{topic.Text}** automated in CI checks so regressions are caught before staging.
                """;
            }

            return """
            ### Comparison: API Rate Limits vs. Database Indexing
            
            | Dimension | #API Rate Limits | #Database Indexing |
            | :--- | :--- | :--- |
            | **Primary Focus** | Burst quotas, `Retry-After`, client backoff | Composite indexes and N+1 query elimination |
            | **Key Benchmark** | 120 req/min (Standard) / 600 req/min (Enterprise) | p95 query latency reduced from 410ms to 38ms |
            
            **Priority Recommendation:** Enforce **#API Rate Limits** first to shield shared capacity from traffic spikes, then roll out **#Database Indexing** optimizations to cut tail latency.
            """;
        }

        /// <summary>
        /// Builds a stakeholder-ready update or announcement draft.
        /// </summary>
        /// <param name="topics">
        /// The topics included in the draft.
        /// </param>
        /// <param name="customNotes">
        /// Additional user-provided context.
        /// </param>
        /// <returns>
        /// A formatted draft response.
        /// </returns>
        private static string BuildDraftResponse(IReadOnlyList<TopicItem> topics, string customNotes)
        {
            if (topics.Count == 0)
            {
                string topicLine = string.IsNullOrWhiteSpace(customNotes) ? "Engineering & Product Update" : customNotes;
                return $"""
                ### Draft Update: {topicLine}
                
                **Highlights:**
                - **Release v4.2:** Mention autocomplete (`#` topics and `/` commands) and streaming UI polish are ready for validation.
                - **Reliability & Security:** OAuth 2.0 PKCE token rotation and API rate-limit backoff protections are active.
                - **Momentum:** Q3 retention stands at **74.2%** (Day 30) with **112.8%** net dollar expansion.
                
                **Next Steps:** Complete staging smoke tests and confirm final release sign-off by Friday.
                """;
            }

            var sb = new StringBuilder();
            string subject = string.Join(" & ", topics.Select(t => t.Text));
            sb.AppendLine($"### Stakeholder Update: {subject}");
            sb.AppendLine();
            sb.AppendLine($"**Subject:** Status & Readiness Update — {subject}");
            sb.AppendLine();
            foreach (var topic in topics)
            {
                sb.AppendLine($"- **{topic.Text}:** {topic.Context}");
            }

            if (!string.IsNullOrWhiteSpace(customNotes))
            {
                sb.AppendLine($"- **Additional Context:** {customNotes}");
            }

            sb.AppendLine();
            sb.Append("**Next Steps:** Confirm milestone owners and review staging validation results ahead of rollout.");
            return sb.ToString();
        }

        /// <summary>
        /// Builds a troubleshooting response that provides diagnostic guidance
        /// and remediation recommendations.
        /// </summary>
        /// <param name="topics">
        /// The topics to troubleshoot.
        /// </param>
        /// <param name="customNotes">
        /// Additional user-provided context.
        /// </param>
        /// <returns>
        /// A formatted troubleshooting response.
        /// </returns>
        private static string BuildTroubleshootResponse(IReadOnlyList<TopicItem> topics, string customNotes)
        {
            if (topics.Count == 0)
            {
                string issue = string.IsNullOrWhiteSpace(customNotes) ? "Service & Client Diagnostics" : customNotes;
                return $"""
                ### Troubleshooting Guide: {issue}
                
                1. **Check Recent Changes:** Inspect recent config, schema, or dependency updates in the staging ring.
                2. **Verify Limits & Auth:** Look for `HTTP 429` throttling responses or expired/revoked OAuth tokens in client logs.
                3. **Mitigate Safely:** Reproduce with verbose telemetry enabled and trigger canary rollback if Sev-1 impact exceeds 5 minutes.
                """;
            }

            var sb = new StringBuilder();
            string title = string.Join(", ", topics.Select(t => t.Text));
            sb.AppendLine($"### Diagnostic Triage: {title}");
            sb.AppendLine();
            foreach (var topic in topics)
            {
                sb.AppendLine($"- **Inspect {topic.Text} Configuration:** Verify runtime settings align with `{topic.Description}`.");
                sb.AppendLine($"- **Baseline Check:** {topic.Context}");
            }

            sb.AppendLine();
            sb.Append("**Remediation Step:** Reproduce in staging with diagnostic logging enabled before promoting a targeted fix.");
            return sb.ToString();
        }
    }
}