using PostmanNet.Core.Models;
using System.ComponentModel;

namespace PostmanNet.UI.Controls;

public class BodyEditor : UserControl
{
    private Panel typePanel;
    private RadioButton noneRadio;
    private RadioButton jsonRadio;
    private RadioButton formDataRadio;
    private RadioButton urlEncodedRadio;
    private RadioButton rawRadio;
    
    private Panel contentPanel;
    private TextBox jsonTextBox;
    private DataGridView formDataGrid;
    private DataGridView urlEncodedGrid;
    private TextBox rawTextBox;
    
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public BodyType BodyType { get; set; } = BodyType.None;
    
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string BodyContent { get; set; } = string.Empty;
    
    public BodyEditor()
    {
        InitializeComponent();
    }
    
    private void InitializeComponent()
    {
        // Type selection panel
        typePanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 35,
            Padding = new Padding(5)
        };
        
        noneRadio = new RadioButton { Text = "None", Location = new Point(5, 8), Width = 70, Checked = true };
        jsonRadio = new RadioButton { Text = "JSON", Location = new Point(80, 8), Width = 70 };
        formDataRadio = new RadioButton { Text = "Form-data", Location = new Point(155, 8), Width = 100 };
        urlEncodedRadio = new RadioButton { Text = "x-www-form-urlencoded", Location = new Point(260, 8), Width = 180 };
        rawRadio = new RadioButton { Text = "Raw", Location = new Point(445, 8), Width = 70 };
        
        noneRadio.CheckedChanged += OnTypeChanged;
        jsonRadio.CheckedChanged += OnTypeChanged;
        formDataRadio.CheckedChanged += OnTypeChanged;
        urlEncodedRadio.CheckedChanged += OnTypeChanged;
        rawRadio.CheckedChanged += OnTypeChanged;
        
        typePanel.Controls.AddRange(new Control[] { noneRadio, jsonRadio, formDataRadio, urlEncodedRadio, rawRadio });
        
        // Content panel
        contentPanel = new Panel { Dock = DockStyle.Fill };
        
        // JSON editor
        jsonTextBox = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            Font = new Font("Consolas", 10),
            ScrollBars = ScrollBars.Both,
            Visible = false
        };
        
        // Form-data grid
        formDataGrid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            AllowUserToAddRows = true,
            Visible = false
        };
        formDataGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Key", DataPropertyName = "Key", Width = 200 });
        formDataGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Value", DataPropertyName = "Value", Width = 400 });
        
        // URL-encoded grid
        urlEncodedGrid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            AllowUserToAddRows = true,
            Visible = false
        };
        urlEncodedGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Key", DataPropertyName = "Key", Width = 200 });
        urlEncodedGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Value", DataPropertyName = "Value", Width = 400 });
        
        // Raw editor
        rawTextBox = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            Font = new Font("Consolas", 10),
            ScrollBars = ScrollBars.Both,
            Visible = false
        };
        
        contentPanel.Controls.AddRange(new Control[] { jsonTextBox, formDataGrid, urlEncodedGrid, rawTextBox });
        
        Controls.Add(contentPanel);
        Controls.Add(typePanel);
    }
    
    private void OnTypeChanged(object? sender, EventArgs e)
    {
        // Hide all
        jsonTextBox.Visible = false;
        formDataGrid.Visible = false;
        urlEncodedGrid.Visible = false;
        rawTextBox.Visible = false;
        
        // Show selected
        if (jsonRadio.Checked)
        {
            BodyType = BodyType.Json;
            jsonTextBox.Visible = true;
            jsonTextBox.Text = BodyContent;
        }
        else if (formDataRadio.Checked)
        {
            BodyType = BodyType.FormData;
            formDataGrid.Visible = true;
        }
        else if (urlEncodedRadio.Checked)
        {
            BodyType = BodyType.UrlEncoded;
            urlEncodedGrid.Visible = true;
        }
        else if (rawRadio.Checked)
        {
            BodyType = BodyType.Raw;
            rawTextBox.Visible = true;
            rawTextBox.Text = BodyContent;
        }
        else
        {
            BodyType = BodyType.None;
        }
    }
    
    public void UpdateBodyContent()
    {
        if (jsonRadio.Checked)
        {
            BodyContent = jsonTextBox.Text;
        }
        else if (rawRadio.Checked)
        {
            BodyContent = rawTextBox.Text;
        }
        else
        {
            BodyContent = string.Empty;
        }
    }
}
