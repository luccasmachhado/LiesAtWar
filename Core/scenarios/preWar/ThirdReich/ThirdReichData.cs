using LiesAtWar.Scenarios.PreWar.Common;

namespace LiesAtWar.Scenarios.PreWar.ThirdReich;

// Reich Alemão em 1º de setembro de 1939. Valores aproximados; fábricas e apoio são de jogo.
public static class ThirdReichData
{
    // O contorno do Reich está em ThirdReichTerritory.
    private static PartyData[] Nsdap(double support) =>
    [
        new("NSDAP", "Partido Nacional-Socialista",
            [
                new("Núcleo de Hitler", "Adolf Hitler", support * 0.70),
                new("SS", "Heinrich Himmler", support * 0.15),
                new("Plano Quadrienal", "Hermann Göring", support * 0.15),
            ]),
    ];

    // Oposição proibida desde 1933: atua na clandestinidade ou no exílio.
    private static PartyData[] ReichParties(double support) =>
    [
        .. Nsdap(support),
        new("SPD", "Social-Democratas (exílio)", [new("Sopade", "Otto Wels", (100 - support) * 0.6)]),
        new("KPD", "Comunistas (clandestinos)", [new("Direção no exílio", "Wilhelm Pieck", (100 - support) * 0.4)]),
    ];

    private static PartyData[] ProtectorateParties() =>
    [
        .. Nsdap(5),
        new("KSC", "Partido Comunista (clandestino)", [new("Direção no exílio", "Klement Gottwald", 30)]),
        new("RES", "Resistência nacional (clandestina)", [new("Círculo de Beneš", "Edvard Beneš", 65)]),
    ];

