namespace TerminalDictionary.DTOs;

public class CityDto
{
    public int? CityID { get; set; }
    public string Name { get; set; } = string.Empty;
    public TerminalsDto Terminals { get; set; } = new();
}
