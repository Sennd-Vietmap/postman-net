using PostmanNet.Core.Models;
using PostmanNet.Core.Services;
using PostmanNet.UI.Utils;
using System.ComponentModel;
using System.Text.Json;

namespace PostmanNet.UI.Controls;

public class RequestPanel : UserControl
{
    private readonly HttpService _httpService;
    private readonly VariableResolver _variableResolver;
    private readonly DataService _dataService;
    private readonly ScriptEngine _scriptEngine;
    
    private ComboBox methodComboBox;
    private TextBox urlTextBox;
    private Button sendButton;
    private TabControl requestTabControl;
    private TabPage headersTabPage;
    private TabPage authTabPage;
    private TabPage bodyTabPage;
    private TabPage preRequestScriptTabPage;
    private TabPage testsTabPage;
    private TabPage testResultsTabPage;
    private DataGridView headersGridView;
    private ComboBox authTypeComboBox;
    private Panel authSettingsPanel;
    private BodyEditor bodyEditor;
    private TextBox preRequestScriptTextBox;
    private TextBox testsScriptTextBox;
    private TestResultsPanel testResultsPanel;
    private RichTextBox responseTextBox;
    private Label statusLabel;
    
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Request CurrentRequest { get; set; } = new();
    public event EventHandler<Response>? ResponseReceived;
    
    public RequestPanel(HttpService httpService, VariableResolver variableResolver, DataService dataService)
    {
        _httpService = httpService;
        _variableResolver = variableResolver;
        _dataService = dataService;
        _scriptEngine = new ScriptEngine(variableResolver, dataService);
        
        InitializeComponent();
        LoadRequest();
    }
    
    private void InitializeComponent()
    {
        // Top panel for URL and method
        var topPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 40,
            Padding = new Padding(5)
        };
        
        methodComboBox = new ComboBox
        {
            Location = new Point(5, 8),
            Width = 100,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        methodComboBox.Items.AddRange(new[] { "GET", "POST", "PUT", "DELETE", "PATCH", "HEAD", "OPTIONS" });
        methodComboBox.SelectedIndex = 0;
        
        urlTextBox = new TextBox
        {
            Location = new Point(110, 8),
            Width = 600,
            PlaceholderText = "Enter request URL..."
        };
        
        sendButton = new Button
        {
            Location = new Point(715, 7),
            Width = 80,
            Text = "Send",
            BackColor = Color.FromArgb(0, 120, 212),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        sendButton.Click += async (s, e) => await SendRequest();
        
        topPanel.Controls.AddRange(new Control[] { methodComboBox, urlTextBox, sendButton });
        
        // Split container for request/response
        var splitContainer = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 250
        };
        
        // Request tabs (Headers, Body)
        requestTabControl = new TabControl { Dock = DockStyle.Fill };
        
        // Headers tab
        headersTabPage = new TabPage("Headers");
        headersGridView = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            AllowUserToAddRows = true
        };
        headersGridView.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Key", DataPropertyName = "Key", Width = 200 });
        headersGridView.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Value", DataPropertyName = "Value", Width = 400 });
        headersTabPage.Controls.Add(headersGridView);
        requestTabControl.TabPages.Add(headersTabPage);

        // Authorization tab
        authTabPage = new TabPage("Authorization");
        var authPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
        var authTypeLabel = new Label { Text = "Type:", Location = new Point(10, 15), Width = 50 };
        authTypeComboBox = new ComboBox { 
            Location = new Point(70, 12), 
            Width = 150, 
            DropDownStyle = ComboBoxStyle.DropDownList 
        };
        authTypeComboBox.Items.AddRange(Enum.GetNames(typeof(AuthType)));
        authTypeComboBox.SelectedIndexChanged += OnAuthTypeChanged;
        
        authSettingsPanel = new Panel { 
            Location = new Point(10, 50), 
            Size = new Size(500, 200) 
        };
        
        authPanel.Controls.Add(authTypeLabel);
        authPanel.Controls.Add(authTypeComboBox);
        authPanel.Controls.Add(authSettingsPanel);
        authTabPage.Controls.Add(authPanel);
        requestTabControl.TabPages.Add(authTabPage);
        
        // Body tab
        bodyTabPage = new TabPage("Body");
        bodyEditor = new BodyEditor { Dock = DockStyle.Fill };
        bodyTabPage.Controls.Add(bodyEditor);
        requestTabControl.TabPages.Add(bodyTabPage);
        
