using System.Net;

namespace PostmanNet.Core.Models;

/// <summary>
/// Represents an HTTP response
/// </summary>
public class Response
{
    public HttpStatusCode StatusCode { get; set; }
    public string StatusDescription { get; set; } = string.Empty;
    public Dictionary<string, string> Headers { get; set; } = new();
    public string Body { get; set; } = string.Empty;
    public byte[]? BinaryBody { get; set; }
    public long ResponseTime { get; set; } // in milliseconds
    public long Size { get; set; } // in bytes
    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;
    public bool IsSuccess => (int)StatusCode >= 200 && (int)StatusCode < 300;
    
    /// <summary>
    /// Get formatted response time
    /// </summary>
    public string FormattedResponseTime => ResponseTime < 1000 
        ? $"{ResponseTime} ms" 
        : $"{ResponseTime / 1000.0:F2} s";
    
    /// <summary>
    /// Get formatted size
    /// </summary>
    public string FormattedSize
    {
        get
        {
            if (Size < 1024) return $"{Size} B";
            if (Size < 1024 * 1024) return $"{Size / 1024.0:F2} KB";
            return $"{Size / (1024.0 * 1024.0):F2} MB";
        }
    }
}
