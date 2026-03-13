namespace TaskService.Models;

public sealed class FeatureRequestTask : BaseTask
{
    public double EstimatedHours { get; set; }

    public FeatureRequestTask(string title, double estimatedHours)
        : base(title)
    {
        EstimatedHours = estimatedHours;
    }
}
