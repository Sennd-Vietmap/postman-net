using System;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text;
using PostmanNet.Core.Models;

namespace PostmanNet.Core.Services;

/// <summary>
/// Service for executing HTTP requests
/// </summary>
public class HttpService
{
    private readonly HttpClient _httpClient;
    
    public HttpService(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    // Parameterless constructor for production use
    public HttpService()
    {
        _httpClient = new HttpClient(new HttpClientHandler
        {
            AllowAutoRedirect = true,
            MaxAutomaticRedirections = 10,
            UseCookies = true
        })
        {
            Timeout = TimeSpan.FromSeconds(30)
        };
    }
    
    
    /// <summary>
    /// Send an HTTP request and return the response
    /// </summary>
    public async Task<Response> SendRequestAsync(Request request, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        var response = new Response();
        
        try
        {
            // Create HTTP request message
            var httpRequest = new HttpRequestMessage(
                new HttpMethod(request.Method),
                request.Url
            );

            // Apply Authentication
            ApplyAuth(httpRequest, request.Auth);
            
            // Add headers
            foreach (var header in request.Headers)
            {
                if (!string.IsNullOrWhiteSpace(header.Key) && !string.IsNullOrWhiteSpace(header.Value))
                {
                    // Try to add to request headers first
                    if (!httpRequest.Headers.TryAddWithoutValidation(header.Key, header.Value))
                    {
                        // If it fails, it might be a content header, we'll add it to content later
                    }
                }
            }
            
            // Add body based on body type
            if (request.BodyType != BodyType.None && !string.IsNullOrEmpty(request.Body))
            {
                switch (request.BodyType)
                {
                    case BodyType.Json:
                        httpRequest.Content = new StringContent(
                            request.Body,
                            Encoding.UTF8,
                            "application/json"
                        );
                        break;
                    
                    case BodyType.Raw:
                        httpRequest.Content = new StringContent(request.Body, Encoding.UTF8);
                        break;
                    
                    case BodyType.UrlEncoded:
                        var urlEncodedContent = new FormUrlEncodedContent(request.UrlEncodedData);
                        httpRequest.Content = urlEncodedContent;
                        break;
                    
                    case BodyType.FormData:
                        var formData = new MultipartFormDataContent();
                        foreach (var kvp in request.FormData)
                        {
                            formData.Add(new StringContent(kvp.Value), kvp.Key);
                        }
                        httpRequest.Content = formData;
                        break;
                }
                
                // Add content headers
                if (httpRequest.Content != null)
                {
                    foreach (var header in request.Headers)
                    {
                        if (!string.IsNullOrWhiteSpace(header.Key) && !string.IsNullOrWhiteSpace(header.Value))
                        {
                            httpRequest.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
                        }
                    }
                }
            }
            
            // Send request
            var httpResponse = await _httpClient.SendAsync(httpRequest, cancellationToken);
            stopwatch.Stop();
            
            // Build response
            response.StatusCode = httpResponse.StatusCode;
            response.StatusDescription = httpResponse.ReasonPhrase ?? string.Empty;
            response.ResponseTime = stopwatch.ElapsedMilliseconds;
            
            // Extract headers
            foreach (var header in httpResponse.Headers)
            {
                response.Headers[header.Key] = string.Join(", ", header.Value);
            }
            
            if (httpResponse.Content?.Headers != null)
            {
                foreach (var header in httpResponse.Content.Headers)
                {
                    response.Headers[header.Key] = string.Join(", ", header.Value);
                }
            }
            
            // Read response body
            var contentBytes = await httpResponse.Content.ReadAsByteArrayAsync(cancellationToken);
            response.Size = contentBytes.Length;
            
            // Try to read as string
            try
            {
                response.Body = Encoding.UTF8.GetString(contentBytes);
            }
            catch
            {
                response.BinaryBody = contentBytes;
                response.Body = $"[Binary data: {response.FormattedSize}]";
            }
        }
        catch (TaskCanceledException)
        {
            stopwatch.Stop();
            response.StatusCode = 0;
            response.StatusDescription = "Request Timeout";
            response.ResponseTime = stopwatch.ElapsedMilliseconds;
            response.Body = "The request timed out.";
        }
        catch (HttpRequestException ex)
        {
            stopwatch.Stop();
            response.StatusCode = 0;
            response.StatusDescription = "Request Failed";
            response.ResponseTime = stopwatch.ElapsedMilliseconds;
            response.Body = $"Error: {ex.Message}";
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            response.StatusCode = 0;
            response.StatusDescription = "Error";
            response.ResponseTime = stopwatch.ElapsedMilliseconds;
            response.Body = $"Unexpected error: {ex.Message}";
        }
        
        return response;
    }

    private void ApplyAuth(HttpRequestMessage httpRequest, AuthConfig auth)
    {
        if (auth.Type == AuthType.None) return;

        switch (auth.Type)
        {
            case AuthType.Basic:
                var credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{auth.BasicUsername}:{auth.BasicPassword}"));
                httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);
                break;

            case AuthType.Bearer:
                httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", auth.BearerToken);
                break;

            case AuthType.ApiKey:
                if (auth.ApiKeyIn == "header")
                {
                    httpRequest.Headers.TryAddWithoutValidation(auth.ApiKeyName ?? "X-API-Key", auth.ApiKeyValue ?? "");
                }
                else if (auth.ApiKeyIn == "query")
                {
                    var uriBuilder = new UriBuilder(httpRequest.RequestUri!);
                    var query = System.Web.HttpUtility.ParseQueryString(uriBuilder.Query);
                    query[auth.ApiKeyName ?? "api_key"] = auth.ApiKeyValue ?? "";
                    uriBuilder.Query = query.ToString();
                    httpRequest.RequestUri = uriBuilder.Uri;
                }
                break;
        }
    }
    
    /// <summary>
    /// Set request timeout
    /// </summary>
    public void SetTimeout(TimeSpan timeout)
    {
        _httpClient.Timeout = timeout;
    }
}
