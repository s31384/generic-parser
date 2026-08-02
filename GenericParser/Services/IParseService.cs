using GenericParser.DTOs;
using GenericParser.Models;

namespace GenericParser.Services;

public interface IParseService
{
    public ParseResult ParsePayload(ContentPayload payload);

}