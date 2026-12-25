using LiesAtWar.Models.Policies.RegionPoliticalLandscapes;
using LiesAtWar.Models.Policies.Factions;
using LiesAtWar.Models.Policies.Leaders;

namespace LiesAtWar.Models.Policies.Parties;

public sealed class Party
{
    private readonly List<Faction> _factions = new();

    // Identifica o mesmo partido em regiões diferentes (ex.: "KPD").
    public string Code { get; }
    public string Name { get; }
    public RegionPoliticalLandscape? Landscape { get; internal set; }
    public IReadOnlyList<Faction> Factions => _factions;
    public Faction LeadingFaction { get; private set; }

    // O líder do partido é sempre o líder da facção dominante.
    public Leader Leader => LeadingFaction.Leader;
    public double Support => _factions.Sum(f => f.Support);

    public Party(string code, string name, Faction leadingFaction)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Code = code;
        Name = name;
        AddFaction(leadingFaction);
        LeadingFaction = leadingFaction;
    }

    public void AddFaction(Faction faction)
    {
        ArgumentNullException.ThrowIfNull(faction);
        if (faction.Party is not null)
            throw new InvalidOperationException($"{faction.Name} já pertence a um partido.");

        _factions.Add(faction);
        faction.Party = this;
    }

    // A facção dominante não pode sair sem que outra assuma antes.
    public bool RemoveFaction(Faction faction)
    {
        if (faction == LeadingFaction || !_factions.Remove(faction)) return false;

        faction.Party = null;
        return true;
    }

    public void SetLeadingFaction(Faction faction)
    {
        if (!_factions.Contains(faction))
            throw new InvalidOperationException("A facção não pertence a este partido.");

        LeadingFaction = faction;
    }
}