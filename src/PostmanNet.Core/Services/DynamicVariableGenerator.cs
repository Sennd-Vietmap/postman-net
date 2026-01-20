namespace PostmanNet.Core.Services;

/// <summary>
/// Generator for dynamic variables like {{$guid}}, {{$timestamp}}, etc.
/// </summary>
public static class DynamicVariableGenerator
{
    private static readonly Random _random = new();
    private static readonly string[] _firstNames = 
    {
        "John", "Jane", "Michael", "Sarah", "David", "Emily", "Robert", "Lisa",
        "James", "Mary", "William", "Patricia", "Richard", "Jennifer", "Thomas", "Linda"
    };
    
    private static readonly string[] _lastNames = 
    {
        "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis",
        "Rodriguez", "Martinez", "Hernandez", "Lopez", "Wilson", "Anderson", "Thomas", "Taylor"
    };
    
    /// <summary>
    /// Check if a variable name is a dynamic variable
    /// </summary>
    public static bool IsDynamicVariable(string variableName)
    {
        return variableName.StartsWith("$");
    }
    
    /// <summary>
    /// Generate value for a dynamic variable
    /// </summary>
    public static string Generate(string variableName)
    {
        return variableName switch
        {
            "$guid" => Guid.NewGuid().ToString(),
            "$timestamp" => DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
            "$isoTimestamp" => DateTime.UtcNow.ToString("o"),
            "$randomInt" => _random.Next(0, 1000).ToString(),
            "$randomUUID" => Guid.NewGuid().ToString(),
            "$randomAlphaNumeric" => GenerateRandomString(10, true),
            "$randomString" => GenerateRandomString(10, false),
            "$randomBoolean" => _random.Next(2) == 0 ? "true" : "false",
            "$randomEmail" => GenerateRandomEmail(),
            "$randomFirstName" => _firstNames[_random.Next(_firstNames.Length)],
            "$randomLastName" => _lastNames[_random.Next(_lastNames.Length)],
            "$randomFullName" => $"{_firstNames[_random.Next(_firstNames.Length)]} {_lastNames[_random.Next(_lastNames.Length)]}",
            "$randomPhoneNumber" => GenerateRandomPhoneNumber(),
            "$randomIP" => GenerateRandomIP(),
            "$randomColor" => GenerateRandomColor(),
            _ => variableName // Return as-is if not recognized
        };
    }
    
    private static string GenerateRandomString(int length, bool alphanumeric)
    {
        const string chars = "abcdefghijklmnopqrstuvwxyz";
        const string alphanumericChars = "abcdefghijklmnopqrstuvwxyz0123456789";
        
        var sourceChars = alphanumeric ? alphanumericChars : chars;
        var result = new char[length];
        
        for (int i = 0; i < length; i++)
        {
            result[i] = sourceChars[_random.Next(sourceChars.Length)];
        }
        
        return new string(result);
    }
    
    private static string GenerateRandomEmail()
    {
        var username = GenerateRandomString(8, true);
        var domains = new[] { "example.com", "test.com", "mail.com", "email.com" };
        return $"{username}@{domains[_random.Next(domains.Length)]}";
    }
    
    private static string GenerateRandomPhoneNumber()
    {
        return $"+1{_random.Next(200, 999)}{_random.Next(100, 999)}{_random.Next(1000, 9999)}";
    }
    
    private static string GenerateRandomIP()
    {
        return $"{_random.Next(1, 255)}.{_random.Next(0, 255)}.{_random.Next(0, 255)}.{_random.Next(1, 255)}";
    }
    
    private static string GenerateRandomColor()
    {
        return $"#{_random.Next(0x1000000):X6}";
    }
}
