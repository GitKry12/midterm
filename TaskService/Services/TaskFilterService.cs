using TaskService.Models;

namespace TaskService.Services;

public static class TaskFilterService
{
    public static (List<BugReportTask> HighSeverityIncompleteBugs, double TotalEstimatedHours) Analyze(
        IEnumerable<BaseTask> tasks)
    {
        var highSeverityBugs = tasks
            .OfType<BugReportTask>()
            .Where(task => !task.IsCompleted && task.SeverityLevel == SeverityLevel.High)
            .OrderByDescending(task => task.CreatedAt)
            .ToList();

        var totalEstimatedHours = tasks
            .OfType<FeatureRequestTask>()
            .Where(task => !task.IsCompleted)
            .Sum(task => task.EstimatedHours);

        return (highSeverityBugs, totalEstimatedHours);
    }
}
