using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Luxembourg;

// Luxemburgo em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class LuxembourgData
{
    private static PartyData[] Parties() =>
    [
        new("PD", "Partido da Direita",
            [new("Governo", "Pierre Dupong", 55)]),
        new("LSAP", "Partido Operário",
            [new("Direção", "Pierre Krier", 45)]),
    ];

    public static CountryData Create() => new("LUX", "Luxemburgo", "PD",
    Regions:
    [
        new("LUX", "Luxemburgo", 300_000,
            Cities:
            [
                new("LUXC", "Luxemburgo", 6.13, 49.61, 60_000, 1, 0, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (5.73, 49.55), (5.75, 49.9), (6.02, 50.18), (6.14, 50.13), (6.53, 49.81), (6.37, 49.46), (5.98, 49.45) ],
    ]);
}
