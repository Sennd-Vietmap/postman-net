namespace PostmanNet.Core.Models;

/// <summary>
/// Represents a collection of requests
/// </summary>
public class Collection
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "New Collection";
    public string Description { get; set; } = string.Empty;
    public AuthConfig Auth { get; set; } = new();
    public List<Request> Requests { get; set; } = new();
    public Dictionary<string, string> Variables { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
