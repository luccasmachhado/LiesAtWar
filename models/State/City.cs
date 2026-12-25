using LiesAtWar.Models.Map.Provinces;
using LiesAtWar.Models.States;

namespace LiesAtWar.Models.States.Cities;

public sealed class City : State
{
    public City(string code, string name, string ownerTag, IEnumerable<Province> provinces,
        long basePopulation = 0, double baseInfrastructure = 1.0, double baseSupplyOutput = 0.0)
        : base(code, name, ownerTag, provinces, null,
               basePopulation, baseInfrastructure, baseSupplyOutput) { }

    protected override bool CanAttach(State child) => false;
}