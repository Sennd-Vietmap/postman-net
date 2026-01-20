using PostmanNet.Core.Models;

namespace PostmanNet.Core.Models;

public class TestRunReport
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? FinishedAt { get; set; }
    public string CollectionName { get; set; } = string.Empty;
    public string EnvironmentName { get; set; } = string.Empty;
    public int TotalRequests { get; set; }
    public int TotalTests { get; set; }
    public int PassedTests { get; set; }
    public int FailedTests { get; set; }
    public List<RequestResult> Results { get; set; } = new();

    public TimeSpan Duration => FinishedAt.HasValue ? FinishedAt.Value - StartedAt : TimeSpan.Zero;
}

public class RequestResult
{
    public string Name { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public long ResponseTime { get; set; }
    public List<TestResult> TestResults { get; set; } = new();
    public bool Success => StatusCode >= 200 && StatusCode < 300;
}
