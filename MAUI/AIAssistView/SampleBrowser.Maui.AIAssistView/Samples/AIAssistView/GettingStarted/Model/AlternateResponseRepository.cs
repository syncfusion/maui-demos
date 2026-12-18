using System.Net;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Offline alternate responses used by the Retry button in the Getting Started sample.
    /// Each topic has four alternates, each with its own title and content;
    /// prompts without a dedicated topic use generated alternates.
    /// </summary>
    internal static class AlternateResponseRepository
    {
        public const int AlternatesPerResponse = 4;

        // Order matters: the first keyword found in the request text wins.
        private static readonly (string Keyword, string[] Alternates)[] Topics = new (string, string[])[]
        {
            ("active listening", new[]
            {
                "<b>Active Listening: Full Attention</b><br>The listener gives full attention, avoids interrupting, and confirms understanding by paraphrasing what was said.",
                "<b>Active Listening: Body Language and Questions</b><br>It uses eye contact, nodding, and follow-up questions to show the speaker that their message is being received.",
                "<b>Active Listening: Building Trust</b><br>By reflecting feelings and facts back to the speaker, active listening reduces misunderstandings and builds trust.",
                "<b>Active Listening: When to Use It</b><br>It is most useful in coaching, negotiations, and conflict resolution, where details and emotions both matter.",
            }),
            ("passive listening", new[]
            {
                "<b>Passive Listening: Receiving Information</b><br>The listener receives the message without responding, as when hearing a lecture, a broadcast, or an announcement.",
                "<b>Passive Listening: Best Situations</b><br>It is suited to situations where the speaker needs no feedback and the goal is simply to take in information.",
                "<b>Passive Listening: Limitations</b><br>Because the listener gives little feedback, details can be missed, so it works best for low-stakes information.",
                "<b>Passive Listening: Letting Someone Vent</b><br>It can be a respectful way to let someone vent, but it should lead to active listening when action is needed.",
            }),
            ("different perspective", new[]
            {
                "<b>Different Perspective: Hidden Assumptions</b><br>Looking at a problem through another person's role or experience reveals assumptions you did not know you had.",
                "<b>Different Perspective: Diverse Teams</b><br>Teams with varied backgrounds spot risks and opportunities that a single viewpoint would overlook.",
                "<b>Different Perspective: Restating the Problem</b><br>Ask each participant to restate the problem in their own words to expose alternative framings.",
                "<b>Different Perspective: Balanced Decisions</b><br>Considering customer, developer, and business viewpoints together leads to more balanced decisions.",
            }),
            ("more ideas", new[]
            {
                "<b>More Ideas: Aim for Quantity</b><br>Set a quantity goal first; a long list of rough ideas makes it easier to find a few strong ones.",
                "<b>More Ideas: Defer Judgment</b><br>Defer judgment during idea generation so people feel free to share unusual suggestions.",
                "<b>More Ideas: Combine Concepts</b><br>Combine two unrelated ideas from the list to create a new option neither would have produced alone.",
                "<b>More Ideas: Remove a Constraint</b><br>Use prompts such as 'what if we removed a constraint?' to push the group past the obvious answers.",
            }),
            ("ownership", new[]
            {
                "<b>Ownership: Taking Initiative</b><ol><li>Acting without waiting to be asked.</li><li>Seeing a task through to the end result, not just to the handoff.</li><li>Admitting mistakes quickly and fixing them.</li></ol>",
                "<b>Ownership: Caring About Outcomes</b><ol><li>Caring about the outcome as if the work were your own business.</li><li>Raising problems early along with possible solutions.</li><li>Following up until the issue is truly closed.</li></ol>",
                "<b>Ownership: Decisions and Improvement</b><ol><li>Making decisions within your scope and explaining the reasoning.</li><li>Not blaming others when plans change.</li><li>Looking for ways to improve the process, not only the task.</li></ol>",
                "<b>Ownership: Dependability and Teamwork</b><ol><li>Being dependable: commitments are met or renegotiated in advance.</li><li>Learning from setbacks and sharing the lessons.</li><li>Helping teammates succeed because the shared goal matters.</li></ol>",
            }),
            ("brainstorming", new[]
            {
                "<b>Brainstorming: The Basics</b><br>Brainstorming gathers a group to produce many ideas quickly, without criticism, so the best ones can be refined afterwards.",
                "<b>Brainstorming: Key Benefits</b><br>Its main benefits are creativity, shared ownership of the result, and faster problem solving through combined experience.",
                "<b>Brainstorming: Running a Session</b><br>A good session has a clear question, a time limit, a facilitator, and a final step that groups and ranks the ideas.",
                "<b>Brainstorming: Inclusive Variations</b><br>Variations such as silent brainstorming or mind mapping help quieter participants contribute equally.",
            }),
            ("listening", new[]
            {
                "<b>Types of Listening: Overview</b><br>Common types include active, passive, critical, empathetic, and appreciative listening.",
                "<b>Types of Listening: Critical Listening</b><br>Critical listening evaluates arguments and evidence, which makes it valuable in meetings and decision making.",
                "<b>Types of Listening: Empathetic Listening</b><br>Empathetic listening focuses on the speaker's feelings, which is effective when supporting a colleague.",
                "<b>Types of Listening: Appreciative and Informational</b><br>Appreciative listening is for enjoyment, such as music or a talk, while informational listening is for learning.",
            }),
            ("resilience", new[]
            {
                "<b>Resilience: Why It Matters</b><br>Resilience is the capacity to recover from difficulty and adapt, and it matters because setbacks are unavoidable at work and in life.",
                "<b>Resilience: Building It Over Time</b><br>People build it through strong relationships, regular rest, and treating failures as information rather than verdicts.",
                "<b>Resilience: Practical Habits</b><br>Practical habits include setting small goals, keeping routines during stress, and reframing problems as challenges to solve.",
                "<b>Resilience: Organizational Support</b><br>Organizations support it with realistic workloads, open communication, and recognition of effort as well as results.",
            }),
            ("initiative", new[]
            {
                "<b>Initiative: Acting Early</b><br>Initiative means spotting a need and acting on it before being told, such as proposing a fix for a recurring issue.",
                "<b>Initiative: A Culture of Trust</b><br>It grows when people are trusted to try things and are not punished for reasonable attempts that fail.",
                "<b>Initiative: Practice Tip</b><br>A simple way to practice it is to pair every problem you report with at least one suggested solution.",
                "<b>Initiative: Role of Managers</b><br>Managers can encourage it by sharing the goal and leaving the method to the team.",
            }),
            ("responsibility", new[]
            {
                "<b>Responsibility: Being Trusted</b><br>Responsibility is being the person who is trusted to do what was agreed and to say so when it will not happen.",
                "<b>Responsibility: Clear Roles</b><br>Clear roles and written expectations make it easier for people to take responsibility for their part.",
                "<b>Responsibility: Keeping Others Informed</b><br>It includes responsibility to others: keeping them informed so they can plan around your work.",
                "<b>Responsibility: Shared Projects</b><br>Shared projects work best when each task has one named person responsible, even if many contribute.",
            }),
            ("accountability", new[]
            {
                "<b>Accountability: Owning Results</b><br>Accountability means explaining the results of your decisions, good or bad, and acting on what you learn.",
                "<b>Accountability: Regular Check-ins</b><br>Regular check-ins and visible progress make accountability a support for success rather than a punishment.",
                "<b>Accountability: Blameless Reviews</b><br>Accountable teams hold blameless reviews that focus on fixing causes instead of finding someone to blame.",
                "<b>Accountability: Leading by Example</b><br>Leaders model it by owning their own mistakes publicly, which encourages the same behavior in others.",
            }),
        };

        private static readonly string[] GenericTemplates = new[]
        {
            "<b>{0}: A Concise Take</b><br>Start with the core idea, apply it to one real example, and review the result.",
            "<b>{0}: A Practical Take</b><br>Break the topic into small steps, pick the most important one, and act on it today.",
            "<b>{0}: A Cautionary Take</b><br>Watch for common mistakes, set a way to measure progress, and adjust when results differ from plans.",
            "<b>{0}: A Team-Focused Take</b><br>Agree on goals together, divide the work clearly, and review progress regularly.",
        };

        /// <summary>
        /// Gets the alternate response (title and content) for the given request and zero-based retry index.
        /// The index cycles through the available alternates.
        /// </summary>
        public static string GetAlternate(string requestText, int index)
        {
            string text = requestText ?? string.Empty;
            foreach (var (keyword, alternates) in Topics)
            {
                if (text.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                {
                    return alternates[index % alternates.Length];
                }
            }

            string title = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(text) ? "Alternative response" : text.Trim());
            return string.Format(GenericTemplates[index % GenericTemplates.Length], title);
        }
    }
}
