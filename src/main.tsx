import React, { useEffect, useState, useRef } from "react";
import { createRoot } from "react-dom/client";
import QRCode from "qrcode";
import {
  LayoutDashboard,
  ScanLine,
  Video,
  History,
  PenTool,
  Workflow,
  Wrench,
  Settings2,
  FolderOpen,
  HardDrive,
  RefreshCw,
  ChevronRight,
  AlertTriangle,
  Copy,
  Trash2,
  ClipboardPlus,
  Plus,
  Monitor,
  ArrowUpRight,
} from "lucide-react";
import {
  call,
  events,
  toast,
  size,
  duration,
  type Clock,
  type Source,
  type Init,
  type Library,
  type Settings,
  type Entry,
  type T,
  nameOf,
} from "./api";
import { Options } from "./Options";
import { UpdatePanel } from "./UpdatePanel";
import { Editor } from "./Editor";
import { LibraryPage } from "./Library";
import "@fontsource-variable/inter";
import "./style.css";
import "./v2.css";
function Tools({
  t,
  go,
  load,
  initial,
}: {
  t: T;
  go: (n: number) => void;
  load: () => void;
  initial: Init;
}) {
  const [value, input] = useState(""),
    [qr, image] = useState(""),
    [color, pick] = useState(""),
    [clips, list] = useState(initial.clips);
  async function update(index?: number) {
    initial.clips = await call<string[]>("clips", { index });
    list(initial.clips);
  }
  async function copy(text: string) {
    await call("text", { text });
    toast(t("Copiado", "Copied"));
  }
  return (
    <div className="tools">
      <section className="panel">
        <h3>{t("Ferramentas de imagem", "Image tools")}</h3>
        <p>
          {t(
            "Converta, redimensione ou consulte dimensões e tamanho no editor.",
            "Convert, resize or view dimensions and file size in the editor.",
          )}
        </p>
        <button onClick={load}>
          <PenTool />
          {t("Abrir imagem", "Open image")}
        </button>
        <button onClick={() => go(8)}>
          <HardDrive />
          {t("Analisar arquivos", "Analyze files")}
        </button>
      </section>
      <section className="panel">
        <h3>{t("Seletor de cor", "Color picker")}</h3>
        <p>
          {t(
            "Posicione o cursor sobre a cor em até 2,5 segundos.",
            "Place the pointer over the color within 2.5 seconds.",
          )}
        </p>
        <button onClick={async () => pick(await call("pick"))}>
          {t("Selecionar pixel", "Pick pixel")}
        </button>
        {color && (
          <button onClick={() => copy(color)}>
            <i style={{ background: color }} />
            {color}
            <Copy />
          </button>
        )}
      </section>
      <section className="panel">
        <h3>QR Code</h3>
        <div className="row">
          <input
            placeholder="URL / Text"
            value={value}
            onChange={(e) => {
              input(e.target.value);
              image("");
            }}
          />
          <button
            disabled={!value}
            onClick={async () =>
              image(await QRCode.toDataURL(value, { width: 512 }))
            }
          >
            {t("Gerar", "Generate")}
          </button>
        </div>
        {qr && (
          <>
            <img width={170} src={qr} />
            <button
              onClick={async () =>
                toast(
                  (await call<Entry>("save", { format: "png", data: qr })).path,
                )
              }
            >
              PNG <Plus />
            </button>
          </>
        )}
      </section>
      <section className="panel">
        <h3>{t("Área de transferência", "Clipboard")}</h3>
        <p>
          {t(
            "Só textos adicionados aqui ficam salvos localmente. Evite dados confidenciais.",
            "Only text added here is stored locally. Avoid sensitive content.",
          )}
        </p>
        <button onClick={() => update()}>
          <ClipboardPlus />
          {t("Guardar texto atual", "Keep current text")}
        </button>
        {clips.map((v, i) => (
          <div className="row clip" key={i}>
            <button onClick={() => copy(v)}>
              {v.slice(0, 35)}
              <Copy />
            </button>
            <button
              aria-label={t("Remover texto", "Remove text")}
              onClick={() => update(i)}
            >
              <Trash2 />
            </button>
          </div>
        ))}
      </section>
    </div>
  );
}
function App() {
  const [initial, init] = useState<Init>(),
    [db, setDB] = useState<Library>(),
    [page, go] = useState(0),
    [clock, time] = useState<Clock>(),
    [source, setSource] = useState<Source>(),
    [message, notify] = useState("");
  const sequence = useRef(0);
  const [refreshing, setRefreshing] = useState(false);
  const refresh = async () => {
    const n = ++sequence.current;
    setRefreshing(true);
    try {
      const next = await call<Library>("state");
      if (sequence.current === n) setDB(next);
    } finally {
      if (sequence.current === n) setRefreshing(false);
    }
  };
  useEffect(() => {
    document.documentElement.lang =
      initial?.settings.lang === "en" ? "en" : "pt-BR";
  }, [initial?.settings.lang]);
  async function edit(e: Entry) {
    setSource({
      src: await call("image", { key: e.id }),
      name: nameOf(e),
      bytes: e.bytes,
    });
    go(4);
  }
  async function load() {
    const im = await call<Source>("import");
    if (im) {
      setSource(im);
      go(4);
    }
  }
  useEffect(() => {
    call<Init>("init").then((i) => {
      init(i);
      if (i.clipWarning) toast(i.clipWarning);
    });
    refresh();
    events.add((e) => {
      switch (e.eventName) {
        case "clock":
          time(e);
          break;
        case "idle":
          time(undefined);
          break;
        case "page":
          go(e.page);
          break;
        case "toast":
          toast(e.message);
          break;
        case "changed":
          refresh();
          break;
        case "edit":
          edit(e.entry);
      }
    });
    window.addEventListener("toast", (e) => notify((e as CustomEvent).detail));
    window.addEventListener("focus", refresh);
  }, []);
  useEffect(() => {
    const h = setTimeout(() => notify(""), 4500);
    return () => clearTimeout(h);
  }, [message]);
  useEffect(() => {
    document.querySelector("main")?.scrollTo(0, 0);
    if (page === 3 || page === 8) refresh();
  }, [page]);
  if (!initial || !db)
    return (
      <div className="loading" role="status">
        <img src="/mark.svg" />
        {message || "SHEREX · Carregando…"}{" "}
        {message && (
          <button onClick={() => location.reload()}>Tentar novamente</button>
        )}
      </div>
    );
  const s = initial.settings,
    t: T = (a, b) => (s.lang === "pt" ? a : b);
  async function commit(settings: Settings) {
    const conflicts = await call<string[]>("config", { settings });
    init({ ...initial!, settings, conflicts });
    refresh();
  }
  const pages = [
    t("Visão geral", "Overview"),
    t("Captura", "Capture"),
    t("Gravador de tela", "Screen recorder"),
    t("Histórico", "History"),
    t("Editor de imagem", "Image editor"),
    t("Fluxos de trabalho", "Workflows"),
    t("Ferramentas", "Tools"),
    t("Configurações", "Settings"),
    t("Armazenamento", "Storage"),
  ];
  const icons = [
    LayoutDashboard,
    ScanLine,
    Video,
    History,
    PenTool,
    Workflow,
    Wrench,
    Settings2,
    HardDrive,
  ];
  const total = db.items.reduce((n, i) => n + Math.max(0, i.bytes), db.other),
    gb = total / 1073741824,
    limit = Math.max(0, ...[1, 5, 10, 28, s.limit].filter((n) => gb >= n));
  const old =
    s.days > 0 &&
    db.items.filter(
      (i) => i.bytes >= 0 && i.time < Date.now() - s.days * 86400000,
    ).length;
  const shoot = (mode: string) => call("capture", { mode, video: false });
  return (
    <div
      className={"app " + s.theme + " " + s.accent + (s.motion ? "" : " still")}
    >
      <aside>
        <div className="brand">
          <img src="/mark.svg" />
          SHEREX
        </div>
        <div className="group">{t("PRINCIPAL", "WORKSPACE")}</div>
        {icons.map((I, i) => (
          <React.Fragment key={i}>
            {i === 4 && (
              <div className="group">{t("PRODUTIVIDADE", "PRODUCTIVITY")}</div>
            )}
            {i === 7 && <div className="spacer" />}
            <button
              aria-current={page === i ? "page" : undefined}
              className={page === i ? "on" : ""}
              aria-label={pages[i]}
              title={
                [
                  pages[i],
                  [pages[i], s.keys[4]].join(" · "),
                  [pages[i], s.keys[3]].join(" · "),
                ][i] ?? pages[i]
              }
              onClick={() => {
                go(i);
                if (i === 3 && s.fun)
                  toast(
                    t("Tudo salvo neste dispositivo.", "Saved on this device."),
                  );
              }}
            >
              <I />
              {pages[i]}
              {i === 2 && clock && <i className="red" />}
              {i === 3 && <small className="push">{db.items.length}</small>}
            </button>
          </React.Fragment>
        ))}
        <div className="studio">
          KaduDev Studios <small>v{initial.version}</small>
        </div>
      </aside>
      <div className="workspace">
        <header>
          <Monitor />
          <small>SHEREX</small>
          <ChevronRight />
          <b>{pages[page]}</b>
          <div className="push row">
            <button
              className={clock ? "status live" : "status"}
              onClick={() => go(clock ? 2 : 7)}
            >
              <i />
              {clock
                ? (clock.paused ? "II " : "REC ") + duration(clock.seconds)
                : t("Pronto", "Ready")}
            </button>
            <button
              className="icon"
              title={t("Atualizar", "Refresh")}
              disabled={refreshing}
              aria-busy={refreshing}
              onClick={refresh}
            >
              <RefreshCw />
            </button>
            <button
              className="icon"
              title={s.folder}
              onClick={() => call("folder")}
            >
              <FolderOpen />
            </button>
          </div>
        </header>
        <main>
          <article>
            {page !== 0 && <h2>{pages[page]}</h2>}
            <UpdatePanel {...{ initial, page, t }} recording={!!clock} />
            {!!initial.conflicts.length && (
              <button className="warning" onClick={() => go(7)}>
                <AlertTriangle />
                {t("Atalhos indisponíveis", "Unavailable shortcuts")} ·{" "}
                {initial.conflicts.join(", ")} <ArrowUpRight />
              </button>
            )}
            {(page === 0 || page === 8) && limit > 0 && (
              <button className="warning" onClick={() => go(8)}>
                {s.fun && gb >= 28
                  ? t(
                      "Já guardei 28 GB. Vamos revisar?",
                      "I saved 28 GB. Time to review?",
                    )
                  : s.fun && limit === 1
                    ? t(
                        "A coleção está crescendo.",
                        "Your collection is growing.",
                      )
                    : t("Limite atingido", "Limit reached")}{" "}
                · {size(total)}
              </button>
            )}
            {!!old && (page === 0 || page === 3) && (
              <button className="warning" onClick={() => call("review")}>
                {t("Revisar para limpeza", "Review for cleanup")} · {old} &gt;{" "}
                {s.days} {t("dias", "days")}
              </button>
            )}
            {[0, 3, 8].includes(page) && (
              <LibraryPage
                key={page}
                {...{ page, db, s, t, go, edit, shoot }}
              />
            )}
            {[1, 2, 5, 7].includes(page) && (
              <Options key={page} {...{ page, initial, t, commit, clock }} />
            )}
            <div hidden={page !== 4}>
              <Editor source={source} load={load} t={t} format={s.format} />
            </div>
            {page === 6 && <Tools {...{ t, go, load, initial }} />}
          </article>
        </main>
      </div>
      {message && (
        <button className="toast" onClick={() => notify("")} role="status">
          <img src="/mark.svg" />
          {message}
        </button>
      )}
    </div>
  );
}
createRoot(document.getElementById("root")!).render(<App />);
