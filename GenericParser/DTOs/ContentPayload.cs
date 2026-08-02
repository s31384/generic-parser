using System.Text.Json.Serialization;
using GenericParser.Models;

namespace GenericParser.DTOs;

public class ContentPayload
{
    
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ContentType ContentType { get; set; }
    public string RawContent { get; set; } =  string.Empty;
}