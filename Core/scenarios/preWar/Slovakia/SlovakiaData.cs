using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Slovakia;

// Eslováquia em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class SlovakiaData
{
    private static PartyData[] Parties() =>
    [
        new("HSLS", "Partido Popular Eslovaco",
            [new("Conservadores", "Jozef Tiso", 60), new("Radicais", "Vojtech Tuka", 25)]),
    ];

    public static CountryData Create() => new("SVK", "Eslováquia", "HSLS",
    Regions:
    [
        new("SVK", "Eslováquia", 2_650_000,
            Cities:
            [
                new("BRA", "Bratislava", 17.11, 48.15, 130_000, 2, 1, 0),
                new("ZIL", "Žilina", 18.74, 49.22, 18_000, 1, 0, 0),
                new("PRE", "Prešov", 21.24, 49.0, 25_000, 1, 0, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (17.0, 48.6), (17.2, 48.85), (18.3, 49.3), (18.8, 49.5), (19.8, 49.2), (20.9, 49.3), (22.55, 49.1), (22.2, 48.95), (21.3, 48.75), (20.0, 48.45), (19.0, 48.1), (18.2, 47.95), (17.2, 48.0) ],
    ]);
}
