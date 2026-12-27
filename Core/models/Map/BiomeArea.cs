using LiesAtWar.Models.Map.Biomes;

namespace LiesAtWar.Models.Map.BiomeAreas;

// Áreas aproximadas, desenhadas à mão: raio em km e pontos (lon, lat).
// Um ponto só vira um círculo; vários pontos viram uma faixa.
public static class BiomeArea
{
    public static readonly (double RadiusKm, (double Lon, double Lat)[] Points)[] Forests =
    {
        (260, new[] { (30.0, 61.0), (40.0, 61.0), (50.0, 60.0), (58.0, 60.0) }), // Taiga russa
        (170, new[] { (25.0, 62.0), (29.0, 64.0), (33.0, 63.0) }), // Carélia e Finlândia
        (130, new[] { (14.0, 59.0), (16.0, 62.0), (19.0, 64.0) }), // Suécia central
        (90, new[] { (24.0, 53.5), (29.0, 54.5), (33.0, 56.0) }), // Bielorrússia
        (100, new[] { (32.0, 56.0), (40.0, 57.0), (47.0, 57.0) }), // Rússia central
        (30, new[] { (8.1, 47.8), (8.4, 48.7) }), // Floresta Negra
        (40, new[] { (12.6, 49.4), (14.0, 48.8) }), // Boêmia
        (45, new[] { (4.8, 49.9), (6.3, 50.3) }), // Ardenas
        (45, new[] { (8.5, 51.0), (11.0, 50.6) }), // Alemanha central
        (45, new[] { (-0.9, 44.0), (-0.6, 44.7) }), // Landes
        (50, new[] { (22.0, 50.5), (23.5, 53.0) }), // Polônia oriental
    };

    public static readonly (double RadiusKm, (double Lon, double Lat)[] Points)[] Hills =
    {
        (110, new[] { (2.5, 45.0), (3.5, 45.0) }), // Maciço Central
        (90, new[] { (-6.0, 40.5), (-3.0, 41.0), (-1.0, 40.0) }), // Meseta Ibérica
        (70, new[] { (-5.0, 56.5), (-4.0, 57.5) }), // Escócia
        (40, new[] { (-3.7, 52.0), (-3.6, 53.0), (-2.2, 54.5) }), // Gales e Peninos
        (70, new[] { (45.0, 49.0), (47.0, 54.0) }), // Planalto do Volga
        (220, new[] { (31.0, 39.0), (39.0, 39.0) }), // Anatólia
        (180, new[] { (48.0, 35.0), (55.0, 32.0) }), // Irã
    };

    public static readonly (double RadiusKm, (double Lon, double Lat)[] Points)[] Deserts =
    {
        (520, new[] { (-10.0, 27.0), (0.0, 29.0), (10.0, 28.0), (20.0, 27.0), (29.0, 26.0) }), // Saara
        (300, new[] { (-13.0, 24.0), (-5.0, 25.0) }), // Saara ocidental
        (420, new[] { (38.0, 28.0), (44.0, 25.0), (50.0, 23.0) }), // Arábia
        (180, new[] { (38.0, 33.5), (41.0, 33.0) }), // Deserto da Síria
        (280, new[] { (56.0, 40.0), (62.0, 42.0), (66.0, 43.0) }), // Karakum e Kyzylkum
        (130, new[] { (47.0, 47.5), (53.0, 47.5), (58.0, 46.5) }), // Baixada do Cáspio
    };

    public static readonly (double RadiusKm, (double Lon, double Lat)[] Points)[] Swamps =
    {
        (70, new[] { (25.0, 52.0), (28.0, 52.0), (30.0, 51.8) }), // Pântanos de Pripet
        (35, new[] { (29.2, 45.2), (29.5, 45.2) }), // Delta do Danúbio
        (45, new[] { (47.8, 46.0), (48.8, 45.8) }), // Delta do Volga
        (55, new[] { (46.0, 31.5), (47.5, 30.8) }), // Mesopotâmia
        (45, new[] { (31.0, 58.0), (32.5, 57.5) }), // Novgorod
    };

