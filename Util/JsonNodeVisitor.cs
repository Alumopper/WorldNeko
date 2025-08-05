using System;
using System.Text.Json.Nodes;

namespace WorldNeko.Util;

public class NodeVisitor: IVisitor<NodeViewModel, JsonNode?>
{
    public JsonNode? Visit(NodeViewModel? node)
    {
        if (node == null) return null;
        return node switch
        {
            DFViewModel a => VisitNode(a),
            DoubleViewModel b => VisitNode(b),
            StringViewModel c => VisitNode(c),
            IntViewModel d => VisitNode(d),
            WorldgenViewModel e => VisitNode(e),
            _ => throw new NotImplementedException()
        };
    }

    public JsonObject? VisitNode(DFViewModel node)
    {
        var qwq = new JsonObject
        {
            ["type"] = node.Title
        };
        foreach (var (key, value) in node.InputNodes)
        {
            var uwu = Visit(value);
            if (uwu == null) return null;
            qwq[key] = uwu;
        }
        return qwq;
    }

    public JsonValue VisitNode(DoubleViewModel node)
    {
        return JsonValue.Create(node.Value);
    }

    public JsonValue VisitNode(StringViewModel node)
    {
        return JsonValue.Create(node.Value);
    }

    public JsonValue VisitNode(IntViewModel node)
    {
        return JsonValue.Create(node.Value);
    }

    public JsonObject? VisitNode(WorldgenViewModel node)
    {
        var qwq = new JsonObject();
        foreach (var (key, value) in node.InputNodes)
        {
            var uwu = Visit(value);
            if (uwu == null) return null;
            qwq[key] = uwu;
        }
        return qwq;
    }
}