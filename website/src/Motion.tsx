import { useRef, useEffect } from "react";
import { ArrowUp } from "lucide-react";

export function Motion({
  paused,
  topLabel,
}: {
  paused: boolean;
  topLabel: string;
}) {
  const canvas = useRef<HTMLCanvasElement>(null);
  const top = useRef<HTMLAnchorElement>(null);
  const clock = useRef(0);
  useEffect(() => {
    const el = canvas.current!;
    const ctx = el.getContext("2d");
    if (!ctx) return;
    const reduced = matchMedia("(prefers-reduced-motion: reduce)");
    let w = 0,
      h = 0,
      raf = 0,
      last = 0,
      x = 0.5,
      y = 0.5,
      tx = 0.5,
      ty = 0.5;
    function resize() {
      const ratio = Math.min(devicePixelRatio, 1.5, 1800 / innerWidth);
      w = innerWidth;
      h = innerHeight;
      el.width = Math.round(w * ratio);
      el.height = Math.round(h * ratio);
      ctx!.setTransform(ratio, 0, 0, ratio, 0, 0);
      restart();
    }
    function paint(now: number) {
      if (!paused && !reduced.matches && !document.hidden)
        raf = requestAnimationFrame(paint);
      if (last && now - last < (w < 700 ? 48 : 32)) return;
      if (last) clock.current += Math.min(75, now - last) * 0.001;
      last = now;
      x += (tx - x) * 0.065;
      y += (ty - y) * 0.065;
      const s = scrollY;
      const t = clock.current;
      const c = ctx!;
      c.clearRect(0, 0, w, h);
      const glow = c.createRadialGradient(
        w * x,
        h * y,
        0,
        w * x,
        h * y,
        Math.min(w * 0.6, 460),
      );
      glow.addColorStop(0, "rgba(255,97,0,.078)");
      glow.addColorStop(1, "rgba(255,75,0,0)");
      c.fillStyle = glow;
      c.fillRect(0, 0, w, h);
      const count = w < 700 ? 34 : Math.min(98, Math.ceil(w / 16));
      const rows = w < 700 ? 15 : 23;
      c.fillStyle = "#ff8128";
      for (let i = 0; i < count; i++) {
        const u = i / count;
        const edge = Math.pow(Math.abs(2 * u - 1), 1.6);
        const phase = u * 10 + t * 0.65 + s * 0.001;
        const wave =
          Math.sin(phase) * 0.085 + Math.cos(phase * 1.9 - t * 0.4) * 0.035;
        for (let j = 0; j < rows; j++) {
          const v = ((j + t * 0.85 + s * 0.008) % rows) / rows;
          const depth = v * v;
          const px =
            w * (0.5 + (u - 0.5) * (0.94 + 0.36 * depth)) + (x - 0.5) * 42 * v;
          const py =
            h *
            (0.53 +
              depth * 0.65 +
              wave +
              (y - 0.5) * 0.08 +
              Math.sin(u * 9 + v * 4 - t) * 0.04);
          const size = 0.7 + v * 1.15;
          c.globalAlpha = (0.08 + edge * 0.46) * Math.sin(Math.PI * v);
          c.fillRect(px, py, size, size);
        }
      }
      for (let i = 1; i < (w < 700 ? 52 : 126); i++) {
        const z = ((i * 73) % 97) / 97;
        const px =
          (((i * 137.29) % 997) / 997) * w +
          Math.sin(t * 0.32 + i) * 12 +
          (x - 0.5) * z * 40;
        const py =
          h + 12 - ((i * 59.13 + t * (6 + z * 19) + s * z * 0.28) % (h + 24));
        c.globalAlpha = (0.23 + 0.17 * Math.sin(i + t)) * z + 0.08;
        c.fillRect(px, py, 1 + z, 1 + z * 2);
      }
      c.globalAlpha = 1;
    }
    function restart() {
      cancelAnimationFrame(raf);
      last = 0;
      if (!reduced.matches && !document.hidden) paint(performance.now());
    }
    function point(e: PointerEvent) {
      if (e.pointerType === "mouse") {
        tx = e.clientX / w;
        ty = e.clientY / h;
      }
    }
    resize();
    reduced.addEventListener("change", restart);
    document.addEventListener("visibilitychange", restart);
    window.addEventListener("resize", resize);
    window.addEventListener("pointermove", point);
    return () => {
      cancelAnimationFrame(raf);
      window.removeEventListener("resize", resize);
      window.removeEventListener("pointermove", point);
      document.removeEventListener("visibilitychange", restart);
      reduced.removeEventListener("change", restart);
    };
  }, [paused]);
  useEffect(() => {
    const links = [
      ...document.querySelectorAll<HTMLAnchorElement>('nav a[href^="#"]'),
    ];
    const sections = links.map((link) => document.querySelector(link.hash)!);
    const end = document.querySelector("#download")!;
    const back = top.current!;
    const frame = document.querySelector<HTMLElement>(".window")!;
    const nav = document.querySelector("header")!;
    let pending = 0;
    function update() {
      pending = 0;
      const height = innerHeight;
      const marker = height * 0.32;
      const positions = sections.map((s) => s.getBoundingClientRect().top);
      const bottom = end.getBoundingClientRect().top;
      const total = Math.max(1, document.documentElement.scrollHeight - height);
      const amount = Math.min(1, Math.max(0, scrollY / total));
      const reveal = Math.min(1, scrollY / (height * 0.55));
      const visible = scrollY > height * 0.65;
      nav.classList.toggle("scrolled", scrollY > 30);
      back.classList.toggle("visible", visible);
      back.tabIndex = visible ? 0 : -1;
      back.style.setProperty("--read", String(amount));
      frame.style.setProperty("--angle", 6 * (1 - reveal) + "deg");
      frame.style.setProperty("--scale", String(0.952 + 0.048 * reveal));
      links.forEach((link, i) => {
        const active =
          positions[i] <= marker && (positions[i + 1] ?? bottom) > marker;
        if (active) link.setAttribute("aria-current", "location");
        else link.removeAttribute("aria-current");
      });
    }
    function schedule() {
      if (!pending) pending = requestAnimationFrame(update);
    }
    update();
    window.addEventListener("scroll", schedule, { passive: true });
    window.addEventListener("resize", schedule);
    return () => {
      cancelAnimationFrame(pending);
      window.removeEventListener("scroll", schedule);
      window.removeEventListener("resize", schedule);
    };
  }, []);
  return (
    <>
      <canvas className="ambient" aria-hidden="true" ref={canvas} />
      <a
        ref={top}
        href="#top"
        className="to-top"
        aria-label={topLabel}
        tabIndex={-1}
      >
        <svg aria-hidden="true" viewBox="0 0 44 44">
          <circle cx="22" cy="22" r="20" pathLength="1" />
        </svg>
        <ArrowUp size={18} />
      </a>
    </>
  );
}
