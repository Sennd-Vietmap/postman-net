using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System.ComponentModel;

namespace PostmanNet.UI.Controls;

public class MonacoEditor : UserControl
{
    private WebView2 webView;
    private bool isReady = false;
    private string pendingValue = string.Empty;
    
    public event EventHandler<string>? ContentChanged;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string TextContent
    {
        get => GetValueAsync().GetAwaiter().GetResult();
        set
        {
            if (isReady)
            {
                SetValue(value);
            }
            else
            {
                pendingValue = value;
            }
        }
    }

    public MonacoEditor()
    {
        InitializeComponent();
        InitializeWebView();
    }

    private void InitializeComponent()
    {
        webView = new WebView2
        {
            Dock = DockStyle.Fill
        };
        Controls.Add(webView);
    }

    private async void InitializeWebView()
    {
        try
        {
            await webView.EnsureCoreWebView2Async();
            
            // Set up communication
            webView.CoreWebView2.WebMessageReceived += OnWebMessageReceived;
            
            // Load the local HTML file
            string htmlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "monaco-editor", "editor.html");
            
            // For development, we might need a fallback or different path
            if (!File.Exists(htmlPath))
            {
                // Try relative to project structure if running from bin
                htmlPath = Path.Combine(Directory.GetCurrentDirectory(), "Resources", "monaco-editor", "editor.html");
            }

            if (File.Exists(htmlPath))
            {
                webView.CoreWebView2.Navigate(new Uri(htmlPath).AbsoluteUri);
            }
            else
            {
                // Fallback for demo: load directly from string if file missing
                // In production, we should handle this better
                webView.CoreWebView2.NavigateToString("<html><body>Error: Monaco assets not found</body></html>");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"WebView2 initialization failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OnWebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        try
        {
            string json = e.WebMessageAsJson;
            using var doc = System.Text.Json.JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (root.TryGetProperty("type", out var typeProp))
            {
                string type = typeProp.GetString() ?? string.Empty;
                if (type == "READY")
                {
                    isReady = true;
                    if (!string.IsNullOrEmpty(pendingValue))
                    {
                        SetValue(pendingValue);
                        pendingValue = string.Empty;
                    }
                }
                else if (type == "CHANGED" && root.TryGetProperty("value", out var valueProp))
                {
                    ContentChanged?.Invoke(this, valueProp.GetString() ?? string.Empty);
                }
            }
        }
        catch { /* Ignore malformed messages */ }
    }

    private void SetValue(string value)
    {
        string escapedValue = System.Text.Json.JsonSerializer.Serialize(value);
        webView.CoreWebView2.ExecuteScriptAsync($"setValue({escapedValue})");
    }

    private async Task<string> GetValueAsync()
    {
        if (!isReady) return string.Empty;
        string result = await webView.CoreWebView2.ExecuteScriptAsync("getValue()");
        // Result is a JSON string
        return System.Text.Json.JsonSerializer.Deserialize<string>(result) ?? string.Empty;
    }
}
