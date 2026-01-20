using System.CommandLine;
using PostmanNet.Core.Models;
using PostmanNet.Core.Services;
using System.Text.Json;

namespace PostmanNet.CLI;

class Program
{
    static async Task<int> Main(string[] args)
    {
        var rootCommand = new RootCommand("PostmanNet CLI Runner");

        var collectionOption = new Option<FileInfo>(
            name: "--collection",
            description: "The path to the collection file.") { IsRequired = true };
        collectionOption.AddAlias("-c");

        var envOption = new Option<FileInfo>(
            name: "--environment",
            description: "The path to the environment file.");
        envOption.AddAlias("-e");

        var iterationsOption = new Option<int>(
            name: "--iterations",
            description: "Number of iterations to run.",
            getDefaultValue: () => 1);
        iterationsOption.AddAlias("-n");

        var delayOption = new Option<int>(
            name: "--delay",
            description: "Delay between requests in milliseconds.",
            getDefaultValue: () => 0);

        rootCommand.AddOption(collectionOption);
        rootCommand.AddOption(envOption);
        rootCommand.AddOption(iterationsOption);
        rootCommand.AddOption(delayOption);

        rootCommand.SetHandler(async (collectionFile, envFile, iterations, delay) =>
        {
            await RunCollection(collectionFile, envFile, iterations, delay);
        }, collectionOption, envOption, iterationsOption, delayOption);

        return await rootCommand.InvokeAsync(args);
    }

    static async Task RunCollection(FileInfo collectionFile, FileInfo? envFile, int iterations, int delay)
    {
        Console.WriteLine($"Running collection: {collectionFile.FullName}");
        if (envFile != null) Console.WriteLine($"With environment: {envFile.FullName}");

        try
        {
            // Load collection
            var collectionJson = await File.ReadAllTextAsync(collectionFile.FullName);
            var collection = JsonSerializer.Deserialize<Collection>(collectionJson);
            if (collection == null) throw new Exception("Failed to deserialize collection.");

            // Initialize services
            var variableResolver = new VariableResolver();
            var dataService = new DataService(); // This might need a different path for CLI
            var httpService = new HttpService();
            var scriptEngine = new ScriptEngine(variableResolver, dataService);
            var runner = new CollectionRunner(httpService, scriptEngine, variableResolver);

            // Load environment if provided
            if (envFile != null)
            {
                var envJson = await File.ReadAllTextAsync(envFile.FullName);
                var env = JsonSerializer.Deserialize<PostmanNet.Core.Models.Environment>(envJson);
                if (env != null) variableResolver.SetEnvironmentVariables(env.Variables);
            }

            runner.RequestCompleted += (result) =>
            {
                var color = result.Success ? ConsoleColor.Green : ConsoleColor.Red;
                Console.ForegroundColor = color;
                Console.Write(result.Success ? "✓ " : "✗ ");
                Console.ResetColor();
                Console.WriteLine($"[{result.StatusCode}] {result.Method} {result.Name} ({result.ResponseTime}ms)");
                
                foreach (var test in result.TestResults)
                {
                    Console.ForegroundColor = test.Passed ? ConsoleColor.Green : ConsoleColor.Red;
                    Console.WriteLine($"  {(test.Passed ? "●" : "○")} {test.Name} {(test.Passed ? "" : $"- {test.ErrorMessage}")}");
                    Console.ResetColor();
                }
            };

            var report = await runner.RunCollectionAsync(collection, iterations, delay);

            Console.WriteLine("\n--- Run Summary ---");
            Console.WriteLine($"Total Requests: {report.Results.Count}");
            Console.WriteLine($"Total Tests:    {report.TotalTests}");
            Console.WriteLine($"Passed Tests:   {report.PassedTests}");
            Console.WriteLine($"Failed Tests:   {report.FailedTests}");
            
            if (report.FailedTests > 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nFAIL");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nPASS");
                Console.ResetColor();
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nError: {ex.Message}");
            Console.ResetColor();
        }
    }
}
