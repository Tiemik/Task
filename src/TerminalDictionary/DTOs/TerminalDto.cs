namespace TerminalDictionary.DTOs;


public class TerminalDto
{
    public string Id { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Latitude { get; set; } = string.Empty;
    public string Longitude { get; set; } = string.Empty;
    public bool IsPVZ { get; set; }
    public bool Storage { get; set; }
    public List<PhoneDto> Phones { get; set; } = [];
    public CalcScheduleDto CalcSchedule { get; set; } = new();
}
