namespace SampleBrowser.Maui.Gantt.SfGantt;

/// <summary>A business object with its own property names, mapped through <c>GanttTaskFields</c>.</summary>
public class ProjectTask
{
	public int TaskId { get; set; }

	public string? Title { get; set; } = string.Empty;

	public DateTime From { get; set; }

	public DateTime To { get; set; }

	public double Done { get; set; }

	public string? DependsOn { get; set; } = string.Empty;

	public bool IsKeyDate { get; set; }

	public IList<ProjectTask>? SubTasks { get; set; }
}
