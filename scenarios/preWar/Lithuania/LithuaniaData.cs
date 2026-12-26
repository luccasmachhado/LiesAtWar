using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Lithuania;

// Lituânia em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class LithuaniaData
{
    private static PartyData[] Parties() =>
    [
        new("LTS", "União Nacionalista",
            [new("Governo", "Antanas Smetona", 55)]),
        new("LKD", "Democratas-Cristãos",
            [new("Oposição", "Leonas Bistras", 30)]),
    ];

    public static CountryData Create() => new("LTU", "Lituânia", "LTS",
    Regions:
    [
        new("LTU", "Lituânia", 2_500_000,
            Cities:
            [
                new("KAU", "Kaunas", 23.9, 54.9, 155_000, 2, 1, 0),
                new("SIA", "Šiauliai", 23.32, 55.93, 32_000, 1, 0, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (21.1, 55.85), (21.05, 56.07), (23.0, 56.35), (25.0, 56.2), (26.6, 55.67), (26.2, 55.3), (25.0, 55.0), (24.3, 54.0), (23.5, 53.95), (22.8, 54.4), (22.8, 54.8), (22.0, 55.05), (21.5, 55.5) ],
    ]);
}
