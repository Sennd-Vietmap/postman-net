namespace PostmanNet.Core.Models;

public enum AuthType
{
    None,
    Basic,
    Bearer,
    ApiKey
}

public class AuthConfig
{
    public AuthType Type { get; set; } = AuthType.None;
    public Dictionary<string, string> Settings { get; set; } = new();

    // Helper properties for common auth types
    public string? BasicUsername 
    { 
        get => Settings.TryGetValue("username", out var v) ? v : null;
        set => Settings["username"] = value ?? "";
    }
    
    public string? BasicPassword 
    { 
        get => Settings.TryGetValue("password", out var v) ? v : null;
        set => Settings["password"] = value ?? "";
    }
    
    public string? BearerToken 
    { 
        get => Settings.TryGetValue("token", out var v) ? v : null;
        set => Settings["token"] = value ?? "";
    }
    
    public string? ApiKeyName 
    { 
        get => Settings.TryGetValue("key", out var v) ? v : null;
        set => Settings["key"] = value ?? "";
    }
    
    public string? ApiKeyValue 
    { 
        get => Settings.TryGetValue("value", out var v) ? v : null;
        set => Settings["value"] = value ?? "";
    }
    
    public string? ApiKeyIn // "header" or "query"
    { 
        get => Settings.TryGetValue("in", out var v) ? v : null;
        set => Settings["in"] = value ?? "header";
    }
}
