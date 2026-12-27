using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.Portugal;

// Portugal em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class PortugalData
{
    private static PartyData[] Parties() =>
    [
        new("UN", "União Nacional",
            [new("Salazaristas", "António de Oliveira Salazar", 70)]),
        new("REP", "Oposição Republicana",
            [new("Exilados", "Bernardino Machado", 30)]),
    ];

    public static CountryData Create() => new("PRT", "Portugal", "UN",
    Regions:
    [
        new("PRT", "Portugal", 7_600_000,
            Cities:
            [
                new("LIS", "Lisboa", -9.14, 38.72, 700_000, 3, 1, 1),
                new("POR", "Porto", -8.61, 41.15, 260_000, 2, 0, 0),
                new("COI", "Coimbra", -8.42, 40.21, 35_000, 1, 0, 0),
            ],
            Parties: Parties()),
        new("ILH", "Madeira e Açores", 500_000,
            Cities:
            [
                new("FUN", "Funchal", -16.92, 32.65, 70_000, 0, 0, 0),
            ],
            Parties: Parties(),
            IsCore: false),
    ],
    Borders:
    [
        [ (-9.3, 36.8), (-7.4, 37.0), (-7.5, 37.6), (-7.0, 38.2), (-7.3, 39.0), (-7.0, 39.7), (-6.8, 40.3), (-6.8, 41.0), (-6.2, 41.6), (-6.6, 41.95), (-8.2, 42.1), (-9.0, 41.9), (-9.8, 39.0) ],
    ],
    Islands:
    [
        [ (-17.5, 32.3), (-16.0, 32.3), (-16.0, 33.3), (-17.5, 33.3) ],
        [ (-32.0, 36.5), (-24.5, 36.5), (-24.5, 40.0), (-32.0, 40.0) ],
    ]);
}
