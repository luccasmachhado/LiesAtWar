using LiesAtWar.Models.Map.MapGenerators;
using LiesAtWar.Models.Map.Provinces;
using LiesAtWar.Models.Map.WorldMaps;
using LiesAtWar.Models.States;
using LiesAtWar.Models.States.AdminStates;
using LiesAtWar.Models.States.Cities;

namespace LiesAtWar.Scenarios.PreWar.Common;

// Monta o território inicial. Depois disso, quem manda é o dono de cada província.
public static class TerritoryPainter
{
    // Cada província livre dentro do contorno vai para a região da cidade mais próxima.
    public static void Fill(WorldMap map, (double Lon, double Lat)[] border,
        IEnumerable<AdminState> states)
    {
        var seats = (from state in states
                     from city in state.Children.OfType<City>()
                     from p in city.Provinces
                     select (State: state, p.X, p.Y)).ToList();
        if (seats.Count == 0) return;

        var points = border.Select(c => MapGenerator.Project(c.Lon, c.Lat)).ToArray();

        for (int x = (int)points.Min(p => p.X); x <= (int)points.Max(p => p.X); x++)
            for (int y = (int)points.Min(p => p.Y); y <= (int)points.Max(p => p.Y); y++)
            {
                var province = map.Get(x, y);
                if (province is null || !province.IsLand || province.Owner is not null) continue;
                if (!Inside(points, x + 0.5, y + 0.5)) continue;

                var seat = seats.MinBy(s => (s.X - x) * (s.X - x) + (s.Y - y) * (s.Y - y));
                seat.State.AddProvince(province);
            }
    }

    // Preenche as frestas entre países, deixadas pelos contornos desenhados à mão.
    public static void CloseGaps(WorldMap map, int reach = 8)
    {
        var fixes = new List<(Province Province, AdminState State)>();
        (int X, int Y)[] directions =
            [(1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (1, -1), (-1, 1), (-1, -1)];

        foreach (var province in map.Provinces)
        {
            if (!province.IsLand || province.Owner is not null) continue;

            var countries = new HashSet<State>();
            AdminState? nearest = null;
            int best = int.MaxValue;

            foreach (var (dx, dy) in directions)
                for (int step = 1; step <= reach; step++)
                {
                    var other = map.Get(province.X + dx * step, province.Y + dy * step);
                    if (other is null || !other.IsLand) break;
                    if (other.Owner is null) continue;

                    State node = other.Owner;
                    AdminState? admin = node as AdminState;
                    while (node.Parent is not null)
                    {
                        node = node.Parent;
                        admin ??= node as AdminState;
                    }
                    countries.Add(node);

                    int distance = (dx * dx + dy * dy) * step * step;
                    if (admin is not null && distance < best) (best, nearest) = (distance, admin);
                    break;
                }

            if (countries.Count >= 2 && nearest is not null)
                fixes.Add((province, nearest));
        }

        // Aplica só no fim, para uma correção não influenciar a outra.
        foreach (var (province, state) in fixes)
            state.AddProvince(province);
    }

    // Toda terra que sobrou (frestas e ilhotas) vai para o dono mais próximo.
    // A busca parte de todas as províncias com dono ao mesmo tempo e atravessa o mar.
    public static void ClaimLeftovers(WorldMap map)
    {
        var nearest = new AdminState?[map.Width, map.Height];
        var queue = new Queue<Province>();

        foreach (var province in map.Provinces)
        {
            State? node = province.Owner;
            while (node is not null and not AdminState) node = node.Parent;
            if (node is not AdminState admin) continue;

            nearest[province.X, province.Y] = admin;
            queue.Enqueue(province);
        }

        while (queue.TryDequeue(out var current))
        {
            var admin = nearest[current.X, current.Y]!;
            if (current.IsLand && current.Owner is null) admin.AddProvince(current);

            foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            {
                var next = map.Get(current.X + dx, current.Y + dy);
                if (next is null || nearest[next.X, next.Y] is not null) continue;

                nearest[next.X, next.Y] = admin;
                queue.Enqueue(next);
            }
        }
    }

    private static bool Inside((double X, double Y)[] border, double x, double y)
    {
        bool inside = false;

        for (int i = 0, j = border.Length - 1; i < border.Length; j = i++)
        {
            var a = border[i];
            var b = border[j];
            if ((a.Y > y) != (b.Y > y) && x < (b.X - a.X) * (y - a.Y) / (b.Y - a.Y) + a.X)
                inside = !inside;
        }

        return inside;
    }
}
