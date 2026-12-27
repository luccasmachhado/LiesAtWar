using LiesAtWar.Models.States.Cities;
using LiesAtWar.Models.States.HierarchyNodes;

namespace LiesAtWar.Models.Industries;

public abstract class Industry : HierarchyNode<Industry>
{
    public string Name { get; }

    // Preenchida só em quem foi adicionado direto à cidade.
    public City? City { get; internal set; }

    // Cidade onde está, direta ou pelo grupo. Dela vem o dono.
    public City? Location => City ?? Parent?.Location;
    public string? OwnerTag => Location?.OwnerTag;

    public abstract IEnumerable<Factory> Factories { get; }

    public double TotalOutput => Factories.Sum(f => f.Output);
    public double TotalEnergyConsumption => Factories.Sum(f => f.EnergyConsumption);

    protected Industry(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }

    // Quem já está direto numa cidade não pode entrar num grupo (contaria duas vezes).
    protected override bool CanAttach(Industry child) => child.City is null;
}