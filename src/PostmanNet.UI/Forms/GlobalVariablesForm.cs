using PostmanNet.Core.Services;

namespace PostmanNet.UI.Forms;

public class GlobalVariablesForm : Form
{
    private readonly DataService _dataService;
    private DataGridView variablesGrid;
    private Button saveButton;
    private Button cancelButton;
    
    public GlobalVariablesForm(DataService dataService)
    {
        _dataService = dataService;
        InitializeComponent();
        LoadGlobalVariables();
    }
    
    private void InitializeComponent()
    {
        Text = "Global Variables";
        Size = new Size(600, 500);
        StartPosition = FormStartPosition.CenterParent;
        
        var label = new Label
        {
            Text = "Global Variables (available across all collections and environments):",
            Location = new Point(10, 10),
            Size = new Size(550, 20)
        };
        
        variablesGrid = new DataGridView
        {
            Location = new Point(10, 40),
            Size = new Size(560, 370),
            AutoGenerateColumns = false,
            AllowUserToAddRows = true
        };
        
        variablesGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Key",
            DataPropertyName = "Key",
            Width = 250
        });
        
        variablesGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Value",
            DataPropertyName = "Value",
            Width = 290
        });
        
        saveButton = new Button
        {
            Text = "Save",
            Location = new Point(370, 420),
            Width = 100
        };
        saveButton.Click += OnSave;
        
        cancelButton = new Button
        {
            Text = "Cancel",
            Location = new Point(480, 420),
            Width = 100
        };
        cancelButton.Click += (s, e) => Close();
        
        Controls.AddRange(new Control[] { label, variablesGrid, saveButton, cancelButton });
    }
    
    private void LoadGlobalVariables()
    {
        var globals = _dataService.GetGlobalVariables();
        var varList = globals.Select(kvp => new { Key = kvp.Key, Value = kvp.Value }).ToList();
        variablesGrid.DataSource = varList;
    }
    
    private void OnSave(object? sender, EventArgs e)
    {
        var globals = new Dictionary<string, string>();
        
        foreach (DataGridViewRow row in variablesGrid.Rows)
        {
            if (row.Cells[0].Value != null && row.Cells[1].Value != null)
            {
                var key = row.Cells[0].Value.ToString();
                var value = row.Cells[1].Value.ToString();
                
                if (!string.IsNullOrWhiteSpace(key) && !string.IsNullOrWhiteSpace(value))
                {
                    globals[key] = value;
                }
            }
        }
        
        _dataService.SaveGlobalVariables(globals);
        MessageBox.Show("Global variables saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        DialogResult = DialogResult.OK;
        Close();
    }
}
