using PostmanNet.Core.Models;
using EnvironmentModel = PostmanNet.Core.Models.Environment;

namespace PostmanNet.Core.Services
{
    public interface IDataService : IDisposable
    {
        IEnumerable<Collection> GetAllCollections();
        Collection? GetCollection(Guid id);
        void SaveCollection(Collection collection);
        void DeleteCollection(Guid id);
        
        IEnumerable<EnvironmentModel> GetAllEnvironments();
        EnvironmentModel? GetEnvironment(Guid id);
        EnvironmentModel? GetActiveEnvironment();
        void SaveEnvironment(EnvironmentModel environment);
        void DeleteEnvironment(Guid id);
        
        Dictionary<string, string> GetGlobalVariables();
        void SaveGlobalVariables(Dictionary<string, string> variables);
    }
}
