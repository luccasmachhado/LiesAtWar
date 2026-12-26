using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Denmark;

// Dinamarca em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class DenmarkData
{
    private static PartyData[] Parties() =>
    [
        new("SD", "Social-Democratas",
            [new("Governo", "Thorvald Stauning", 46)]),
        new("RV", "Esquerda Radical",
            [new("Direção", "Peter Munch", 12)]),
        new("KF", "Conservadores",
            [new("Direção", "John Christmas Møller", 18)]),
    ];

    public static CountryData Create() => new("DNK", "Dinamarca", "SD",
    Regions:
    [
        new("DNK", "Dinamarca", 3_800_000,
            Cities:
            [
                new("COP", "Copenhague", 12.57, 55.68, 890_000, 4, 0, 2),
                new("AAR", "Aarhus", 10.2, 56.16, 115_000, 1, 0, 1),
                new("ODE", "Odense", 10.39, 55.4, 85_000, 1, 0, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (8.0, 54.95), (9.9, 54.8), (11.0, 54.7), (12.2, 54.5), (12.75, 55.6), (12.6, 56.15), (11.2, 56.6), (10.9, 57.8), (9.5, 57.3), (8.0, 56.8) ],
    ]);
}
