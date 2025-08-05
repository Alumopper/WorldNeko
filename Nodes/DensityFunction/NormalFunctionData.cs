namespace WorldNeko.Nodes.DensityFunction;

public interface INormalFunctionData
{
    public string Name { get; }
    
    public IFunctionArgType[] Inputs { get; }
}

public abstract class NoArgumentFunctionData : INormalFunctionData
{
    public abstract string Name { get; }
    
    public IFunctionArgType[] Inputs => [];
}

public abstract class SingleArgumentFunctionData : INormalFunctionData
{
    public abstract string Name { get; }
    
    public virtual IFunctionArgType[] Inputs => [new DensityValueArg("argument")];
}

public abstract class DoubleArgumentFunctionData : INormalFunctionData
{
    public abstract string Name { get; }
    
    public virtual IFunctionArgType[] Inputs => [
        new DensityValueArg("argument1"), 
        new DensityValueArg("argument2")
    ];
}

public class InterpolatedFunction : SingleArgumentFunctionData
{
    public override string Name => "interpolated";
}

public class FlatCacheFunction: SingleArgumentFunctionData
{
    public override string Name => "flat_cache";
}

public class Cache2DFunction: DoubleArgumentFunctionData
{
    public override string Name => "cache_2d";
}

public class CacheOnceFunction: SingleArgumentFunctionData
{
    public override string Name => "cache_once";
}

public class CacheAllInCellFunction: SingleArgumentFunctionData
{
    public override string Name => "cache_all_in_cell";
}

public class AbsFunction: SingleArgumentFunctionData
{
    public override string Name => "abs";
}

public class SquareFunction : SingleArgumentFunctionData
{
    public override string Name => "square";
}

public class CubeFunction : SingleArgumentFunctionData
{
    public override string Name => "cube";
}

public class HalfNegativeFunction: SingleArgumentFunctionData
{
    public override string Name => "half_negative";
}

public class QuarterNegativeFunction: SingleArgumentFunctionData
{
    public override string Name => "quarter_negative";
}

public class SqueezeFunction : DoubleArgumentFunctionData
{
    public override string Name => "squeeze";
}

public class InvertFunction : SingleArgumentFunctionData
{
    public override string Name => "invert";
}

public class AddFunction: DoubleArgumentFunctionData
{
    public override string Name => "add";
}

public class MulFunction : DoubleArgumentFunctionData
{
    public override string Name => "mul";
}

public class MinFunction: DoubleArgumentFunctionData
{
    public override string Name => "min";
}

public class MaxFunction : DoubleArgumentFunctionData
{
    public override string Name => "max";
}

public class BlendAlphaFunction : NoArgumentFunctionData
{
    public override string Name => "blend_alpha";
}

public class BlendOffsetFunction : NoArgumentFunctionData
{
    public override string Name => "blend_offset";
}

public class BlendDensityFunction : SingleArgumentFunctionData
{
    public override string Name => "blend_density";
}

public class BeardifierFunction : NoArgumentFunctionData
{
    public override string Name => "beardifier";
}

public class OldBlendedNoiseFunction : INormalFunctionData
{
    public string Name => "old_blended_noise";
    public IFunctionArgType[] Inputs => [
        new DoubleValueArg("xz_scale"),
        new DoubleValueArg("y_scale"),
        new DoubleValueArg("xz_factor"),
        new DoubleValueArg("y_factor"),
        new DoubleValueArg("smear_scale_multiplier")
    ];
}

public class NoiseFunction : INormalFunctionData
{
    public string Name => "noise";

    public IFunctionArgType[] Inputs => [
        new StringValueArg("noise"),
        new DoubleValueArg("xz_scale"),
        new DoubleValueArg("y_scale")
    ];
}

public class EndIslandsFunction : NoArgumentFunctionData
{
    public override string Name => "end_islands";
}

public class WeirdScaledSamplerFunction : INormalFunctionData
{
    public string Name => "weird_scaled_sampler";

    public IFunctionArgType[] Inputs => [
        new StringValueArg("rarity_value_mapper"),
        new StringValueArg("noise"),
        new DensityValueArg("input")
    ];
}

public class ShiftedNoiseFunction : INormalFunctionData
{
    public string Name => "shifted_noise";

    public IFunctionArgType[] Inputs => [
        new DoubleValueArg("xz_scale"),
        new DoubleValueArg("y_scale"),
        new DensityValueArg("shift_x"),
        new DensityValueArg("shift_y"),
        new DensityValueArg("shift_z")
    ];
}

public class RangeChoiceFunction : INormalFunctionData
{
    public string Name => "range_choice";

    public IFunctionArgType[] Inputs => [
        new DensityValueArg("input"),
        new DoubleValueArg("min_inclusive"),
        new DoubleValueArg("max_inclusive"),
        new DensityValueArg("when_in_range"),
        new DensityValueArg("when_out_of_range")
    ];
}

public class ShiftAFunction : SingleArgumentFunctionData
{
    public override string Name => "shift_a";
    
    public override IFunctionArgType[] Inputs => [
        new StringValueArg("argument")
    ];
}

public class ShiftBFunction : SingleArgumentFunctionData
{
    public override string Name => "shift_b";
    public override IFunctionArgType[] Inputs => [
        new StringValueArg("argument")
    ];
}

public class ShiftFunction : SingleArgumentFunctionData
{
    public override string Name => "shift";
    public override IFunctionArgType[] Inputs => [
        new StringValueArg("argument")
    ];
}

public class ClampFunction : INormalFunctionData
{
    public string Name => "clamp";

    public IFunctionArgType[] Inputs => [
        new DensityValueArg("input"),
        new DoubleValueArg("min"),
        new DoubleValueArg("max")
    ];
}

public class ConstantFunction : SingleArgumentFunctionData
{
    public override string Name => "constant";
}

public class YClampedGradientFunction : INormalFunctionData
{
    public string Name => "y_clamped_gradient";

    public IFunctionArgType[] Inputs => [
        new IntValueArg("from_y"),
        new IntValueArg("to_y"),
        new DoubleValueArg("from_value"),
        new DoubleValueArg("to_value")
    ];
}

public class FindTopSurfaceFunction : INormalFunctionData
{
    public string Name => "find_top_surface";

    public IFunctionArgType[] Inputs => [
        new DensityValueArg("density"),
        new DensityValueArg("upper_bound"),
        new IntValueArg("lower_bound"),
        new IntValueArg("cell_height")
    ];
}