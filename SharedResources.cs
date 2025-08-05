using System.Runtime.InteropServices;
using Avalonia.Media;

namespace WorldNeko;

// ReSharper disable once InconsistentNaming
public static class SharedResources
{
    public static SolidColorBrush DoubleBrush { get; } = new(Colors.DarkCyan);
    public static SolidColorBrush DFBrush { get; } = new(Colors.DarkSlateBlue);
    public static SolidColorBrush StringBrush { get; } = new(Colors.Orchid);
    public static SolidColorBrush IntBrush { get; } = new(Colors.MediumSeaGreen);
    public static SolidColorBrush WorldgenBrush { get; } = new(Colors.DarkOrange);
}