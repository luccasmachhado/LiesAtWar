using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Romania;

// Romênia em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class RomaniaData
{
    private static PartyData[] Parties() =>
    [
        new("FRN", "Frente do Renascimento Nacional",
            [new("Palácio", "Carlos II", 45), new("Governo", "Armand Călinescu", 15)]),
        new("GF", "Guarda de Ferro (clandestina)",
            [new("Legionários", "Horia Sima", 20)]),
    ];

    public static CountryData Create() => new("ROU", "Romênia", "FRN",
    Regions:
    [
        new("VAL", "Valáquia e Dobruja", 8_500_000,
            Cities:
            [
                new("BUC", "Bucareste", 26.1, 44.43, 640_000, 4, 2, 0),
                new("PLI", "Ploiești", 26.02, 44.94, 80_000, 2, 0, 0),
                new("CON", "Constança", 28.63, 44.18, 80_000, 1, 0, 1),
            ],
            Parties: Parties()),
        new("TRA", "Transilvânia", 6_400_000,
            Cities:
            [
                new("CLU", "Cluj", 23.59, 46.77, 110_000, 1, 1, 0),
                new("BRS", "Brașov", 25.59, 45.65, 85_000, 1, 1, 0),
                new("TIM", "Timișoara", 21.23, 45.75, 110_000, 1, 0, 0),
            ],
            Parties: Parties()),
        new("MOL", "Moldávia e Bessarábia", 5_000_000,
            Cities:
            [
                new("IAS", "Iași", 27.59, 47.16, 100_000, 1, 0, 0),
                new("CHI", "Chișinău", 28.86, 47.01, 115_000, 1, 0, 0),
                new("CER", "Cernăuți", 25.94, 48.29, 110_000, 1, 0, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (20.2, 46.1), (21.2, 46.3), (22.0, 47.4), (22.9, 47.95), (24.55, 48.0), (25.2, 47.9), (25.9, 48.7), (26.6, 48.3), (27.5, 48.45), (28.2, 48.2), (29.2, 47.5), (29.9, 46.8), (30.2, 46.4), (30.6, 46.1), (29.8, 45.2), (29.0, 44.5), (28.7, 43.4), (27.9, 43.75), (27.0, 44.1), (25.4, 43.65), (22.9, 43.8), (22.4, 44.2), (22.0, 44.6), (21.4, 44.8), (20.8, 45.5) ],
    ]);
}
