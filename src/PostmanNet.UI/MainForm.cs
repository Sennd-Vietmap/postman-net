using PostmanNet.Core.Models;
using PostmanNet.Core.Services;
using PostmanNet.UI.Controls;

namespace PostmanNet.UI;

public partial class MainForm : Form
{
    private readonly HttpService _httpService;
    private readonly DataService _dataService;
    private readonly VariableResolver _variableResolver;
    private readonly ScriptEngine _scriptEngine;
    
    private SplitContainer mainSplitContainer;
    private SidebarControl sidebarControl;
    private TabControl requestTabControl;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel statusLabel;
    private Panel rightPanel;
    
    public MainForm()
    {
        _httpService = new HttpService();
        _dataService = new DataService();
        _variableResolver = new VariableResolver();
        _scriptEngine = new ScriptEngine(_variableResolver, _dataService);
        
        InitializeComponent();
        LoadData();
    }
    
    private void InitializeComponent()
    {
        // Form properties
        Text = "PostmanNet - Lightweight API Client";
        Size = new Size(1400, 900);
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true; // For keyboard shortcuts
        
        // Create menu
        CreateMenu();
        
        // Main split container (Sidebar | Content)
        mainSplitContainer = new SplitContainer
        {
            Dock = DockStyle.Fill,
            SplitterDistance = 300,
            FixedPanel = FixedPanel.Panel1
        };
        
        // Sidebar
        sidebarControl = new SidebarControl(_dataService)
        {
            Dock = DockStyle.Fill
        };
        sidebarControl.RequestSelected += OnRequestSelected;
        sidebarControl.NewRequestClicked += OnNewRequest;
        sidebarControl.RunCollectionRequested += OnRunCollection;
        mainSplitContainer.Panel1.Controls.Add(sidebarControl);
        
        // Right Panel
        rightPanel = new Panel
        {
            Dock = DockStyle.Fill
        };
        
        // Request tab control
        requestTabControl = new TabControl
        {
            Dock = DockStyle.Fill,
            Padding = new Point(10, 3)
        };
        
        var tabContextMenu = new ContextMenuStrip();
        var closeTabItem = new ToolStripMenuItem("Close Tab");
        closeTabItem.Click += (s, e) => CloseSelectedTab();
        tabContextMenu.Items.Add(closeTabItem);
        
        var closeOtherTabsItem = new ToolStripMenuItem("Close Other Tabs");
        closeOtherTabsItem.Click += (s, e) => CloseOtherTabs();
        tabContextMenu.Items.Add(closeOtherTabsItem);
        
        requestTabControl.ContextMenuStrip = tabContextMenu;
        requestTabControl.MouseClick += (s, e) => {
            if (e.Button == MouseButtons.Middle)
            {
                for (int i = 0; i < requestTabControl.TabCount; i++)
                {
                    if (requestTabControl.GetTabRect(i).Contains(e.Location))
                    {
                        requestTabControl.TabPages.RemoveAt(i);
                        break;
                    }
                }
            }
        };
        
        rightPanel.Controls.Add(requestTabControl);
        
        // Add initial tab
        AddNewRequestTab();
        
        mainSplitContainer.Panel2.Controls.Add(rightPanel);
        
        // Status bar
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel("Ready");
        statusStrip.Items.Add(statusLabel);
        
        // Add controls to form
        Controls.Add(mainSplitContainer);
        Controls.Add(statusStrip);
    }
    
    private void CreateMenu()
    {
        var menuStrip = new MenuStrip();
        
        // File menu
        var fileMenu = new ToolStripMenuItem("&File");
        fileMenu.DropDownItems.Add("&New Request", null, (s, e) => AddNewRequestTab());
        fileMenu.DropDownItems.Add("&New Collection", null, (s, e) => sidebarControl.CreateNewCollection());
        fileMenu.DropDownItems.Add(new ToolStripSeparator());
        fileMenu.DropDownItems.Add("E&xit", null, (s, e) => Close());
        menuStrip.Items.Add(fileMenu);
        
        // Edit menu
        var editMenu = new ToolStripMenuItem("&Edit");
        editMenu.DropDownItems.Add("&Environments", null, (s, e) => ShowEnvironmentManager());
        editMenu.DropDownItems.Add("&Global Variables", null, (s, e) => ShowGlobalVariables());
        menuStrip.Items.Add(editMenu);
        
        // Help menu
        var helpMenu = new ToolStripMenuItem("&Help");
        helpMenu.DropDownItems.Add("&About", null, (s, e) => ShowAbout());
        menuStrip.Items.Add(helpMenu);
        
        Controls.Add(menuStrip);
        MainMenuStrip = menuStrip;
    }
    
