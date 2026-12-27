using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Netherlands;

// Países Baixos em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class NetherlandsData
{
    private static PartyData[] Parties() =>
    [
        new("CHU", "União Cristã Histórica",
            [new("Governo", "Dirk Jan de Geer", 45)]),
        new("SDAP", "Social-Democratas",
            [new("Direção", "Koos Vorrink", 40)]),
        new("NSB", "Movimento Nacional-Socialista",
            [new("Ala de Mussert", "Anton Mussert", 5)]),
    ];

    public static CountryData Create() => new("NLD", "Países Baixos", "CHU",
    Regions:
    [
        new("HOL", "Holanda", 4_600_000,
            Cities:
            [
                new("AMS", "Amsterdã", 4.9, 52.37, 790_000, 4, 0, 2),
                new("ROT", "Roterdã", 4.48, 51.92, 610_000, 3, 0, 3),
            ],
            Parties: Parties()),
        new("NLI", "Interior", 4_100_000,
            Cities:
            [
                new("UTR", "Utrecht", 5.12, 52.09, 165_000, 2, 0, 0),
                new("EIN", "Eindhoven", 5.48, 51.44, 110_000, 2, 1, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (3.3, 51.4), (3.4, 51.8), (4.6, 52.7), (4.7, 53.3), (6.0, 53.55), (7.2, 53.45), (7.2, 53.2), (6.7, 52.65), (7.05, 52.4), (6.8, 51.95), (5.95, 51.8), (6.2, 51.4), (6.0, 50.75), (5.7, 50.9), (5.85, 51.2), (5.0, 51.5), (4.3, 51.45), (3.4, 51.45) ],
    ]);
}
