import { readFile, access } from "node:fs/promises";
import assert from "node:assert/strict";
for (const [route, lang] of [
  ["", "en"],
  ["pt-br/", "pt-BR"],
]) {
  const html = await readFile("dist/" + route + "index.html", "utf8");
  assert(html.includes('lang="' + lang + '"'));
  for (const marker of [
    "og:image",
    "twitter:card",
    "<h1>",
    "v2.0.0-alpha.1.zip",
    "1.0.0-rc.2",
    "1.0.0-rc.1",
    "/releases/tag/v2.0.0-alpha.1",
    "/releases/download/v2.0.0-alpha.1/Recording.txt",
    "/releases/download/v2.0.0-alpha.1/SHA256SUMS.txt",
    "NVENC",
    "OCR",
  ])
    assert(html.includes(marker), marker);
  for (const [, hash] of html.matchAll(/href="#([^"]+)"/g))
    assert(html.includes('id="' + hash + '"'), hash);
  for (const [, file] of html.matchAll(/(?:href|src)="(\/[^"]+)"/g))
    await access("dist" + file);
  for (let i = 0; i < 10; i++)
    await access("dist/" + lang.slice(0, 2) + "-" + i + ".png");
  assert.equal(
    html.split(
      'href="https://github.com/kadudevstudios/Sherex/releases/download/v2.0.0-alpha.1/Sherex-Setup.exe"',
    ).length - 1,
    2,
  );
  assert(
    !/file:\/\/\/|0[.]9[.]|source code only|apenas código-fonte/i.test(html),
  );
  if (process.env.SITE_URL)
    assert(
      html.includes(
        'href="' + new URL(process.env.SITE_URL).origin + "/" + route + '"',
      ) && !html.includes("noindex"),
    );
  console.log("PASS", lang);
}
for (const file of [
  "robots.txt",
  "sitemap.xml",
  "share.png",
  "mark.svg",
  "notices.txt",
])
  await access("dist/" + file);
