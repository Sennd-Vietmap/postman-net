using PostmanNet.Core.Models;
using PostmanNet.Core.Services;

namespace PostmanNet.UI.Forms;

public class CollectionRunnerForm : Form
{
    private readonly DataService _dataService;
    private readonly CollectionRunner _runner;
    private readonly Collection _collection;
    
    private ComboBox environmentComboBox;
    private NumericUpDown iterationsNumeric;
    private NumericUpDown delayNumeric;
    private Button runButton;
    private ProgressBar progressBar;
    private Label progressLabel;
    private ListView resultsListView;
    private Button viewReportButton;
    
    private TestRunReport? lastReport;
    private CancellationTokenSource? _cts;

    public CollectionRunnerForm(DataService dataService, HttpService httpService, ScriptEngine scriptEngine, VariableResolver variableResolver, Collection collection)
    {
        _dataService = dataService;
        _collection = collection;
        _runner = new CollectionRunner(httpService, scriptEngine, variableResolver);
        
        InitializeComponent();
        LoadEnvironments();
        
        _runner.RequestCompleted += OnRequestCompleted;
        _runner.ProgressUpdated += OnProgressUpdated;
    }

    private void InitializeComponent()
    {
        Text = $"Collection Runner - {_collection.Name}";
        Size = new Size(800, 600);
        StartPosition = FormStartPosition.CenterParent;

        var headerPanel = new Panel { Dock = DockStyle.Top, Height = 120, Padding = new Padding(10) };
        
        var envLabel = new Label { Text = "Environment:", Location = new Point(10, 15), Width = 80 };
        environmentComboBox = new ComboBox { Location = new Point(100, 12), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
        
        var iterLabel = new Label { Text = "Iterations:", Location = new Point(10, 45), Width = 80 };
        iterationsNumeric = new NumericUpDown { Location = new Point(100, 42), Width = 60, Minimum = 1, Maximum = 1000, Value = 1 };
        
        var delayLabel = new Label { Text = "Delay (ms):", Location = new Point(180, 45), Width = 80 };
        delayNumeric = new NumericUpDown { Location = new Point(270, 42), Width = 60, Minimum = 0, Maximum = 10000, Value = 0 };
        
        runButton = new Button { Text = "Run Collection", Location = new Point(10, 80), Width = 150, Height = 30, BackColor = Color.FromArgb(0, 120, 212), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        runButton.Click += OnRunClick;
        
        headerPanel.Controls.AddRange(new Control[] { envLabel, environmentComboBox, iterLabel, iterationsNumeric, delayLabel, delayNumeric, runButton });
        
        var footerPanel = new Panel { Dock = DockStyle.Bottom, Height = 80, Padding = new Padding(10) };
        progressBar = new ProgressBar { Dock = DockStyle.Top, Height = 20 };
        progressLabel = new Label { Dock = DockStyle.Top, Height = 20, Text = "Ready" };
        
        viewReportButton = new Button { Text = "View Full Report", Dock = DockStyle.Right, Width = 120, Enabled = false };
        viewReportButton.Click += (s, e) => { if (lastReport != null) new TestReportForm(lastReport).ShowDialog(); };
        
        footerPanel.Controls.Add(progressLabel);
        footerPanel.Controls.Add(progressBar);
        footerPanel.Controls.Add(viewReportButton);
        
        resultsListView = new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, GridLines = true };
        resultsListView.Columns.Add("Status", 60);
        resultsListView.Columns.Add("Method", 60);
        resultsListView.Columns.Add("Name", 300);
        resultsListView.Columns.Add("Time", 80);
        resultsListView.Columns.Add("Tests", 150);
        
        Controls.Add(resultsListView);
        Controls.Add(footerPanel);
        Controls.Add(headerPanel);
    }

    private void LoadEnvironments()
    {
        var envs = _dataService.GetAllEnvironments().ToList();
        environmentComboBox.Items.Add("No Environment");
        foreach (var env in envs) environmentComboBox.Items.Add(env);
        environmentComboBox.SelectedIndex = 0;
    }

    private async void OnRunClick(object? sender, EventArgs e)
    {
        if (_cts != null)
        {
            _cts.Cancel();
            runButton.Text = "Stopping...";
            runButton.Enabled = false;
            return;
        }

        resultsListView.Items.Clear();
        progressBar.Value = 0;
        viewReportButton.Enabled = false;
        runButton.Text = "Stop Run";
        runButton.BackColor = Color.IndianRed;
        
        _cts = new CancellationTokenSource();
        
        try
        {
            lastReport = await _runner.RunCollectionAsync(
                _collection, 
                (int)iterationsNumeric.Value, 
                (int)delayNumeric.Value, 
                _cts.Token
            );
            
            progressLabel.Text = $"Run Complete: {lastReport.Results.Count} requests, {lastReport.PassedTests} passed, {lastReport.FailedTests} failed";
            viewReportButton.Enabled = true;
        }
        catch (OperationCanceledException)
        {
            progressLabel.Text = "Run Cancelled";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Runner error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _cts.Dispose();
            _cts = null;
            runButton.Text = "Run Collection";
            runButton.Enabled = true;
            runButton.BackColor = Color.FromArgb(0, 120, 212);
        }
    }

    private void OnRequestCompleted(RequestResult result)
    {
        if (InvokeRequired)
        {
            Invoke(new Action<RequestResult>(OnRequestCompleted), result);
            return;
        }

        var item = new ListViewItem(result.StatusCode.ToString());
        item.ForeColor = result.Success ? Color.Green : Color.Red;
        item.SubItems.Add(result.Method);
        item.SubItems.Add(result.Name);
        item.SubItems.Add($"{result.ResponseTime} ms");
        
        var passed = result.TestResults.Count(t => t.Passed);
        item.SubItems.Add($"{passed}/{result.TestResults.Count} passed");
        
        resultsListView.Items.Add(item);
        item.EnsureVisible();
    }

    private void OnProgressUpdated(int current, int total)
    {
        if (InvokeRequired)
        {
            Invoke(new Action<int, int>(OnProgressUpdated), current, total);
            return;
        }

        progressBar.Maximum = total;
        progressBar.Value = current;
        progressLabel.Text = $"Running: {current} of {total} requests...";
    }
}
