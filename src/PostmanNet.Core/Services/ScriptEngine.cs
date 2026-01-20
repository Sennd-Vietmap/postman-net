using Jint;
using Jint.Native;
using Jint.Runtime;
using PostmanNet.Core.Models;
using System.Text.Json;

namespace PostmanNet.Core.Services;

/// <summary>
/// JavaScript execution engine using Jint
/// </summary>
public class ScriptEngine
{
    private readonly VariableResolver _variableResolver;
    private readonly IDataService _dataService;
    private readonly List<TestResult> _testResults = new();
    
    public ScriptEngine(VariableResolver variableResolver, IDataService dataService)
    {
        _variableResolver = variableResolver;
        _dataService = dataService;
    }
    
    /// <summary>
    /// Execute pre-request script
    /// </summary>
    public void ExecutePreRequestScript(string script, Request request)
    {
        if (string.IsNullOrWhiteSpace(script))
            return;
        
        var engine = CreateEngine(request, null);
        
        try
        {
            engine.Execute(script);
        }
        catch (JavaScriptException ex)
        {
            throw new Exception($"Pre-request script error: {ex.Message}", ex);
        }
    }
    
    /// <summary>
    /// Execute test script and return test results
    /// </summary>
    public List<TestResult> ExecuteTestScript(string script, Request request, Response response)
    {
        if (string.IsNullOrWhiteSpace(script))
            return new List<TestResult>();
        
        _testResults.Clear();
        var engine = CreateEngine(request, response);
        
        try
        {
            engine.Execute(script);
        }
        catch (JavaScriptException ex)
        {
            _testResults.Add(new TestResult
            {
                Name = "Script Execution",
                Passed = false,
                ErrorMessage = ex.Message
            });
        }
        
        return new List<TestResult>(_testResults);
    }
    
    private Engine CreateEngine(Request request, Response? response)
    {
        var engine = new Engine(options =>
        {
            options.TimeoutInterval(TimeSpan.FromSeconds(5));
            options.LimitMemory(50_000_000); // 50MB
            options.MaxStatements(10000);
        });
        
        // Create pm object
        var pm = new
        {
            environment = new EnvironmentApi(_variableResolver, _dataService),
            globals = new GlobalsApi(_variableResolver, _dataService),
            variables = new VariablesApi(_variableResolver),
            request = new RequestApi(request),
            response = response != null ? new ResponseApi(response) : null,
            test = new Action<string, Action>((name, testFunc) =>
            {
                var testResult = new TestResult { Name = name };
                var startTime = DateTime.UtcNow;
                
                try
                {
                    testFunc();
                    testResult.Passed = true;
                }
                catch (Exception ex)
                {
                    testResult.Passed = false;
                    testResult.ErrorMessage = ex.Message;
                }
                
                testResult.ExecutionTime = (long)(DateTime.UtcNow - startTime).TotalMilliseconds;
                _testResults.Add(testResult);
            }),
            expect = new Func<object, ExpectApi>(value => new ExpectApi(value))
        };
        
        engine.SetValue("pm", pm);
        engine.SetValue("console", new ConsoleApi());
        
        return engine;
    }
    
    // API Classes
    private class EnvironmentApi
    {
        private readonly VariableResolver _resolver;
        private readonly IDataService _dataService;
        
        public EnvironmentApi(VariableResolver resolver, IDataService dataService)
        {
            _resolver = resolver;
            _dataService = dataService;
        }
        
        public string? get(string key) => _resolver.GetVariable(key);
        
        public void set(string key, string value)
        {
            _resolver.SetEnvironmentVariable(key, value);
            
            // Persist to database
            var env = _dataService.GetActiveEnvironment();
            if (env != null)
            {
                env.Variables[key] = value;
                _dataService.SaveEnvironment(env);
            }
        }
        
        public void unset(string key)
        {
            var env = _dataService.GetActiveEnvironment();
            if (env != null)
            {
                env.Variables.Remove(key);
                _dataService.SaveEnvironment(env);
            }
        }
    }
    
