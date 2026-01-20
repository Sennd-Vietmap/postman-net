using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PostmanNet.Core.Models;

namespace PostmanNet.UI.Controls;

public class TestResultsPanel : UserControl
{
    private ListView testListView = null!;
    private Label summaryLabel = null!;
    
    public TestResultsPanel()
    {
        InitializeComponent();
    }
    
    private void InitializeComponent()
    {
        summaryLabel = new Label
        {
            Dock = DockStyle.Top,
            Height = 30,
            Text = "No tests run yet",
            Padding = new Padding(5),
            BackColor = Color.LightGray,
            Font = new Font(Font.FontFamily, 10, FontStyle.Bold)
        };
        
        testListView = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            GridLines = true
        };
        
        testListView.Columns.Add("Status", 60);
        testListView.Columns.Add("Test Name", 300);
        testListView.Columns.Add("Time", 80);
        testListView.Columns.Add("Error", 300);
        
        Controls.Add(testListView);
        Controls.Add(summaryLabel);
    }
    
    public void DisplayResults(List<TestResult> results)
    {
        testListView.Items.Clear();
        
        if (results.Count == 0)
        {
            summaryLabel.Text = "No tests run";
            summaryLabel.BackColor = Color.LightGray;
            return;
        }
        
        var passed = results.Count(r => r.Passed);
        var failed = results.Count - passed;
        
        summaryLabel.Text = $"Tests: {passed} passed, {failed} failed ({results.Count} total)";
        summaryLabel.BackColor = failed == 0 ? Color.LightGreen : Color.LightCoral;
        
        foreach (var result in results)
        {
            var item = new ListViewItem(result.Passed ? "✓ PASS" : "✗ FAIL");
            item.ForeColor = result.Passed ? Color.Green : Color.Red;
            item.SubItems.Add(result.Name);
            item.SubItems.Add($"{result.ExecutionTime} ms");
            item.SubItems.Add(result.ErrorMessage ?? "");
            
            testListView.Items.Add(item);
        }
    }
}
