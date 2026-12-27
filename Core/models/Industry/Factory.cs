using LiesAtWar.Models.Industries.FactoryTypes;

namespace LiesAtWar.Models.Industries;

public sealed class Factory : Industry
{
    public FactoryType Type { get; }
    public double Output { get; }
    public double EnergyConsumption { get; }

    public override IEnumerable<Factory> Factories => new[] { this };

    public Factory(string name, FactoryType type, double output = 1.0, double energyConsumption = 1.0)
        : base(name)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(output);
        ArgumentOutOfRangeException.ThrowIfNegative(energyConsumption);

        Type = type;
        Output = output;
        EnergyConsumption = energyConsumption;
    }

    protected override bool CanAttach(Industry child) => false;
}