using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.France;

// França em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class FranceData
{
    private static PartyData[] Parties() =>
    [
        new("RAD", "Partido Radical",
            [new("Governo", "Édouard Daladier", 30)]),
        new("SFIO", "Socialistas",
            [new("Direção", "Léon Blum", 25)]),
        new("PCF", "Comunistas",
            [new("Direção", "Maurice Thorez", 15)]),
        new("AD", "Aliança Democrática",
            [new("Direita", "Pierre-Étienne Flandin", 20)]),
    ];

    public static CountryData Create() => new("FRA", "França", "RAD",
    Regions:
    [
        new("NFR", "Norte da França", 18_000_000,
            Cities:
            [
                new("PAR", "Paris", 2.35, 48.86, 2_830_000, 10, 5, 0),
                new("LIL", "Lille", 3.06, 50.63, 200_000, 3, 1, 0),
                new("HAV", "Le Havre", 0.11, 49.49, 165_000, 1, 0, 2),
                new("NAN", "Nantes", -1.55, 47.22, 195_000, 1, 1, 2),
                new("BRE", "Brest", -4.49, 48.39, 80_000, 0, 0, 3),
                new("REI", "Reims", 4.03, 49.26, 115_000, 1, 0, 0),
            ],
            Parties: Parties()),
        new("EFR", "Leste da França", 9_000_000,
            Cities:
            [
                new("LYO", "Lyon", 4.84, 45.76, 570_000, 4, 2, 0),
                new("NCY", "Nancy", 6.18, 48.69, 120_000, 2, 1, 0),
                new("STR", "Estrasburgo", 7.75, 48.58, 190_000, 1, 0, 0),
                new("DIJ", "Dijon", 5.04, 47.32, 95_000, 1, 0, 0),
            ],
            Parties: Parties()),
        new("SFR", "Sul da França", 14_500_000,
            Cities:
            [
                new("MRS", "Marselha", 5.37, 43.3, 915_000, 3, 1, 2),
                new("TLN", "Toulon", 5.93, 43.12, 150_000, 0, 0, 3),
                new("BOR", "Bordeaux", -0.58, 44.84, 260_000, 2, 0, 1),
                new("TOU", "Toulouse", 1.44, 43.6, 213_000, 2, 1, 0),
                new("AJA", "Ajaccio", 8.74, 41.92, 35_000, 1, 0, 0),
            ],
            Parties: Parties()),
        new("MAG", "Magrebe Francês", 16_000_000,
            Cities:
            [
                new("ALG", "Argel", 3.06, 36.75, 250_000, 1, 0, 1),
                new("TUN", "Túnis", 10.18, 36.81, 220_000, 1, 0, 0),
                new("RAB", "Casablanca", -7.6, 33.55, 250_000, 1, 0, 0),
            ],
            Parties: Parties(),
            IsCore: false),
        new("LEV", "Síria e Líbano", 3_700_000,
            Cities:
            [
                new("DAM", "Damasco", 36.29, 33.51, 230_000, 0, 0, 0),
                new("ALE", "Alepo", 37.16, 36.2, 230_000, 0, 0, 0),
            ],
            Parties: Parties(),
            IsCore: false),
    ],
    Borders:
    [
        [ (-5.3, 48.5), (-2.0, 49.9), (1.5, 50.2), (2.55, 51.1), (3.3, 50.5), (4.2, 49.95), (4.9, 49.8), (5.73, 49.55), (6.37, 49.46), (6.7, 49.2), (8.2, 49.0), (7.6, 48.1), (7.6, 47.6), (6.9, 47.35), (6.1, 46.6), (6.0, 46.15), (6.8, 46.45), (6.8, 45.9), (6.6, 45.1), (7.0, 44.2), (7.5, 43.75), (6.6, 43.0), (5.0, 43.2), (3.2, 42.45), (1.7, 42.55), (0.7, 42.75), (-0.7, 42.85), (-1.8, 43.4), (-1.6, 44.5), (-1.5, 46.0), (-3.0, 47.2), (-5.0, 47.8) ],
        [ (8.5, 41.3), (8.5, 42.6), (9.4, 43.1), (9.6, 42.0), (9.3, 41.35) ],
        [ (-6.0, 35.8), (-2.2, 35.1), (-1.2, 32.5), (-4.0, 30.5), (-8.7, 28.7), (-13.0, 28.0), (-9.8, 31.5), (-9.8, 33.0), (-6.5, 34.2) ],
        [ (-2.2, 35.1), (0.0, 36.2), (3.0, 37.2), (8.6, 37.0), (8.2, 34.5), (9.5, 30.0), (12.0, 23.5), (6.0, 19.5), (4.0, 19.0), (-4.8, 25.0), (-8.7, 28.7), (-4.0, 30.5), (-1.2, 32.5) ],
        [ (8.6, 37.0), (10.0, 37.6), (11.3, 37.2), (11.6, 33.2), (10.0, 31.5), (9.5, 30.0), (8.2, 34.5) ],
        [ (35.6, 35.9), (36.6, 36.8), (38.0, 36.8), (42.4, 37.1), (41.2, 34.7), (38.8, 33.4), (36.8, 32.3), (35.6, 32.7), (35.0, 33.1) ],
    ]);
}
