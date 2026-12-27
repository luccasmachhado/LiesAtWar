using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Finland;

// Finlândia em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class FinlandData
{
    private static PartyData[] Parties() =>
    [
        new("KEP", "Partido Progressista",
            [new("Governo", "Aimo Cajander", 25)]),
        new("SDP", "Social-Democratas",
            [new("Direção", "Väinö Tanner", 40)]),
        new("IKL", "Movimento Patriótico",
            [new("Direção", "Vilho Annala", 7)]),
    ];

    public static CountryData Create() => new("FIN", "Finlândia", "KEP",
    Regions:
    [
        new("FIS", "Sul da Finlândia", 3_000_000,
            Cities:
            [
                new("HEL", "Helsinque", 24.94, 60.17, 300_000, 3, 1, 1),
                new("TUR", "Turku", 22.27, 60.45, 75_000, 1, 0, 1),
                new("TAM", "Tampere", 23.76, 61.5, 80_000, 1, 1, 0),
                new("VII", "Viipuri", 28.75, 60.71, 75_000, 1, 0, 0),
            ],
            Parties: Parties()),
        new("FIN", "Norte da Finlândia", 700_000,
            Cities:
            [
                new("OUL", "Oulu", 25.47, 65.01, 27_000, 1, 0, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (19.3, 60.0), (22.5, 59.7), (26.0, 60.0), (27.8, 60.45), (30.4, 60.15), (30.9, 61.2), (31.6, 62.9), (30.0, 64.0), (30.0, 66.0), (29.0, 69.0), (31.5, 69.9), (29.0, 69.3), (27.0, 70.1), (25.7, 68.9), (23.5, 68.6), (20.6, 69.05), (23.6, 67.9), (24.15, 65.8), (21.0, 63.5), (19.0, 60.3) ],
    ]);
}
