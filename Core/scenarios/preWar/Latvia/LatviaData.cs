using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Latvia;

// Letônia em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class LatviaData
{
    private static PartyData[] Parties() =>
    [
        new("ULM", "Regime de Ulmanis",
            [new("Governo", "Kārlis Ulmanis", 70)]),
    ];

    public static CountryData Create() => new("LVA", "Letônia", "ULM",
    Regions:
    [
        new("LVA", "Letônia", 1_900_000,
            Cities:
            [
                new("RIG", "Riga", 24.11, 56.95, 390_000, 3, 1, 1),
                new("DAU", "Daugavpils", 26.54, 55.87, 45_000, 1, 0, 0),
                new("LIE", "Liepāja", 21.01, 56.51, 57_000, 1, 0, 1),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (21.05, 56.07), (20.9, 56.8), (21.5, 57.6), (22.6, 57.8), (24.35, 57.85), (25.3, 58.0), (27.35, 57.5), (27.9, 57.0), (28.2, 56.2), (26.6, 55.67), (25.0, 56.2), (23.0, 56.35) ],
    ]);
}
