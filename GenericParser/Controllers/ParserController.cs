using GenericParser.DTOs;
using GenericParser.Models;
using GenericParser.Services;
using Microsoft.AspNetCore.Mvc;

namespace GenericParser.Controllers;

[Route("api/v1")]
[ApiController]
public class ParserController : ControllerBase
{
    
    private readonly IParseService _parseService;
    
    public ParserController(IParseService parseService)
    {
        _parseService = parseService;
    }

    [HttpPost("parse-content")]
    public IActionResult parseContent([FromBody] ContentPayload rawContent)
    {
        ParseResult parseResult = _parseService.ParsePayload(rawContent);
        
        return Ok(parseResult);
    }
    
}