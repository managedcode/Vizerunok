import { defineConfig } from "astro/config";

// The domain comes from SiteUrl in the project file, and a path in it becomes the base of every link.
const url = new URL(process.env.SITE_URL ?? "https://vizerunok.managed-code.com/");

export default defineConfig({
  site: url.origin,
  base: url.pathname,
  trailingSlash: "always",
  build: { format: "directory", assets: "assets" },
  prefetch: { prefetchAll: true, defaultStrategy: "hover" },
  devToolbar: { enabled: false },
});
