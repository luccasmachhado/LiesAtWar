using Models.Map.Provinces.BiomeFrictions;

namespace Models.Map.Provinces;

public class Province
{
    public Guid Id {get;} = Guid.NewGuid();
    public int X {get; set;}
    public int Y {get; set;}
    public int CombatRange {get; set;}
    public string Biome {get; set;}
    
    public Province(int x, int y, int combatRange, string biome){
        X = x;
        Y = y;
        CombatRange = combatRange;
        Biome = biome;
    }

    public double Friction => BiomeFriction.GetFriction(Biome);
}