    private class GlobalsApi
    {
        private readonly VariableResolver _resolver;
        private readonly IDataService _dataService;
        
        public GlobalsApi(VariableResolver resolver, IDataService dataService)
        {
            _resolver = resolver;
            _dataService = dataService;
        }
        
        public string? get(string key) => _resolver.GetVariable(key);
        
        public void set(string key, string value)
        {
            _resolver.SetGlobalVariable(key, value);
            
            // Persist to database
            var globals = _dataService.GetGlobalVariables();
            globals[key] = value;
            _dataService.SaveGlobalVariables(globals);
        }
        
        public void unset(string key)
        {
            var globals = _dataService.GetGlobalVariables();
            globals.Remove(key);
            _dataService.SaveGlobalVariables(globals);
        }
    }
    
    private class VariablesApi
    {
        private readonly VariableResolver _resolver;
        
        public VariablesApi(VariableResolver resolver)
        {
            _resolver = resolver;
        }
        
        public string? get(string key) => _resolver.GetVariable(key);
        
        public void set(string key, string value)
        {
            _resolver.SetCollectionVariable(key, value);
        }
    }
    
    private class RequestApi
    {
        private readonly Request _request;
        
        public RequestApi(Request request)
        {
            _request = request;
        }
        
        public string url => _request.Url;
        public string method => _request.Method;
        public Dictionary<string, string> headers => _request.Headers;
    }
    
    private class ResponseApi
    {
        private readonly Response _response;
        
        public ResponseApi(Response response)
        {
            _response = response;
        }
        
        public int code => (int)_response.StatusCode;
        public string status => _response.StatusDescription;
        public Dictionary<string, string> headers => _response.Headers;
        public long responseTime => _response.ResponseTime;
        
        public object json()
        {
            try
            {
                return JsonSerializer.Deserialize<object>(_response.Body) ?? new object();
            }
            catch
            {
                throw new Exception("Response body is not valid JSON");
            }
        }
        
        public string text() => _response.Body;
    }
    
    private class ExpectApi
    {
        private readonly object _actual;
        
        public ExpectApi(object actual)
        {
            _actual = actual;
        }
        
        public ToApi to => new ToApi(_actual);
        
        public class ToApi
        {
            private readonly object _actual;
            
            public ToApi(object actual)
            {
                _actual = actual;
            }
            
            public void equal(object expected)
            {
                if (!Equals(_actual, expected))
                {
                    throw new Exception($"Expected {expected} but got {_actual}");
                }
            }
            
            public BeApi be => new BeApi(_actual);
            
            public HaveApi have => new HaveApi(_actual);
        }
        
        public class BeApi
        {
            private readonly object _actual;
            
            public BeApi(object actual)
            {
                _actual = actual;
            }
            
            public void @true()
            {
                if (_actual is not bool b || !b)
                {
                    throw new Exception($"Expected true but got {_actual}");
                }
            }
            
            public void @false()
            {
                if (_actual is not bool b || b)
                {
                    throw new Exception($"Expected false but got {_actual}");
                }
            }
        }
        
        public class HaveApi
        {
            private readonly object _actual;
            
            public HaveApi(object actual)
            {
                _actual = actual;
            }
            
            public void status(int expectedStatus)
            {
                if (_actual is not int actualStatus || actualStatus != expectedStatus)
                {
                    throw new Exception($"Expected status {expectedStatus} but got {_actual}");
                }
            }
            
            public void property(string propertyName)
            {
                // Simple property check for JSON objects
                var json = _actual.ToString();
                if (json == null || !json.Contains($"\"{propertyName}\""))
                {
                    throw new Exception($"Expected object to have property '{propertyName}'");
                }
            }
        }
    }
    
    private class ConsoleApi
    {
        public void log(params object[] args)
        {
            // Could be extended to capture console output
            System.Diagnostics.Debug.WriteLine(string.Join(" ", args));
        }
    }
}
