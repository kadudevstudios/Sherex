import { useState, useEffect, useRef } from "react";
import {
  Layers,
  Eye,
  EyeOff,
  Trash2,
  ArrowUp,
  ArrowDown,
  Plus,
} from "lucide-react";
import { type T, toast } from "./api";

type Layer = {
  id: number;
  text: string;
  x: number;
  y: number;
  color: string;
  size: number;
  opacity: number;
  visible: boolean;
};
export const blank = {
  pad: 0,
  background: "sunset",
  shadow: true,
  filter: "none",
  layers: [] as Layer[],
};
type Design = typeof blank;

export function compose(
  base: HTMLCanvasElement,
  d: Design,
  preview?: HTMLCanvasElement,
) {
  if (!preview && !d.pad && !d.layers.length && d.filter === "none")
    return base;
  const w = base.width,
    h = base.height,
    p = Math.round((Math.min(w, h) * d.pad) / 100);
  const scale = preview
    ? Math.min(1, 1100 / (w + 2 * p), 720 / (h + 2 * p))
    : 1;
  if (
    !preview &&
    ((w + 2 * p) * (h + 2 * p) > 50000000 || Math.max(w, h) + 2 * p > 30000)
  )
    throw Error("Máximo / Max 50 MP · 30000 px");
  const out = preview || document.createElement("canvas");
  out.width = Math.max(1, Math.round((w + 2 * p) * scale));
  out.height = Math.max(1, Math.round((h + 2 * p) * scale));
  const ctx = out.getContext("2d")!;
  ctx.scale(scale, scale);
  if (p) {
    const gradient = ctx.createLinearGradient(0, 0, w + 2 * p, h + 2 * p);
    const colors =
      d.background === "sunset"
        ? ["#ffd989", "#ff7153", "#713078"]
        : d.background === "ocean"
          ? ["#84f4dc", "#3c78e7", "#37225a"]
          : ["#424354", "#171724", "#080910"];
    colors.forEach((c, i) => gradient.addColorStop(i / 2, c));
    ctx.fillStyle = gradient;
    ctx.fillRect(0, 0, w + 2 * p, h + 2 * p);
    if (d.shadow) {
      ctx.shadowColor = "#09081b99";
      ctx.shadowBlur = p * scale * 0.7;
      ctx.shadowOffsetY = p * scale * 0.25;
    }
  }
  ctx.filter = d.filter;
  ctx.drawImage(base, p, p, w, h);
  ctx.filter = "none";
  ctx.shadowColor = "transparent";
  ctx.textBaseline = "middle";
  ctx.textAlign = "center";
  for (const l of d.layers)
    if (l.visible) {
      ctx.globalAlpha = l.opacity / 100;
      ctx.fillStyle = l.color;
      ctx.font = "700 " + l.size + 'px "Inter Variable",sans-serif';
      ctx.fillText(l.text, p + (w * l.x) / 100, p + (h * l.y) / 100, w);
    }
  return out;
}

