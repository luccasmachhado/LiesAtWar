using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Italy;

// Itália em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class ItalyData
{
    private static PartyData[] Parties() =>
    [
        new("PNF", "Partido Nacional Fascista",
            [new("Mussolinistas", "Benito Mussolini", 55), new("Ala de Ciano", "Galeazzo Ciano", 10), new("Ala de Balbo", "Italo Balbo", 8)]),
        new("PCI", "Comunistas (clandestinos)",
            [new("Exílio", "Palmiro Togliatti", 15)]),
    ];

    public static CountryData Create() => new("ITA", "Itália", "PNF",
    Regions:
    [
        new("NIT", "Norte da Itália", 20_000_000,
            Cities:
            [
                new("MIL", "Milão", 9.19, 45.46, 1_100_000, 5, 4, 0),
                new("TOR", "Turim", 7.69, 45.07, 630_000, 3, 4, 0),
                new("GEN", "Gênova", 8.93, 44.41, 630_000, 2, 1, 3),
                new("VEN", "Veneza", 12.33, 45.44, 265_000, 2, 0, 2),
                new("TRI", "Trieste", 13.77, 45.65, 250_000, 1, 0, 3),
            ],
            Parties: Parties()),
        new("CIT", "Centro da Itália", 10_000_000,
            Cities:
            [
                new("ROM", "Roma", 12.5, 41.9, 1_150_000, 5, 1, 0),
                new("FIR", "Florença", 11.26, 43.77, 320_000, 2, 1, 0),
                new("BOL", "Bolonha", 11.34, 44.49, 280_000, 2, 1, 0),
            ],
            Parties: Parties()),
        new("SIT", "Sul e ilhas", 14_000_000,
            Cities:
            [
                new("NAP", "Nápoles", 14.27, 40.85, 865_000, 3, 1, 2),
                new("BAR", "Bari", 16.87, 41.12, 195_000, 1, 0, 0),
                new("PAL", "Palermo", 13.36, 38.12, 410_000, 2, 0, 1),
                new("CAG", "Cagliari", 9.11, 39.22, 105_000, 1, 0, 0),
            ],
            Parties: Parties()),
        new("ALB", "Albânia (ocupada)", 1_100_000,
            Cities:
            [
                new("TIR", "Tirana", 19.82, 41.33, 35_000, 1, 0, 0),
            ],
            Parties: Parties(),
            IsCore: false),
        new("LIB", "Líbia Italiana", 890_000,
            Cities:
            [
                new("TRP", "Trípoli", 13.19, 32.89, 110_000, 1, 0, 1),
                new("BEN", "Bengasi", 20.07, 32.12, 65_000, 0, 0, 0),
            ],
            Parties: Parties(),
            IsCore: false),
        new("EGE", "Dodecaneso", 140_000,
            Cities:
            [
                new("ROD", "Rodes", 28.22, 36.43, 28_000, 0, 0, 0),
            ],
            Parties: Parties(),
            IsCore: false),
    ],
    Borders:
    [
        [ (6.8, 45.9), (7.9, 45.9), (8.4, 46.3), (8.9, 45.85), (9.3, 46.45), (10.1, 46.25), (10.45, 46.55), (11.0, 46.8), (12.1, 47.0), (12.4, 46.7), (13.7, 46.5), (13.8, 46.0), (14.1, 45.7), (14.4, 45.35), (14.3, 44.8), (13.4, 45.3), (12.4, 45.3), (12.4, 44.3), (14.2, 42.6), (16.3, 41.95), (18.6, 40.1), (17.0, 39.0), (16.0, 37.9), (15.6, 38.3), (15.6, 39.9), (13.5, 41.1), (11.0, 42.3), (10.0, 44.0), (8.9, 44.3), (7.5, 43.75), (7.0, 44.2), (6.6, 45.1) ],
        [ (12.2, 37.9), (13.3, 38.3), (15.7, 38.3), (15.2, 36.6), (14.2, 36.9) ],
        [ (8.0, 38.8), (8.0, 41.0), (9.3, 41.3), (9.9, 40.5), (9.7, 39.0), (8.9, 38.8) ],
        [ (19.3, 41.9), (20.1, 42.6), (20.6, 41.9), (20.5, 41.2), (21.0, 40.85), (20.0, 39.7), (19.2, 40.4) ],
        [ (11.6, 33.2), (12.0, 33.6), (15.0, 33.2), (19.0, 31.5), (20.0, 33.2), (23.0, 33.4), (25.2, 31.7), (25.0, 22.0), (24.0, 19.5), (16.0, 23.5), (15.0, 23.0), (12.0, 23.5), (9.5, 30.0), (10.0, 31.5) ],
    ],
    Islands:
    [
        [ (26.5, 35.3), (27.4, 35.3), (28.4, 36.0), (28.3, 36.55), (27.9, 36.5), (27.2, 36.95), (26.5, 36.6) ],
    ]);
}
