using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Switzerland;

// Suíça em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class SwitzerlandData
{
    private static PartyData[] Parties() =>
    [
        new("FDP", "Liberais-Radicais",
            [new("Governo", "Marcel Pilet-Golaz", 40)]),
        new("KVP", "Conservadores Católicos",
            [new("Direção", "Philipp Etter", 30)]),
        new("SPS", "Social-Democratas",
            [new("Direção", "Hans Oprecht", 30)]),
    ];

    public static CountryData Create() => new("CHE", "Suíça", "FDP",
    Regions:
    [
        new("CHE", "Suíça", 4_200_000,
            Cities:
            [
                new("ZUR", "Zurique", 8.54, 47.38, 330_000, 3, 1, 0),
                new("BER", "Berna", 7.45, 46.95, 120_000, 2, 0, 0),
                new("GEN", "Genebra", 6.14, 46.2, 125_000, 1, 0, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (6.0, 46.15), (6.8, 46.45), (6.8, 45.9), (7.9, 45.9), (8.4, 46.3), (8.9, 45.85), (9.3, 46.45), (10.1, 46.25), (10.45, 46.55), (10.4, 46.9), (9.6, 47.05), (9.6, 47.5), (8.6, 47.8), (7.6, 47.6), (6.9, 47.35), (6.1, 46.6) ],
    ]);
}
