using LiesAtWar.Models.Map.MapGenerators;
using LiesAtWar.Models.Map.Provinces;
using LiesAtWar.Models.Map.WorldMaps;
using LiesAtWar.Models.States.AdminStates;
using LiesAtWar.Models.States.Cities;
using LiesAtWar.Models.States.Contries;
using LiesAtWar.Models.Industries;
using LiesAtWar.Models.Industries.FactoryTypes;
using LiesAtWar.Models.Policies.Parties;
using LiesAtWar.Models.Policies.Factions;
using LiesAtWar.Models.Policies.Leaders;

namespace LiesAtWar.Scenarios.PreWar.Common;

// Transforma os dados de um país em State, Industry e Policy.
public static class CountryBuilder
{
    public static Country Build(WorldMap map, CountryData data)
    {
        var states = data.Regions.Select(r => BuildRegion(map, data.Tag, r)).ToList();
        var country = new Country(data.Tag, data.Name, data.Tag, subStates: states);
        country.Politics.RulingPartyCode = data.RulingParty;

        // Territórios ocupados não são core e têm baixa colaboração.
        foreach (var region in data.Regions.Where(r => !r.IsCore))
            states.Single(s => s.Code == region.Code).TransferOwnership(data.Tag, isCore: false);

        return country;
    }

    private static AdminState BuildRegion(WorldMap map, string tag, RegionData data)
    {
        var cities = data.Cities.Select(c => BuildCity(map, tag, c)).ToList();
        long countryside = data.Population - data.Cities.Sum(c => c.Population);

        var state = new AdminState(data.Code, data.Name, tag,
            cities: cities, basePopulation: countryside, baseInfrastructure: 6.0);

        // Cada região precisa das próprias instâncias de partidos e facções.
        foreach (var partyData in data.Parties)
        {
            var factions = partyData.Factions
                .Select(f => new Faction(f.Name, new Leader(f.Leader), f.Support))
                .ToList();

            var party = new Party(partyData.Code, partyData.Name, factions[0]);
            foreach (var faction in factions.Skip(1))
                party.AddFaction(faction);

            state.Politics.AddParty(party);
        }

        return state;
    }

    private static City BuildCity(WorldMap map, string tag, CityData data)
    {
        var city = new City(data.Code, data.Name, tag,
            new[] { NearestFreeLand(map, data) },
            basePopulation: data.Population, baseInfrastructure: 8.0);

        string company = data.Company == "" ? $"Indústria militar de {data.Name}" : data.Company;

        AddFactories(city, $"Indústria civil de {data.Name}", FactoryType.Civil, data.Civil);
        AddFactories(city, company, FactoryType.Military, data.Military);
        AddFactories(city, $"Estaleiros de {data.Name}", FactoryType.Dockyard, data.Dockyards);

        return city;
    }

    // Província da cidade ou, se for mar ou já tiver dono, a mais próxima que sirva.
    private static Province NearestFreeLand(WorldMap map, CityData city, double radiusKm = 50)
    {
        var position = MapGenerator.Project(city.Lon, city.Lat);
        int x = (int)position.X, y = (int)position.Y;
        int maxRadius = (int)Math.Ceiling(radiusKm / WorldMap.CellSizeKm);

        for (int radius = 0; radius <= maxRadius; radius++)
        {
            var found = (from dx in Enumerable.Range(-radius, 2 * radius + 1)
                         from dy in Enumerable.Range(-radius, 2 * radius + 1)
                         let p = map.Get(x + dx, y + dy)
                         where p is not null && p.IsLand && p.Owner is null
                         orderby dx * dx + dy * dy
                         select p).FirstOrDefault();

            if (found is not null) return found;
        }

        throw new InvalidOperationException($"Sem terra livre para {city.Name} (província {x}, {y}).");
    }

    private static void AddFactories(City city, string group, FactoryType type, int amount)
    {
        if (amount == 0) return;

        var factories = new FactoryGroup(group);
        for (int i = 1; i <= amount; i++)
            factories.Attach(new Factory($"{group} {i}", type));

        city.AddIndustry(factories);
    }
}
