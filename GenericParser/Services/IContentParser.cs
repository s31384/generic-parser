using GenericParser.DTOs;
using GenericParser.Models;

namespace GenericParser.Services;

public interface IContentParser
{
    ContentType SupportedType { get; }
    
    ParseResult Parse(string rawContent);
}