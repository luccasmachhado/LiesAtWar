namespace LiesAtWar.Scenarios.PreWar.Common;

public record FactionData(string Name, string Leader, double Support);

public record PartyData(string Code, string Name, FactionData[] Factions);

public record CityData(string Code, string Name, double Lon, double Lat, long Population,
    int Civil, int Military, int Dockyards, string Company = "");

public record RegionData(string Code, string Name, long Population,
    CityData[] Cities, PartyData[] Parties, bool IsCore = true);

public record CountryData(string Tag, string Name, string RulingParty,
    RegionData[] Regions, (double Lon, double Lat)[][] Borders,
    (double Lon, double Lat)[][]? Islands = null);