export function Composition({
  t,
  base,
  d,
  set,
  revision,
}: {
  t: T;
  base: HTMLCanvasElement | null;
  d: Design;
  set: (d: Design) => void;
  revision: HTMLCanvasElement | undefined;
}) {
  const [open, toggle] = useState(false),
    ref = useRef<HTMLCanvasElement>(null),
    id = useRef(0);
  useEffect(() => {
    if (!ref.current || !base) return;
    if (!open) {
      ref.current.width = 0;
      return;
    }
    const frame = requestAnimationFrame(() => {
      try {
        compose(base, d, ref.current!);
      } catch (err) {
        toast(String(err));
      }
    });
    return () => cancelAnimationFrame(frame);
  }, [base, d, open, revision]);
  return (
    <details
      className="panel composition"
      onToggle={(e) => toggle(e.currentTarget.open)}
    >
      <summary>
        <Layers /> {t("Camadas e acabamento", "Layers and finish")} ·{" "}
        {d.layers.length}
      </summary>
      <canvas
        ref={ref}
        aria-label={t("Prévia da exportação", "Export preview")}
      />
      <div className="row">
        <select
          aria-label={t("Efeito", "Effect")}
          value={d.filter}
          onChange={(e) => set({ ...d, filter: e.target.value })}
        >
          <option value="none">{t("Original", "Original")}</option>
          <option value="grayscale(1)">{t("Monocromático", "Mono")}</option>
          <option value="contrast(1.12) saturate(1.35)">
            {t("Vívido", "Vivid")}
          </option>
          <option value="sepia(.6)">Retro</option>
        </select>
        <select
          aria-label={t("Fundo", "Background")}
          value={d.background}
          onChange={(e) =>
            set({ ...d, background: e.target.value, pad: d.pad || 8 })
          }
        >
          <option value="sunset">Sunset</option>
          <option value="ocean">Ocean</option>
          <option value="carbon">Carbon</option>
        </select>
        <label>
          {t("Margem", "Padding")} {d.pad}%{" "}
          <input
            type="range"
            min="0"
            max="30"
            value={d.pad}
            onChange={(e) => set({ ...d, pad: +e.target.value })}
          />
        </label>
        <label>
          <input
            type="checkbox"
            checked={d.shadow}
            onChange={(e) => set({ ...d, shadow: e.target.checked })}
          />
          {t("Sombra", "Shadow")}
        </label>
        <button
          disabled={d.layers.length >= 16}
          onClick={() =>
            set({
              ...d,
              layers: [
                ...d.layers,
                {
                  id: id.current++,
                  text: "SHEREX",
                  color: "#ffffff",
                  x: 50,
                  y: 50,
                  size: Math.min(
                    256,
                    Math.max(14, Math.round((base?.width || 800) / 15)),
                  ),
                  opacity: 100,
                  visible: true,
                },
              ],
            })
          }
        >
          <Plus />
          {t("Texto", "Text")}
        </button>
      </div>
      {d.layers.map((l, i) => {
        function change(p: Partial<Layer>) {
          set({
            ...d,
            layers: d.layers.map((x) => (x === l ? { ...x, ...p } : x)),
          });
        }
        function move(j: number) {
          const layers = d.layers.slice();
          layers.splice(i, 1);
          layers.splice(j, 0, l);
          set({ ...d, layers });
        }
        return (
          <div className="row layer" key={l.id}>
            <input
              aria-label={t("Texto", "Text")}
              maxLength={300}
              value={l.text}
              onChange={(e) => change({ text: e.target.value })}
            />
            <input
              aria-label={t("Cor", "Color")}
              type="color"
              value={l.color}
              onChange={(e) => change({ color: e.target.value })}
            />
            {(["x", "y", "size", "opacity"] as const).map((k) => (
              <label key={k}>
                {k === "size" ? "px" : k === "opacity" ? "α" : k} {l[k]}
                <input
                  type="range"
                  min={k === "size" ? 1 : 0}
                  max={k === "size" ? 256 : 100}
                  value={l[k]}
                  onChange={(e) => change({ [k]: +e.target.value })}
                />
              </label>
            ))}
            <button
              title={t("Visibilidade", "Visibility")}
              onClick={() => change({ visible: !l.visible })}
            >
              {l.visible ? <Eye /> : <EyeOff />}
            </button>
            <button
              disabled={!i}
              title={t("Subir", "Up")}
              onClick={() => move(i - 1)}
            >
              <ArrowUp />
            </button>
            <button
              disabled={i === d.layers.length - 1}
              title={t("Descer", "Down")}
              onClick={() => move(i + 1)}
            >
              <ArrowDown />
            </button>
            <button
              title={t("Excluir", "Remove")}
              onClick={() =>
                set({ ...d, layers: d.layers.filter((x) => x !== l) })
              }
            >
              <Trash2 />
            </button>
          </div>
        );
      })}
      <small>
        {t(
          "A última camada fica na frente. A prévia mostra a cópia final. O original permanece intacto.",
          "The last layer is on top. Preview shows the exported copy. The original stays intact.",
        )}
      </small>
    </details>
  );
}
