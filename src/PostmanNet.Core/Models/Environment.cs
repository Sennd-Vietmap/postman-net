namespace PostmanNet.Core.Models;

/// <summary>
/// Represents an environment with variables
/// </summary>
public class Environment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "New Environment";
    public Dictionary<string, string> Variables { get; set; } = new();
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
