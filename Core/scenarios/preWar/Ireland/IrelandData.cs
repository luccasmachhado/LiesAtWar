using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Ireland;

// Irlanda em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class IrelandData
{
    private static PartyData[] Parties() =>
    [
        new("FF", "Fianna Fáil",
            [new("Governo", "Éamon de Valera", 52)]),
        new("FG", "Fine Gael",
            [new("Direção", "W. T. Cosgrave", 33)]),
        new("LAB", "Trabalhistas",
            [new("Direção", "William Norton", 10)]),
    ];

    public static CountryData Create() => new("IRL", "Irlanda", "FF",
    Regions:
    [
        new("IRL", "Irlanda", 2_930_000,
            Cities:
            [
                new("DUB", "Dublin", -6.26, 53.35, 470_000, 3, 0, 1),
                new("COR", "Cork", -8.47, 51.9, 90_000, 1, 0, 0),
                new("GAL", "Galway", -9.05, 53.27, 20_000, 1, 0, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (-10.8, 51.3), (-8.0, 51.5), (-6.0, 52.1), (-5.9, 53.8), (-6.2, 54.05), (-7.6, 54.15), (-8.2, 54.45), (-7.3, 55.0), (-7.0, 55.45), (-8.6, 55.3), (-10.3, 54.3), (-10.6, 52.0) ],
    ]);
}
