using LiesAtWar.Models.Map.Provinces;

namespace LiesAtWar.Models.Map.Regions;

public class Region
{
    private readonly List<Province> _provinces = new();

    public int Id { get; }
    public IReadOnlyList<Province> Provinces => _provinces;

    public Region(int id) => Id = id;

    internal void Add(Province province) => _provinces.Add(province);
}
