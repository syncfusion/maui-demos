using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Syncfusion.Maui.AIAssistView;
using SfTrace = Syncfusion.Maui.AIAssistView.AgentTrace;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Supplies a locally simulated support run for <see cref="SfAgentTrace"/>. The completed trace is shown on load;
    /// Replay re-runs the script so the spans appear in start order, as in a live run.
    /// </summary>
    public class AgentTraceViewModel : PrimitiveViewModelBase
    {
        private const int StepDelayMs = 350;

        private SfTrace? trace;
        private bool isRunning;

        public AgentTraceViewModel()
        {
            ReplayCommand = new Command(async () => await RunAsync(), () => !IsRunning);
            Trace = Snapshot(AgentTraceMockData.Spans.Select(span => span.ToSpan(AgentTraceStatus.Completed)).ToList(),
                AgentTraceStatus.Completed, TimeSpan.FromMilliseconds(AgentTraceMockData.RunDurationMs));
        }

        public SfTrace? Trace
        {
            get => trace;
            private set => SetProperty(ref trace, value);
        }

        public bool IsRunning
        {
            get => isRunning;
            private set
            {
                if (SetProperty(ref isRunning, value))
                {
                    ((Command)ReplayCommand).ChangeCanExecute();
                }
            }
        }

        public ICommand ReplayCommand { get; }

        private async Task RunAsync()
        {
            IsRunning = true;
            var spans = new List<AgentTraceSpan>();
            var started = DateTimeOffset.Now;

            foreach (SpanSpec spec in AgentTraceMockData.InStartOrder())
            {
                // Spans are immutable once attached, so the open span is replaced by its finished copy.
                spans.Add(spec.ToSpan(AgentTraceStatus.Running));
                Trace = Snapshot(spans, AgentTraceStatus.Running, DateTimeOffset.Now - started);

                await Task.Delay(StepDelayMs);

                spans[spans.Count - 1] = spec.ToSpan(AgentTraceStatus.Completed);
                Trace = Snapshot(spans, AgentTraceStatus.Running, DateTimeOffset.Now - started);
            }

            Trace = Snapshot(spans, AgentTraceStatus.Completed, DateTimeOffset.Now - started);
            IsRunning = false;
        }

        private static SfTrace Snapshot(List<AgentTraceSpan> spans, AgentTraceStatus status, TimeSpan elapsed)
        {
            var finished = spans.Where(span => span.Status == AgentTraceStatus.Completed).ToList();
            return new SfTrace
            {
                RunId = "a1b2c3d4",
                Status = status,
                StartedAt = DateTimeOffset.Now - elapsed,
                Elapsed = elapsed,
                Spans = spans.ToArray(),
                InputTokens = finished.Sum(span => span.InputTokens ?? 0),
                OutputTokens = finished.Sum(span => span.OutputTokens ?? 0),
                Cost = finished.Sum(span => span.Cost ?? 0),
                CurrencyCode = "USD",
            };
        }
    }
}
