using LiesAtWar.Models.States.AdminStates;
using LiesAtWar.Models.States.Contries;
using LiesAtWar.Models.Policies.RegionPoliticalLandscapes;

namespace LiesAtWar.Models.Policies;

// Política do país; as regiões são os AdminStates dele.
public sealed class Policy
{
    public Country Country { get; }
    public string? RulingPartyCode { get; set; }

    // Lidas da árvore de estados: quando um AdminState muda de país, a política vai junto.
    public IEnumerable<RegionPoliticalLandscape> Regions =>
        Country.Children.OfType<AdminState>().Select(a => a.Politics);

    internal Policy(Country country) => Country = country;

    // Apoio nacional de 0 a 1, ponderado pela população de cada região.
    public double SupportOf(string partyCode)
    {
        double population = Regions.Sum(r => (double)r.Region.TotalPopulation);
        if (population == 0) return 0;

        return Regions.Sum(r => r.SupportOf(partyCode) * r.Region.TotalPopulation) / population;
    }
}