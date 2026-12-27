using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.SovietUnion;

// União Soviética em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class SovietUnionData
{
    private static PartyData[] Parties() =>
    [
        new("VKP", "Partido Comunista (bolchevique)",
            [new("Stalinistas", "Josef Stalin", 70), new("NKVD", "Lavrenti Beria", 10), new("Exército Vermelho", "Kliment Voroshilov", 10)]),
    ];

    public static CountryData Create() => new("SOV", "União Soviética", "VKP",
    Regions:
    [
        new("MOS", "Rússia Central", 45_000_000,
            Cities:
            [
                new("MOW", "Moscou", 37.62, 55.75, 4_130_000, 12, 10, 0),
                new("GOR", "Gorki", 44.0, 56.33, 640_000, 3, 4, 0),
                new("YAR", "Iaroslavl", 39.89, 57.63, 300_000, 2, 1, 0),
                new("VOR", "Voronej", 39.2, 51.66, 330_000, 2, 1, 0),
            ],
            Parties: Parties()),
        new("LEN", "Noroeste", 12_000_000,
            Cities:
            [
                new("LEG", "Leningrado", 30.32, 59.94, 3_200_000, 7, 6, 4),
                new("MUR", "Murmansk", 33.08, 68.97, 120_000, 1, 0, 2),
                new("ARK", "Arkhangelsk", 40.54, 64.54, 250_000, 1, 0, 1),
            ],
            Parties: Parties()),
        new("BLR", "Bielorrússia", 5_600_000,
            Cities:
            [
                new("MIN", "Minsk", 27.56, 53.9, 240_000, 2, 1, 0),
                new("SMO", "Smolensk", 32.04, 54.78, 160_000, 1, 0, 0),
            ],
            Parties: Parties()),
        new("UKR", "Ucrânia", 31_000_000,
            Cities:
            [
                new("KIE", "Kiev", 30.52, 50.45, 850_000, 4, 2, 0),
                new("KHA", "Kharkov", 36.23, 49.99, 830_000, 4, 4, 0),
                new("DNE", "Dnepropetrovsk", 35.04, 48.46, 500_000, 3, 2, 0),
                new("STA", "Stalino", 37.8, 48.0, 460_000, 3, 2, 0),
                new("ODE", "Odessa", 30.73, 46.48, 600_000, 2, 0, 2),
                new("SEV", "Sebastopol", 33.52, 44.62, 110_000, 0, 0, 3),
            ],
            Parties: Parties()),
        new("VOL", "Volga e Urais", 25_000_000,
            Cities:
            [
                new("KAZ", "Kazan", 49.11, 55.8, 400_000, 2, 2, 0),
                new("KUY", "Kuibyshev", 50.15, 53.2, 390_000, 2, 2, 0),
                new("STG", "Stalingrado", 44.52, 48.71, 445_000, 3, 3, 0),
                new("SVE", "Sverdlovsk", 60.6, 56.84, 425_000, 3, 3, 0),
            ],
            Parties: Parties()),
        new("CAU", "Sul e Cáucaso", 17_000_000,
            Cities:
            [
                new("ROS", "Rostov", 39.71, 47.23, 500_000, 2, 1, 0),
                new("BAK", "Baku", 49.87, 40.41, 800_000, 4, 0, 0),
                new("TBI", "Tbilisi", 44.79, 41.72, 520_000, 2, 1, 0),
                new("YER", "Erevan", 44.51, 40.18, 200_000, 1, 0, 0),
            ],
            Parties: Parties()),
        new("CAS", "Ásia Central e Sibéria", 22_000_000,
            Cities:
            [
                new("TAS", "Tashkent", 69.24, 41.31, 550_000, 2, 1, 0),
                new("ALM", "Alma-Ata", 76.9, 43.25, 220_000, 1, 0, 0),
                new("OMS", "Omsk", 73.37, 54.99, 290_000, 1, 1, 0),
                new("ASH", "Ashkhabad", 58.38, 37.95, 125_000, 1, 0, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (28.2, 59.5), (27.5, 58.9), (27.8, 57.85), (27.35, 57.5), (27.9, 57.0), (28.2, 56.2), (28.2, 55.8), (27.8, 54.5), (26.8, 53.5), (27.6, 52.5), (27.2, 51.6), (26.6, 50.5), (26.2, 49.6), (26.6, 48.3), (27.5, 48.45), (28.2, 48.2), (29.2, 47.5), (29.9, 46.8), (30.2, 46.4), (30.6, 46.1), (31.5, 45.8), (32.3, 45.2), (33.5, 44.3), (36.5, 44.9), (38.0, 44.3), (41.6, 41.5), (43.5, 41.1), (43.7, 40.1), (44.8, 39.7), (46.5, 38.8), (48.0, 39.5), (48.9, 38.4), (50.7, 40.4), (48.0, 43.5), (47.0, 45.5), (49.5, 46.5), (53.0, 46.8), (61.0, 49.0), (66.0, 55.0), (67.0, 69.0), (55.0, 70.5), (45.0, 69.0), (41.0, 67.5), (33.0, 70.0), (31.5, 69.9), (29.0, 69.0), (30.0, 66.0), (30.0, 64.0), (31.6, 62.9), (30.9, 61.2), (30.4, 60.15), (27.8, 60.45), (28.2, 59.9) ],
        [ (53.0, 46.8), (49.5, 46.5), (47.0, 45.5), (48.0, 43.5), (50.7, 40.4), (50.7, 37.0), (54.0, 36.8), (54.0, 37.4), (57.0, 38.3), (61.2, 36.6), (63.0, 35.4), (66.0, 37.4), (68.0, 37.0), (71.0, 38.3), (74.9, 37.2), (73.5, 39.5), (76.0, 40.5), (80.0, 42.2), (80.2, 45.0), (83.0, 47.0), (87.5, 49.0), (100.0, 50.0), (100.0, 80.0), (60.0, 80.0), (55.0, 70.5), (67.0, 69.0), (66.0, 55.0), (61.0, 49.0) ],
    ],
    Islands:
    [
        [ (50.0, 70.4), (70.0, 70.4), (70.0, 78.0), (50.0, 78.0) ],
    ]);
}
