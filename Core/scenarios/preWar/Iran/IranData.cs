using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Iran;

// Irã em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class IranData
{
    private static PartyData[] Parties() =>
    [
        new("PAH", "Regime Pahlavi",
            [new("Corte", "Reza Xá Pahlavi", 70)]),
    ];

    public static CountryData Create() => new("IRN", "Irã", "PAH",
    Regions:
    [
        new("IRN", "Irã", 15_000_000,
            Cities:
            [
                new("TEH", "Teerã", 51.39, 35.69, 540_000, 2, 1, 0),
                new("TAB", "Tabriz", 46.3, 38.07, 210_000, 1, 0, 0),
                new("SHI", "Shiraz", 52.53, 29.6, 120_000, 0, 0, 0),
                new("MAS", "Mashhad", 59.6, 36.3, 170_000, 0, 0, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (44.8, 39.7), (46.5, 38.8), (48.0, 39.5), (48.9, 38.4), (50.7, 37.0), (54.0, 36.8), (54.0, 37.4), (57.0, 38.3), (61.2, 36.6), (60.6, 33.5), (61.8, 31.3), (63.3, 27.0), (61.6, 25.0), (57.0, 25.5), (54.0, 26.5), (50.5, 29.0), (48.6, 30.0), (48.0, 31.0), (45.5, 34.0), (46.0, 35.5), (44.8, 37.2), (44.2, 38.3) ],
    ]);
}
