using PostmanNet.Core.Models;
using System.Diagnostics;

namespace PostmanNet.Core.Services;

/// <summary>
/// Service for executing collections of requests sequentially
/// </summary>
public class CollectionRunner
{
    private readonly HttpService _httpService;
    private readonly ScriptEngine _scriptEngine;
    private readonly VariableResolver _variableResolver;

    public CollectionRunner(HttpService httpService, ScriptEngine scriptEngine, VariableResolver variableResolver)
    {
        _httpService = httpService;
        _scriptEngine = scriptEngine;
        _variableResolver = variableResolver;
    }

    public event Action<RequestResult>? RequestCompleted;
    public event Action<int, int>? ProgressUpdated;

    public async Task<TestRunReport> RunCollectionAsync(
        Collection collection, 
        int iterations = 1, 
        int delayMs = 0,
        CancellationToken ct = default)
    {
        var report = new TestRunReport
        {
            CollectionName = collection.Name,
            TotalRequests = collection.Requests.Count * iterations
        };

        int completedRequests = 0;

        for (int i = 0; i < iterations; i++)
        {
            foreach (var request in collection.Requests)
            {
                if (ct.IsCancellationRequested) break;

                // Clone request to avoid modifying original with dynamic resolved variables if needed
                // For simplicity here, we assume the UI handles persistence and this is a snapshot
                
                var startTime = Stopwatch.StartNew();
                
                // 1. Execute pre-request script
                if (!string.IsNullOrWhiteSpace(request.PreRequestScript))
                {
                    try
                    {
                        _scriptEngine.ExecutePreRequestScript(request.PreRequestScript, request);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Pre-request script error for {request.Name}: {ex.Message}");
                    }
                }

                // 2. Resolve variables (URL, Headers, Body) - This might happen inside HttpService but better to be explicit if we use VariableResolver here
                // Note: VariableResolver should have the correct context loaded (Environment + Globals)
                
                // 3. Send HTTP request
                Response response;
                try
                {
                    response = await _httpService.SendRequestAsync(request);
                }
                catch (Exception ex)
                {
                    response = new Response
                    {
                        StatusCode = System.Net.HttpStatusCode.InternalServerError,
                        Body = ex.Message,
                        StatusDescription = "Runner Error"
                    };
                }

                startTime.Stop();

                // 4. Execute test script
                List<TestResult> testResults = new();
                if (!string.IsNullOrWhiteSpace(request.TestScript))
                {
                    try
                    {
                        testResults = _scriptEngine.ExecuteTestScript(request.TestScript, request, response);
                    }
                    catch (Exception ex)
                    {
                        testResults.Add(new TestResult { Name = "Runner Script Error", Passed = false, ErrorMessage = ex.Message });
                    }
                }

                var result = new RequestResult
                {
                    Name = request.Name,
                    Method = request.Method,
                    Url = request.Url,
                    StatusCode = (int)response.StatusCode,
                    ResponseTime = response.ResponseTime,
                    TestResults = testResults
                };

                report.Results.Add(result);
                report.TotalTests += testResults.Count;
                report.PassedTests += testResults.Count(t => t.Passed);
                report.FailedTests += testResults.Count(t => !t.Passed);

                RequestCompleted?.Invoke(result);
                completedRequests++;
                ProgressUpdated?.Invoke(completedRequests, report.TotalRequests);

                if (delayMs > 0 && completedRequests < report.TotalRequests)
                {
                    await Task.Delay(delayMs, ct);
                }
            }
            if (ct.IsCancellationRequested) break;
        }

        report.FinishedAt = DateTime.UtcNow;
        return report;
    }
}
