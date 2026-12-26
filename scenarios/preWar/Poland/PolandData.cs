using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Poland;

// Polônia em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class PolandData
{
    private static PartyData[] Parties() =>
    [
        new("OZN", "Campo da Unidade Nacional",
            [new("Militares", "Edward Rydz-Śmigły", 25), new("Grupo do Castelo", "Ignacy Mościcki", 15)]),
        new("SN", "Partido Nacional",
            [new("Direção", "Kazimierz Kowalski", 25)]),
        new("PPS", "Socialistas",
            [new("Direção", "Tomasz Arciszewski", 25)]),
    ];

    public static CountryData Create() => new("POL", "Polônia", "OZN",
    Regions:
    [
        new("WPL", "Polônia Ocidental e Central", 21_000_000,
            Cities:
            [
                new("WAW", "Varsóvia", 21.01, 52.23, 1_290_000, 6, 3, 0),
                new("LOD", "Łódź", 19.46, 51.76, 670_000, 3, 0, 0),
                new("POZ", "Poznań", 16.93, 52.41, 270_000, 2, 1, 0),
                new("KRA", "Cracóvia", 19.94, 50.06, 260_000, 2, 0, 0),
                new("KAT", "Katowice", 19.02, 50.26, 135_000, 3, 2, 0),
                new("GDY", "Gdynia", 18.53, 54.52, 120_000, 1, 0, 2),
            ],
            Parties: Parties()),
        new("EPL", "Fronteiras Orientais", 14_000_000,
            Cities:
            [
                new("LWO", "Lwów", 24.03, 49.84, 320_000, 2, 1, 0),
                new("WIL", "Wilno", 25.28, 54.69, 210_000, 2, 0, 0),
                new("BRZ", "Brześć", 23.69, 52.1, 50_000, 1, 0, 0),
                new("LUC", "Łuck", 25.34, 50.75, 40_000, 1, 0, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (17.9, 54.85), (18.5, 54.8), (18.6, 54.45), (18.6, 54.1), (19.0, 54.0), (19.0, 53.7), (19.5, 53.3), (20.5, 53.1), (22.2, 53.5), (22.8, 54.4), (23.5, 53.95), (24.3, 54.0), (25.0, 55.0), (26.2, 55.3), (26.6, 55.67), (28.2, 55.8), (27.8, 54.5), (26.8, 53.5), (27.6, 52.5), (27.2, 51.6), (26.6, 50.5), (26.2, 49.6), (26.6, 48.3), (25.9, 48.7), (25.2, 47.9), (24.55, 48.0), (23.5, 48.65), (22.55, 49.1), (20.9, 49.3), (19.8, 49.2), (18.8, 49.5), (18.6, 49.9), (19.0, 50.5), (18.4, 50.9), (17.9, 51.3), (17.0, 51.6), (16.1, 51.9), (15.9, 52.3), (16.2, 52.9), (17.0, 53.6), (17.4, 54.3) ],
    ]);
}
