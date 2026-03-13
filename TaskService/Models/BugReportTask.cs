namespace TaskService.Models;

public sealed class BugReportTask : BaseTask
{
    public SeverityLevel SeverityLevel { get; set; }

    public BugReportTask(string title, SeverityLevel severityLevel)
        : base(title)
    {
        SeverityLevel = severityLevel;
    }
}
