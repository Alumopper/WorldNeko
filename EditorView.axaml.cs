using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Interactivity;
using WorldNeko.Nodes.DensityFunction;
using WorldNeko.Util;

namespace WorldNeko;

public partial class EditorView : UserControl
{
    public static EditorView CurrEditor { get; private set; } = null!;

    public DFCalViewModel? DensityFunctionCal => Editor.DataContext as DFCalViewModel;
    
    public EditorView()
    {
        InitializeComponent();
        CurrEditor = this;

        Editor.DataContextChanged += (_, _) =>
        {
            if (DensityFunctionCal == null) return;
            DensityFunctionCal.Nodes.Add(new WorldgenViewModel
            {
                Location = new Point(400, 200)
            });
            DensityFunctionCal.WorldgenNode = DensityFunctionCal.Nodes[^1];
        };
    }

    private void AddConstNode_OnClick(object? sender, RoutedEventArgs e)
    {
        var item = sender as MenuItem;
        switch (item!.Header)
        {
            case "string" :
                DensityFunctionCal!.Nodes.Add(new StringViewModel {Location = Editor.MouseLocation});
                return;
            case "int" :
                DensityFunctionCal!.Nodes.Add(new IntViewModel {Location = Editor.MouseLocation});
                return;
            case "double" :
                DensityFunctionCal!.Nodes.Add(new DoubleViewModel {Location = Editor.MouseLocation});
                return;
        }
    }
    
    private void AddDFNode_OnClick(object? sender, RoutedEventArgs e)
    {
        var item = sender as MenuItem;
        INormalFunctionData df = item!.Header switch 
        {
            "add" => new AddFunction(),
            "cache_2d" => new Cache2DFunction(),
            "flat_cache" => new FlatCacheFunction(),
            "interpolated" => new InterpolatedFunction(),
            "cache_all_in_cell" => new CacheAllInCellFunction(),
            "cube" => new CubeFunction(),
            "square" => new SquareFunction(),
            "shift" => new ShiftFunction(),
            "clamp" => new ClampFunction(),
            // "spline" => new SplineFunction(),
            "constant" => new ConstantFunction(),
            "y_clamped_gradient" => new YClampedGradientFunction(),
            "find_top_surface" => new FindTopSurfaceFunction(),
            "quarter_negative" => new QuarterNegativeFunction(),
            "half_negative" => new HalfNegativeFunction(),
            "squeeze" => new SqueezeFunction(),
            "invert" => new InvertFunction(),
            "mul" => new MulFunction(),
            "min" => new MinFunction(),
            "max" => new MaxFunction(),
            "blend_alpha" => new BlendAlphaFunction(),
            "blend_offset" => new BlendOffsetFunction(),
            "blend_density" => new BlendDensityFunction(),
            "beardifier" => new BeardifierFunction(),
            "old_blended_noise" => new OldBlendedNoiseFunction(),
            "noise" => new NoiseFunction(),
            "end_islands" => new EndIslandsFunction(),
            "weird_scaled_sampler" => new WeirdScaledSamplerFunction(),
            "shifted_noise" => new ShiftedNoiseFunction(),
            "range_choice" => new RangeChoiceFunction(),
            "shift_a" => new ShiftAFunction(),
            "shift_b" => new ShiftBFunction(),
            _ => throw new ArgumentException("Unknown expression type")
        };
        DensityFunctionCal!.Nodes.Add(new DFViewModel{ DensityFunction = df, Location = Editor.MouseLocation});
    }

    private void ExportJson_OnClick(object? sender, RoutedEventArgs e)
    {
        var visitor = new NodeVisitor();
        var json = visitor.Visit(DensityFunctionCal!.WorldgenNode);
        Console.WriteLine(json?.ToJsonString(new JsonSerializerOptions
        {
            WriteIndented = true
        }));
    }
}

public class StringToDoubleConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value?.ToString() ?? "";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (double.TryParse(value as string, out double result))
            return result;
        return null; // 或返回0，视需求而定
    }
}

public class StringToIntConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value?.ToString() ?? "";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (int.TryParse(value as string, out int result))
            return result;
        return null; // 或返回0，视需求而定
    }
}

public class StartCommandConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is DFCalViewModel model ? model.StartConnectionCommand : null;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}


public class FinishCommandConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is DFCalViewModel model ? model.CreateConnectionCommand : null;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}