    public static CountryData Create() => new("GER", "Reich Alemão", "NSDAP",
    Regions:
    [
        new("BRA", "Brandemburgo e Berlim", 7_400_000,
            Cities:
            [
                new("BER", "Berlim", 13.4, 52.52, 4_339_000, 8, 5, 0, "Siemens e Rheinmetall"),
            ],
            Parties: ReichParties(60)),
        new("OPR", "Prússia Oriental e Memel", 2_600_000,
            Cities:
            [
                new("KON", "Königsberg", 20.51, 54.71, 372_000, 2, 0, 1),
                new("MEM", "Memel", 21.13, 55.71, 41_000, 1, 0, 0),
            ],
            Parties: ReichParties(65)),
        new("POM", "Pomerânia", 2_400_000,
            Cities:
            [
                new("STE", "Stettin", 14.55, 53.43, 383_000, 2, 0, 2),
            ],
            Parties: ReichParties(65)),
        new("SIL", "Silésia", 4_800_000,
            Cities:
            [
                new("BRE", "Breslau", 17.03, 51.11, 630_000, 3, 2, 0, "FAMO"),
            ],
            Parties: ReichParties(60)),
        new("SAX", "Saxônia-Anhalt", 4_100_000,
            Cities:
            [
                new("MAG", "Magdeburgo", 11.63, 52.13, 337_000, 2, 2, 0, "Krupp-Gruson"),
                new("HAL", "Halle e Leuna", 11.97, 51.48, 220_000, 3, 1, 0, "IG Farben Leuna"),
            ],
            Parties: ReichParties(60)),
        new("SHH", "Schleswig-Holstein e Hamburgo", 3_300_000,
            Cities:
            [
                new("HAM", "Hamburgo", 9.99, 53.55, 1_712_000, 5, 1, 4, "Indústria bélica de Hamburgo"),
                new("KIE", "Kiel", 10.14, 54.32, 273_000, 1, 0, 4),
            ],
            Parties: ReichParties(60)),
        new("HAN", "Hanôver, Bremen e Brunsvique", 5_000_000,
            Cities:
            [
                new("HNV", "Hanôver", 9.73, 52.37, 471_000, 3, 2, 0, "Hanomag"),
                new("BRM", "Bremen", 8.8, 53.08, 354_000, 2, 0, 3),
                new("WIL", "Wilhelmshaven", 8.11, 53.52, 114_000, 0, 0, 3),
                new("FAL", "Fallersleben (KdF-Wagen)", 10.79, 52.42, 3_000, 1, 1, 0, "Volkswagen"),
                new("SZG", "Salzgitter", 10.38, 52.15, 45_000, 1, 1, 0, "Reichswerke Hermann Göring"),
            ],
            Parties: ReichParties(62)),
        new("WES", "Vestfália", 5_200_000,
            Cities:
            [
                new("DOR", "Dortmund", 7.47, 51.51, 542_000, 3, 4, 0, "Aços de Dortmund"),
            ],
            Parties: ReichParties(52)),
        new("RHE", "Renânia", 8_000_000,
            Cities:
            [
                new("ESS", "Essen", 7.01, 51.46, 667_000, 2, 6, 0, "Krupp"),
                new("COL", "Colônia", 6.96, 50.94, 772_000, 4, 1, 0, "Ford-Werke"),
                new("DUS", "Düsseldorf", 6.78, 51.23, 541_000, 3, 3, 0, "Rheinmetall-Borsig"),
                new("DUI", "Duisburg", 6.76, 51.43, 435_000, 2, 3, 0, "Siderurgia de Duisburg"),
            ],
            Parties: ReichParties(50)),
        new("HES", "Hessen", 3_500_000,
            Cities:
            [
                new("FRA", "Frankfurt", 8.68, 50.11, 553_000, 4, 1, 0, "Adlerwerke"),
                new("KAS", "Kassel", 9.49, 51.31, 216_000, 1, 3, 0, "Henschel"),
            ],
            Parties: ReichParties(60)),
        new("THU", "Turíngia", 1_700_000,
            Cities:
            [
                new("ERF", "Erfurt", 11.03, 50.98, 166_000, 2, 1, 0, "Erma Werke"),
                new("JEN", "Jena", 11.59, 50.93, 70_000, 1, 1, 0, "Zeiss"),
            ],
            Parties: ReichParties(62)),
        new("SAC", "Saxônia", 5_200_000,
            Cities:
            [
                new("LEI", "Leipzig", 12.37, 51.34, 707_000, 4, 2, 0, "HASAG"),
                new("DRE", "Dresden", 13.74, 51.05, 630_000, 4, 1, 0, "Indústria bélica de Dresden"),
                new("CHE", "Chemnitz", 12.92, 50.83, 337_000, 3, 1, 0, "Auto Union"),
            ],
            Parties: ReichParties(55)),
        new("BAY", "Baviera", 8_200_000,
            Cities:
            [
                new("MUN", "Munique", 11.58, 48.14, 829_000, 5, 3, 0, "BMW"),
                new("NUR", "Nuremberg", 11.08, 49.45, 423_000, 2, 2, 0, "MAN"),
                new("AUG", "Augsburg", 10.9, 48.37, 186_000, 1, 2, 0, "Messerschmitt"),
            ],
            Parties: ReichParties(60)),
        new("WUB", "Württemberg e Baden", 5_400_000,
            Cities:
            [
                new("STU", "Stuttgart", 9.18, 48.78, 458_000, 3, 3, 0, "Daimler-Benz"),
                new("MAN", "Mannheim", 8.47, 49.49, 285_000, 2, 1, 0, "Lanz"),
            ],
            Parties: ReichParties(58)),
        new("WMK", "Sarre e Palatinado", 1_900_000,
            Cities:
            [
                new("SAA", "Saarbrücken", 6.99, 49.24, 133_000, 2, 1, 0, "Aços do Sarre"),
                new("LUD", "Ludwigshafen", 8.44, 49.48, 144_000, 2, 1, 0, "IG Farben BASF"),
            ],
            Parties: ReichParties(58)),
        new("MEC", "Mecklemburgo", 900_000,
            Cities:
            [
                new("ROS", "Rostock", 12.14, 54.09, 122_000, 1, 1, 1, "Heinkel"),
            ],
            Parties: ReichParties(63)),
        new("OST", "Áustria (Ostmark)", 6_650_000,
            Cities:
            [
                new("VIE", "Viena", 16.37, 48.21, 1_930_000, 7, 2, 0, "Indústria bélica de Viena"),
                new("LIN", "Linz", 14.29, 48.31, 128_000, 1, 2, 0, "Reichswerke Hermann Göring"),
                new("STY", "Steyr", 14.42, 48.04, 37_000, 0, 2, 0, "Steyr-Werke"),
            ],
            Parties: ReichParties(50)),
        new("SUD", "Sudetos", 2_900_000,
            Cities:
            [
                new("REI", "Reichenberg", 15.06, 50.77, 70_000, 2, 1, 0, "Indústria bélica dos Sudetos"),
            ],
            Parties: ReichParties(65)),
        new("DAN", "Danzig", 400_000,
            Cities:
            [
                new("DZG", "Danzig", 18.65, 54.35, 250_000, 1, 0, 2),
            ],
            Parties: ReichParties(60)),
        new("PBM", "Protetorado da Boêmia e Morávia", 7_300_000,
            Cities:
            [
                new("PRA", "Praga", 14.42, 50.09, 930_000, 5, 3, 0, "ČKD"),
                new("PIL", "Pilsen", 13.38, 49.74, 115_000, 1, 4, 0, "Škoda"),
                new("BRN", "Brno", 16.61, 49.2, 280_000, 2, 2, 0, "Zbrojovka Brno"),
            ],
            Parties: ProtectorateParties(),
            IsCore: false),
    ],
    Borders:
    [

    ]);
}
