import { Resvg } from "@resvg/resvg-js";
import ico from "png-to-ico";
import fs from "node:fs";
const images = [16, 24, 32, 48, 64, 128, 256].map((value) =>
  new Resvg(fs.readFileSync("public/mark.svg"), {
    fitTo: { mode: "width", value },
  })
    .render()
    .asPng(),
);
fs.writeFileSync("native/Sherex.ico", await ico(images));