    private void AddNewRequestTab(Request? request = null)
    {
        request ??= new Request { Name = $"Request {requestTabControl.TabCount + 1}" };
        
        var tabPage = new TabPage(request.Name);
        var requestPanel = new RequestPanel(_httpService, _variableResolver, _dataService)
        {
            Dock = DockStyle.Fill,
            CurrentRequest = request
        };
        
        requestPanel.ResponseReceived += (sender, response) =>
        {
            // Response will be shown in the RequestPanel's response viewer
            statusLabel.Text = $"Response: {response.StatusCode} - {response.FormattedResponseTime}";
        };
        
        tabPage.Controls.Add(requestPanel);
        requestTabControl.TabPages.Add(tabPage);
        requestTabControl.SelectedTab = tabPage;
    }
    
    private void OnRequestSelected(object? sender, Request request)
    {
        // Try to find if a tab for this request is already open
        foreach (TabPage page in requestTabControl.TabPages)
        {
            if (page.Controls[0] is RequestPanel panel && panel.CurrentRequest.Id == request.Id)
            {
                requestTabControl.SelectedTab = page;
                return;
            }
        }
        
        AddNewRequestTab(request);
    }
    
    private void CloseSelectedTab()
    {
        if (requestTabControl.SelectedTab != null)
        {
            requestTabControl.TabPages.Remove(requestTabControl.SelectedTab);
        }
    }
    
    private void CloseOtherTabs()
    {
        var selected = requestTabControl.SelectedTab;
        if (selected == null) return;
        
        var toRemove = requestTabControl.TabPages.Cast<TabPage>()
            .Where(p => p != selected)
            .ToList();
            
        foreach (var page in toRemove)
        {
            requestTabControl.TabPages.Remove(page);
        }
    }
    
    private void OnNewRequest(object? sender, EventArgs e)
    {
        AddNewRequestTab();
    }

    private void OnRunCollection(object? sender, Collection collection)
    {
        var runnerForm = new Forms.CollectionRunnerForm(
            _dataService, 
            _httpService, 
            _scriptEngine, 
            _variableResolver, 
            collection
        );
        runnerForm.ShowDialog();
    }
    
    private void LoadData()
    {
        // Load global variables
        var globalVars = _dataService.GetGlobalVariables();
        _variableResolver.SetGlobalVariables(globalVars);
        
        // Load active environment
        var activeEnv = _dataService.GetActiveEnvironment();
        if (activeEnv != null)
        {
            _variableResolver.SetEnvironmentVariables(activeEnv.Variables);
            statusLabel.Text = $"Environment: {activeEnv.Name}";
        }
    }
    
    private void ShowEnvironmentManager()
    {
        var form = new Forms.EnvironmentManagerForm(_dataService);
        if (form.ShowDialog() == DialogResult.OK)
        {
            LoadData(); // Reload environment data
        }
    }
    
    private void ShowGlobalVariables()
    {
        var form = new Forms.GlobalVariablesForm(_dataService);
        if (form.ShowDialog() == DialogResult.OK)
        {
            LoadData(); // Reload global variables
        }
    }
    
    private void ShowAbout()
    {
        MessageBox.Show(
            "PostmanNet v0.1.0\n\n" +
            "A lightweight, Native AOT API client\n" +
            "Compatible with Postman collections\n\n" +
            "Built with .NET 9, Jint, and LiteDB",
            "About PostmanNet",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        );
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        // Ctrl + N: New Request
        if (keyData == (Keys.Control | Keys.N))
        {
            AddNewRequestTab();
            return true;
        }

        // Ctrl + Enter: Send Request (if RequestPanel is active)
        if (keyData == (Keys.Control | Keys.Enter))
        {
            if (requestTabControl.SelectedTab?.Controls[0] is RequestPanel panel)
            {
                // We'd need to expose a public method to trigger Send
                // For now, let's keep it simple.
            }
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _dataService?.Dispose();
        base.OnFormClosing(e);
    }
}
