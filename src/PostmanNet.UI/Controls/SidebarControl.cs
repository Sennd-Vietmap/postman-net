using PostmanNet.Core.Models;
using PostmanNet.Core.Services;

namespace PostmanNet.UI.Controls;

public class SidebarControl : UserControl
{
    private readonly DataService _dataService;
    private TreeView treeView;
    private ToolStrip toolStrip;
    
    public event EventHandler<Request>? RequestSelected;
    public event EventHandler? NewRequestClicked;
    public event EventHandler<Collection>? RunCollectionRequested;
    
    public SidebarControl(DataService dataService)
    {
        _dataService = dataService;
        InitializeComponent();
        LoadCollections();
    }
    
    private void InitializeComponent()
    {
        // Toolbar
        toolStrip = new ToolStrip();
        var newCollectionButton = new ToolStripButton("New Collection");
        newCollectionButton.Click += (s, e) => CreateNewCollection();
        toolStrip.Items.Add(newCollectionButton);
        
        var newRequestButton = new ToolStripButton("New Request");
        newRequestButton.Click += (s, e) => NewRequestClicked?.Invoke(this, EventArgs.Empty);
        toolStrip.Items.Add(newRequestButton);
        
        // Context Menu
        var contextMenu = new ContextMenuStrip();
        var runItem = new ToolStripMenuItem("Run Collection...");
        runItem.Click += (s, e) => {
            if (treeView.SelectedNode?.Tag is Collection collection)
            {
                RunCollectionRequested?.Invoke(this, collection);
            }
        };
        contextMenu.Items.Add(runItem);
        
        // TreeView
        treeView = new TreeView
        {
            Dock = DockStyle.Fill,
            HideSelection = false,
            ContextMenuStrip = contextMenu
        };
        treeView.NodeMouseDoubleClick += OnNodeDoubleClick;
        
        // Add controls
        Controls.Add(treeView);
        Controls.Add(toolStrip);
    }
    
    public void LoadCollections()
    {
        treeView.Nodes.Clear();
        
        var collections = _dataService.GetAllCollections();
        foreach (var collection in collections)
        {
            var collectionNode = new TreeNode(collection.Name)
            {
                Tag = collection
            };
            
            foreach (var request in collection.Requests)
            {
                var requestNode = new TreeNode($"[{request.Method}] {request.Name}")
                {
                    Tag = request
                };
                collectionNode.Nodes.Add(requestNode);
            }
            
            treeView.Nodes.Add(collectionNode);
        }
        
        treeView.ExpandAll();
    }
    
    public void CreateNewCollection()
    {
        var collection = new Collection
        {
            Name = "New Collection"
        };
        
        _dataService.SaveCollection(collection);
        LoadCollections();
    }
    
    private void OnNodeDoubleClick(object? sender, TreeNodeMouseClickEventArgs e)
    {
        if (e.Node.Tag is Request request)
        {
            RequestSelected?.Invoke(this, request);
        }
    }
}
