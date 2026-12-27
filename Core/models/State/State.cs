using LiesAtWar.Models.States.HierarchyNodes;
using LiesAtWar.Models.Map.Provinces;
using LiesAtWar.Models.Industries;
using LiesAtWar.Models.Industries.FactoryTypes;

namespace LiesAtWar.Models.States;

public abstract class State : HierarchyNode<State>
{
    private readonly HashSet<Province> _provinces = new();
    private long _drafted;

    public string Code { get; }
    public string Name { get; }
    public string OwnerTag { get; private set; }

    public long BasePopulation { get; }
    public double BaseInfrastructure { get; } // 0 a 10
    public double BaseSupplyOutput { get; }
    public double Compliance { get; private set; } = 1.0;
    public double RecruitmentFactor { get; } = 0.02;
    public bool IsCore { get; private set; } = true;

    // Só as províncias diretas; AllProvinces inclui as dos subestados.
    public IReadOnlyCollection<Province> Provinces => _provinces;
    public IEnumerable<Province> AllProvinces =>
        _provinces.Concat(Children.SelectMany(c => c.AllProvinces));

    protected State(
        string code,
        string name,
        string ownerTag,
        IEnumerable<Province>? provinces = null,
        IEnumerable<State>? subStates = null,
        long basePopulation = 0,
        double baseInfrastructure = 1.0,
        double baseSupplyOutput = 0.0)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(ownerTag);

        Code = code;
        Name = name;
        OwnerTag = ownerTag;
        BasePopulation = Math.Max(0, basePopulation);
        BaseInfrastructure = Math.Clamp(baseInfrastructure, 0.0, 10.0);
        BaseSupplyOutput = Math.Max(0.0, baseSupplyOutput);

        var own = (provinces ?? []).Distinct().ToList();
        var subs = (subStates ?? []).Distinct().ToList();

        if (own.Count == 0 && subs.Count == 0)
            throw new ArgumentException("O estado precisa de pelo menos uma província.");
        if (subs.Any(s => s.Parent is not null || !CanAttach(s)))
            throw new ArgumentException("Subestado inválido ou já pertence a outro estado.");

        // Valida tudo antes de alterar qualquer província.
        foreach (var province in own) Validate(province);
        foreach (var province in own) Claim(province);
        foreach (var sub in subs) Attach(sub);
    }

    // --- Províncias ---

    public void AddProvince(Province province)
    {
        if (_provinces.Contains(province)) return;
        Validate(province);
        Claim(province);
    }

    public bool RemoveProvince(Province province)
    {
        if (!_provinces.Contains(province) || !AllProvinces.Skip(1).Any()) return false;

        _provinces.Remove(province);
        province.Owner = null;
        return true;
    }

    // Tira a província do dono atual e passa para este estado.
    // Devolve false se for mar ou se o dono atual ficasse sem nenhuma província.
    public bool TakeProvince(Province province)
    {
        ArgumentNullException.ThrowIfNull(province);
        if (province.Owner == this) return true;
        if (!province.IsLand) return false;
        if (province.Owner is { } previous && !previous.RemoveProvince(province)) return false;

        Claim(province);
        return true;
    }

    private static void Validate(Province province)
    {
        if (!province.IsLand)
            throw new ArgumentException("Um estado não pode ter província de mar.");
        if (province.Owner is not null)
            throw new ArgumentException($"A província já pertence a {province.Owner.Name}.");
    }

    private void Claim(Province province)
    {
        _provinces.Add(province);
        province.Owner = this;
    }

    // Um subestado só sai se o pai continuar com alguma província.
    protected override bool CanDetach(State child) => _provinces.Count > 0 || Children.Count > 1;

    // --- Posse ---

    public void TransferOwnership(string newOwnerTag, bool isCore = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newOwnerTag);

        OwnerTag = newOwnerTag;
        IsCore = isCore;
        Compliance = isCore ? 1.0 : Math.Min(Compliance, 0.25);

        foreach (var child in Children)
            child.TransferOwnership(newOwnerTag, isCore);
    }

    // --- Totais (calculados na hora, nunca ficam desatualizados) ---

    public long TotalPopulation => BasePopulation + Children.Sum(c => c.TotalPopulation);
    public long TotalDraftedManpower => _drafted + Children.Sum(c => c.TotalDraftedManpower);
    public long AvailableManpower => LocalAvailable + Children.Sum(c => c.AvailableManpower);
    public double TotalSupplyOutput =>
        BaseSupplyOutput * (0.5 + 0.5 * BaseInfrastructure / 10.0)
        + Children.Sum(c => c.TotalSupplyOutput);

    // Média ponderada pelo número de províncias.
    public double AverageInfrastructure =>
        (BaseInfrastructure * _provinces.Count
            + Children.Sum(c => c.AverageInfrastructure * c.AllProvinces.Count()))
        / AllProvinces.Count();

    // --- Indústria (só cidades têm fábricas; os demais níveis somam as dos filhos) ---

    public virtual IEnumerable<Factory> AllFactories => Children.SelectMany(c => c.AllFactories);

    public int CivilFactories => AllFactories.Count(f => f.Type == FactoryType.Civil);
    public int MilitaryFactories => AllFactories.Count(f => f.Type == FactoryType.Military);
    public int Dockyards => AllFactories.Count(f => f.Type == FactoryType.Dockyard);
    public double IndustrialOutput => AllFactories.Sum(f => f.Output);
    public double EnergyConsumption => AllFactories.Sum(f => f.EnergyConsumption);

    // --- Recrutamento ---

    private long LocalAvailable
    {
        get
        {
            double core = IsCore ? 1.0 : Math.Clamp(Compliance, 0.05, 0.8);
            long pool = (long)(BasePopulation * RecruitmentFactor * core);
            return Math.Max(0, pool - _drafted);
        }
    }

    public bool TryDraftManpower(long amount)
    {
        if (amount <= 0 || amount > AvailableManpower) return false;
        Draft(amount);
        return true;
    }

    private long Draft(long amount)
    {
        long taken = Math.Min(LocalAvailable, amount);
        _drafted += taken;

        foreach (var child in Children)
            taken += child.Draft(amount - taken);

        return taken;
    }

    public void ReleaseManpower(long amount) => Release(Math.Max(0, amount));

    private long Release(long amount)
    {
        long released = Math.Min(_drafted, amount);
        _drafted -= released;

        foreach (var child in Children)
            released += child.Release(amount - released);

        return released;
    }

    public override string ToString() =>
        $"{Name} [{OwnerTag}] | Pop: {TotalPopulation:N0} | MP: {AvailableManpower:N0} | Ind: {CivilFactories}C/{MilitaryFactories}M/{Dockyards}D";
}