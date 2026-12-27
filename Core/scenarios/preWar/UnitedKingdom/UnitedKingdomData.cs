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
        new("PAL", "Palestina e Transjordânia", 1_800_000,
            Cities:
            [
                new("JER", "Jerusalém", 35.21, 31.77, 130_000, 0, 0, 0),
                new("AMM", "Amã", 35.93, 31.95, 30_000, 0, 0, 0),
            ],
            Parties: Parties(),
            IsCore: false),
        new("ARA", "Golfo Britânico", 900_000,
            Cities:
            [
                new("MUS", "Mascate", 58.4, 23.6, 10_000, 0, 0, 0),
                new("KUW", "Kuwait", 47.98, 29.37, 70_000, 0, 0, 0),
            ],
            Parties: Parties(),
            IsCore: false),
        new("IND", "Índia Britânica", 60_000_000,
            Cities:
            [
                new("CHA", "Chagai", 62.75, 29.5, 5_000, 0, 0, 0),
            ],
            Parties: Parties(),
            IsCore: false),
        new("CYP", "Chipre", 400_000,
            Cities:
            [
                new("NIC", "Nicósia", 33.36, 35.17, 25_000, 0, 0, 0),
            ],
            Parties: Parties(),
            IsCore: false),
    ],
    Borders:
    [
        [ (-6.3, 49.9), (-2.0, 50.3), (1.0, 50.7), (1.9, 51.3), (2.1, 52.7), (0.5, 53.6), (-1.0, 55.0), (-1.5, 57.0), (-1.5, 58.8), (-3.0, 59.4), (-6.0, 58.5), (-7.8, 57.0), (-6.6, 55.6), (-5.3, 54.9), (-5.6, 54.0), (-4.8, 53.6), (-5.6, 52.0), (-5.0, 51.4) ],
        [ (-5.4, 54.05), (-6.2, 54.05), (-7.6, 54.15), (-8.2, 54.45), (-7.3, 55.0), (-7.0, 55.35), (-5.8, 55.3), (-5.3, 54.6) ],
        [ (34.2, 31.3), (35.0, 33.1), (35.6, 32.7), (36.8, 32.3), (39.0, 32.0), (37.0, 31.0), (36.0, 29.2), (34.9, 29.5) ],
        [ (46.5, 29.1), (47.0, 29.9), (48.4, 29.5), (48.4, 28.5) ],
        [ (50.2, 26.5), (51.6, 26.3), (52.0, 24.5), (56.0, 26.4), (60.0, 22.5), (57.5, 18.0), (53.0, 16.5), (49.0, 18.6), (52.0, 19.0), (55.0, 20.0), (55.0, 22.5), (51.0, 24.5) ],
        [ (61.6, 25.0), (63.3, 27.0), (61.8, 31.3), (66.3, 30.0), (69.5, 34.0), (71.5, 36.0), (74.9, 37.2), (78.0, 35.0), (79.0, 31.0), (95.0, 27.0), (95.0, 0.0), (61.0, 0.0) ],
    ],
    Islands:
    [
        [ (32.0, 34.4), (34.8, 34.4), (34.8, 35.8), (32.0, 35.8) ],
    ]);
}
