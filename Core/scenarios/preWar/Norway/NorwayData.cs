using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Norway;

// Noruega em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class NorwayData
{
    private static PartyData[] Parties() =>
    [
        new("DNA", "Partido Trabalhista",
            [new("Governo", "Johan Nygaardsvold", 43)]),
        new("H", "Conservadores",
            [new("Direção", "C. J. Hambro", 22)]),
        new("NS", "União Nacional",
            [new("Quislinguistas", "Vidkun Quisling", 2)]),
    ];

    public static CountryData Create() => new("NOR", "Noruega", "DNA",
    Regions:
    [
        new("NOR", "Noruega", 2_900_000,
            Cities:
            [
                new("OSL", "Oslo", 10.75, 59.91, 280_000, 3, 1, 1),
                new("BGN", "Bergen", 5.32, 60.39, 100_000, 1, 0, 2),
                new("TRD", "Trondheim", 10.4, 63.43, 55_000, 1, 0, 1),
                new("NAR", "Narvik", 17.43, 68.44, 10_000, 1, 0, 0),
                new("TRO", "Tromsø", 18.96, 69.65, 10_000, 1, 0, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (4.5, 58.8), (7.0, 57.8), (11.0, 58.9), (11.8, 59.8), (12.2, 61.0), (12.1, 63.6), (14.5, 66.1), (16.1, 67.4), (18.1, 68.5), (20.6, 69.05), (23.5, 68.6), (25.7, 68.9), (27.0, 70.1), (29.0, 69.3), (31.5, 69.9), (31.0, 70.6), (25.5, 71.3), (18.0, 70.3), (11.0, 67.5), (8.0, 64.0), (4.5, 62.3) ],
    ],
    Islands:
    [
        [ (-10.0, 70.5), (-7.0, 70.5), (-7.0, 71.5), (-10.0, 71.5) ],
    ]);
}
