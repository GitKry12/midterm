using TaskService.Models;

namespace TaskService.Dtos;

public sealed record CreateBugReportRequest(string Title, SeverityLevel SeverityLevel);
