using LiesAtWar.Models.Map.Biomes;

namespace LiesAtWar.Models.Map.BiomeFrictions;

public static class BiomeFriction
{
    public static double GetFriction(Biome biome) => biome switch
    {
        Biome.Sea => double.PositiveInfinity,
        Biome.Flat => 0.0,
        Biome.Hill => 0.2,
        Biome.Forest => 0.3,
        Biome.Urban => 0.4,
        Biome.Mountain => 0.5,
        Biome.Desert => 0.6,
        Biome.Swamp => 0.7,
        Biome.Jungle => 0.8,
        _ => throw new ArgumentOutOfRangeException(nameof(biome), biome, "Bioma desconhecido")
    };
}
