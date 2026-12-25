using LiesAtWar.Models.Map.Provinces;
using LiesAtWar.Models.States;
using LiesAtWar.Models.States.Cities;

namespace LiesAtWar.Models.States.AdminStates;

public sealed class AdminState : State
{
    public AdminState(string code, string name, string ownerTag,
        IEnumerable<Province>? provinces = null, IEnumerable<City>? cities = null,
        long basePopulation = 0, double baseInfrastructure = 1.0, double baseSupplyOutput = 0.0)
        : base(code, name, ownerTag, provinces, cities,
               basePopulation, baseInfrastructure, baseSupplyOutput) { }

    protected override bool CanAttach(State child) => child is City;
}