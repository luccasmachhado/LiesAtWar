using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Hungary;

// Hungria em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class HungaryData
{
    private static PartyData[] Parties() =>
    [
        new("MEP", "Partido da Vida Húngara",
            [new("Ala de Teleki", "Pál Teleki", 40), new("Ala de Imrédy", "Béla Imrédy", 15)]),
        new("NYKP", "Cruz Flechada",
            [new("Szálasistas", "Ferenc Szálasi", 20)]),
        new("MSZDP", "Social-Democratas",
            [new("Direção", "Károly Peyer", 15)]),
    ];

    public static CountryData Create() => new("HUN", "Hungria", "MEP",
    Regions:
    [
        new("HUN", "Hungria", 9_200_000,
            Cities:
            [
                new("BUD", "Budapeste", 19.04, 47.5, 1_160_000, 6, 3, 0),
                new("DEB", "Debrecen", 21.63, 47.53, 125_000, 1, 0, 0),
                new("SZE", "Szeged", 20.15, 46.25, 135_000, 1, 0, 0),
                new("KOS", "Košice", 21.26, 48.72, 70_000, 1, 0, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (16.1, 46.85), (16.4, 47.4), (17.1, 48.1), (17.2, 48.0), (18.2, 47.95), (19.0, 48.1), (20.0, 48.45), (21.3, 48.75), (22.2, 48.95), (22.55, 49.1), (23.5, 48.65), (24.55, 48.0), (22.9, 47.95), (22.0, 47.4), (21.2, 46.3), (20.2, 46.1), (18.9, 45.9), (17.6, 45.95), (16.6, 46.5) ],
    ]);
}
