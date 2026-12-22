using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SampleBrowser.Maui.Gantt.SfGantt;

/// <summary>
/// Task model shared by the samples. It has the same fields as the default Gantt task model,
/// plus optional baseline dates. Each sample chooses its grid columns explicitly.
/// </summary>
public class GanttSampleTask : INotifyPropertyChanged
{
	int id;
	string? name = string.Empty;
	DateTime startDate;
	DateTime endDate;
	double progress;
	string? predecessors = string.Empty;
	bool isMilestone;
	bool isManual;
	DateTime? baselineStartDate;
	DateTime? baselineEndDate;
	IList<GanttSampleTask>? children;

	public event PropertyChangedEventHandler? PropertyChanged;

	public int Id { get => id; set => SetProperty(ref id, value); }

	public string? Name { get => name; set => SetProperty(ref name, value ?? string.Empty); }

	public DateTime StartDate { get => startDate; set => SetProperty(ref startDate, value); }

	public DateTime EndDate { get => endDate; set => SetProperty(ref endDate, value); }

	public double Progress { get => progress; set => SetProperty(ref progress, value); }

	public string? Predecessors { get => predecessors; set => SetProperty(ref predecessors, value ?? string.Empty); }

	public bool IsMilestone { get => isMilestone; set => SetProperty(ref isMilestone, value); }

	public bool IsManual { get => isManual; set => SetProperty(ref isManual, value); }

	public DateTime? BaselineStartDate { get => baselineStartDate; set => SetProperty(ref baselineStartDate, value); }

	public DateTime? BaselineEndDate { get => baselineEndDate; set => SetProperty(ref baselineEndDate, value); }

	public IList<GanttSampleTask>? Children { get => children; set => SetProperty(ref children, value); }

	void SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
	{
		if (!EqualityComparer<T>.Default.Equals(field, value))
		{
			field = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
