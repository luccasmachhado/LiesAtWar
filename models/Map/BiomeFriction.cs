namespace Models.Map.Provinces.BiomeFrictions;

public static class BiomeFriction
{
    public static double GetFriction(string biome)
    {
        return biome switch
        {
            "Flat" => 0.0,
            "Hill" => 0.2,
            "Forest" => 0.3,
            "Urban" => 0.4,
            "Mountain" => 0.5,
            "Desert" => 0.6,
            "Swamp" => 0.7,
            "Jungle" => 0.8,

            _ => throw new ArgumentException(
                $"Bioma desconhecido: {biome}"
            )
        };
    }
}