using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Iraq;

// Iraque em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class IraqData
{
    private static PartyData[] Parties() =>
    [
        new("GOV", "Governo",
            [new("Gabinete", "Nuri al-Said", 55)]),
    ];

    public static CountryData Create() => new("IRQ", "Iraque", "GOV",
    Regions:
    [
        new("IRQ", "Iraque", 3_700_000,
            Cities:
            [
                new("BAG", "Bagdá", 44.37, 33.31, 350_000, 1, 0, 0),
                new("BAS", "Basra", 47.8, 30.5, 90_000, 0, 0, 1),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (38.8, 33.4), (41.2, 34.7), (42.4, 37.1), (44.8, 37.2), (46.0, 35.5), (45.5, 34.0), (48.0, 31.0), (48.6, 30.0), (47.0, 29.9), (46.5, 29.1), (44.7, 29.2), (39.0, 32.0) ],
    ]);
}
