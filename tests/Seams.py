"""From the repository root after a Release build, with Playwright and Chromium:
python3 tests/Seams.py draw | python3 tests/Seams.py check
"""
import json
import subprocess
import sys


def draw():
    requests = []
    for i in range(300):
        scheme = ("repeat", "bands", "medallion", "radial", "axis")[i % 5]
        grid = (1, 2, 3, 4, 6, 8)[i // 5 % 6]
        mix = ("one", "blend", "free")[i // 30 % 3]
        item = dict(name=f"№ {i + 1}", mix=mix, shape="cover", scheme=scheme, grid=grid, invent=i // 30 % 2 == 0)
        if scheme == "repeat":
            # Compare whole outer tiles. A shifted row cuts through a brick's interior.
            if grid == 1:
                item["mix"] = "one"
            if grid >= 3:
                item["arrangement"] = "straight"
        requests.append(item)
    cli = "src/ManagedCode.Vizerunok.Cli/bin/Release/net10.0/ManagedCode.Vizerunok.Cli.dll"
    result = subprocess.check_output(["dotnet", cli, "batch", "-", "--json"], input=json.dumps(requests).encode())
    for item in json.loads(result):
        print(json.dumps([item["name"], item["grid"] if item["arrangement"] == "straight" else 0, item["svg"]]))


def check():
    from playwright.sync_api import sync_playwright

    with sync_playwright() as pw:
        browser = pw.chromium.launch()
        page = browser.new_page()
        count = 0
        for line in sys.stdin:
            name, grid, svg = json.loads(line)
            error = page.evaluate(RASTER, [grid, svg])
            if error:
                raise ValueError(f"{name} {error}")
            count += 1
        browser.close()
        if count != 300:
            raise ValueError(f"Expected 300 covers, received {count}")
        print(f"{count} covers close at 1080 and 500 px.")


RASTER = r"""async ([grid, svg]) => {
  const ink = new Set(Array.from(svg.matchAll(/#([0-9a-f]{6})"/gi), m => parseInt(m[1], 16)));
  const image = new Image();
  image.src = URL.createObjectURL(new Blob([svg], { type: 'image/svg+xml' }));
  await image.decode();
  URL.revokeObjectURL(image.src);
  for (const n of [1080, 500]) {
    const canvas = document.createElement('canvas');
    canvas.width = canvas.height = n;
    const ctx = canvas.getContext('2d');
    ctx.drawImage(image, 0, 0, n, n);
    const data = ctx.getImageData(0, 0, n, n).data;
    const rgb = i => data[i * 4] * 65536 + data[i * 4 + 1] * 256 + data[i * 4 + 2];
    for (let i = 0; i < n; i++) {
      if (rgb(i) !== rgb(i + n * (n - 1))) return n + ' top/bottom at ' + i;
      if (rgb(i * n) !== rgb(i * n + n - 1)) return n + ' left/right at ' + i;
      // A shared stroke must use a solid ink, even at a fractional tile boundary.
      for (let j = 1; j < grid; j++) {
        const x = Math.floor(n * j / grid);
        if (!ink.has(rgb(i * n + x))) return n + ' blended joint at ' + x + ',' + i;
      }
    }
  }
}"""


if __name__ == "__main__":
    {"draw": draw, "check": check}[sys.argv[1]]()
