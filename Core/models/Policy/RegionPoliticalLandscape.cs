using LiesAtWar.Models.States.AdminStates;
using LiesAtWar.Models.Policies.Parties;

namespace LiesAtWar.Models.Policies.RegionPoliticalLandscapes;

public sealed class RegionPoliticalLandscape
{
    private readonly List<Party> _parties = new();

    public AdminState Region { get; }
    public IReadOnlyList<Party> Parties => _parties;

    // Partido com mais apoio na região.
    public Party? DominantParty => _parties.MaxBy(p => p.Support);

    internal RegionPoliticalLandscape(AdminState region) => Region = region;

    public void AddParty(Party party)
    {
        ArgumentNullException.ThrowIfNull(party);
        if (party.Landscape is not null || _parties.Any(p => p.Code == party.Code))
            throw new InvalidOperationException($"{party.Code} já está em uma região.");

        _parties.Add(party);
        party.Landscape = this;
    }

    public bool RemoveParty(Party party)
    {
        if (!_parties.Remove(party)) return false;

        party.Landscape = null;
        return true;
    }

    // Fatia do apoio na região, de 0 a 1.
    public double SupportOf(string partyCode)
    {
        double total = _parties.Sum(p => p.Support);
        if (total == 0) return 0;

        return _parties.Where(p => p.Code == partyCode).Sum(p => p.Support) / total;
    }
}