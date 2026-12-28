namespace ManagedCode.Vizerunok;

internal static class HookedArms
{
    internal static bool Match(List<string> cells, int size)
    {
        // A stroke may change colour, or the background may itself be inked.
        // Check the silhouette and the ink of the central crossing.
        var centre = cells[size / 2 * size + size / 2];
        return centre != "@0" && (MatchInk(null) || MatchInk(centre));

        bool MatchInk(string? ink)
        {
            bool Filled(int x, int y)
            {
                if (x < 0 || y < 0 || x >= size || y >= size) return false;
                var cell = cells[y * size + x];
                return ink is null ? cell != "@0" : cell == ink;
            }

            if (!HasQuarterTurnWithoutMirror(size, Filled)) return false;

            // Rotation makes one arm sufficient. Test the north and north-east
            // directions, including both centre columns of an even grid.
            var mid = size / 2;
            var near = (size - 1) / 2;
            return HasHook(mid, near, 0, Filled) || HasHook(mid, near, 1, Filled) ||
                (mid != near && HasHook(near, near, 0, Filled));
        }
    }

    private static bool HasQuarterTurnWithoutMirror(int size, Func<int, int, bool> filled)
    {
        var last = size - 1;
        var vertical = true;
        var diagonal = true;
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var on = filled(x, y);
                if (on != filled(last - y, x)) return false;
                vertical &= on == filled(last - x, y);
                diagonal &= on == filled(y, x);
            }
        }
        // The other two mirrors follow by rotation.
        return !vertical && !diagonal;
    }

    private static bool HasHook(int x, int centre, int dx, Func<int, int, bool> filled)
    {
        var y = centre;
        while (filled(x + dx, y - 1))
        {
            x += dx;
            y--;
        }
        // At the tip, one side must turn at a right angle with open ground
        // inside the bend. A straight spoke or a symmetric cap has no hook.
        return Overhang(1) != Overhang(-1);

        bool Overhang(int direction)
        {
            for (var step = direction; filled(x + step, y + step * dx); step += direction)
            {
                for (var depth = 1; y + depth < centre; depth++)
                    if (!filled(x + step - depth * dx, y + step * dx + depth)) return true;
            }
            return false;
        }
    }
}
