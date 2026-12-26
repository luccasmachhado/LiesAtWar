using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Iceland;

// Islândia em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class IcelandData
{
    private static PartyData[] Parties() =>
    [
        new("FSF", "Partido do Progresso",
            [new("Governo", "Hermann Jónasson", 40)]),
    ];

    public static CountryData Create() => new("ISL", "Islândia", "FSF",
    Regions:
    [
        new("ISL", "Islândia", 120_000,
            Cities:
            [
                new("REY", "Reykjavík", -21.9, 64.14, 38_000, 1, 0, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (-24.8, 65.6), (-22.0, 66.6), (-14.5, 66.5), (-13.2, 65.0), (-18.5, 63.2), (-23.0, 63.7) ],
    ]);
}
