using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Greece;

// Grécia em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class GreeceData
{
    private static PartyData[] Parties() =>
    [
        new("4AUG", "Regime de 4 de Agosto",
            [new("Metaxistas", "Ioannis Metaxas", 55)]),
        new("KKE", "Comunistas (clandestinos)",
            [new("Direção", "Nikos Zachariadis", 15)]),
    ];

    public static CountryData Create() => new("GRC", "Grécia", "4AUG",
    Regions:
    [
        new("GRC", "Grécia", 7_200_000,
            Cities:
            [
                new("ATH", "Atenas", 23.73, 37.98, 480_000, 3, 1, 1),
                new("SAL", "Salônica", 22.94, 40.64, 270_000, 2, 0, 0),
                new("PAT", "Patras", 21.73, 38.25, 60_000, 1, 0, 0),
                new("HER", "Heraklion", 25.13, 35.34, 40_000, 1, 0, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (20.0, 39.7), (21.0, 40.85), (22.9, 41.35), (24.5, 41.55), (26.1, 41.7), (26.6, 41.3), (26.0, 40.7), (26.6, 39.3), (27.0, 37.8), (28.3, 36.3), (26.5, 34.8), (23.3, 34.8), (21.0, 36.6), (19.5, 39.4) ],
    ]);
}
