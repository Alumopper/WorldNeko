
using System.ComponentModel;
using System.Linq;
using Avalonia;
using WorldNeko.Util;

namespace WorldNeko.Nodes.DensityFunction;

public class DFViewModel: ObservableObject
{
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

    public string? Title => DensityFunction?.Name;

    private bool _isSelected;
    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }
    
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
                    Title = valueInput,
                    DensityFunction = this,
                    IsInput = true
                });
            }
        }
    }
    
    public NodifyObservableCollection<ConnectorViewModel> Input { get; } = [];

    private NodifyObservableCollection<ConnectorViewModel>? _output = [new ConnectorViewModel {Title = "Result"}];
    public NodifyObservableCollection<ConnectorViewModel>? Output
    {
        get => _output;
        set
        {
            if (SetProperty(ref _output, value) && _output != null)
            {
                _output[0].DensityFunction = this;
                _output[0].IsInput = false;
            }
        }
    }

    protected virtual void OnInputValueChanged()
    {
        if (Output != null && DensityFunction != null)
        {
        }
    }
}