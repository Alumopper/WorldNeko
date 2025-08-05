using System.Collections.Generic;
using System.Linq;
using WorldNeko.Util;

namespace WorldNeko;

// ReSharper disable InconsistentNaming
public class DFCalViewModel: ObservableObject
{
    private readonly List<string> _dfNodeTypes = new List<string>
    {
        "squeeze", "invert", "mul", "min", "max", "blend_alpha", "blend_offset", "blend_density", "beardifier",
        "old_blended_noise", "noise", "end_islands", "weird_scaled_sampler", "shifted_noise", "range_choice", "shift_a",
        "shift_b", "shift", "clamp", "spline", "constant", "y_clamped_gradient", "find_top_surface", "quarter_negative",
        "half_negative", "add", "cache_2d", "cache_all_in_cell", "cube", "square", "flat_cache", "interpolated"
    }.OrderBy(x => x).ToList();

    public List<string> DFNodeTypes => _dfNodeTypes;
    
    public DFCalViewModel()
    {
        CreateConnectionCommand = new DelegateCommand<ConnectorViewModel>(
            _ => CreateConnection(PendingConnection.Source, PendingConnection.Target!),
            _ => CanCreateConnection(PendingConnection.Source, PendingConnection.Target));
        StartConnectionCommand = new DelegateCommand<ConnectorViewModel>(_ => PendingConnection.IsVisible = true, (c) => !(c.IsConnected && c.IsInput));
        DisconnectConnectorCommand = new DelegateCommand<ConnectorViewModel>(DisconnectConnector);
        DeleteSelectionCommand = new DelegateCommand(DeleteSelection);
        
        Connections.WhenAdded(c =>
            {
                c.Input.IsConnected = true;
                c.Output.IsConnected = true;

                c.Input.Value = c.Output.Value;

                c.Output.ValueObservers.Add(c.Input);
            })
            .WhenRemoved(c =>
            {
                var ic = Connections.Count(con => con.Input == c.Input || con.Output == c.Input);
                var oc = Connections.Count(con => con.Input == c.Output || con.Output == c.Output);

                if (ic == 0)
                {
                    c.Input.IsConnected = false;
                }

                if (oc == 0)
                {
                    c.Output.IsConnected = false;
                }

                c.Output.ValueObservers.Remove(c.Input);
            });
    }

    private NodifyObservableCollection<NodeViewModel> _nodes = [];
    public NodifyObservableCollection<NodeViewModel> Nodes
    {
        get => _nodes;
        set => SetProperty(ref _nodes, value);
    }
    
    private NodifyObservableCollection<NodeViewModel> _selectedNodes = [];
    public NodifyObservableCollection<NodeViewModel> SelectedNodes
    {
        get => _selectedNodes;
        set => SetProperty(ref _selectedNodes, value);
    }
    
    public NodifyObservableCollection<ConnectionViewModel> Connections { get; } = [];
    public PendingConnectionViewModel PendingConnection { get; set; } = new();
    public INodifyCommand StartConnectionCommand { get; }
    public INodifyCommand CreateConnectionCommand { get; }
    public INodifyCommand DisconnectConnectorCommand { get; }
    public INodifyCommand DeleteSelectionCommand { get; }

    public NodeViewModel WorldgenNode;
    
    private void DisconnectConnector(ConnectorViewModel connector)
    {
        var qwq = Connections.Where(c => c.Input == connector || c.Output == connector).ToList();
        qwq.ForEach(c => Connections.Remove(c));
    }

    internal bool CanCreateConnection(ConnectorViewModel source, ConnectorViewModel? target)
        => target != null && 
           source != target && 
           source.Node != target.Node && 
           source.IsInput != target.IsInput &&
           target.AcceptedType.Contains(source.Node.Type);

    internal void CreateConnection(ConnectorViewModel source, ConnectorViewModel target)
    {
        var input = source.IsInput ? source : target;
        var output = target.IsInput ? source : target;

        PendingConnection.IsVisible = false;

        //移除节点已有的连接
        DisconnectConnector(input);
        DisconnectConnector(output);
        
        // 输入节点
        input.Node.InputNodes[input.Title!] = output.Node;
        // 输出节点
        output.Node.OutputNode = input.Node;
        
        Connections.Add(new ConnectionViewModel
        {
            Input = input,
            Output = output
        });
    }

    private void DeleteSelection()
    {
         var selected = SelectedNodes.ToList();
        selected.ForEach(o => Nodes.Remove(o));
    }

    
}