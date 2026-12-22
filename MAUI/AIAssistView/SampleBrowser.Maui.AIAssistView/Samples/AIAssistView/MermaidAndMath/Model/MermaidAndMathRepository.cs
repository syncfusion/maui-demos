using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Microsoft.Extensions.AI;
using Syncfusion.Maui.AIAssistView;
using ISuggestion = Syncfusion.Maui.AIAssistView.ISuggestion;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Represents a single response produced for a user prompt.
    /// </summary>
    internal sealed record AssistResponse(string Text, bool ContainsMermaid);

    /// <summary>
    /// Provides curated Mermaid diagram and LaTeX math equation examples and responses
    /// for the Mermaid and Math Equations sample.
    /// </summary>
    internal static class MermaidAndMathRepository
    {

        /// <summary>
        /// Creates the starter suggestions displayed when the assist view loads.
        /// </summary>
        /// <returns>
        /// A collection of predefined Mermaid and mathematical equation prompts.
        /// </returns>
        public static ObservableCollection<ISuggestion> CreateStarterSuggestions()
        {
            return new ObservableCollection<ISuggestion>
            {
                new AssistSuggestion { Text = "Draw a flowchart for quadratic root classification" },
                new AssistSuggestion { Text = "Show the quadratic formula and discriminant math equations" },
                new AssistSuggestion { Text = "Generate an OAuth 2.0 authentication flowchart" },
                new AssistSuggestion { Text = "Explain normal distribution and Z-score equations" },
                new AssistSuggestion { Text = "Show gradient descent with flowchart and math equations" },
                new AssistSuggestion { Text = "Visualize binary search with flowchart and complexity math" },
            };
        }

        /// <summary>
        /// Creates contextual follow-up suggestions based on the user's last prompt.
        /// </summary>
        /// <param name="prompt">
        /// The most recent user prompt.
        /// </param>
        /// <returns>
        /// A collection of suggested follow-up prompts.
        /// </returns>
        public static ObservableCollection<ISuggestion> GetFollowUpSuggestions(string? prompt)
        {
            string normalized = (prompt ?? string.Empty).ToLowerInvariant();
            var list = new ObservableCollection<ISuggestion>();

            if (!normalized.Contains("quadratic root", StringComparison.Ordinal))
            {
                list.Add(new AssistSuggestion { Text = "Draw a flowchart for quadratic root classification" });
            }

            if (!normalized.Contains("quadratic formula", StringComparison.Ordinal))
            {
                list.Add(new AssistSuggestion { Text = "Show the quadratic formula and discriminant math equations" });
            }

            if (!normalized.Contains("oauth", StringComparison.Ordinal))
            {
                list.Add(new AssistSuggestion { Text = "Generate an OAuth 2.0 authentication flowchart" });
            }

            if (!normalized.Contains("normal", StringComparison.Ordinal))
            {
                list.Add(new AssistSuggestion { Text = "Explain normal distribution and Z-score equations" });
            }

            if (!normalized.Contains("gradient", StringComparison.Ordinal))
            {
                list.Add(new AssistSuggestion { Text = "Show gradient descent with flowchart and math equations" });
            }

            return list;
        }

        /// <summary>
        /// Generates a Mermaid diagram response, mathematical equation response,
        /// or a combined response using Azure AI when available.
        /// Falls back to predefined offline responses when AI services are unavailable.
        /// </summary>
        /// <param name="azureService">
        /// The Azure AI service used to generate responses.
        /// </param>
        /// <param name="userPrompt">
        /// The user prompt used to determine the response content.
        /// </param>
        /// <returns>
        /// A task that returns an <see cref="AssistResponse"/> containing the
        /// generated content and Mermaid diagram information.
        /// </returns>
        public static async Task<AssistResponse> BuildResponseAsync(AzureAIService azureService, string userPrompt)
        {
            if (AzureBaseService.IsCredentialValid && azureService.Client != null)
            {
                try
                {
                    bool wantsMermaid = ContainsMermaidIntent(userPrompt);
                    bool wantsMath = ContainsMathIntent(userPrompt);
                    string aiInstruction;

                    if (wantsMermaid && wantsMath)
                    {
                        aiInstruction = $"Return a single Markdown response combining concise LaTeX math equations ($...$ and $$...$$) and one valid Mermaid flowchart enclosed in ```mermaid and ``` tags.\n\nPrompt: {userPrompt}";
                    }
                    else if (wantsMermaid)
                    {
                        aiInstruction = $"Return ONLY valid Mermaid flowchart code enclosed in ```mermaid and ``` tags with no surrounding text.\n\nPrompt: {userPrompt}";
                    }
                    else
                    {
                        aiInstruction = $"Answer using clean Markdown and LaTeX math equations ($...$ for inline and $$...$$ for display blocks).\n\nPrompt: {userPrompt}";
                    }

                    var chatResponse = await azureService.Client.GetResponseAsync(aiInstruction).ConfigureAwait(true);
                    string result = chatResponse.ToString().Trim();
                    if (!string.IsNullOrWhiteSpace(result))
                    {
                        bool containsMermaid = result.Contains("```mermaid", StringComparison.OrdinalIgnoreCase);
                        return new AssistResponse(result, containsMermaid);
                    }
                }
                catch
                {
                    // Fall back to curated offline Mermaid + Math responses below.
                }
            }

            await Task.Delay(700).ConfigureAwait(true);
            return GetOfflineResponse(userPrompt);
        }

        /// <summary>
        /// Determines whether the specified prompt requests Mermaid diagram content.
        /// </summary>
        /// <param name="prompt">
        /// The user prompt to evaluate.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if a Mermaid diagram is requested; otherwise,
        /// <see langword="false"/>.
        /// </returns>
        private static bool ContainsMermaidIntent(string? prompt)
        {
            string query = (prompt ?? string.Empty).ToLowerInvariant();
            return query.Contains("mermaid", StringComparison.Ordinal)
                || query.Contains("flowchart", StringComparison.Ordinal)
                || query.Contains("diagram", StringComparison.Ordinal)
                || query.Contains("workflow", StringComparison.Ordinal);
        }

        /// <summary>
        /// Determines whether the specified prompt requests mathematical content.
        /// </summary>
        /// <param name="prompt">
        /// The user prompt to evaluate.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if mathematical equations are requested; otherwise,
        /// <see langword="false"/>.
        /// </returns>
        private static bool ContainsMathIntent(string? prompt)
        {
            string query = (prompt ?? string.Empty).ToLowerInvariant();
            return query.Contains("math", StringComparison.Ordinal)
                || query.Contains("equation", StringComparison.Ordinal)
                || query.Contains("formula", StringComparison.Ordinal)
                || query.Contains("complexity", StringComparison.Ordinal)
                || query.Contains("z-score", StringComparison.Ordinal);
        }

        /// <summary>
        /// Combines mathematical content and a Mermaid diagram into a single response.
        /// </summary>
        /// <param name="mathContent">
        /// The mathematical content.
        /// </param>
        /// <param name="mermaidDiagram">
        /// The Mermaid diagram content.
        /// </param>
        /// <returns>
        /// An <see cref="AssistResponse"/> containing the combined content.
        /// </returns>
        private static AssistResponse CombineMathAndMermaid(string mathContent, string mermaidDiagram)
        {
            return new AssistResponse(string.Concat(mathContent.TrimEnd(), "\n\n", mermaidDiagram.Trim()), true);
        }

        /// <summary>
        /// Creates an offline response based on the specified user prompt.
        /// </summary>
        /// <param name="userPrompt">
        /// The user prompt used to determine the response.
        /// </param>
        /// <returns>
        /// An <see cref="AssistResponse"/> containing predefined Mermaid diagrams,
        /// mathematical equations, or both.
        /// </returns>
        private static AssistResponse GetOfflineResponse(string userPrompt)
        {
            string query = (userPrompt ?? string.Empty).ToLowerInvariant();

            if (query.Contains("quadratic root", StringComparison.Ordinal) ||
                (query.Contains("quadratic", StringComparison.Ordinal) && ContainsMermaidIntent(query) && !query.Contains("formula", StringComparison.Ordinal)))
            {
                return new AssistResponse(GetQuadraticFlowchart(), true);
            }

            if (query.Contains("quadratic", StringComparison.Ordinal) ||
                query.Contains("discriminant", StringComparison.Ordinal))
            {
                return ContainsMermaidIntent(query)
                    ? CombineMathAndMermaid(GetQuadraticMath(), GetQuadraticFlowchart())
                    : new AssistResponse(GetQuadraticMath(), false);
            }

            if (query.Contains("oauth", StringComparison.Ordinal) ||
                query.Contains("auth", StringComparison.Ordinal))
            {
                return (query.Contains("math", StringComparison.Ordinal) || query.Contains("ttl", StringComparison.Ordinal))
                    ? CombineMathAndMermaid(GetOAuthMath(), GetOAuthFlowchart())
                    : new AssistResponse(GetOAuthFlowchart(), true);
            }

            if (query.Contains("normal", StringComparison.Ordinal) ||
                query.Contains("gaussian", StringComparison.Ordinal) ||
                query.Contains("z-score", StringComparison.Ordinal) ||
                query.Contains("statistics", StringComparison.Ordinal))
            {
                return ContainsMermaidIntent(query)
                    ? CombineMathAndMermaid(GetNormalDistributionMath(), GetNormalDistributionFlowchart())
                    : new AssistResponse(GetNormalDistributionMath(), false);
            }

            if (query.Contains("binary search", StringComparison.Ordinal) ||
                query.Contains("complexity", StringComparison.Ordinal) ||
                query.Contains("algorithm", StringComparison.Ordinal))
            {
                return (query.Contains("math", StringComparison.Ordinal) || query.Contains("complexity", StringComparison.Ordinal))
                    ? CombineMathAndMermaid(GetBinarySearchMath(), GetBinarySearchFlowchart())
                    : new AssistResponse(GetBinarySearchFlowchart(), true);
            }

            if (query.Contains("gradient", StringComparison.Ordinal) ||
                query.Contains("descent", StringComparison.Ordinal) ||
                query.Contains("loss", StringComparison.Ordinal))
            {
                if (ContainsMermaidIntent(query) && (query.Contains("math", StringComparison.Ordinal) || query.Contains("equation", StringComparison.Ordinal)))
                {
                    return CombineMathAndMermaid(GetGradientDescentMath(), GetGradientDescentFlowchart());
                }

                return ContainsMermaidIntent(query)
                    ? new AssistResponse(GetGradientDescentFlowchart(), true)
                    : new AssistResponse(GetGradientDescentMath(), false);
            }

            if (query.Contains("bayes", StringComparison.Ordinal) ||
                query.Contains("probability", StringComparison.Ordinal))
            {
                return CombineMathAndMermaid(GetBayesTheoremMath(), GetBayesFlowchart());
            }

            if (ContainsMermaidIntent(query))
            {
                return new AssistResponse(GetServiceArchitectureFlowchart(), true);
            }

            return CombineMathAndMermaid(
                GetServiceAvailabilityMath(userPrompt ?? string.Empty),
                GetServiceArchitectureFlowchart());
        }

        /// <summary>
        /// Creates a Mermaid flowchart for quadratic root classification.
        /// </summary>
        /// <returns>
        /// A Mermaid flowchart describing quadratic root evaluation.
        /// </returns>
        private static string GetQuadraticFlowchart()
        {
            return """
            ```mermaid
            flowchart TD
                A([Input a, b, c]) --> B["Compute Discriminant<br/>D = b^2 - 4ac"]
                B --> C{D > 0?}
                C -- Yes --> D[Two Distinct Real Roots]
                C -- No --> E{D == 0?}
                E -- Yes --> F[One Repeated Real Root]
                E -- No --> G[Two Complex Conjugate Roots]
            ```
            """;
        }

        /// <summary>
        /// Creates mathematical equations describing the quadratic formula
        /// and discriminant.
        /// </summary>
        /// <returns>
        /// Formatted mathematical content.
        /// </returns>
        private static string GetQuadraticMath()
        {
            return """
            ### Quadratic Formula & Discriminant
            
            For any quadratic equation $ax^2 + bx + c = 0$ where $a \neq 0$, the roots are:
            
            $$
            x = \frac{-b \pm \sqrt{b^2 - 4ac}}{2a}
            $$
            
            The discriminant $\Delta = b^2 - 4ac$ determines the root classification:
            - $\Delta > 0$: Two distinct real roots
            - $\Delta = 0$: One repeated real root $x = -\frac{b}{2a}$
            - $\Delta < 0$: Two complex conjugate roots
            """;
        }

        /// <summary>
        /// Creates a Mermaid flowchart that illustrates the OAuth 2.0 PKCE authentication flow.
        /// </summary>
        /// <returns>
        /// OAuth authentication Mermaid diagram content.
        /// </returns>
        private static string GetOAuthFlowchart()
        {
            return """
            ```mermaid
            flowchart TD
                A([Mobile Client]) --> B["Generate PKCE Challenge<br/>SHA256(code_verifier)"]
                B --> C[Request Authorization Code]
                C --> D{User Approved?}
                D -- No --> E([Access Denied])
                D -- Yes --> F[Receive Auth Code]
                F --> G["Exchange Code + Verifier<br/>POST /oauth/token"]
                G --> H[Issue Access + Refresh Tokens]
                H --> I([Call Protected Resource API])
            ```
            """;
        }

        /// <summary>
        /// Creates mathematical equations related to OAuth 2.0 PKCE generation
        /// and token refresh timing.
        /// </summary>
        /// <returns>
        /// Formatted mathematical content.
        /// </returns>
        private static string GetOAuthMath()
        {
            return """
            ### OAuth 2.0 PKCE & Token Refresh Timing
            
            PKCE derives the challenge $c$ from a random verifier $v$:
            
            $$
            c = \text{Base64Url}\!\left(\text{SHA256}(v)\right)
            $$
            
            Proactive token refresh at fraction $\alpha \in (0, 1)$ of access token lifetime $T_{\text{access}}$ triggers at:
            
            $$
            t_{\text{refresh}} = t_{\text{issued}} + \alpha \cdot T_{\text{access}}
            $$
            """;
        }

        /// <summary>
        /// Creates mathematical equations describing the normal distribution
        /// and Z-score standardization.
        /// </summary>
        /// <returns>
        /// Formatted mathematical content.
        /// </returns>
        private static string GetNormalDistributionMath()
        {
            return """
            ### Normal Distribution & Z-Score Standardization
            
            A continuous random variable $X \sim \mathcal{N}(\mu, \sigma^2)$ has probability density function:
            
            $$
            f(x) = \frac{1}{\sigma\sqrt{2\pi}} \exp\!\left(-\frac{(x - \mu)^2}{2\sigma^2}\right)
            $$
            
            Standardizing an observation $x$ into a Z-score yields $Z \sim \mathcal{N}(0, 1)$:
            
            $$
            z = \frac{x - \mu}{\sigma}
            $$
            """;
        }

        /// <summary>
        /// Creates a Mermaid flowchart that illustrates Z-score calculation.
        /// </summary>
        /// <returns>
        /// Normal distribution Mermaid diagram content.
        /// </returns>
        private static string GetNormalDistributionFlowchart()
        {
            return """
            ```mermaid
            flowchart LR
                A([Raw Value x]) --> B["Center Value<br/>x - mu"]
                B --> C["Normalize by Std Dev<br/>z = (x - mu) / sigma"]
                C --> D{Abs z <= 1.96?}
                D -- Yes --> E[Within 95% Interval]
                D -- No --> F[Statistical Outlier]
            ```
            """;
        }

        /// <summary>
        /// Creates mathematical equations describing binary search complexity.
        /// </summary>
        /// <returns>
        /// Formatted mathematical content.
        /// </returns>
        private static string GetBinarySearchMath()
        {
            return """
            ### Binary Search Time Complexity
            
            Halving the search interval $[L, R]$ at each step gives the recurrence:
            
            $$
            T(n) = T\!\left(\frac{n}{2}\right) + O(1) \implies T(n) = O(\log_2 n)
            $$
            
            Overflow-safe midpoint calculation:
            
            $$
            \text{mid} = L + \left\lfloor \frac{R - L}{2} \right\rfloor
            $$
            """;
        }

        /// <summary>
        /// Creates a Mermaid flowchart that illustrates the binary search algorithm.
        /// </summary>
        /// <returns>
        /// Binary search Mermaid diagram content.
        /// </returns>
        private static string GetBinarySearchFlowchart()
        {
            return """
            ```mermaid
            flowchart TD
                A(["Start L = 0, R = n - 1"]) --> B{L <= R?}
                B -- No --> C([Return Not Found])
                B -- Yes --> D["mid = L + (R - L) / 2"]
                D --> E{MidValue == Target?}
                E -- Yes --> F([Return mid])
                E -- No --> G{MidValue < Target?}
                G -- Yes --> H[L = mid + 1]
                G -- No --> I[R = mid - 1]
                H --> B
                I --> B
            ```
            """;
        }

        /// <summary>
        /// Creates mathematical equations describing the gradient descent algorithm.
        /// </summary>
        /// <returns>
        /// Formatted mathematical content.
        /// </returns>
        private static string GetGradientDescentMath()
        {
            return """
            ### Gradient Descent Optimization
            
            Mean Squared Error loss over $n$ samples:
            
            $$
            \mathcal{L}(\theta) = \frac{1}{n} \sum_{i=1}^{n} \left(y_i - \hat{y}_i\right)^2
            $$
            
            Parameter update with learning rate $\eta > 0$:
            
            $$
            \theta_{t+1} = \theta_t - \eta \, \nabla_{\theta}\mathcal{L}(\theta_t)
            $$
            """;
        }

        /// <summary>
        /// Creates a Mermaid flowchart that illustrates the gradient descent workflow.
        /// </summary>
        /// <returns>
        /// Gradient descent Mermaid diagram content.
        /// </returns>
        private static string GetGradientDescentFlowchart()
        {
            return """
            ```mermaid
            flowchart TD
                A([Initialize Weights]) --> B[Compute Predictions]
                B --> C[Evaluate Loss L]
                C --> D["Compute Gradient dL/dw"]
                D --> E["Update Weights<br/>w = w - lr * grad"]
                E --> F{Converged?}
                F -- No --> B
                F -- Yes --> G([Return Optimal Weights])
            ```
            """;
        }

        /// <summary>
        /// Creates mathematical equations describing Bayes' theorem.
        /// </summary>
        /// <returns>
        /// Formatted mathematical content.
        /// </returns>
        private static string GetBayesTheoremMath()
        {
            return """
            ### Bayes' Theorem & Posterior Probability
            
            Bayes' theorem updates prior belief $P(A)$ given evidence $B$:
            
            $$
            P(A \mid B) = \frac{P(B \mid A) \, P(A)}{P(B)}
            $$
            
            Total probability over complementary hypotheses $A$ and $\neg A$:
            
            $$
            P(B) = P(B \mid A)\,P(A) + P(B \mid \neg A)\,P(\neg A)
            $$
            """;
        }

        /// <summary>
        /// Creates a Mermaid flowchart that illustrates Bayesian probability updates.
        /// </summary>
        /// <returns>
        /// Bayes theorem Mermaid diagram content.
        /// </returns>
        private static string GetBayesFlowchart()
        {
            return """
            ```mermaid
            flowchart TD
                A([Prior Belief]) --> B{Hypothesis A True?}
                B -- Yes --> C["True Positive<br/>P(B given A)"]
                B -- No --> D["False Positive<br/>P(B given not A)"]
                C --> E["Compute Posterior<br/>P(A given B)"]
                D --> E
            ```
            """;
        }

        /// <summary>
        /// Creates an availability model using mathematical equations
        /// for the specified user scenario.
        /// </summary>
        /// <param name="userPrompt">
        /// The scenario provided by the user.
        /// </param>
        /// <returns>
        /// Formatted availability equations.
        /// </returns>
        private static string GetServiceAvailabilityMath(string userPrompt)
        {
            string template = """
            ### System Availability Model
            
            For **__USER_QUERY__**, parallel availability across $k$ independent replicas each with availability $a \in (0, 1)$ is:
            
            $$
            A_{\text{parallel}} = 1 - (1 - a)^k
            $$
            
            For two sequential stages with availability $A_1$ and $A_2$, end-to-end availability is:
            
            $$
            A_{\text{total}} = A_1 \times A_2
            $$
            """;

            return template.Replace("__USER_QUERY__", userPrompt.Trim(), StringComparison.Ordinal);
        }

        /// <summary>
        /// Creates a Mermaid flowchart that illustrates a distributed service architecture.
        /// </summary>
        /// <returns>
        /// Service architecture Mermaid diagram content.
        /// </returns>
        private static string GetServiceArchitectureFlowchart()
        {
            return """
            ```mermaid
            flowchart LR
                Client([Client]) --> LB[Load Balancer]
                LB --> Node1[API Replica 1]
                LB --> Node2[API Replica 2]
                Node1 --> Cache[Redis Cache]
                Node2 --> Cache
                Cache --> DB[Primary Database]
            ```
            """;
        }
    }
}