    public static readonly (double RadiusKm, (double Lon, double Lat)[] Points)[] Mountains =
    {
        (70, new[] { (6.5, 44.5), (7.5, 46.0), (10.5, 46.6), (14.5, 47.2) }), // Alpes
        (35, new[] { (-1.5, 43.0), (2.5, 42.5) }), // Pirineus
        (50, new[] { (18.5, 49.3), (24.0, 48.5), (26.5, 46.0), (22.5, 45.3) }), // Cárpatos
        (60, new[] { (38.0, 44.3), (43.0, 43.0), (48.5, 41.0) }), // Cáucaso
        (80, new[] { (7.0, 60.5), (13.0, 63.0), (18.0, 68.0) }), // Escandinávia
        (35, new[] { (9.0, 44.5), (13.5, 42.3), (16.0, 39.5) }), // Apeninos
        (60, new[] { (16.0, 44.5), (20.0, 42.5), (21.5, 39.5) }), // Bálcãs
        (30, new[] { (23.0, 43.0), (27.0, 42.8) }), // Balcãs orientais
        (70, new[] { (-8.0, 31.0), (-3.0, 33.0), (3.0, 35.5), (8.0, 35.8) }), // Atlas
        (50, new[] { (30.0, 37.0), (35.0, 37.3), (40.0, 38.3) }), // Tauro
        (40, new[] { (32.0, 41.2), (38.0, 40.7), (42.0, 40.5) }), // Pôntica
        (90, new[] { (45.0, 37.0), (48.0, 33.5), (53.0, 29.0) }), // Zagros
        (60, new[] { (59.0, 52.0), (59.0, 58.0), (60.0, 65.0) }), // Urais
        (30, new[] { (-6.0, 40.3), (-3.5, 41.0) }), // Sistemas ibéricos
    };

    public static readonly (double RadiusKm, (double Lon, double Lat)[] Points)[] Cities =
    {
        (25, new[] { (-0.1, 51.5) }), // Londres
        (20, new[] { (2.35, 48.85) }), // Paris
        (20, new[] { (13.4, 52.5) }), // Berlim
        (20, new[] { (37.6, 55.75) }), // Moscou
        (15, new[] { (30.3, 59.95) }), // Leningrado
        (30, new[] { (7.2, 51.45) }), // Ruhr
        (12, new[] { (10.0, 53.55) }), // Hamburgo
        (10, new[] { (11.6, 48.14) }), // Munique
        (12, new[] { (16.37, 48.2) }), // Viena
        (10, new[] { (14.4, 50.08) }), // Praga
        (12, new[] { (21.0, 52.23) }), // Varsóvia
        (12, new[] { (19.04, 47.5) }), // Budapeste
        (12, new[] { (12.5, 41.9) }), // Roma
        (12, new[] { (9.19, 45.46) }), // Milão
        (10, new[] { (14.27, 40.85) }), // Nápoles
        (12, new[] { (-3.7, 40.42) }), // Madri
        (10, new[] { (2.17, 41.39) }), // Barcelona
        (10, new[] { (-9.14, 38.72) }), // Lisboa
        (10, new[] { (4.35, 50.85) }), // Bruxelas
        (10, new[] { (4.9, 52.37) }), // Amsterdã
        (10, new[] { (12.57, 55.68) }), // Copenhague
        (10, new[] { (18.07, 59.33) }), // Estocolmo
        (8, new[] { (10.75, 59.91) }), // Oslo
        (12, new[] { (30.52, 50.45) }), // Kiev
        (8, new[] { (27.56, 53.9) }), // Minsk
        (10, new[] { (44.5, 48.7) }), // Stalingrado
        (10, new[] { (36.23, 49.99) }), // Kharkov
        (10, new[] { (26.1, 44.43) }), // Bucareste
        (8, new[] { (20.46, 44.82) }), // Belgrado
        (8, new[] { (23.32, 42.7) }), // Sófia
        (10, new[] { (23.73, 37.98) }), // Atenas
        (12, new[] { (28.98, 41.01) }), // Istambul
        (18, new[] { (31.24, 30.04) }), // Cairo
        (8, new[] { (3.06, 36.75) }), // Argel
        (18, new[] { (-2.24, 53.48) }), // Manchester
        (15, new[] { (-1.9, 52.48) }), // Birmingham
    };
}