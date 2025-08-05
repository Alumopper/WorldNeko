namespace WorldNeko.Util;

public interface IVisitor<in TInput ,out TOutput>
{
    TOutput Visit(TInput obj);
}