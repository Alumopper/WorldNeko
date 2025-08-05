using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml.Templates;
using Avalonia.Media;
using Nodify;

namespace WorldNeko.Nodes.DensityFunction;

public enum FunctionArgType
{
    String,
    Int,
    Double,
    DensityFunction,
    None
}

public interface IFunctionArgType
{
    FunctionArgType[] AcceptedType { get; }

    Brush ArgColor { get; }
    
    string Name { get; }

    void OnInputChanged(object? sender, RoutedEventArgs routedEventArgs);
}

public record DensityValueArg(string Name) : IFunctionArgType
{
    public Brush ArgColor => SharedResources.DFBrush;

    public FunctionArgType[] AcceptedType => 
    [
        FunctionArgType.DensityFunction, 
        FunctionArgType.Double, 
        FunctionArgType.Int, 
        FunctionArgType.String
    ];
    
    public double? NumValue = null;
    public string? DensityFunctionID = null;
    
    public void OnInputChanged(object? sender, RoutedEventArgs routedEventArgs)
    {
    }
}

public record StringValueArg(string Name) : IFunctionArgType
{
    public Brush ArgColor => SharedResources.StringBrush;
    
    public FunctionArgType[] AcceptedType =>
    [
        FunctionArgType.String
    ];

    public string? StringValue = null;
    
    public void OnInputChanged(object? sender, RoutedEventArgs routedEventArgs)
    {
    }
}

public record DoubleValueArg(string Name) : IFunctionArgType
{
    public Brush ArgColor => SharedResources.DoubleBrush;
    
    public FunctionArgType[] AcceptedType =>
    [
        FunctionArgType.Double
    ];
    
    public double? DoubleValue = null;
    
    public void OnInputChanged(object? sender, RoutedEventArgs routedEventArgs)
    {
    }
}

public record IntValueArg(string Name) : IFunctionArgType
{
    public Brush ArgColor => SharedResources.IntBrush;
    
    public FunctionArgType[] AcceptedType =>
    [
        FunctionArgType.Int
    ];
    
    public int? IntValue = null;
    
    public void OnInputChanged(object? sender, RoutedEventArgs routedEventArgs)
    {
    }
}