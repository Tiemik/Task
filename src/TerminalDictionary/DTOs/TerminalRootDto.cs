using System.Text.Json.Serialization;

namespace TerminalDictionary.DTOs;



public class TerminalRootDto
{
    [JsonPropertyName("city")]
    public List<CityDto> Cities { get; set; } = [];
}
