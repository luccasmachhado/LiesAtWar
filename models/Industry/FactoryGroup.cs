namespace LiesAtWar.Models.Industries;

public sealed class FactoryGroup : Industry
{
    public override IEnumerable<Factory> Factories => Children.SelectMany(c => c.Factories);

    public FactoryGroup(string name) : base(name) { }

    protected override bool CanAttach(Industry child) => child is Factory && base.CanAttach(child);
}