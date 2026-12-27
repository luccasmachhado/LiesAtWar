using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Estonia;

// Estônia em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class EstoniaData
{
    private static PartyData[] Parties() =>
    [
        new("ISA", "Liga da Pátria",
            [new("Ala de Päts", "Konstantin Päts", 45), new("Exército", "Johan Laidoner", 25)]),
    ];

    public static CountryData Create() => new("EST", "Estônia", "ISA",
    Regions:
    [
        new("EST", "Estônia", 1_130_000,
            Cities:
            [
                new("TAL", "Tallinn", 24.75, 59.44, 145_000, 2, 0, 1),
                new("TAR", "Tartu", 26.72, 58.38, 60_000, 1, 0, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (21.7, 58.0), (22.0, 59.0), (23.5, 59.4), (25.5, 59.75), (28.2, 59.5), (27.5, 58.9), (27.8, 57.85), (27.35, 57.5), (25.3, 58.0), (24.35, 57.85), (22.5, 57.75) ],
    ]);
}
