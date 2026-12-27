using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Turkey;

// Turquia em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class TurkeyData
{
    private static PartyData[] Parties() =>
    [
        new("CHP", "Partido Republicano do Povo",
            [new("İnönüistas", "İsmet İnönü", 55), new("Governo", "Refik Saydam", 20)]),
    ];

    public static CountryData Create() => new("TUR", "Turquia", "CHP",
    Regions:
    [
        new("THR", "Trácia e Oeste", 7_500_000,
            Cities:
            [
                new("IST", "Istambul", 28.98, 41.01, 790_000, 4, 1, 2),
                new("IZM", "Esmirna", 27.14, 38.42, 180_000, 2, 0, 1),
                new("BUR", "Bursa", 29.06, 40.19, 75_000, 1, 0, 0),
            ],
            Parties: Parties()),
        new("ANA", "Anatólia", 10_000_000,
            Cities:
            [
                new("ANK", "Ancara", 32.86, 39.93, 155_000, 2, 1, 0),
                new("ADA", "Adana", 35.32, 37.0, 90_000, 1, 0, 0),
                new("ERZ", "Erzurum", 41.27, 39.9, 45_000, 1, 0, 0),
                new("SAM", "Samsun", 36.33, 41.29, 35_000, 1, 0, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (26.0, 40.7), (26.6, 41.3), (26.1, 41.7), (27.0, 42.1), (28.3, 42.0), (29.5, 41.4), (33.0, 42.2), (35.2, 42.3), (39.0, 41.2), (41.5, 41.6), (43.5, 41.1), (43.7, 40.1), (44.8, 39.7), (44.2, 38.3), (44.8, 37.2), (42.4, 37.1), (38.0, 36.8), (36.6, 36.8), (36.0, 35.9), (34.0, 36.1), (30.5, 36.1), (27.3, 36.6), (26.2, 38.3), (26.0, 40.0) ],
    ]);
}
