using LiesAtWar.Models.Policies.Leaders;
using LiesAtWar.Models.Policies.Parties;


namespace LiesAtWar.Models.Policies.Factions;

public sealed class Faction
{
    private double _support;

    public string Name { get; }
    public Leader Leader { get; set; }
    public Party? Party { get; internal set; }

    // Peso do apoio popular na região (ex.: 30 = 30 pontos).
    public double Support
    {
        get => _support;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            _support = value;
        }
    }

    public Faction(string name, Leader leader, double support = 0)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(leader);
        Name = name;
        Leader = leader;
        Support = support;
    }
}