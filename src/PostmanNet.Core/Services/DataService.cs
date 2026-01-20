using LiteDB;
using PostmanNet.Core.Models;
using EnvironmentModel = PostmanNet.Core.Models.Environment;

namespace PostmanNet.Core.Services;

/// <summary>
/// Service for data persistence using LiteDB
/// </summary>
public class DataService : IDataService
{
    private readonly LiteDatabase _database;
    private readonly ILiteCollection<Collection> _collections;
    private readonly ILiteCollection<EnvironmentModel> _environments;
    private readonly ILiteCollection<GlobalSettings> _settings;
    
    public DataService(string? databasePath = null)
    {
        // Default database path in user's AppData
        databasePath ??= Path.Combine(
            System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData),
            "PostmanNet",
            "postmannet.db"
        );
        
        // Ensure directory exists
        var directory = Path.GetDirectoryName(databasePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
        
        _database = new LiteDatabase(databasePath);
        _collections = _database.GetCollection<Collection>("collections");
        _environments = _database.GetCollection<EnvironmentModel>("environments");
        _settings = _database.GetCollection<GlobalSettings>("settings");
        
        // Create indexes
        _collections.EnsureIndex(x => x.Name);
        _environments.EnsureIndex(x => x.Name);
    }
    
    #region Collections
    
    public IEnumerable<Collection> GetAllCollections()
    {
        return _collections.FindAll();
    }
    
    public Collection? GetCollection(Guid id)
    {
        return _collections.FindById(id);
    }
    
    public void SaveCollection(Collection collection)
    {
        collection.UpdatedAt = DateTime.UtcNow;
        _collections.Upsert(collection);
    }
    
    public void DeleteCollection(Guid id)
    {
        _collections.Delete(id);
    }
    
    #endregion
    
    #region Environments
    
    public IEnumerable<EnvironmentModel> GetAllEnvironments()
    {
        return _environments.FindAll();
    }
    
    public EnvironmentModel? GetEnvironment(Guid id)
    {
        return _environments.FindById(id);
    }
    
    public EnvironmentModel? GetActiveEnvironment()
    {
        return _environments.FindOne(x => x.IsActive);
    }
    
    public void SaveEnvironment(EnvironmentModel environment)
    {
        environment.UpdatedAt = DateTime.UtcNow;
        
        // If setting this environment as active, deactivate others
        if (environment.IsActive)
        {
            var allEnvs = _environments.FindAll();
            foreach (var env in allEnvs)
            {
                if (env.Id != environment.Id && env.IsActive)
                {
                    env.IsActive = false;
                    _environments.Update(env);
                }
            }
        }
        
        _environments.Upsert(environment);
    }
    
    public void DeleteEnvironment(Guid id)
    {
        _environments.Delete(id);
    }
    
    #endregion
    
    #region Global Settings
    
    public Dictionary<string, string> GetGlobalVariables()
    {
        var settings = _settings.FindById(1);
        return settings?.GlobalVariables ?? new Dictionary<string, string>();
    }
    
    public void SaveGlobalVariables(Dictionary<string, string> variables)
    {
        var settings = _settings.FindById(1) ?? new GlobalSettings { Id = 1 };
        settings.GlobalVariables = variables;
        _settings.Upsert(settings);
    }
    
    #endregion
    
    public void Dispose()
    {
        _database?.Dispose();
    }
}

/// <summary>
/// Global settings model
/// </summary>
public class GlobalSettings
{
    public int Id { get; set; }
    public Dictionary<string, string> GlobalVariables { get; set; } = new();
}
