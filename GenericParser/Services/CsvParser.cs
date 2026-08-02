
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using GenericParser.DTOs;
using GenericParser.Models;

namespace GenericParser.Services;

public class CsvParser : IContentParser
{
    public ContentType SupportedType => ContentType.CSV;
    public ParseResult Parse(string rawContent)
    {
        
        if (string.IsNullOrWhiteSpace(rawContent))
        {
            return new ParseResult
            {
                content = Array.Empty<object>(),
                ObjectsAffected = 0,
            };
        }

       
        using var reader = new StringReader(rawContent);

        using var csvReader = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            TrimOptions = TrimOptions.Trim,
            MissingFieldFound =  null,
            HeaderValidated = null
        });
        
        var rows = new List<Dictionary<string, string>>();
        
        csvReader.Read();
        csvReader.ReadHeader();

        var headers = csvReader.HeaderRecord;

        if (headers == null || headers.Length == 0)
        {
            return new ParseResult
            {
                content = Array.Empty<object>(),
                ObjectsAffected = 0,
            };
            
        }

        while (csvReader.Read())
        {
            var row = new Dictionary<string, string>();
            foreach (var header in headers)
            {
                row[header] = csvReader.GetField(header) ??  string.Empty;
            }
            rows.Add(row);
        }

        return new ParseResult
        {
            content = rows,
            ObjectsAffected = rows.Count,
        };
    }
}