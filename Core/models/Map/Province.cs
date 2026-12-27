using LiesAtWar.Models.Map.Biomes;
using LiesAtWar.Models.Map.BiomeFrictions;
using LiesAtWar.Models.States.Cities;
using LiesAtWar.Models.States.Contries;
using LiesAtWar.Models.States.AdminStates;
using LiesAtWar.Models.States;

namespace LiesAtWar.Models.Map.Provinces;

public class Province
{
    public Guid Id { get; } = Guid.NewGuid();
    public int X { get; }
    public int Y { get; }
    public int RegionId { get; set; }
    public int CombatRange { get; set; }
    public Biome Biome { get; set; }
    public State? Owner { get; internal set; }

    public Province(int x, int y, Biome biome, int combatRange = 1)
    {
        X = x;
        Y = y;
        Biome = biome;
        CombatRange = combatRange;
    }

    public bool IsLand => Biome != Biome.Sea;

    public double Friction => BiomeFriction.GetFriction(Biome);
}