using ManagedCode.Vizerunok;

namespace Prerender;

// Work in tile units so labels as well as pictures have room in the map.
internal sealed class Layout(School school)
{
    internal School School { get; } = school;
    public double X { get; private set; } = (school.Longitude - 22.5) * 0.66;
    public double Y { get; private set; } = (51.5 - school.Latitude) * 0.78;

    internal static Layout[] Arrange()
    {
        var points = Schools.All.Select(item => new Layout(item)).ToArray();
        for (var pass = 0; pass < 100; pass++)
        {
            for (var i = 0; i < points.Length; i++)
            {
                foreach (var other in points.AsSpan(i + 1))
                {
                    points[i].Separate(other);
                }
            }
        }

        return points;
    }

    private void Separate(Layout other)
    {
        var dx = X - other.X;
        var dy = Y - other.Y;
        var width = 1 - Math.Abs(dx);
        var height = 1 - Math.Abs(dy);
        if (width <= 0 || height <= 0)
        {
            return;
        }

        if (width < height)
        {
            var push = Math.CopySign(width / 2, dx);
            X += push;
            other.X -= push;
        }
        else
        {
            var push = Math.CopySign(height / 2, dy);
            Y += push;
            other.Y -= push;
        }
    }
}
