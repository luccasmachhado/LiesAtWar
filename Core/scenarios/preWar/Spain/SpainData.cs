using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Spain;

// Espanha em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class SpainData
{
    private static PartyData[] Parties() =>
    [
        new("FET", "Falange Espanhola Tradicionalista",
            [new("Franquistas", "Francisco Franco", 30), new("Falangistas", "Ramón Serrano Suñer", 20), new("Carlistas", "Conde de Rodezno", 10)]),
        new("PCE", "Comunistas (clandestinos)",
            [new("Direção", "José Díaz", 15)]),
        new("PSOE", "Socialistas (exílio)",
            [new("Negrinistas", "Juan Negrín", 25)]),
    ];

    public static CountryData Create() => new("ESP", "Espanha", "FET",
    Regions:
    [
        new("CAS", "Castela", 11_000_000,
            Cities:
            [
                new("MAD", "Madri", -3.7, 40.42, 1_100_000, 4, 2, 0),
                new("VAD", "Valladolid", -4.73, 41.65, 115_000, 1, 0, 0),
                new("COR", "La Coruña", -8.41, 43.36, 105_000, 1, 0, 1),
            ],
            Parties: Parties()),
        new("NES", "Norte e Catalunha", 8_000_000,
            Cities:
            [
                new("BAR", "Barcelona", 2.17, 41.39, 1_080_000, 4, 1, 1),
                new("BIL", "Bilbao", -2.93, 43.26, 190_000, 2, 1, 1),
                new("ZAR", "Saragoça", -0.89, 41.65, 235_000, 1, 1, 0),
            ],
            Parties: Parties()),
        new("SUL", "Andaluzia e Levante", 6_500_000,
            Cities:
            [
                new("SEV", "Sevilha", -5.98, 37.39, 310_000, 2, 1, 0),
                new("VLC", "Valência", -0.38, 39.47, 450_000, 2, 0, 0),
                new("CAD", "Cádiz", -6.29, 36.53, 90_000, 1, 0, 1),
            ],
            Parties: Parties()),
        new("AFE", "África Espanhola", 1_000_000,
            Cities:
            [
                new("TET", "Tetuão", -5.37, 35.57, 60_000, 0, 0, 0),
                new("AAI", "El Aaiún", -13.2, 27.15, 2_000, 0, 0, 0),
                new("LPA", "Las Palmas", -15.43, 28.12, 120_000, 0, 0, 0),
            ],
            Parties: Parties(),
            IsCore: false),
    ],
    Borders:
    [
        [ (-9.8, 43.0), (-8.0, 44.0), (-4.0, 43.7), (-1.8, 43.4), (-0.7, 42.85), (0.7, 42.75), (1.7, 42.55), (3.2, 42.45), (3.5, 41.8), (1.0, 40.7), (0.3, 39.5), (0.5, 38.7), (-0.5, 37.5), (-2.0, 36.6), (-5.0, 36.2), (-6.5, 36.0), (-7.4, 37.0), (-7.5, 37.6), (-7.0, 38.2), (-7.3, 39.0), (-7.0, 39.7), (-6.8, 40.3), (-6.8, 41.0), (-6.2, 41.6), (-6.6, 41.95), (-8.2, 42.1), (-9.3, 41.9) ],
        [ (-6.0, 35.8), (-5.3, 36.0), (-2.2, 35.3), (-2.9, 34.9), (-5.5, 34.8), (-6.3, 35.2) ],
        [ (-17.5, 27.7), (-8.7, 27.7), (-8.7, 26.0), (-12.0, 26.0), (-12.0, 23.0), (-13.0, 21.3), (-17.5, 21.0) ],
    ],
    Islands:
    [
        [ (1.0, 38.5), (4.5, 38.5), (4.5, 40.2), (1.0, 40.2) ],
        [ (-18.5, 27.5), (-13.3, 27.5), (-13.3, 29.5), (-18.5, 29.5) ],
    ]);
}
