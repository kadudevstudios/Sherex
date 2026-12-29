import { build } from "vite";
import { createElement } from "react";
import { renderToString } from "react-dom/server";
import { mkdir, readFile, writeFile } from "node:fs/promises";
const site = new URL(process.env.SITE_URL || "http://localhost:4173/");
if (
  site.pathname !== "/" ||
  site.search ||
  site.hash ||
  site.username ||
  site.password ||
  (!["localhost", "127.0.0.1"].includes(site.hostname) &&
    site.protocol !== "https:")
)
  throw new Error("Set SITE_URL to the HTTPS origin of the website");
const origin = site.origin;
const preview = !process.env.SITE_URL;
if (preview) console.info("Preview only. Set SITE_URL before deploying.");
await build({
  logLevel: "error",
  publicDir: false,
  build: {
    ssr: "src/App.tsx",
    outDir: "node_modules/.ssr",
    emptyOutDir: true,
    rollupOptions: { output: { entryFileNames: "app.mjs" } },
  },
});
const { default: App } = await import("./node_modules/.ssr/app.mjs");
const base = await readFile("dist/index.html", "utf8");
const pages = ["/", "/pt-br/"];
await mkdir("dist/pt-br", { recursive: true });
for (const path of pages) {
  const pt = path !== "/";
  const title = pt
    ? "SHEREX 2 Alpha — Captura e gravação de tela para Windows"
    : "SHEREX 2 Alpha — The Screen Eater | Screen capture for Windows";
  const description = pt
    ? "Baixe o SHEREX v2.0.0-alpha.1 para Windows x64. Explore OCR local, gravação NVENC, camadas de texto e coleções em dez telas reais."
    : "Download SHEREX v2.0.0-alpha.1 for Windows x64. Explore local OCR, NVENC recording, text layers and collections in ten real screenshots.";
  const meta = `<meta name="description" content="${description}">
<link rel="canonical" href="${origin + path}">
<link rel="alternate" hreflang="en" href="${origin}/">
<link rel="alternate" hreflang="pt-BR" href="${origin}/pt-br/">
<link rel="alternate" hreflang="x-default" href="${origin}/">
<meta property="og:type" content="website">
<meta property="og:site_name" content="SHEREX">
<meta property="og:locale" content="${pt ? "pt_BR" : "en_US"}">
<meta property="og:url" content="${origin + path}">
<meta property="og:title" content="${title}">
<meta property="og:description" content="${description}">
<meta property="og:image" content="${origin}/share.png">
<meta property="og:image:width" content="1200">
<meta property="og:image:height" content="630">
<meta name="twitter:card" content="summary_large_image">
<meta name="twitter:title" content="${title}">
<meta name="twitter:description" content="${description}">
<meta name="twitter:image" content="${origin}/share.png">
${preview ? '<meta name="robots" content="noindex">' : ""}`;
  const page = base
    .replace('lang="en"', pt ? 'lang="pt-BR"' : 'lang="en"')
    .replace(/<title>.*?<\/title>/, "<title>" + title + "</title>")
    .replace("<!--seo-->", meta)
    .replace("<!--content-->", () =>
      renderToString(createElement(App, { pt })),
    );
  if (!page.includes("<h1>") || !page.includes("og:title"))
    throw Error("Missing prerendered page");
  await writeFile("dist" + path + "index.html", page);
}
await writeFile(
  "dist/sitemap.xml",
  '<?xml version="1.0" encoding="UTF-8"?>\n<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">' +
    pages
      .map((path) => "<url><loc>" + origin + path + "</loc></url>")
      .join("") +
    "</urlset>",
);
await writeFile(
  "dist/robots.txt",
  "User-agent: *\n" +
    (preview ? "Disallow: /" : "Allow: /") +
    "\nSitemap: " +
    origin +
    "/sitemap.xml\n",
);
