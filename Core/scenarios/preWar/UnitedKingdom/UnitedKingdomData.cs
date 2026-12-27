using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.UnitedKingdom;

// Reino Unido em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class UnitedKingdomData
{
    private static PartyData[] Parties() =>
    [
        new("CON", "Conservadores",
            [new("Ala de Chamberlain", "Neville Chamberlain", 38), new("Ala de Churchill", "Winston Churchill", 12)]),
        new("LAB", "Trabalhistas",
            [new("Direção", "Clement Attlee", 38)]),
        new("LIB", "Liberais",
            [new("Direção", "Archibald Sinclair", 8)]),
    ];

    public static CountryData Create() => new("GBR", "Reino Unido", "CON",
    Regions:
    [
        new("ENG", "Inglaterra", 38_000_000,
            Cities:
            [
                new("LON", "Londres", -0.13, 51.51, 8_200_000, 14, 6, 3),
                new("BIR", "Birmingham", -1.89, 52.49, 1_050_000, 4, 4, 0),
                new("MAN", "Manchester", -2.24, 53.48, 730_000, 4, 2, 0),
                new("LIV", "Liverpool", -2.98, 53.41, 850_000, 3, 0, 4),
                new("NEW", "Newcastle", -1.61, 54.98, 290_000, 1, 1, 3),
                new("POR", "Portsmouth", -1.09, 50.8, 260_000, 0, 0, 4),
            ],
            Parties: Parties()),
        new("SCO", "Escócia", 5_000_000,
            Cities:
            [
                new("GLA", "Glasgow", -4.25, 55.86, 1_100_000, 3, 2, 4),
                new("EDI", "Edimburgo", -3.19, 55.95, 470_000, 2, 0, 0),
                new("ABE", "Aberdeen", -2.1, 57.15, 170_000, 1, 0, 0),
            ],
            Parties: Parties()),
        new("WNI", "Gales e Irlanda do Norte", 3_800_000,
            Cities:
            [
                new("CAR", "Cardiff", -3.18, 51.48, 230_000, 2, 0, 1),
                new("BEL", "Belfast", -5.93, 54.6, 440_000, 2, 1, 3),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (-6.3, 49.9), (-2.0, 50.3), (1.0, 50.7), (1.9, 51.3), (2.1, 52.7), (0.5, 53.6), (-1.0, 55.0), (-1.5, 57.0), (-1.5, 58.8), (-3.0, 59.4), (-6.0, 58.5), (-7.8, 57.0), (-6.6, 55.6), (-5.3, 54.9), (-5.6, 54.0), (-4.8, 53.6), (-5.6, 52.0), (-5.0, 51.4) ],
        [ (-5.4, 54.05), (-6.2, 54.05), (-7.6, 54.15), (-8.2, 54.45), (-7.3, 55.0), (-7.0, 55.35), (-5.8, 55.3), (-5.3, 54.6) ],
    ]);
}
