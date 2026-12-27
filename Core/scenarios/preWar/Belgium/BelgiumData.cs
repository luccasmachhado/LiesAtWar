using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Belgium;

// Bélgica em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class BelgiumData
{
    private static PartyData[] Parties() =>
    [
        new("CAT", "Partido Católico",
            [new("Governo", "Hubert Pierlot", 45)]),
        new("POB", "Partido Operário Belga",
            [new("Direção", "Henri de Man", 40)]),
        new("REX", "Rex",
            [new("Rexistas", "Léon Degrelle", 5)]),
    ];

    public static CountryData Create() => new("BEL", "Bélgica", "CAT",
    Regions:
    [
        new("FLA", "Flandres", 4_300_000,
            Cities:
            [
                new("ANT", "Antuérpia", 4.4, 51.22, 530_000, 3, 1, 1),
                new("GHE", "Gante", 3.72, 51.05, 210_000, 2, 0, 0),
            ],
            Parties: Parties()),
        new("WAL", "Valônia e Bruxelas", 4_100_000,
            Cities:
            [
                new("BRU", "Bruxelas", 4.35, 50.85, 912_000, 4, 1, 0),
                new("LIE", "Liège", 5.57, 50.63, 420_000, 2, 2, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (2.5, 51.15), (3.4, 51.45), (4.3, 51.45), (5.0, 51.5), (5.85, 51.2), (5.7, 50.9), (6.0, 50.75), (6.4, 50.3), (6.1, 50.15), (5.75, 49.9), (5.73, 49.55), (4.9, 49.8), (4.2, 49.95), (3.3, 50.5), (2.55, 50.9) ],
    ]);
}
