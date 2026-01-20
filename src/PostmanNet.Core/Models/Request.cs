namespace PostmanNet.Core.Models;

/// <summary>
/// Represents an HTTP request
/// </summary>
public class Request
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "New Request";
    public string Method { get; set; } = "GET";
    public string Url { get; set; } = string.Empty;
    public Dictionary<string, string> Headers { get; set; } = new();
    public string? Body { get; set; }
    public BodyType BodyType { get; set; } = BodyType.None;
    public Dictionary<string, string> FormData { get; set; } = new();
    public Dictionary<string, string> UrlEncodedData { get; set; } = new();
    public string? PreRequestScript { get; set; }
    public string? TestScript { get; set; }
    public AuthConfig Auth { get; set; } = new();
    public Guid? CollectionId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Body type enumeration
/// </summary>
public enum BodyType
{
    None,
    Json,
    FormData,
    UrlEncoded,
    Binary,
    Raw
}
