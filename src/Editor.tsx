import { useEffect, useRef, useState } from "react";
import {
  Crop,
  Pencil,
  MoveUpRight,
  Square,
  Circle,
  Type,
  Blend,
  Grid2X2,
  Highlighter,
  ListOrdered,
  Undo2,
  Redo2,
  Copy,
  Save,
  FolderOpen,
  Scaling,
} from "lucide-react";
import { call, size, toast, type Source, type T, type Entry } from "./api";
type Point = { x: number; y: number };
function clone(c: HTMLCanvasElement) {
  const b = document.createElement("canvas");
  b.width = c.width;
  b.height = c.height;
  b.getContext("2d")!.drawImage(c, 0, 0);
  return b;
}
import { Composition, compose, blank } from "./Compose";
import { ReadText } from "./Focus";
export function Editor({
  source,
  load,
  t,
  format,
}: {
  source?: Source;
  load: () => void;
  t: T;
  format: string;
}) {
  const ref = useRef<HTMLCanvasElement>(null),
    stack = useRef<HTMLCanvasElement[]>([]),
    drag = useRef<Point[]>([]);
  const [tool, choose] = useState(1),
    [color, tint] = useState("#ff6b00"),
    [opacity, alpha] = useState(100),
    [line, weight] = useState(6),
    [font, fontSize] = useState(36),
    [text, type] = useState("SHEREX"),
    [num, count] = useState(1),
    [pos, setPos] = useState(0),
    [w, width] = useState(0),
    [h, height] = useState(0),
    [ext, encode] = useState(format),
    [prefix, name] = useState("");
  const [design, setDesign] = useState(blank);
  function sync(c: HTMLCanvasElement) {
    width(c.width);
    height(c.height);
  }
  function commit() {
    const c = ref.current!,
      list = stack.current.slice(0, pos + 1);
    for (const old of stack.current.slice(pos + 1)) old.width = 0;
    list.push(clone(c));
    while (
      list.length > 2 &&
      (list.length > 22 ||
        list.reduce((n, x) => n + x.width * x.height, 0) > 60000000)
    ) {
      const old = list.shift()!;
      old.width = 0;
      old.height = 0;
    }
    stack.current = list;
    setPos(list.length - 1);
    sync(c);
  }
  function restore(i: number) {
    const c = ref.current!,
      b = stack.current[i];
    if (!b) return;
    c.width = b.width;
    c.height = b.height;
    c.getContext("2d")!.drawImage(b, 0, 0);
    sync(c);
    setPos(i);
  }
  useEffect(() => {
    function keys(e: KeyboardEvent) {
      if (
        !e.ctrlKey ||
        e.target instanceof HTMLInputElement ||
        !ref.current?.offsetWidth
      )
        return;
      if (e.key.toLowerCase() === "z" || e.key.toLowerCase() === "y") {
        e.preventDefault();
        restore(pos + (e.shiftKey || e.key.toLowerCase() === "y" ? 1 : -1));
      }
    }
    window.addEventListener("keydown", keys);
    return () => window.removeEventListener("keydown", keys);
  }, [pos]);
  useEffect(() => {
    if (!source) return;
    drag.current = [];
    setDesign(blank);
    const im = new Image();
    im.onload = () => {
      const c = ref.current!;
      c.width = im.width;
      c.height = im.height;
      c.getContext("2d")!.drawImage(im, 0, 0);
      for (const old of stack.current) {
        old.width = 0;
        old.height = 0;
      }
      stack.current = [clone(c)];
      setPos(0);
      sync(c);
      count(1);
    };
    im.onerror = () => toast(t("Imagem inválida", "Invalid image"));
    im.src = source.src;
    return () => {
      im.onload = null;
    };
  }, [source]);
  const tools = [
    [Crop, t("Recortar", "Crop")],
    [Pencil, t("Desenhar", "Draw")],
    [MoveUpRight, t("Seta", "Arrow")],
    [Square, t("Retângulo", "Rectangle")],
    [Circle, t("Elipse", "Ellipse")],
    [Type, t("Texto", "Text")],
    [Blend, t("Desfoque", "Blur")],
    [Grid2X2, t("Pixelar", "Pixelate")],
    [Highlighter, t("Marca-texto", "Highlight")],
    [ListOrdered, t("Numerar", "Number")],
  ] as const;
  function point(e: React.PointerEvent<HTMLCanvasElement>) {
    const c = e.currentTarget,
      r = c.getBoundingClientRect();
    return {
      x: Math.round(
        Math.min(
          c.width,
          Math.max(0, ((e.clientX - r.left) * c.width) / r.width),
        ),
      ),
      y: Math.round(
        Math.min(
          c.height,
          Math.max(0, ((e.clientY - r.top) * c.height) / r.height),
        ),
      ),
    };
  }
  function paint(b: Point, end = false) {
    const a = drag.current[0],
      c = ref.current!,
      base = stack.current[pos];
    if (!a || !base) return;
    const g = c.getContext("2d")!,
      x = Math.min(a.x, b.x),
      y = Math.min(a.y, b.y),
      dx = Math.abs(b.x - a.x),
      dy = Math.abs(b.y - a.y);
    c.width = base.width;
    g.drawImage(base, 0, 0);
    g.strokeStyle = g.fillStyle = color;
    g.lineWidth = line;
    g.lineCap = g.lineJoin = "round";
    g.globalAlpha = opacity / 100;
    g.font = "bold " + font + "px Inter, sans-serif";
    if (tool === 0) {
      if (end && dx && dy) {
        c.width = dx;
        c.height = dy;
        g.drawImage(base, -x, -y);
      } else {
        g.fillStyle = "#0008";
        g.fillRect(0, 0, c.width, c.height);
        g.drawImage(base, x, y, dx, dy, x, y, dx, dy);
        g.lineWidth = 2;
        g.strokeRect(x, y, dx, dy);
      }
    } else if (tool === 1) {
      drag.current.push(b);
      g.beginPath();
      g.moveTo(a.x, a.y);
      drag.current.forEach((p) => g.lineTo(p.x, p.y));
      g.stroke();
    } else if (tool === 2) {
      const angle = Math.atan2(b.y - a.y, b.x - a.x);
      g.beginPath();
      g.moveTo(a.x, a.y);
      g.lineTo(b.x, b.y);
      for (const d of [-0.55, 0.55]) {
        g.moveTo(b.x, b.y);
        g.lineTo(
          b.x - line * 5 * Math.cos(angle + d),
          b.y - line * 5 * Math.sin(angle + d),
        );
      }
      g.stroke();
    } else if (tool === 3) g.strokeRect(x, y, dx, dy);
    else if (tool === 4) {
      g.beginPath();
      g.ellipse(x + dx / 2, y + dy / 2, dx / 2, dy / 2, 0, 0, Math.PI * 2);
      g.stroke();
    } else if (tool === 5) g.fillText(text, b.x, b.y);
    else if (tool === 6) {
      g.beginPath();
      g.rect(x, y, dx, dy);
      g.clip();
      g.filter = "blur(" + line + "px)";
      g.drawImage(base, 0, 0);
    } else if (tool === 7 && dx && dy) {
      const p = document.createElement("canvas");
      p.width = Math.max(1, dx / line);
      p.height = Math.max(1, dy / line);
      p.getContext("2d")!.drawImage(
        base,
        x,
        y,
        dx,
        dy,
        0,
        0,
        p.width,
        p.height,
      );
      g.imageSmoothingEnabled = false;
      g.drawImage(p, x, y, dx, dy);
    } else if (tool === 8) {
      g.globalAlpha *= 0.35;
      g.fillRect(x, y, dx, dy);
    } else if (tool === 9) {
      g.beginPath();
      g.arc(b.x, b.y, font * 0.8, 0, Math.PI * 2);
      g.fill();
      g.fillStyle = "white";
      g.textAlign = "center";
      g.textBaseline = "middle";
      g.fillText(String(num), b.x, b.y);
      if (end) count(num + 1);
    }
    if (end) {
      drag.current = [];
      if (tool === 0 && (!dx || !dy)) restore(pos);
      else commit();
    }
  }
  async function save(copy: boolean) {
    const result = compose(ref.current!, design);
    const data = result.toDataURL();
    if (result !== ref.current) result.width = 0;
    if (copy) {
      await call("copyData", { data });
      toast(t("Copiado", "Copied"));
    } else {
      const e = await call<Entry>("save", {
        data,
        format: ext,
        name: prefix || undefined,
      });
      toast(e.path);
    }
  }
  return (
    <div className="editor">
      <div className="row">
        <button onClick={load}>
          <FolderOpen />
          {t("Abrir imagem", "Open image")}
        </button>
        {source && (
          <small>
            {source.name} · {size(source.bytes)} · {stack.current[pos]?.width} ×{" "}
            {stack.current[pos]?.height}
          </small>
        )}
      </div>
      {!source ? (
        <div className="empty">
          <Pencil />
          {t(
            "Abra uma imagem ou escolha Editar no histórico.",
            "Open an image or select Edit in history.",
          )}
        </div>
      ) : (
        <>
          <div className="row toolbar">
            {tools.map(([Icon, label], i) => (
              <button
                key={label}
                title={label}
                className={tool === i ? "chosen" : ""}
                onClick={() => choose(i)}
              >
                <Icon />
              </button>
            ))}
            <button
              disabled={!pos}
              title="Undo"
              aria-label={t("Desfazer", "Undo") + " Ctrl+Z"}
              onClick={() => restore(pos - 1)}
            >
              <Undo2 />
            </button>
            <button
              disabled={pos >= stack.current.length - 1}
              title="Redo"
              aria-label={t("Refazer", "Redo") + " Ctrl+Y"}
              onClick={() => restore(pos + 1)}
            >
              <Redo2 />
            </button>
          </div>
          <div className="row">
            <b>{tools[tool][1]}</b>
            <input
              aria-label={t("Cor", "Color")}
              type="color"
              value={color}
              onChange={(e) => tint(e.target.value)}
            />
            <small>
              {t("Traço", "Stroke")} {line}
            </small>
            <input
              type="range"
              min={1}
              max={50}
              aria-label={t("Espessura", "Thickness")}
              value={line}
              onChange={(e) => weight(+e.target.value)}
            />
            <small>{opacity}%</small>
            <input
              aria-label="Opacity"
              type="range"
              value={opacity}
              onChange={(e) => alpha(+e.target.value)}
            />
            {(tool === 5 || tool === 9) && (
              <>
                <small>px</small>
                <input
                  type="number"
                  value={font}
                  onChange={(e) => fontSize(Math.max(1, +e.target.value))}
                />
              </>
            )}
            {tool === 5 && (
              <input value={text} onChange={(e) => type(e.target.value)} />
            )}
          </div>
          <div className="stage">
            <canvas
              ref={ref}
              onPointerDown={(e) => {
                if (!e.isPrimary || e.button !== 0) return;
                e.currentTarget.setPointerCapture(e.pointerId);
                drag.current = [point(e)];
              }}
              onPointerMove={(e) => {
                if (drag.current.length) paint(point(e));
              }}
              onPointerUp={(e) => paint(point(e), true)}
              onPointerCancel={() => {
                drag.current = [];
                restore(pos);
              }}
            />
          </div>
          <Composition
            t={t}
            base={ref.current}
            revision={stack.current[pos]}
            d={design}
            set={setDesign}
          />
          <div className="row">
            <input
              type="number"
              aria-label={t("Largura", "Width")}
              value={w}
              onChange={(e) => width(+e.target.value)}
            />
            ×
            <input
              type="number"
              aria-label={t("Altura", "Height")}
              value={h}
              onChange={(e) => height(+e.target.value)}
            />
            <button
              disabled={
                w < 1 || h < 1 || w * h > 50000000 || w > 30000 || h > 30000
              }
              onClick={() => {
                const c = ref.current!;
                c.width = w;
                c.height = h;
                c.getContext("2d")!.drawImage(stack.current[pos], 0, 0, w, h);
                commit();
              }}
            >
              <Scaling />
              {t("Redimensionar", "Resize")}
            </button>
            <button onClick={() => save(true)}>
              <Copy />
              {t("Copiar", "Copy")}
            </button>
          </div>
          <div className="row">
            <input
              placeholder={t(
                "Salvar como · prefixo opcional",
                "Save as · optional prefix",
              )}
              value={prefix}
              onChange={(e) => name(e.target.value)}
            />
            <select value={ext} onChange={(e) => encode(e.target.value)}>
              {["png", "jpg", "webp"].map((x) => (
                <option key={x}>{x}</option>
              ))}
            </select>
            <ReadText t={t} image={() => ref.current!.toDataURL()} />
            <button className="primary" onClick={() => save(false)}>
              <Save />
              {t("Salvar cópia", "Save copy")}
            </button>
          </div>
        </>
      )}
    </div>
  );
}
