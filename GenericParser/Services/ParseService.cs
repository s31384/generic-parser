using System.Text;
using GenericParser.DTOs;
using GenericParser.Models;

namespace GenericParser.Services;

public class ParseService : IParseService
{
    
    private readonly IEnumerable<IContentParser> _parsers;

    public ParseService(IEnumerable<IContentParser> parsers)
    {
        _parsers = parsers;
    }

    public ParseResult ParsePayload(ContentPayload payload)
    {
        IContentParser parser = _parsers.FirstOrDefault(p=>p.SupportedType == payload.ContentType);

        if (parser == null)
        {
            throw new NotSupportedException($"The content type {payload.ContentType} is not supported");
        }
        
        if (string.IsNullOrWhiteSpace(payload.RawContent))
        {
            throw new FormatException("Content is empty or null");
        }

        byte[] bytes = Convert.FromBase64String(payload.RawContent);
        
        var result =  parser.Parse(Encoding.UTF8.GetString(bytes));

        return result;

    }
    
}