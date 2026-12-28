export function registerTools(schools, themes, generate, call) {
  const text = { type: "string" };
  const level = { type: "number", minimum: 0, maximum: 1 };
  const choice = values => ({ type: "string", enum: values });
  const schema = (properties, required = Object.keys(properties)) => ({ type: "object", properties, required, additionalProperties: false });
  const input = schema({
    name: { type: "string", minLength: 1 }, school: choice(schools),
    schools: { type: "array", items: choice(schools), minItems: 1, maxItems: 3, uniqueItems: true },
    scheme: choice(["repeat", "bands", "medallion", "radial", "axis"]),
    grid: { type: "integer", enum: [1, 2, 3, 4, 6, 8] }, variety: { type: "integer", minimum: 1, maximum: 4 },
    arrangement: choice(["straight", "checkerboard", "brick", "mirror"]),
    harmony: choice(["monochrome", "analogous", "complementary", "split-complementary", "triadic", "with-neutrals"]),
    ground: choice(["light", "dark", "primary"]),
    style: choice(["abstract", "natural"]), shape: choice(["tile", "card", "cover", "strip", "badge"]),
    figure: choice(["any", "round", "square", "triangular"]), roundness: level, calm: level, theme: choice(themes), color: { type: "string", pattern: "^#[a-fA-F0-9]{6}$" }
  }, ["name"]);
  async function register(name, description, inputSchema, outputSchema, execute) {
    try {
      const metadata = { description, inputSchema, outputSchema };
      const context = navigator.modelContext ?? document.modelContext;
      if (context?.registerTool) {
        await context.registerTool({ name, ...metadata, execute });
      } else if (window.toolManager?.registerTool) {
        await window.toolManager.registerTool({ name, naturalLanguageProperties: metadata, execute });
      }
    } catch { /* Optional API or permission unavailable. */ }
  }
  register("generate_pattern", "Draw a Ukrainian pattern for a name and return SVG and a story in the page language.", input,
    schema({ svg: text, story: text, school: text }), async args => {
      const { svg, story, key } = await generate(args);
      return { svg, story, school: key };
    });
  register("explain_pattern", "Explain a name’s pattern in the page language, with sources.", input,
    schema({ story: text }), async args => ({ story: (await generate(args)).story }));
  register("list_schools", "List the regional traditions and their keys.", schema({}),
    schema({ schools: { type: "array", items: schema({ key: text, en: text, uk: text }) } }),
    async () => {
      const entries = await call("ListSchools");
      const list = [];
      for (let i = 0; i < entries.length; i += 3) list.push({ key: entries[i], en: entries[i + 1], uk: entries[i + 2] });
      return { schools: list };
    });
}
