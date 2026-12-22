using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SampleBrowser.Maui.Gantt.SfGantt;

/// <summary>
/// A flat task record for the Self Relation sample. <see cref="ParentId"/> holds the Id of the parent task
/// (null for a root task) and <see cref="Children"/> is filled by the Gantt when it builds the hierarchy.
/// </summary>
public class SelfRelationTask : INotifyPropertyChanged
{
	int id;
	int parentId;
	string? name = string.Empty;
	DateTime startDate;
	DateTime endDate;
	double progress;
	string? predecessors = string.Empty;
	bool isMilestone;
	IList<SelfRelationTask>? children;

	public event PropertyChangedEventHandler? PropertyChanged;

	public int Id { get => id; set => SetProperty(ref id, value); }

	public int ParentId { get => parentId; set => SetProperty(ref parentId, value); }

	public string? Name { get => name; set => SetProperty(ref name, value ?? string.Empty); }

	public DateTime StartDate { get => startDate; set => SetProperty(ref startDate, value); }

	public DateTime EndDate { get => endDate; set => SetProperty(ref endDate, value); }

	public double Progress { get => progress; set => SetProperty(ref progress, value); }

	public string? Predecessors { get => predecessors; set => SetProperty(ref predecessors, value ?? string.Empty); }

	public bool IsMilestone { get => isMilestone; set => SetProperty(ref isMilestone, value); }

	public IList<SelfRelationTask>? Children { get => children; set => SetProperty(ref children, value); }

	void SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
	{
		if (!EqualityComparer<T>.Default.Equals(field, value))
		{
			field = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
