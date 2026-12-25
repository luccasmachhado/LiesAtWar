using LiesAtWar.Models.Map.Provinces;
using LiesAtWar.Models.States;
using LiesAtWar.Models.States.Cities;
using LiesAtWar.Models.States.AdminStates;

namespace LiesAtWar.Models.States.Contries;

public sealed class Country : State
{
    public Country(string code, string name, string ownerTag,
        IEnumerable<Province>? provinces = null, IEnumerable<State>? subStates = null)
        : base(code, name, ownerTag, provinces, subStates) { }

    protected override bool CanAttach(State child) => child is AdminState or City;
}