using LiesAtWar.Models.Map.Provinces;
using LiesAtWar.Models.States;
using LiesAtWar.Models.Industries;

namespace LiesAtWar.Models.States.Cities;

public sealed class City : State
{
    private readonly List<Industry> _industries = new();

    public IReadOnlyList<Industry> Industries => _industries;

    public override IEnumerable<Factory> AllFactories => _industries.SelectMany(i => i.Factories);

    public City(string code, string name, string ownerTag, IEnumerable<Province> provinces,
        long basePopulation = 0, double baseInfrastructure = 1.0, double baseSupplyOutput = 0.0)
        : base(code, name, ownerTag, provinces, null,
               basePopulation, baseInfrastructure, baseSupplyOutput) { }

    public void AddIndustry(Industry industry)
    {
        ArgumentNullException.ThrowIfNull(industry);
        if (industry.City == this) return;
        if (industry.City is not null || industry.Parent is not null)
            throw new InvalidOperationException($"{industry.Name} já pertence a uma cidade ou grupo.");

        _industries.Add(industry);
        industry.City = this;
    }

    public bool RemoveIndustry(Industry industry)
    {
        if (!_industries.Remove(industry)) return false;

        industry.City = null;
        return true;
    }

    protected override bool CanAttach(State child) => false;
}