using System.Globalization;
using TerminalDictionary.DTOs;
using TerminalDictionary.Entities;
using TerminalDictionary.Enums;

namespace TerminalDictionary.Mappers;

public static class OfficeMapper
{
    public static Office MapToOffice(CityDto city, TerminalDto terminal)
    {
        _ = int.TryParse(terminal.Id, out int id);
        _ = double.TryParse(terminal.Latitude, CultureInfo.InvariantCulture, out double lat);
        _ = double.TryParse(terminal.Longitude, CultureInfo.InvariantCulture, out double lon);

        var office = new Office
        {
            Id = id,
            Code = terminal.Id,
            CityCode = city.CityID ?? 0,
            Uuid = Guid.NewGuid().ToString(),
            Type = terminal.IsPVZ ? OfficeType.PVZ : (terminal.Storage ? OfficeType.WAREHOUSE : OfficeType.POSTAMAT),
            CountryCode = "RU",
            Coordinates = new Coordinates { Latitude = lat, Longitude = lon },
            AddressCity = city.Name,
            AddressStreet = terminal.Address,
            WorkTime = terminal.CalcSchedule?.Arrival ?? ""
        };

        var firstPhone = terminal.Phones?.FirstOrDefault();
        if (firstPhone != null)
        {
            office.Phones = new Phone { PhoneNumber = firstPhone.Number, Additional = firstPhone.Comment };
        }

        return office;
    }
}
