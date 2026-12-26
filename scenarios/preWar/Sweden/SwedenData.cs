using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Sweden;

// Suécia em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class SwedenData
{
    private static PartyData[] Parties() =>
    [
        new("SAP", "Social-Democratas",
            [new("Governo", "Per Albin Hansson", 52)]),
        new("HOG", "Direita",
            [new("Direção", "Gösta Bagge", 18)]),
    ];

    public static CountryData Create() => new("SWE", "Suécia", "SAP",
    Regions:
    [
        new("SVE", "Sul da Suécia", 5_300_000,
            Cities:
            [
                new("STO", "Estocolmo", 18.07, 59.33, 590_000, 4, 2, 1),
                new("GOT", "Gotemburgo", 11.97, 57.71, 280_000, 3, 1, 2),
                new("MAL", "Malmö", 13.0, 55.6, 150_000, 2, 0, 1),
            ],
            Parties: Parties()),
        new("NOL", "Norrland", 1_000_000,
            Cities:
            [
                new("KIR", "Kiruna", 20.23, 67.86, 12_000, 1, 0, 0),
                new("SUN", "Sundsvall", 17.31, 62.39, 20_000, 1, 0, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (11.0, 58.9), (11.4, 57.5), (12.7, 56.1), (12.85, 55.35), (14.3, 55.3), (16.5, 56.1), (19.0, 57.0), (19.6, 57.9), (19.0, 59.8), (17.8, 60.7), (19.0, 62.5), (21.5, 64.0), (24.15, 65.8), (23.6, 67.9), (20.6, 69.05), (18.1, 68.5), (16.1, 67.4), (14.5, 66.1), (12.1, 63.6), (12.2, 61.0), (11.8, 59.8) ],
    ]);
}
