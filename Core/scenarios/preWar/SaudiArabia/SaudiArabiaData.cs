using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.SaudiArabia;

// Arábia Saudita em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class SaudiArabiaData
{
    private static PartyData[] Parties() =>
    [
        new("SAUD", "Casa de Saud",
            [new("Corte", "Ibn Saud", 80)]),
    ];

    public static CountryData Create() => new("SAU", "Arábia Saudita", "SAUD",
    Regions:
    [
        new("SAU", "Arábia Saudita", 3_000_000,
            Cities:
            [
                new("RIY", "Riad", 46.72, 24.69, 50_000, 0, 0, 0),
                new("MED", "Medina", 39.6, 24.47, 20_000, 0, 0, 0),
            ],
            Parties: Parties()),
    ],
    Borders:
    [
        [ (34.9, 29.5), (36.0, 29.2), (37.0, 31.0), (39.0, 32.0), (44.7, 29.2), (46.5, 29.1), (48.4, 28.5), (50.2, 26.5), (51.0, 24.5), (55.0, 22.5), (55.0, 20.0), (52.0, 19.0), (45.0, 17.4), (43.0, 16.5), (42.0, 17.0), (39.0, 21.0), (36.5, 26.0) ],
    ]);
}
