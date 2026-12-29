// dotnet run --project eng/Profile.csproj -c Release -f net11.0 -- one
// Use a fresh process for each workload. The first draw includes catalogue loading.
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using ManagedCode.Vizerunok;

const int Count = 2000;
var workload = args.Length == 0 ? "letters" : args.Single();
string[] names = ["Весна", "Ukrainian patterns", "Яблуневий сад", "Блакитна річка", "Winter", "Полонина",
    "Kyiv", "Південний вітер", "Марічка", "Sofia", "Київ", "Olivia", "Нова сторінка"];
string[] colors = ["#b43c19", "#ad0032", "#de566f", "#986300", "#7854c7", "#725d42", "#57105a"];
var requests = Enumerable.Range(0, Count).Select(i =>
{
    var options = new PatternOptions
    {
        Shape = i % 2 == 0 ? PatternShape.Tile : PatternShape.Cover,
        Color = colors[i % colors.Length],
        Harmony = PaletteHarmony.Monochrome,
        Ground = PaletteGround.Light,
    };
    return (Name: $"{names[i % names.Length]} {i}", Options: workload switch
    {
        "letters" => options,
        "one" => options with { Mix = PatternMix.One },
        "natural" => options with { Mix = PatternMix.One, Style = PatternStyle.Natural },
        "mix" => new PatternOptions { Shape = PatternShape.Cover, Mix = PatternMix.Free, Styles = 3 },
        _ => throw new ArgumentException("Choose letters, one, natural or mix."),
    });
}).ToArray();

using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
using var process = Process.GetCurrentProcess();
var timings = new long[Count];
long bytes = 0;
var initial = GC.GetTotalMemory(forceFullCollection: true);
var collections = Enumerable.Range(0, 3).Select(GC.CollectionCount).ToArray();
var cpu = process.TotalProcessorTime;
for (var i = 0; i < Count; i++)
{
    var (name, options) = requests[i];
    var startBytes = GC.GetAllocatedBytesForCurrentThread();
    var start = Stopwatch.GetTimestamp();
    var pattern = PatternGenerator.Generate(name, options);
    timings[i] = Stopwatch.GetTimestamp() - start;
    bytes += GC.GetAllocatedBytesForCurrentThread() - startBytes;
    if (!pattern.Accessibility.Passes) throw new InvalidOperationException(name);
    hash.AppendData(MemoryMarshal.AsBytes(pattern.Svg.AsSpan()));
}
cpu = process.TotalProcessorTime - cpu;
for (var i = 0; i < collections.Length; i++) collections[i] = GC.CollectionCount(i) - collections[i];
var retained = GC.GetTotalMemory(forceFullCollection: true) - initial;
static double Milliseconds(long ticks) => ticks * 1000d / Stopwatch.Frequency;
var first = Milliseconds(timings[0]);
Array.Sort(timings);
Console.WriteLine($"{workload} / {Count} draws / {RuntimeInformation.FrameworkDescription} / {RuntimeInformation.ProcessArchitecture}");
Console.WriteLine($"Generate: {Milliseconds(timings.Sum()):F1} ms, first {first:F2} ms, median {Milliseconds(timings[Count / 2]):F3} ms, p95 {Milliseconds(timings[Count * 95 / 100 - 1]):F3} ms");
Console.WriteLine($"Allocated: {bytes / Count} bytes/draw. Process CPU including checks: {cpu.TotalSeconds:F3} s");
Console.WriteLine($"Managed heap change after GC: {retained / 1048576d:F2} MiB. Collections by generation: {string.Join("/", collections)}");
Console.WriteLine($"SVG SHA-256 (UTF-16): {Convert.ToHexString(hash.GetHashAndReset())}");

// Leave room for cold catalogue loading and differences between runtimes.
// Timing depends heavily on the host. Only gate the allocation regression.
const long maxBytesPerDraw = 3 * 1024 * 1024;
if (workload == "one" && bytes > Count * maxBytesPerDraw)
    throw new InvalidOperationException($"Single-school generation exceeded {maxBytesPerDraw} allocated bytes per draw.");
