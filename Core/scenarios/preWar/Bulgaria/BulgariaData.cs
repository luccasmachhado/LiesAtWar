using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Bulgaria;

// Bulgária em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class BulgariaData
{
    private static PartyData[] Parties() =>
    [
        new("GOV", "Governo do czar",
            [new("Palácio", "Georgi Kyoseivanov", 55)]),
        new("BZNS", "União Agrária",
            [new("Direção", "Dimitar Gichev", 25)]),
        new("BRP", "Partido Operário (clandestino)",
            [new("Comintern", "Georgi Dimitrov", 20)]),
    ];

    public static CountryData Create() => new("BGR", "Bulgária", "GOV",
    Regions:
    [
        new("BGR", "Bulgária", 6_300_000,
            Cities:
            [
                new("SOF", "Sófia", 23.32, 42.7, 400_000, 3, 1, 0),
                new("PLO", "Plovdiv", 24.75, 42.15, 100_000, 1, 0, 0),
                new("VAR", "Varna", 27.91, 43.21, 70_000, 1, 0, 1),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (22.4, 44.2), (22.9, 43.8), (25.4, 43.65), (27.0, 44.1), (27.9, 43.75), (28.7, 43.4), (28.3, 42.0), (27.0, 42.1), (26.1, 41.7), (24.5, 41.55), (22.9, 41.35), (22.4, 42.3), (23.0, 43.2), (22.4, 43.6) ],
    ]);
}
