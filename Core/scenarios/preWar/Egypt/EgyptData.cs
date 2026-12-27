using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Egypt;

// Egito em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class EgyptData
{
    private static PartyData[] Parties() =>
    [
        new("PAL", "Governo do Palácio",
            [new("Gabinete", "Ali Maher", 45)]),
        new("WAF", "Partido Wafd",
            [new("Direção", "Mustafa el-Nahhas", 45)]),
    ];

    public static CountryData Create() => new("EGY", "Egito", "PAL",
    Regions:
    [
        new("EGY", "Egito", 16_500_000,
            Cities:
            [
                new("CAI", "Cairo", 31.24, 30.04, 1_310_000, 2, 1, 0),
                new("ALX", "Alexandria", 29.92, 31.2, 690_000, 1, 0, 1),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (25.2, 31.7), (27.0, 31.6), (30.0, 31.9), (32.6, 31.4), (34.2, 31.3), (34.9, 29.5), (33.0, 27.0), (35.5, 23.9), (37.0, 22.0), (25.0, 22.0) ],
    ]);
}
