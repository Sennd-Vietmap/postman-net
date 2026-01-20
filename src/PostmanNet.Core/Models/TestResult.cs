namespace PostmanNet.Core.Models;

/// <summary>
/// Represents a test execution result
/// </summary>
public class TestResult
{
    public string Name { get; set; } = string.Empty;
    public bool Passed { get; set; }
    public string? ErrorMessage { get; set; }
    public long ExecutionTime { get; set; } // in milliseconds
    public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;
}
