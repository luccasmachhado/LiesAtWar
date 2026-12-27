using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Afghanistan;

// Afeganistão em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class AfghanistanData
{
    private static PartyData[] Parties() =>
    [
        new("REI", "Governo real",
            [new("Gabinete", "Mohammad Hashim Khan", 70)]),
    ];

    public static CountryData Create() => new("AFG", "Afeganistão", "REI",
    Regions:
    [
        new("AFG", "Afeganistão", 7_000_000,
            Cities:
            [
                new("HER", "Herat", 62.2, 34.35, 70_000, 0, 0, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (61.2, 36.6), (63.0, 35.4), (66.0, 37.4), (68.0, 37.0), (71.0, 38.3), (74.9, 37.2), (71.5, 36.0), (69.5, 34.0), (66.3, 30.0), (61.8, 31.3), (60.6, 33.5) ],
    ]);
}
