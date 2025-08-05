using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;
using WorldNeko.Nodes.DensityFunction;
using WorldNeko.Util;

namespace WorldNeko;

public class ConnectorViewModel: ObservableObject
{
    private Brush? _connectorColor;
    public Brush? ConnectorColor
    {
        get => _connectorColor;
        set => SetProperty(ref _connectorColor, value);
    }
    
    private string? _title;
    public string? Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    private double _value;
    public double Value
    {
        get => _value;
        set => SetProperty(ref _value, value)
            .Then(() => ValueObservers.ForEach(o => o.Value = value));
    }

    private bool _isConnected;
    public bool IsConnected
    {
        get => _isConnected;
        set => SetProperty(ref _isConnected, value);
    }

    private bool _isInput;
    public bool IsInput
    {
        get => _isInput;
        set => SetProperty(ref _isInput, value);
    }

    private Point _anchor;
    public Point Anchor
    {
        get => _anchor;
        set => SetProperty(ref _anchor, value);
    }

    private NodeViewModel _node = default!;
    public NodeViewModel Node
    {
        get => _node;
        set => SetProperty(ref _node, value);
    }

    public FunctionArgType[] AcceptedType = [];

    public List<ConnectorViewModel> ValueObservers { get; } = [];
}