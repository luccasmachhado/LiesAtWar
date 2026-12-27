using LiesAtWar.Models.Map.WorldMaps;
using LiesAtWar.Models.States.AdminStates;
using LiesAtWar.Models.States.Contries;
using LiesAtWar.Scenarios.PreWar.Common;
using LiesAtWar.Scenarios.PreWar.ThirdReich.ThirdReichTerritories;
using LiesAtWar.Scenarios.PreWar.ThirdReich;
using LiesAtWar.Scenarios.PreWar.Luxembourg;
using LiesAtWar.Scenarios.PreWar.Belgium;
using LiesAtWar.Scenarios.PreWar.Netherlands;
using LiesAtWar.Scenarios.PreWar.Switzerland;
using LiesAtWar.Scenarios.PreWar.Denmark;
using LiesAtWar.Scenarios.PreWar.Slovakia;
using LiesAtWar.Scenarios.PreWar.Estonia;
using LiesAtWar.Scenarios.PreWar.Latvia;
using LiesAtWar.Scenarios.PreWar.Lithuania;
using LiesAtWar.Scenarios.PreWar.Ireland;
using LiesAtWar.Scenarios.PreWar.Portugal;
using LiesAtWar.Scenarios.PreWar.Bulgaria;
using LiesAtWar.Scenarios.PreWar.Hungary;
using LiesAtWar.Scenarios.PreWar.Greece;
using LiesAtWar.Scenarios.PreWar.Finland;
using LiesAtWar.Scenarios.PreWar.Sweden;
using LiesAtWar.Scenarios.PreWar.Norway;
using LiesAtWar.Scenarios.PreWar.Romania;
using LiesAtWar.Scenarios.PreWar.Yugoslavia;
using LiesAtWar.Scenarios.PreWar.Spain;
using LiesAtWar.Scenarios.PreWar.UnitedKingdom;
using LiesAtWar.Scenarios.PreWar.Italy;
using LiesAtWar.Scenarios.PreWar.France;
using LiesAtWar.Scenarios.PreWar.Poland;
using LiesAtWar.Scenarios.PreWar.Turkey;
using LiesAtWar.Scenarios.PreWar.SovietUnion;
using LiesAtWar.Scenarios.PreWar.Iceland;

namespace LiesAtWar.Scenarios.PreWar;

public static class PreWarScenario
{
    public static List<Country> Load(WorldMap map)
    {
        // A ordem importa: onde os contornos se sobrepõem, vale o primeiro.
        CountryData[] data =
        [
            ThirdReichData.Create(),
            LuxembourgData.Create(),
            BelgiumData.Create(),
            NetherlandsData.Create(),
            SwitzerlandData.Create(),
            DenmarkData.Create(),
            SlovakiaData.Create(),
            EstoniaData.Create(),
            LatviaData.Create(),
            LithuaniaData.Create(),
            IrelandData.Create(),
            PortugalData.Create(),
            BulgariaData.Create(),
            HungaryData.Create(),
            GreeceData.Create(),
            FinlandData.Create(),
            SwedenData.Create(),
            NorwayData.Create(),
            RomaniaData.Create(),
            YugoslaviaData.Create(),
            SpainData.Create(),
            UnitedKingdomData.Create(),
            ItalyData.Create(),
            FranceData.Create(),
            PolandData.Create(),
            TurkeyData.Create(),
            SovietUnionData.Create(),
            IcelandData.Create(),
        ];

        // Primeiro todos os países e cidades, depois os territórios.
        var countries = data.Select(d => CountryBuilder.Build(map, d)).ToList();

        ThirdReichTerritory.Ocupar(map, countries.Single(c => c.Code == "GER"));

        foreach (var (countryData, country) in data.Zip(countries))
            foreach (var border in countryData.Borders)
                TerritoryPainter.Fill(map, border, country.Children.OfType<AdminState>().ToList());

        TerritoryPainter.CloseGaps(map);

        return countries;
    }
}
