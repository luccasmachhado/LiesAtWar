using Models.Map.Provinces;

namespace LiesAtWar;

class Program
{
    static void Main(string[] args)
    {
        Province province = new Province(
            0,
            0,
            1,
            "Mountain");
        Console.WriteLine(province.Biome);
        Console.WriteLine(province.Friction);
    }
}
