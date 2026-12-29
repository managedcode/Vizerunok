using System.Globalization;
using System.Text.Json;
using ManagedCode.Vizerunok.Color;
using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok.Tests;

public sealed class RenderingTests
{
    [Test]
    public async Task GridDirectionsMatchThePaintedEdges()
    {
        var checkedGrids = 0;
        foreach (var school in Schools.All)
        {
            for (var i = 0; i < school.Motifs.Count; i++)
            {
                if (school.Art.Draw[i].Pictures["tile"].Parts is not [{ Cells: not null }]) continue;
                var mask = Contacts.Measure(Abstract.Tile(school, i, 0, 0));
                var direction = Composition.TileEdges(new(school, i + 1));
                await Assert.That(direction).IsEqualTo((mask.Horizontal, mask.Vertical)).Because($"{school.Key}/{i + 1}");
                checkedGrids++;
            }
        }
        await Assert.That(checkedGrids).IsGreaterThan(0);
    }

    [Test]
    public async Task IncrementalRepairsPreserveThePaintOrderAndEdges()
    {
        const string Base = "<path fill=\"@2\" stroke=\"@1\" stroke-width=\".25\" d=\"M-12 -4.25Q0 -7 12 -4.25L12 5H-12z\"/>";
        const string Repair = "<path fill=\"@3\" d=\"M-12 -4.125h.125v9.125h-.125z\"/>";
        var mask = Contacts.Rasterize(Base);
        mask.Paint(Repair);
        var reference = Contacts.Rasterize(Base + Repair);
        var equal = mask.Pixels.SequenceEqual(reference.Pixels);
        await Assert.That(equal).IsTrue();
        await Assert.That(mask[0, 96]).IsEqualTo((byte)3);
        await Assert.That(mask[191, 96]).IsEqualTo((byte)1);
        await Assert.That(mask[96, 96]).IsEqualTo((byte)2);
        await Assert.That(mask.Closes()).IsEqualTo(reference.Read().Closes);
    }

    [Test]
    public async Task LongStrokesDoNotBufferEverySegment()
    {
        const string Segment = "M0 0L1 1";
        static string Path(int count) => $"<path stroke=\"@1\" stroke-width=\".25\" d=\"{string.Concat(Enumerable.Repeat(Segment, count))}\"/>";
        var shortPath = Path(1);
        var longPath = Path(8192);
        var reference = Contacts.Rasterize(shortPath);
        var start = GC.GetAllocatedBytesForCurrentThread();
        var mask = Contacts.Rasterize(longPath);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - start;
        var equal = mask.Pixels.SequenceEqual(reference.Pixels);
        await Assert.That(equal).IsTrue();
        // One 192 x 192 image and row references, independent of path length.
        await Assert.That(allocated).IsLessThan(64L * 1024);
    }

    [Test]
    public async Task TileCoordinatesMatchInvariantFormattingAcrossRoundingBoundaries()
    {
        for (var i = -2500; i <= 2500; i++)
        {
            var value = i / 200d;
            var rounded = Canvas.RoundCoordinate(value);
            var expected = (rounded == 0 ? 0 : rounded).ToString("0.##", CultureInfo.InvariantCulture);
            if (Canvas.Number(value) != expected)
                throw new InvalidOperationException(FormattableString.Invariant($"Coordinate changed at {value}."));
        }
        await Assert.That(Canvas.Number(-0.001)).IsEqualTo("0");
    }

    [Test]
    public async Task InvalidCoordinateReportsTheExactIndex()
    {
        using var data = JsonDocument.Parse("[1,2,-1001]");
        var field = new Field(data.RootElement, "part.args");
        await Assert.That(() => field.Numbers()).Throws<InvalidDataException>()
            .WithMessage("part.args[2]: expected a number from -1000 to 1000");
    }

    [Test]
    [Arguments(1)]
    [Arguments(7)]
    [Arguments(19)]
    [Arguments(64)]
    [Arguments(95)]
    [Arguments(96)]
    public async Task GridMasksMatchTheRoundedSvgAtEveryPixel(int period)
    {
        var cells = Enumerable.Range(0, period * period)
            .Select(i => Part.Inks[(i % period + 3 * (i / period) + 1) % 5]).ToArray();
        foreach (var split in new[] { false, true })
        {
            var canvas = new Canvas { SplitStitches = split };
            new T(canvas, 0, 0).Cells(cells);
            var expected = Contacts.Rasterize(canvas.Body());
            var actual = new Contacts.Mask();
            actual.PaintGrid(cells, split);
            var equal = actual.Pixels.SequenceEqual(expected.Pixels);
            await Assert.That(equal).IsTrue();
            await Assert.That(actual.Read().Overflow).IsEqualTo(expected.Read().Overflow);
        }
    }

    [Test]
    public async Task ReusedMasksMatchScalarAreaAndContactsAcrossRowBoundaries()
    {
        string[] paths = [
            "<path fill=\"@4\" d=\"M-13 -13H13V13H-13z\"/>",
            "",
            "<path fill=\"@2\" d=\"M-12 -12H-11.875V12H-12z\"/><path fill=\"@1\" d=\"M11.875 -12H12V12H11.875z\"/>",
            "<path fill=\"@3\" d=\"M-12 0L12 -12V12z\"/><path fill=\"@4\" d=\"M0 -12H2V3H0z\"/>",
        ];
        foreach (var path in paths)
        {
            var reference = Contacts.Rasterize(path);
            var area = new int[5];
            var pairs = 0;
            for (var y = 0; y < Contacts.Mask.N; y++)
            {
                for (var x = 0; x < Contacts.Mask.N; x++)
                {
                    var color = reference[x, y];
                    area[color]++;
                    if (x != 0) pairs |= Contacts.Bit(color, reference[x - 1, y]);
                    if (y != 0) pairs |= Contacts.Bit(color, reference[x, y - 1]);
                }
            }
            var actual = Contacts.Measure(path);
            await Assert.That(actual.Area.SequenceEqual(area)).IsTrue();
            await Assert.That(actual.Pairs).IsEqualTo(pairs);
            await Assert.That(actual.Overflow).IsEqualTo(reference.Read().Overflow);
        }
    }
}
