using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.China;

// China em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class ChinaData
{
    private static PartyData[] Parties() =>
    [
        new("KMT", "Kuomintang",
            [new("Governo", "Chiang Kai-shek", 55), new("Xinjiang", "Sheng Shicai", 15)]),
    ];

    public static CountryData Create() => new("CHN", "China", "KMT",
    Regions:
    [
        new("XIN", "Xinjiang", 3_700_000,
            Cities:
            [
                new("TAC", "Tacheng", 83.0, 46.7, 20_000, 0, 0, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (74.9, 37.2), (73.5, 39.5), (76.0, 40.5), (80.0, 42.2), (80.2, 45.0), (83.0, 47.0), (87.5, 49.0), (100.0, 48.0), (100.0, 27.0), (90.0, 27.0), (79.0, 31.0), (78.0, 35.0) ],
    ]);
}
