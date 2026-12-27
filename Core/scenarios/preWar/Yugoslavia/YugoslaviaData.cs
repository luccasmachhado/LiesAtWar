using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Yugoslavia;

// Iugoslávia em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class YugoslaviaData
{
    private static PartyData[] Parties() =>
    [
        new("JRZ", "União Radical Iugoslava",
            [new("Governo", "Dragiša Cvetković", 35)]),
        new("HSS", "Partido Camponês Croata",
            [new("Direção", "Vladko Maček", 30)]),
        new("KPJ", "Comunistas (clandestinos)",
            [new("Direção", "Josip Broz Tito", 10)]),
    ];

    public static CountryData Create() => new("YUG", "Iugoslávia", "JRZ",
    Regions:
    [
        new("SER", "Sérvia e sul", 9_600_000,
            Cities:
            [
                new("BEO", "Belgrado", 20.46, 44.82, 320_000, 3, 2, 0),
                new("SKO", "Skopje", 21.43, 42.0, 65_000, 1, 0, 0),
                new("SAR", "Sarajevo", 18.41, 43.86, 80_000, 1, 0, 0),
                new("NIS", "Niš", 21.9, 43.32, 45_000, 1, 0, 0),
            ],
            Parties: Parties()),
        new("CRO", "Croácia e Eslovênia", 6_000_000,
            Cities:
            [
                new("ZAG", "Zagreb", 15.98, 45.81, 230_000, 3, 1, 0),
                new("LJU", "Ljubljana", 14.51, 46.05, 85_000, 1, 0, 0),
                new("SPL", "Split", 16.44, 43.51, 45_000, 1, 0, 1),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (13.7, 46.5), (15.0, 46.6), (16.1, 46.85), (16.6, 46.5), (17.6, 45.95), (18.9, 45.9), (20.2, 46.1), (20.8, 45.5), (21.4, 44.8), (22.0, 44.6), (22.4, 44.2), (22.4, 43.6), (23.0, 43.2), (22.4, 42.3), (22.9, 41.35), (21.0, 40.85), (20.5, 41.2), (20.6, 41.9), (20.1, 42.6), (19.3, 41.9), (18.4, 42.4), (16.0, 43.3), (14.6, 44.8), (14.4, 45.35), (14.1, 45.7), (13.8, 46.0) ],
    ]);
}
