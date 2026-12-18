using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Syncfusion.Maui.Diagram;

namespace SampleBrowser.Maui.Diagram.SfDiagram;

/// <summary>Data model for a small mind-map hierarchy.</summary>
public class MindMapItem : INotifyPropertyChanged
{
    private string branch = string.Empty;
    private string label = string.Empty;
    private bool isExpanded = true;

    public MindMapItem(string id, string? parentId, string label, string branch)
    {
        Id = id;
        ParentId = parentId;
        Label = label;
        Branch = branch;
    }

    public string Id { get; }

    public string? ParentId { get; }

    public string Label
    {
        get => label;
        set => Set(ref label, value);
    }

    public string Branch
    {
        get => branch;
        set => Set(ref branch, value);
    }

    public bool IsExpanded
    {
        get => isExpanded;
        set => Set(ref isExpanded, value);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void Set<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

/// <summary>View-model for the MAUI mind map sample.</summary>
public class MindMapViewModel : INotifyPropertyChanged
{
    private string orientation = nameof(LayoutOrientation.Horizontal);
    private double horizontalSpacing = 40;
    private double verticalSpacing = 40;
    private int layoutRequestId;
    private DiagramLayout autoLayout = null!;

    public MindMapViewModel()
    {
        Items = new ObservableCollection<MindMapItem>(MindMapViewModel.CreateItems());
        OrientationOptions = new[] { nameof(LayoutOrientation.Horizontal), nameof(LayoutOrientation.Vertical) };
        DataSourceSettings = CreateDataSourceSettings();
        NodeDefaults = CreateNodeDefaults();
        ConnectorDefaults = CreateConnectorDefaults();
        autoLayout = CreateAutoLayout();
    }

    public ObservableCollection<MindMapItem> Items { get; }

    public IList<string> OrientationOptions { get; }

    public DataSourceSettings DataSourceSettings { get; }

    public NodeDefaults NodeDefaults { get; }

    public ConnectorDefaults ConnectorDefaults { get; }

    public DiagramLayout AutoLayout
    {
        get => autoLayout;
        private set => Set(ref autoLayout, value);
    }

    public int LayoutRequestId
    {
        get => layoutRequestId;
        private set => Set(ref layoutRequestId, value);
    }

    public string Orientation
    {
        get => orientation;
        set
        {
            if (string.IsNullOrEmpty(value) || !Enum.IsDefined(typeof(LayoutOrientation), value))
                return;

            if (Set(ref orientation, value))
                RefreshLayout();
        }
    }

    public double HorizontalSpacing
    {
        get => horizontalSpacing;
        set { if (Set(ref horizontalSpacing, value)) RefreshLayout(); }
    }

    public double VerticalSpacing
    {
        get => verticalSpacing;
        set { if (Set(ref verticalSpacing, value)) RefreshLayout(); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private static MindMapItem[] CreateItems()
    {

        var items = new List<MindMapItem>
        {
            new("root", null, "Creativity", "Root"),
            new("brainstorming", "root", "Brainstorming", "Left"),
            new("complementing", "root", "Complementing", "Right"),
        };

        void Add(string parent, string side, params string[] labels)
        {
            foreach (var label in labels)
                items.Add(new MindMapItem(label.ToLowerInvariant().Replace(' ', '_'), parent, label, side));
        }

        Add("brainstorming", "Left", "Sessions", "Generate");
        Add("sessions", "Left", "Local", "Remote", "Individual", "Teams");
        Add("generate", "Left", "Ideas", "Engagement");
        Add("ideas", "Left", "Product", "Service", "Business Direction");
        Add("engagement", "Left", "Empowering", "Ownership");

        Add("complementing", "Right", "Information", "Expectations");
        Add("information", "Right", "Competitors", "Products", "Features", "Other Data");
        Add("expectations", "Right", "Organization", "Customer", "Staff", "Stakeholders");

        return items.ToArray();
    }

    private DataSourceSettings CreateDataSourceSettings()
    {
        return new DataSourceSettings
        {
            DataSource = Items,
            Id = nameof(MindMapItem.Id),
            ParentId = nameof(MindMapItem.ParentId),
            IsExpandedPath = nameof(MindMapItem.IsExpanded),
            WriteBackExpandState = true,
            AdditionalDataPaths = new ObservableCollection<string>
            {
                nameof(MindMapItem.Label),
                nameof(MindMapItem.Branch),
            },
        };
    }

    private static NodeDefaults CreateNodeDefaults() => new()
    {
        Width = 142,
        Height = 42,
        Shape = NodeBasicShapes.Ellipse,
        ExpandIcon = new ExpandIcon(),      // no collapse/expand icons, as in the EJ2 sample
        CollapseIcon = new ExpandIcon(),
        Annotations = new ObservableCollection<AnnotationMapping>
        {
            new()
            {
                TextPath = nameof(MindMapItem.Label),
                Offset = new Point(0.5, 0.5),
                TextColor = Colors.White,
                FontSize = 14,
            },
        },
    };

    private static ConnectorDefaults CreateConnectorDefaults() => new()
    {
        Type = ConnectorSegmentType.Bezier,
        ShowTargetArrow = false,
    };

    // EJ2 getNodeDefaults: root and first-level topics are filled ellipses; deeper topics are a thin colored
    // bar with the label sitting above it.
    public Action<Node> GetNodeDefaults { get; } = node =>
    {
        if (node.Data is not MindMapItem item)
            return;

        node.Constraints = NodeConstraints.Select;      // EJ2: NodeConstraints.Default & ~Drag (nodes can't be dragged)

        if (item.Branch == "Root" || item.ParentId == "root")
        {
            node.Shape = new BasicShape { Shape = NodeBasicShapes.Ellipse };
            node.Style = new ShapeStyle
            {
                Fill = Color.FromArgb(item.Branch == "Root" ? "#E74C3C" : "#F39C12"),
                StrokeColor = Colors.Transparent,
                StrokeWidth = 2,
            };
            node.Annotations[0].Style.Color = Colors.White;
        }
        else
        {
            node.Shape = new BasicShape { Shape = NodeBasicShapes.Rectangle };
            node.Style = new ShapeStyle { Fill = BranchColor(item.Branch), StrokeWidth = 0 };
            node.Width = 100;
            node.Height = 4;
            node.Annotations[0].Offset = new DiagramPoint(0.5, 0);
            node.Annotations[0].VerticalAlignment = Syncfusion.Maui.Diagram.VerticalAlignment.Bottom;
            node.Annotations[0].Style.Color = Colors.Black;
        }
    };

    // EJ2 getConnectorDefaults: Bezier connectors colored by the target topic's branch.
    public Action<Connector, Node, Node> GetConnectorDefaults { get; } = (connector, _, target) =>
    {
        connector.Type = ConnectorSegmentType.Bezier;
        connector.Style = new ShapeStyle
        {
            StrokeColor = target.Data is MindMapItem item ? BranchColor(item.Branch) : Colors.DarkSlateBlue,
            StrokeWidth = 5,
        };
    };

    private const string LeftArrow = "M11.924,6.202 L4.633,6.202 L4.633,9.266 L0,4.633 L4.632,0 L4.632,3.551 L11.923,3.551 L11.923,6.202Z";
    private const string RightArrow = "M0,3.063 L7.292,3.063 L7.292,0 L11.924,4.633 L7.292,9.266 L7.292,5.714 L0.001,5.714 L0.001,3.063Z";
    private const string DeleteIcon = "M 7.04 22.13 L 92.95 22.13 L 92.95 88.8 C 92.95 91.92 91.55 94.58 88.76 96.74 C 85.97 98.91 82.55 100 78.52 100 L 21.48 100 C 17.45 100 14.03 98.91 11.24 96.74 C 8.45 94.58 7.04 91.92 7.04 88.8 z M 32.22 0 L 67.78 0 L 75.17 5.47 L 100 5.47 L 100 16.67 L 0 16.67 L 0 5.47 L 24.83 5.47 z";

    // EJ2 selection handles: the root offers an "add" handle on both sides; any other topic offers "add" on its
    // outer side and "delete" on the side facing the root.
    public Func<Node, IList<UserHandle>?> GetUserHandles { get; } = node =>
    {
        if (node.Data is not MindMapItem item)
            return null;

        var isMobile = DeviceInfo.Platform == DevicePlatform.Android || DeviceInfo.Platform == DevicePlatform.iOS;

        UserHandle Handle(string name, string path, UserHandleSide side) => new()
        {
            Name = name,
            PathData = path,
            Side = side,
            Offset = 1,
            Margin = side == UserHandleSide.Left
                ? new Thickness(0, 0, isMobile ? 5 : 10, 0)
                : new Thickness(isMobile ? 5 : 10, 0, 0, 0),
            HorizontalAlignment = side == UserHandleSide.Left ? Syncfusion.Maui.Diagram.HorizontalAlignment.Right : Syncfusion.Maui.Diagram.HorizontalAlignment.Left,
            VerticalAlignment = Syncfusion.Maui.Diagram.VerticalAlignment.Top,
        };

        if (item.Branch == "Root")
            return new[] { Handle("addLeft", LeftArrow, UserHandleSide.Left), Handle("addRight", RightArrow, UserHandleSide.Right) };

        var onLeft = string.Equals(item.Branch, "Left", StringComparison.OrdinalIgnoreCase);
        return new[]
        {
            Handle("add", onLeft ? LeftArrow : RightArrow, onLeft ? UserHandleSide.Left : UserHandleSide.Right),
            Handle("delete", DeleteIcon, onLeft ? UserHandleSide.Right : UserHandleSide.Left),
        };
    };

    /// <summary>Handles a click on a selection handle: "add" extends the mind map, "delete" removes the topic and its branch.</summary>
    public void OnUserHandleTapped(string name, MindMapItem item)
    {
        if (item == null)
            return;

        if (item != null && name == "delete")
        {
            if (item.Branch == "Root")
                return;

            var doomed = new HashSet<string> { item.Id };
            var added = true;
            while (added)
            {
                added = false;
                foreach (var child in Items.Where(i => i.ParentId is not null && doomed.Contains(i.ParentId) && !doomed.Contains(i.Id)))
                {
                    doomed.Add(child.Id);
                    added = true;
                }
            }

            foreach (var gone in Items.Where(i => doomed.Contains(i.Id)).ToList())
                Items.Remove(gone);
            return;
        }
        
        if (item != null)
        {
            var branch = item.Branch == "Root" ? (name == "addLeft" ? "Left" : "Right") : item.Branch;
            Items.Add(new MindMapItem(Guid.NewGuid().ToString("N"), item.Id, "Node", branch));
        }
    }

    private static Color BranchColor(string branch) =>
        Color.FromArgb(string.Equals(branch, "Left", StringComparison.OrdinalIgnoreCase) ? "#8E44AD" : "#2E94DB");

    private DiagramLayout CreateAutoLayout()
    {
        return new DiagramLayout
        {
            Type = DiagramLayoutType.MindMap,
            Root = "root",
            Orientation = Enum.TryParse<LayoutOrientation>(orientation, out var parsed) ? parsed : LayoutOrientation.LeftToRight,
            HorizontalSpacing = horizontalSpacing,
            VerticalSpacing = verticalSpacing,
            Margin = new Thickness(50),
            BranchSelector = node => node.Data is MindMapItem item
                ? Enum.TryParse<BranchDirection>(item.Branch, true, out var branch) ? branch : BranchDirection.Root
                : BranchDirection.Root,
        };
    }

    private void RefreshLayout()
    {
        AutoLayout = CreateAutoLayout();
        LayoutRequestId++;
    }

    private bool Set<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }
}
