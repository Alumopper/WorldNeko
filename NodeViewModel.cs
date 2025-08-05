using System.Collections.Generic;
using System.ComponentModel;
using Avalonia;
using Avalonia.Media;
using WorldNeko.Nodes.DensityFunction;
using WorldNeko.Util;

namespace WorldNeko;

public abstract class NodeViewModel: ObservableObject
{
    public abstract FunctionArgType Type { get; }
    public abstract Brush NodeColor { get; }
    public abstract string? Title { get; }
    
    private void OnInputValueChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ConnectorViewModel.Value))
        {
            OnInputValueChanged();
        }
    }
    
    private Point _location;
    public Point Location
    {
        get => _location;
        set => SetProperty(ref _location, value);
    }

    private Size _size;
    public Size Size
    {
        get => _size;
        set => SetProperty(ref _size, value);
    }

    private bool _isSelected;
    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }

    public NodifyObservableCollection<ConnectorViewModel> Input { get; } = [];

    public NodifyObservableCollection<ConnectorViewModel> Output { get; } = [];

    // 输入参数名和输入节点
    public readonly Dictionary<string, NodeViewModel?> InputNodes = [];
    // 输出连接节点
    public NodeViewModel? OutputNode = null;
    
    protected void OnInputValueChanged()
    {
        InputNodes.Clear();
    }
}

// ReSharper disable once InconsistentNaming
public sealed class DFViewModel: NodeViewModel
{

    public override FunctionArgType Type => FunctionArgType.DensityFunction;

    public DFViewModel()
    {
        Output.Add(new ConnectorViewModel
        {
            Node = this,
            ConnectorColor = NodeColor
        });
    }
    
    public override Brush NodeColor => SharedResources.DFBrush;

    public override string? Title => DensityFunction?.Name;
    
    private INormalFunctionData? _densityFunction;
    public INormalFunctionData? DensityFunction
    {
        get => _densityFunction;
        set 
        { 
            SetProperty(ref _densityFunction, value).Then(OnInputValueChanged);
            if(value == null) return;
            foreach (var valueInput in value.Inputs)
            {
                Input.Add(new ConnectorViewModel
                {
                    Title = valueInput.Name,
                    Node = this,
                    IsInput = true,
                    ConnectorColor = valueInput.ArgColor,
                    AcceptedType = valueInput.AcceptedType
                });
                InputNodes[valueInput.Name] = null;
            }
        }
    }
}

public sealed class DoubleViewModel : NodeViewModel
{
    public override FunctionArgType Type => FunctionArgType.Double;
    public DoubleViewModel()
    {
        Output.Add(new ConnectorViewModel
        {
            Node = this,
            ConnectorColor = NodeColor
        });
    }
    public override Brush NodeColor => SharedResources.DoubleBrush;
    public override string Title => "double";
    
    private double _value;
    public double Value
    {
        get => _value;
        set => SetProperty(ref _value, value).Then(OnInputValueChanged);
    }
}

public sealed class StringViewModel : NodeViewModel
{
    public override FunctionArgType Type => FunctionArgType.String;
    public StringViewModel()
    {
        Output.Add(new ConnectorViewModel
        {
            Node = this,
            ConnectorColor = NodeColor
        });
    }
    
    public override Brush NodeColor => SharedResources.StringBrush;
    public override string Title => "string";
    
    private string _value = "";
    public string Value
    {
        get => _value;
        set => SetProperty(ref _value, value).Then(OnInputValueChanged);
    }
}

public sealed class IntViewModel : NodeViewModel
{
    public override FunctionArgType Type => FunctionArgType.Int;
    public IntViewModel()
    {
        Output.Add(new ConnectorViewModel
        {
            Node = this,
            ConnectorColor = NodeColor
        });
    }
    public override Brush NodeColor => SharedResources.IntBrush;
    public override string Title => "int";
    
    private int _value;
    public int Value
    {
        get => _value;
        set => SetProperty(ref _value, value).Then(OnInputValueChanged);
    }
}

public sealed class WorldgenViewModel : NodeViewModel
{
    public override FunctionArgType Type => FunctionArgType.None;

    public readonly IFunctionArgType[] InputArgs =
    [
        new DensityValueArg("final_density")
    ];
    
    public WorldgenViewModel()
    {
        foreach (var arg in InputArgs)
        {
            Input.Add(new ConnectorViewModel
            {
                Title = arg.Name,
                Node = this,
                IsInput = true,
                ConnectorColor = SharedResources.DFBrush,
                AcceptedType = arg.AcceptedType
            });
            InputNodes[arg.Name] = null;
        }
    }
    
    public override Brush NodeColor => SharedResources.WorldgenBrush;
    public override string Title => "World";
}