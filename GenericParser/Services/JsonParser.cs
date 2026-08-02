using System.Text.Json;
using GenericParser.DTOs;
using GenericParser.Models;

namespace GenericParser.Services;

public class JsonParser : IContentParser
{
    public ContentType SupportedType => ContentType.INTERNAL_JSON;
    public ParseResult Parse(string rawContent)
    {

        using var jsonDocument = JsonDocument.Parse(rawContent);

        var root = jsonDocument.RootElement;

        int count = root.ValueKind switch
        {
            JsonValueKind.Object => 1,
            JsonValueKind.Array => root.GetArrayLength(),
            _ => 0
        };

        return new ParseResult
        {
            ObjectsAffected = count,
            content = root.Clone(),
        };
    }
}