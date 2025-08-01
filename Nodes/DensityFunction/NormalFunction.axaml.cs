using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Nodify;

namespace WorldNeko.Nodes.DensityFunction;

public partial class NormalFunction : UserControl
{
    public INormalFunctionData FunctionData { get; set; }
    
    public string Title => FunctionData.Name;
    
    public NormalFunction(INormalFunctionData functionData)
    {
        FunctionData = functionData;
        
        InitializeComponent();
        
        Node.Input = new ObservableCollection<string>(functionData.Inputs);
        Node.Output = new ObservableCollection<string>(["output"]);
        Node.Header = functionData.Name;
    }
}