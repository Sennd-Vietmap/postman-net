using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using PostmanNet.Core.Models;

namespace PostmanNet.Core.Services
{
    /// <summary>
    /// Service for resolving variables in strings
    /// </summary>
    public class VariableResolver
    {
        private readonly IDataService? _dataService;
        private readonly Dictionary<string, string> _globalVariables = new();
        private readonly Dictionary<string, string> _environmentVariables = new();
        private readonly Dictionary<string, string> _collectionVariables = new();
        
        private static readonly Regex VariablePattern = new(@"\{\{([^}]+)\}\}", RegexOptions.Compiled);
        
        public VariableResolver(IDataService? dataService = null)
        {
            _dataService = dataService;
        }
        
        /// <summary>
        /// Set global variables
        /// </summary>
        public void SetGlobalVariables(Dictionary<string, string> variables)
        {
            _globalVariables.Clear();
            foreach (var kvp in variables)
            {
                _globalVariables[kvp.Key] = kvp.Value;
            }
        }
        
        /// <summary>
        /// Set environment variables
        /// </summary>
        public void SetEnvironmentVariables(Dictionary<string, string> variables)
        {
            _environmentVariables.Clear();
            foreach (var kvp in variables)
            {
                _environmentVariables[kvp.Key] = kvp.Value;
            }
        }
        
        /// <summary>
        /// Set collection variables
        /// </summary>
        public void SetCollectionVariables(Dictionary<string, string> variables)
        {
            _collectionVariables.Clear();
            foreach (var kvp in variables)
            {
                _collectionVariables[kvp.Key] = kvp.Value;
            }
        }
        
        /// <summary>
        /// Resolve variables in a string
        /// Variable priority: Dynamic > Collection > Environment > Global
        /// </summary>
        public string Resolve(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;
            
            return VariablePattern.Replace(input, match =>
            {
                var variableName = match.Groups[1].Value.Trim();
                
                // Check for dynamic variables first (e.g., {{$guid}})
                if (DynamicVariableGenerator.IsDynamicVariable(variableName))
                {
                    return DynamicVariableGenerator.Generate(variableName);
                }
                
                // Check collection variables
                if (_collectionVariables.TryGetValue(variableName, out var collectionValue))
                    return collectionValue;
                
                // Then environment variables
                if (_environmentVariables.TryGetValue(variableName, out var envValue))
                    return envValue;
                
                // Finally global variables
                if (_globalVariables.TryGetValue(variableName, out var globalValue))
                    return globalValue;
                
                // If not found, return the original placeholder
                return match.Value;
            });
        }
        
        /// <summary>
        /// Resolve variables in a dictionary
        /// </summary>
        public Dictionary<string, string> ResolveDictionary(Dictionary<string, string> input)
        {
            var result = new Dictionary<string, string>();
            foreach (var kvp in input)
            {
                result[Resolve(kvp.Key)] = Resolve(kvp.Value);
            }
            return result;
        }
        
        /// <summary>
        /// Get a variable value by name (respects priority)
        /// </summary>
        public string? GetVariable(string name)
        {
            if (_collectionVariables.TryGetValue(name, out var collectionValue))
                return collectionValue;
            
            if (_environmentVariables.TryGetValue(name, out var envValue))
                return envValue;
            
            if (_globalVariables.TryGetValue(name, out var globalValue))
                return globalValue;
            
            return null;
        }
        
        /// <summary>
        /// Set a global variable
        /// </summary>
        public void SetGlobalVariable(string name, string value)
        {
            _globalVariables[name] = value;
        }
        
        /// <summary>
        /// Set an environment variable
        /// </summary>
        public void SetEnvironmentVariable(string name, string value)
        {
            _environmentVariables[name] = value;
        }
        
        /// <summary>
        /// Set a collection variable
        /// </summary>
        public void SetCollectionVariable(string name, string value)
        {
            _collectionVariables[name] = value;
        }
    }
}
