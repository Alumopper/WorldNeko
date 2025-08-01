using Avalonia.Controls;
using WorldNeko.Nodes.DensityFunction;

namespace WorldNeko;

public partial class MainWindow : Window
{
    public EditorViewModel Editor { get; set; } = new();
    
    public MainWindow()
    {
        InitializeComponent();
        EditorView.DataContext = Editor;
    }
}