        // Pre-request Script tab
        preRequestScriptTabPage = new TabPage("Pre-request Script");
        preRequestScriptTextBox = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            Font = new Font("Consolas", 10),
            ScrollBars = ScrollBars.Both,
            PlaceholderText = "// JavaScript code to execute before sending the request\npm.environment.set('variable', 'value');"
        };
        preRequestScriptTabPage.Controls.Add(preRequestScriptTextBox);
        requestTabControl.TabPages.Add(preRequestScriptTabPage);
        
        // Tests tab
        testsTabPage = new TabPage("Tests");
        testsScriptTextBox = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            Font = new Font("Consolas", 10),
            ScrollBars = ScrollBars.Both,
            PlaceholderText = "// JavaScript code to test the response\npm.test('Status is 200', () => {\n    pm.expect(pm.response.code).to.equal(200);\n});"
        };
        testsTabPage.Controls.Add(testsScriptTextBox);
        requestTabControl.TabPages.Add(testsTabPage);
        
        // Test Results tab
        testResultsTabPage = new TabPage("Test Results");
        testResultsPanel = new TestResultsPanel { Dock = DockStyle.Fill };
        testResultsTabPage.Controls.Add(testResultsPanel);
        requestTabControl.TabPages.Add(testResultsTabPage);
        
        splitContainer.Panel1.Controls.Add(requestTabControl);
        
        // Response panel
        var responsePanel = new Panel { Dock = DockStyle.Fill };
        
        statusLabel = new Label
        {
            Dock = DockStyle.Top,
            Height = 30,
            Text = "Status: Ready",
            Padding = new Padding(5),
            BackColor = Color.LightGray
        };
        
        responseTextBox = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            Font = new Font("Consolas", 10),
            WordWrap = false
        };
        
        responsePanel.Controls.Add(responseTextBox);
        responsePanel.Controls.Add(statusLabel);
        
        splitContainer.Panel2.Controls.Add(responsePanel);
        
        // Add to control
        Controls.Add(splitContainer);
        Controls.Add(topPanel);
    }
    
    private void LoadRequest()
    {
        methodComboBox.SelectedItem = CurrentRequest.Method;
        urlTextBox.Text = CurrentRequest.Url;
        
        // Load headers
        var headersList = CurrentRequest.Headers.Select(h => new { Key = h.Key, Value = h.Value }).ToList();
        headersGridView.DataSource = headersList;
        
        // Load body
        bodyEditor.BodyType = CurrentRequest.BodyType;
        bodyEditor.BodyContent = CurrentRequest.Body ?? string.Empty;
        
        // Load scripts
        preRequestScriptTextBox.Text = CurrentRequest.PreRequestScript ?? string.Empty;
        testsScriptTextBox.Text = CurrentRequest.TestScript ?? string.Empty;

        // Load auth
        authTypeComboBox.SelectedItem = CurrentRequest.Auth.Type.ToString();
        UpdateAuthUI();
    }

    private void OnAuthTypeChanged(object? sender, EventArgs e)
    {
        if (Enum.TryParse<AuthType>(authTypeComboBox.SelectedItem?.ToString(), out var type))
        {
            CurrentRequest.Auth.Type = type;
            UpdateAuthUI();
        }
    }

    private void UpdateAuthUI()
    {
        authSettingsPanel.Controls.Clear();
        var type = CurrentRequest.Auth.Type;

        switch (type)
        {
            case AuthType.Basic:
                AddAuthField("Username:", "username", CurrentRequest.Auth.BasicUsername, 0);
                AddAuthField("Password:", "password", CurrentRequest.Auth.BasicPassword, 30, true);
                break;
            case AuthType.Bearer:
                AddAuthField("Token:", "token", CurrentRequest.Auth.BearerToken, 0);
                break;
            case AuthType.ApiKey:
                AddAuthField("Key:", "key", CurrentRequest.Auth.ApiKeyName, 0);
                AddAuthField("Value:", "value", CurrentRequest.Auth.ApiKeyValue, 30);
                var inLabel = new Label { Text = "Add to:", Location = new Point(0, 65), Width = 60 };
                var inCombo = new ComboBox { Location = new Point(70, 62), Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
                inCombo.Items.AddRange(new[] { "header", "query" });
                inCombo.SelectedItem = CurrentRequest.Auth.ApiKeyIn ?? "header";
                inCombo.SelectedIndexChanged += (s, e) => CurrentRequest.Auth.ApiKeyIn = inCombo.SelectedItem?.ToString();
                authSettingsPanel.Controls.Add(inLabel);
                authSettingsPanel.Controls.Add(inCombo);
                break;
        }
    }

    private void AddAuthField(string labelText, string settingKey, string? value, int y, bool isPassword = false)
    {
        var label = new Label { Text = labelText, Location = new Point(0, y + 3), Width = 70 };
        var textBox = new TextBox { 
            Location = new Point(70, y), 
            Width = 300, 
            Text = value ?? "",
            UseSystemPasswordChar = isPassword
        };
        textBox.TextChanged += (s, e) => CurrentRequest.Auth.Settings[settingKey] = textBox.Text;
        authSettingsPanel.Controls.Add(label);
        authSettingsPanel.Controls.Add(textBox);
    }
    
    private async Task SendRequest()
    {
        try
        {
            sendButton.Enabled = false;
            sendButton.Text = "Sending...";
            statusLabel.Text = "Status: Sending request...";
            statusLabel.BackColor = Color.LightBlue;
            
            // Update request from UI
            CurrentRequest.Method = methodComboBox.SelectedItem?.ToString() ?? "GET";
            CurrentRequest.Url = _variableResolver.Resolve(urlTextBox.Text);
            
            // Get headers from grid
            CurrentRequest.Headers.Clear();
            foreach (DataGridViewRow row in headersGridView.Rows)
            {
                if (row.Cells[0].Value != null && row.Cells[1].Value != null)
                {
                    var key = row.Cells[0].Value.ToString();
                    var value = row.Cells[1].Value.ToString();
                    if (!string.IsNullOrWhiteSpace(key) && !string.IsNullOrWhiteSpace(value))
                    {
                        CurrentRequest.Headers[key] = _variableResolver.Resolve(value);
                    }
                }
            }
            
            // Get body
            CurrentRequest.BodyType = bodyEditor.BodyType;
            CurrentRequest.Body = bodyEditor.BodyContent;
            
            // Get scripts
            CurrentRequest.PreRequestScript = preRequestScriptTextBox.Text;
            CurrentRequest.TestScript = testsScriptTextBox.Text;
            
            // Execute pre-request script
            if (!string.IsNullOrWhiteSpace(CurrentRequest.PreRequestScript))
            {
                try
                {
                    _scriptEngine.ExecutePreRequestScript(CurrentRequest.PreRequestScript, CurrentRequest);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Pre-request script error: {ex.Message}", "Script Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            
            // Send request
            var response = await _httpService.SendRequestAsync(CurrentRequest);
            
            // Execute test script
            List<TestResult> testResults = new();
            if (!string.IsNullOrWhiteSpace(CurrentRequest.TestScript))
            {
                try
                {
                    testResults = _scriptEngine.ExecuteTestScript(CurrentRequest.TestScript, CurrentRequest, response);
                    testResultsPanel.DisplayResults(testResults);
                    
                    // Switch to test results tab if there are tests
                    if (testResults.Count > 0)
                    {
                        requestTabControl.SelectedTab = testResultsTabPage;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Test script error: {ex.Message}", "Script Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            
            // Display response
            DisplayResponse(response);
            
            ResponseReceived?.Invoke(this, response);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error sending request: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            sendButton.Enabled = true;
            sendButton.Text = "Send";
        }
    }
    
    private void DisplayResponse(Response response)
    {
        // Update status
        var statusColor = response.IsSuccess ? Color.LightGreen : Color.LightCoral;
        statusLabel.BackColor = statusColor;
        statusLabel.Text = $"Status: {(int)response.StatusCode} {response.StatusDescription} | Time: {response.FormattedResponseTime} | Size: {response.FormattedSize}";
        
        // Format and display body
        try
        {
            // Try to parse as JSON and format
            var jsonDoc = JsonDocument.Parse(response.Body);
            var formatted = JsonSerializer.Serialize(jsonDoc, new JsonSerializerOptions { WriteIndented = true });
            responseTextBox.Text = formatted;
            JsonFormatter.ApplySyntaxHighlighting(responseTextBox, formatted);
        }
        catch
        {
            // Not JSON, display as-is
            responseTextBox.Text = response.Body;
        }
    }
}
