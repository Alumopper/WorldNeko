using System;
using WorldNeko.Util;

namespace WorldNeko;

public class EditorViewModel: ObservableObject
{
    public EditorViewModel()
    {
        DensityFunctionCal = new DFCalViewModel();
    }

    private DFCalViewModel _densityFunctionCal = default!;
    public DFCalViewModel DensityFunctionCal 
    {
        get => _densityFunctionCal;
        set => SetProperty(ref _densityFunctionCal, value);
    }

    private string? _name;
    public string? Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }
}