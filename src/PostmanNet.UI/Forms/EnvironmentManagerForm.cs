using PostmanNet.Core.Models;
using PostmanNet.Core.Services;
using EnvironmentModel = PostmanNet.Core.Models.Environment;

namespace PostmanNet.UI.Forms;

public class EnvironmentManagerForm : Form
{
    private readonly DataService _dataService;
    private ListBox environmentListBox;
    private DataGridView variablesGrid;
    private Button addButton;
    private Button deleteButton;
    private Button setActiveButton;
    private Button saveButton;
    private Button cancelButton;
    private TextBox nameTextBox;
    
    private List<EnvironmentModel> environments = new();
    private EnvironmentModel? selectedEnvironment;
    
    public EnvironmentManagerForm(DataService dataService)
    {
        _dataService = dataService;
        InitializeComponent();
        LoadEnvironments();
    }
    
    private void InitializeComponent()
    {
        Text = "Manage Environments";
        Size = new Size(800, 600);
        StartPosition = FormStartPosition.CenterParent;
        
        // Left panel - Environment list
        var leftPanel = new Panel
        {
            Dock = DockStyle.Left,
            Width = 250,
            Padding = new Padding(10)
        };
        
        var listLabel = new Label
        {
            Text = "Environments",
            Dock = DockStyle.Top,
            Height = 25
        };
        
        environmentListBox = new ListBox
        {
            Dock = DockStyle.Fill,
            DisplayMember = "Name"
        };
        environmentListBox.SelectedIndexChanged += OnEnvironmentSelected;
        
        var buttonPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 40
        };
        
        addButton = new Button
        {
            Text = "Add",
            Location = new Point(5, 5),
            Width = 75
        };
        addButton.Click += OnAddEnvironment;
        
        deleteButton = new Button
        {
            Text = "Delete",
            Location = new Point(85, 5),
            Width = 75
        };
        deleteButton.Click += OnDeleteEnvironment;
        
        setActiveButton = new Button
        {
            Text = "Set Active",
            Location = new Point(165, 5),
            Width = 75
        };
        setActiveButton.Click += OnSetActive;
        
        buttonPanel.Controls.AddRange(new Control[] { addButton, deleteButton, setActiveButton });
        leftPanel.Controls.Add(environmentListBox);
        leftPanel.Controls.Add(listLabel);
        leftPanel.Controls.Add(buttonPanel);
        
        // Right panel - Environment details
        var rightPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(10)
        };
        
        var nameLabel = new Label
        {
            Text = "Environment Name:",
            Location = new Point(10, 15),
            Width = 120
        };
        
        nameTextBox = new TextBox
        {
            Location = new Point(135, 12),
            Width = 300
        };
        
        var varsLabel = new Label
        {
            Text = "Variables:",
            Location = new Point(10, 45),
            Width = 100
        };
        
        variablesGrid = new DataGridView
        {
            Location = new Point(10, 70),
            Size = new Size(500, 400),
            AutoGenerateColumns = false,
            AllowUserToAddRows = true
        };
        
        variablesGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Key",
            DataPropertyName = "Key",
            Width = 200
        });
        
        variablesGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Value",
            DataPropertyName = "Value",
            Width = 280
        });
        
        var bottomPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 50
        };
        
        saveButton = new Button
        {
            Text = "Save",
            Location = new Point(300, 10),
            Width = 100
        };
        saveButton.Click += OnSave;
        
        cancelButton = new Button
        {
            Text = "Cancel",
            Location = new Point(410, 10),
            Width = 100
        };
        cancelButton.Click += (s, e) => Close();
        
        bottomPanel.Controls.AddRange(new Control[] { saveButton, cancelButton });
        
        rightPanel.Controls.AddRange(new Control[] { nameLabel, nameTextBox, varsLabel, variablesGrid, bottomPanel });
        
        Controls.Add(rightPanel);
        Controls.Add(leftPanel);
    }
    
    private void LoadEnvironments()
    {
        environments = _dataService.GetAllEnvironments().ToList();
        environmentListBox.Items.Clear();
        
        foreach (var env in environments)
        {
            var displayText = env.IsActive ? $"● {env.Name}" : env.Name;
            environmentListBox.Items.Add(new { Text = displayText, Environment = env });
        }
        
        if (environmentListBox.Items.Count > 0)
        {
            environmentListBox.SelectedIndex = 0;
        }
    }
    
    private void OnEnvironmentSelected(object? sender, EventArgs e)
    {
        if (environmentListBox.SelectedItem == null) return;
        
        dynamic selected = environmentListBox.SelectedItem;
        selectedEnvironment = selected.Environment;
        
        nameTextBox.Text = selectedEnvironment.Name;
        
        var varList = selectedEnvironment.Variables
            .Select(kvp => new { Key = kvp.Key, Value = kvp.Value })
            .ToList();
        
        variablesGrid.DataSource = varList;
    }
    
    private void OnAddEnvironment(object? sender, EventArgs e)
    {
        var newEnv = new EnvironmentModel
        {
            Name = "New Environment"
        };
        
        _dataService.SaveEnvironment(newEnv);
        LoadEnvironments();
    }
    
    private void OnDeleteEnvironment(object? sender, EventArgs e)
    {
        if (selectedEnvironment == null) return;
        
        var result = MessageBox.Show(
            $"Delete environment '{selectedEnvironment.Name}'?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        );
        
        if (result == DialogResult.Yes)
        {
            _dataService.DeleteEnvironment(selectedEnvironment.Id);
            LoadEnvironments();
        }
    }
    
    private void OnSetActive(object? sender, EventArgs e)
    {
        if (selectedEnvironment == null) return;
        
        selectedEnvironment.IsActive = true;
        _dataService.SaveEnvironment(selectedEnvironment);
        LoadEnvironments();
    }
    
    private void OnSave(object? sender, EventArgs e)
    {
        if (selectedEnvironment == null) return;
        
        selectedEnvironment.Name = nameTextBox.Text;
        selectedEnvironment.Variables.Clear();
        
        foreach (DataGridViewRow row in variablesGrid.Rows)
        {
            if (row.Cells[0].Value != null && row.Cells[1].Value != null)
            {
                var key = row.Cells[0].Value.ToString();
                var value = row.Cells[1].Value.ToString();
                
                if (!string.IsNullOrWhiteSpace(key) && !string.IsNullOrWhiteSpace(value))
                {
                    selectedEnvironment.Variables[key] = value;
                }
            }
        }
        
        _dataService.SaveEnvironment(selectedEnvironment);
        MessageBox.Show("Environment saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        LoadEnvironments();
    }
}
