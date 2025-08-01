namespace WorldNeko.Nodes.DensityFunction;

public interface INormalFunctionData
{
    public abstract string Name { get; }
    
    public abstract string[] Inputs { get; }
}

public class AddFunction: INormalFunctionData
{
    public string Name => "add";
    public string[] Inputs => ["argument1", "argument2"];
}

public class MulFunction : INormalFunctionData
{
    public string Name => "mul";
    public string[] Inputs => ["argument1", "argument2"];
}