using System;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Supplies the sample generative UI blocks: the suggestions shown in the header and the
    /// block that answers each of them.
    /// </summary>
    /// <remarks>
    /// Each block is a flat list of instances with one root, exactly as the control expects.
    /// Because the block is data, it can be replaced by a provider that streams the same
    /// shape, without changing the view or the catalog.
    /// </remarks>
    internal static class GenerativeUiSampleProvider
    {
        #region Constants

        /// <summary>
        /// The prose shown above a block when the AI service is not connected.
        /// </summary>
        private const string OfflineProse = "Here is the requested view.";

        #endregion

        #region Internal Properties

        /// <summary>
        /// Gets the suggestions that start a request which answers with a block.
        /// </summary>
        internal static string[] Prompts { get; } =
        {
            "Create a data form for Employee Leave Request",
            "Create a Scrum Dashboard with velocity, capacity, risks and team tasks",
            "Create a Customer Feedback Survey form",
            "Create a Project Status Report",
        };

        /// <summary>
        /// Gets the introductory line shown above a block when the AI service is not connected.
        /// </summary>
        internal static string OfflineMessage => OfflineProse;

        #endregion

        #region Internal Methods

        /// <summary>
        /// Creates the block that answers <paramref name="prompt"/>, when the prompt asks for one.
        /// </summary>
        /// <param name="prompt">The text the user sent.</param>
        /// <param name="title">The title of the block, used as its accessible name.</param>
        /// <param name="block">The block description.</param>
        /// <returns><c>true</c> when the prompt maps to a block.</returns>
        internal static bool TryCreateBlock(string prompt, out string title, out GenerativeUiBlockDescription block)
        {
            title = string.Empty;
            block = new GenerativeUiBlockDescription();

            if (string.IsNullOrWhiteSpace(prompt))
            {
                return false;
            }

            var text = prompt.ToLowerInvariant();
            if (text.Contains("leave"))
            {
                title = "Employee leave request";
                block = CreateLeaveRequestForm();
                return true;
            }

            if (text.Contains("scrum") || text.Contains("sprint") || text.Contains("velocity"))
            {
                title = "Sprint dashboard";
                block = CreateSprintDashboard();
                return true;
            }

            if (text.Contains("feedback") || text.Contains("survey"))
            {
                title = "Customer feedback survey";
                block = CreateFeedbackSurvey();
                return true;
            }

            if (text.Contains("project") || text.Contains("status"))
            {
                title = "Project status report";
                block = CreateProjectStatusReport();
                return true;
            }

            return false;
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Creates the employee leave request form.
        /// </summary>
        /// <returns>The block description.</returns>
        private static GenerativeUiBlockDescription CreateLeaveRequestForm()
        {
            return new GenerativeUiBlockDescription
            {
                RootId = "root",
                IsComplete = true,
                FallbackText = "Employee leave request form: employee name, leave type, duration, start date and reason, with a submit request button.",
                Components =
                {
                    Column("root", "title", "intro", "name", "type", "duration", "start", "reason", "rule", "submit"),
                    Leaf("title", GenerativeUiCatalog.HeadingType, "Employee leave request"),
                    Leaf("intro", GenerativeUiCatalog.TextType, "Fill in the details below and submit the request to your manager."),
                    Leaf("name", GenerativeUiCatalog.FieldType, "Employee name", ("label", "Employee name"), ("placeholder", "Full name"), ("path", "employee.name")),
                    Leaf("type", GenerativeUiCatalog.FieldType, "Leave type", ("label", "Leave type"), ("placeholder", "Annual, sick or unpaid"), ("path", "leave.type")),
                    Leaf("duration", GenerativeUiCatalog.ChoiceType, "Duration", ("label", "Duration"), ("items", new[] { "1 day", "3 days", "5 days", "10 days" }), ("path", "leave.duration")),
                    Leaf("start", GenerativeUiCatalog.FieldType, "Start date", ("label", "Start date"), ("placeholder", "YYYY-MM-DD"), ("path", "leave.start")),
                    Leaf("reason", GenerativeUiCatalog.FieldType, "Reason", ("label", "Reason"), ("placeholder", "Why do you need this leave?"), ("path", "leave.reason")),
                    Leaf("rule", GenerativeUiCatalog.DividerType, null),
                    Leaf("submit", GenerativeUiCatalog.ButtonType, "Submit request", ("text", "Submit request"), ("action", "submit")),
                },
            };
        }

        /// <summary>
        /// Creates the sprint dashboard.
        /// </summary>
        /// <returns>The block description.</returns>
        private static GenerativeUiBlockDescription CreateSprintDashboard()
        {
            return new GenerativeUiBlockDescription
            {
                RootId = "root",
                IsComplete = true,
                FallbackText = "Sprint 24.3 dashboard: velocity 34 points, capacity used 88 percent, 2 open risks and 18 team tasks.",
                Components =
                {
                    Column("root", "title", "velocity", "capacity", "risks", "tasks", "confidence", "rule", "refresh"),
                    Leaf("title", GenerativeUiCatalog.HeadingType, "Sprint 24.3 dashboard"),
                    Leaf("velocity", GenerativeUiCatalog.StatType, "34 points", ("label", "Sprint velocity"), ("value", "34 points")),
                    Leaf("capacity", GenerativeUiCatalog.StatType, "88%", ("label", "Capacity used"), ("value", "88%")),
                    Leaf("risks", GenerativeUiCatalog.StatType, "2", ("label", "Open risks"), ("value", "2")),
                    Leaf("tasks", GenerativeUiCatalog.StatType, "18", ("label", "Team tasks"), ("value", "18")),
                    Leaf("confidence", GenerativeUiCatalog.RatingType, "Confidence", ("label", "Confidence in the sprint goal"), ("count", 5), ("value", 4), ("path", "sprint.confidence")),
                    Leaf("rule", GenerativeUiCatalog.DividerType, null),
                    Leaf("refresh", GenerativeUiCatalog.ButtonType, "Refresh dashboard", ("text", "Refresh dashboard"), ("action", "refresh")),
                },
            };
        }

        /// <summary>
        /// Creates the customer feedback survey.
        /// </summary>
        /// <returns>The block description.</returns>
        private static GenerativeUiBlockDescription CreateFeedbackSurvey()
        {
            return new GenerativeUiBlockDescription
            {
                RootId = "root",
                IsComplete = true,
                FallbackText = "Customer feedback survey: an overall experience rating and two open questions about what went well and what can improve.",
                Components =
                {
                    Column("root", "title", "intro", "score", "good", "improve", "rule", "send"),
                    Leaf("title", GenerativeUiCatalog.HeadingType, "Customer feedback survey"),
                    Leaf("intro", GenerativeUiCatalog.TextType, "Your answers help the team improve the next release."),
                    Leaf("score", GenerativeUiCatalog.RatingType, "Overall experience", ("label", "Overall experience"), ("count", 5), ("value", 3), ("path", "survey.score")),
                    Leaf("good", GenerativeUiCatalog.FieldType, "What did we do well?", ("label", "What did we do well?"), ("placeholder", "Tell us what worked"), ("path", "survey.good")),
                    Leaf("improve", GenerativeUiCatalog.FieldType, "What can we improve?", ("label", "What can we improve?"), ("placeholder", "Tell us what to change"), ("path", "survey.improve")),
                    Leaf("rule", GenerativeUiCatalog.DividerType, null),
                    Leaf("send", GenerativeUiCatalog.ButtonType, "Send feedback", ("text", "Send feedback"), ("action", "submit")),
                },
            };
        }

        /// <summary>
        /// Creates the project status report.
        /// </summary>
        /// <returns>The block description.</returns>
        private static GenerativeUiBlockDescription CreateProjectStatusReport()
        {
            return new GenerativeUiBlockDescription
            {
                RootId = "root",
                IsComplete = true,
                FallbackText = "Project Atlas status report: 72 percent complete, on schedule, 91 percent of the budget used, and an update status control.",
                Components =
                {
                    Column("root", "title", "summary", "progress", "schedule", "budget", "update", "log"),
                    Leaf("title", GenerativeUiCatalog.HeadingType, "Project Atlas status"),
                    Leaf("summary", GenerativeUiCatalog.TextType, "Three of four milestones are closed. The last milestone is in review."),
                    Leaf("progress", GenerativeUiCatalog.StatType, "72%", ("label", "Complete"), ("value", "72%")),
                    Leaf("schedule", GenerativeUiCatalog.StatType, "On track", ("label", "Schedule"), ("value", "On track")),
                    Leaf("budget", GenerativeUiCatalog.StatType, "91% used", ("label", "Budget"), ("value", "91% used")),
                    Leaf("update", GenerativeUiCatalog.ChoiceType, "New status", ("label", "New status"), ("items", new[] { "On track", "At risk", "Delayed" }), ("path", "project.status")),
                    Leaf("log", GenerativeUiCatalog.ButtonType, "Log status update", ("text", "Log status update"), ("action", "submit")),
                },
            };
        }

        /// <summary>
        /// Creates an instance that has children.
        /// </summary>
        /// <param name="id">The instance id.</param>
        /// <param name="children">The ids of the children.</param>
        /// <returns>The instance.</returns>
        private static GenerativeUiComponent Column(string id, params string[] children)
        {
            var component = new GenerativeUiComponent { Id = id, Type = GenerativeUiCatalog.ColumnType };
            foreach (var child in children)
            {
                component.Children.Add(child);
            }

            return component;
        }

        /// <summary>
        /// Creates an instance without children.
        /// </summary>
        /// <param name="id">The instance id.</param>
        /// <param name="type">The catalog type name.</param>
        /// <param name="text">The plain text of the instance, which also feeds the text alternative.</param>
        /// <param name="properties">The remaining declarative properties.</param>
        /// <returns>The instance.</returns>
        private static GenerativeUiComponent Leaf(string id, string type, string? text, params (string Key, object? Value)[] properties)
        {
            var component = new GenerativeUiComponent { Id = id, Type = type, Text = text };
            foreach (var property in properties)
            {
                component.Properties[property.Key] = property.Value;
            }

            return component;
        }

        #endregion
    }
}
