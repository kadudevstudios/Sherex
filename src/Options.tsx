import { useState, useEffect } from "react";
import {
  FolderOpen,
  Save,
  RotateCcw,
  Monitor,
  AppWindow,
  ScanLine,
  Mouse,
  Square,
  Pause,
  Play,
  Trash2,
  CircleDot,
  MonitorDot,
} from "lucide-react";
import {
  call,
  duration,
  size,
  toast,
  type Clock,
  type Settings,
  type Init,
  type T,
} from "./api";
type Device = { id: string; name: string };
type Props = {
  page: number;
  initial: Init;
  t: T;
  commit: (s: Settings) => Promise<void>;
  clock?: Clock;
};
export function Options({ page, initial, t, commit, clock }: Props) {
  const [s, set] = useState(initial.settings),
    [mode, pick] = useState("all"),
    [devices, audio] = useState<{ mic: Device[]; sound: Device[] }>({
      mic: [],
      sound: [],
    });
  const [installed, detect] = useState<boolean>();
  useEffect(() => {
    if (page === 2) call<boolean>("encoderStatus").then(detect);
  }, [page]);
  const [loaded, setLoaded] = useState(false),
    [screens, setScreens] = useState(initial.screens),
    [pending, setPending] = useState(false);
  const missing = (["mic", "sound"] as const).filter(
    (k) => s[k] && !devices[k].some((d) => d.id === s[k]),
  );
  const settings = page === 7,
    video = page === 2,
    capture = page === 1,
    flow = page === 5;
  useEffect(() => {
    if (video || settings)
      call<typeof devices>("audio")
        .then((d) => {
          audio(d);
          setLoaded(true);
        })
        .catch((e) => {
          setLoaded(true);
          toast(e.message);
        });
    if (video || capture) {
      const refresh = () => call<Init["screens"]>("screens").then(setScreens);
      refresh();
      window.addEventListener("focus", refresh);
      return () => window.removeEventListener("focus", refresh);
    }
  }, []);
  function update(k: keyof Settings, v: unknown) {
    set({ ...s, [k]: v });
  }
  function field(
    k: keyof Settings,
    label: string,
    options?: (string | number | [string | number, string])[],
  ) {
    const value = s[k];
    return (
      <label>
        <span>{label}</span>
        {typeof value === "boolean" ? (
          <input
            type="checkbox"
            checked={value}
            onChange={(e) => update(k, e.target.checked)}
          />
        ) : options ? (
          <select
            value={String(value)}
            onChange={(e) =>
              update(
                k,
                typeof value === "number"
                  ? Number(e.target.value)
                  : e.target.value,
              )
            }
          >
            {options.map((op) => {
              const [v, l] = Array.isArray(op) ? op : [op, op];
              return (
                <option key={v} value={v}>
                  {l}
                </option>
              );
            })}
          </select>
        ) : (
          <input
            type={typeof value === "number" ? "number" : "text"}
            value={String(value)}
            onChange={(e) =>
              update(
                k,
                typeof value === "number"
                  ? Number(e.target.value)
                  : e.target.value,
              )
            }
          />
        )}
      </label>
    );
  }
  const modes = [
    ["all", Monitor, t("Tela inteira", "All screens")],
    ["region", ScanLine, t("Região", "Region")],
    ["active", AppWindow, t("Janela ativa", "Active window")],
    ...(!video ? [["scroll", Mouse, t("Rolagem", "Scrolling")] as const] : []),
    ...screens.map(
      (m, i) =>
        [
          String(i),
          MonitorDot,
          "Monitor " + (i + 1) + " · " + m.w + "×" + m.h,
        ] as const,
    ),
  ] as const;
  async function run() {
    if (pending) return;
    setPending(true);
    try {
      await commit(s);
      await call("capture", { mode, video });
    } finally {
      setPending(false);
    }
  }
  if (video && clock)
    return (
      <section className="panel center">
        <CircleDot color="#ff6b00" size={44} />
        <h1>{duration(clock.seconds)}</h1>
        <p>
          {clock.ending
            ? t("Finalizando…", "Finishing…")
            : clock.paused
              ? t("Em pausa", "Paused")
              : "REC"}{" "}
          · {s.video.toUpperCase()} · {s.fps} FPS ·{" "}
          {clock.gpu ? "NVENC" : "CPU"}{" "}
          {s.video !== "gif"
            ? " · ≈ " + size(clock.seconds * s.rate * 125)
            : ""}
        </p>
        <div className="row">
          <button disabled={clock.ending} onClick={() => call("pause")}>
            {clock.paused ? <Play /> : <Pause />}
            {clock.paused ? t("Retomar", "Resume") : t("Pausar", "Pause")}
          </button>
          <button
            disabled={clock.ending}
            className="primary"
            onClick={() => call("stop")}
          >
            <Square />
            {t("Parar e salvar", "Stop and save")}
          </button>
          <button disabled={clock.ending} onClick={() => call("cancel")}>
            <Trash2 />
            {t("Descartar", "Discard")}
          </button>
        </div>
      </section>
    );
  return (
    <div className="options">
      {(capture || video) && (
        <>
          <h3>{t("Área da tela", "Screen area")}</h3>
          <div className="modes">
            {modes.map(([id, Icon, label]) => (
              <button
                key={id}
                aria-pressed={id === mode}
                className={id === mode ? "chosen" : ""}
                onClick={() => pick(id)}
              >
                <Icon />
                {label}
              </button>
            ))}
          </div>
          <p>
            {mode === "region"
              ? t(
                  "Arraste e pressione Enter para confirmar, Z para ampliar ou Esc para cancelar.",
                  "Drag and press Enter to confirm, Z to zoom or Esc to cancel.",
                )
              : mode === "active"
                ? t(
                    "Usa os limites visíveis da janela em foco após o atraso. Não acompanha o movimento.",
                    "Uses visible foreground bounds after the delay. Does not track movement.",
                  )
                : mode === "scroll"
                  ? t(
                      "Selecione só a área rolável. Mova o mouse para interromper. Até 12 passos.",
                      "Select scrolling content only. Move the mouse to stop. Up to 12 steps.",
                    )
                  : video
                    ? t(
                        "Clique no cronômetro para abrir os controles. Use o atalho ou a bandeja para parar.",
                        "Click the timer for controls. Use the shortcut or tray menu to stop.",
                      )
                    : t(
                        "O painel se oculta durante a captura.",
                        "This panel hides during capture.",
                      )}
          </p>
        </>
      )}
      {settings && (
        <>
          <h3>{t("Geral", "General")}</h3>
          <section className="fields">
            {field("lang", t("Idioma", "Language"), [
              ["pt", "Português (Brasil)"],
              ["en", "English"],
            ])}
            {field("theme", t("Tema", "Theme"), [
              ["dark", t("Escuro", "Dark")],
              ["light", t("Claro", "Light")],
            ])}
            {field("startup", t("Iniciar com Windows", "Launch at login"))}
            {field("accent", t("Cor de destaque", "Accent"), [
              ["ember", t("Laranja", "Ember")],
              ["mint", t("Menta", "Mint")],
              ["iris", t("Íris", "Iris")],
            ])}
            {field("motion", t("Animações", "Motion"))}
            {field(
              "autoUpdates",
              t("Buscar atualizações no GitHub", "Check GitHub for updates"),
            )}
            {field("tray", t("Fechar para a bandeja", "Close to tray"))}
            {field(
              "minimize",
              t("Minimizar para a bandeja", "Minimize to tray"),
            )}
            {field(
              "fun",
              t("Personalidade SHEREX", "Enable Sherex Personality"),
            )}
          </section>
        </>
      )}
      {!video && (
        <>
          <h3>
            {flow
              ? t("Após capturar", "After capture")
              : t("Imagens", "Images")}
          </h3>
          <section className="fields">
            {field("format", t("Formato", "Format"), ["png", "jpg", "webp"])}
            {field(
              "quality",
              t("Qualidade JPEG / WebP · 1–100", "JPEG / WebP quality · 1–100"),
            )}
            {field("after", t("Fluxo", "Workflow"), [
              ["save", t("Salvar", "Save")],
              ["copy", t("Salvar e copiar", "Save and copy")],
              ["edit", t("Salvar e editar", "Save and edit")],
              ["folder", t("Salvar e abrir pasta", "Save and open folder")],
            ])}
          </section>
        </>
      )}
      {(capture || video) && mode === "region" && (
        <p>
          {t(
            "Na seleção, W enquadra a janela e M o monitor. Setas movem, Shift redimensiona e Ctrl ajusta em 10 px.",
            "In selection, W frames the window and M the monitor. Arrows move, Shift resizes and Ctrl steps by 10 px.",
          )}
        </p>
      )}
      {video && installed !== undefined && (
        <div className="panel row">
          <b>FFmpeg</b>
          {installed ? (
            t("Disponível", "Available")
          ) : (
            <>
              <small>Gyan 9.0.2 full · SHA-256</small>
              <button onClick={() => call("encoderSite")}>
                {t("Baixar", "Download")}
              </button>
              <button
                onClick={async () => {
                  if (await call<boolean>("encoderSetup")) detect(true);
                }}
              >
                {t("Selecionar ffmpeg.exe", "Select ffmpeg.exe")}
              </button>
            </>
          )}
        </div>
      )}
      {(video || settings) && (
        <>
          <h3>{t("Gravação", "Recording")}</h3>
          <section className="fields">
            {field("video", t("Formato e codec", "Format and codec"), [
              ["mp4", "MP4 · H.264"],
              ["webm", "WebM · VP9"],
              ["gif", "GIF"],
            ])}
            {s.video === "mp4" &&
              field("encoder", t("Codificação", "Encoding"), [
                ["cpu", "CPU · x264"],
                ["nvenc", "NVIDIA NVENC → CPU"],
              ])}
            {field("fps", "FPS", [15, 24, 30, 60])}
            {field("width", t("Largura", "Width"), [
              [0, t("Original", "Source")],
              1280,
              1920,
              2560,
            ])}
            {s.video !== "gif" && (
              <>
                {field("rate", t("Qualidade · kbps", "Quality · kbps"))}
                {(["mic", "sound"] as const).map((k) => (
                  <div key={k}>
                    {field(
                      k,
                      k === "mic"
                        ? t("Microfone", "Microphone")
                        : t("Áudio do sistema", "System audio"),
                      [
                        ["", t("Desligado", "Off")],
                        ...(missing.includes(k)
                          ? [
                              [s[k], t("Indisponível", "Unavailable")] as [
                                string,
                                string,
                              ],
                            ]
                          : []),
                        ...devices[k].map(
                          (d) => [d.id, d.name] as [string, string],
                        ),
                      ],
                    )}
                  </div>
                ))}
              </>
            )}
          </section>
        </>
      )}
      {(video || settings) &&
        s.video !== "gif" &&
        (!loaded ? (
          <p role="status">
            {t("Consultando dispositivos…", "Loading devices…")}
          </p>
        ) : missing.length ? (
          <p role="alert">
            {t(
              "Dispositivo desconectado. Selecione outro ou desligue o áudio.",
              "Device disconnected. Select another device or disable audio.",
            )}
          </p>
        ) : !devices.mic.length || !devices.sound.length ? (
          <p>
            {t(
              "Sem dispositivo de áudio disponível para",
              "No audio device available for",
            )}{" "}
            {(!devices.mic.length ? "MIC " : "") +
              (!devices.sound.length ? "OUT" : "")}
          </p>
        ) : null)}
      <h3>{t("Destino", "Destination")}</h3>
      <section className="fields">
        {field("prefix", t("Prefixo do arquivo", "File prefix"))}
        {!flow && (
          <div>
            <div className="row">
              {field("delay", t("Atraso (s)", "Delay (s)"))}
              {[0, 3, 5, 10].map((n) => (
                <button key={n} onClick={() => update("delay", n)}>
                  {n}s
                </button>
              ))}
            </div>
          </div>
        )}
        <button
          className="path"
          onClick={async () => {
            const folder = await call<string>("browse");
            if (folder) update("folder", folder);
          }}
        >
          <FolderOpen />
          {s.folder}
        </button>
        <small>
          {s.prefix}_YYYYMMDD_HHMMSS_mmm_id.{video ? s.video : s.format}
        </small>
      </section>
      {settings && (
        <>
          <h3>{t("Armazenamento", "Storage")}</h3>
          <section className="fields">
            {field(
              "limit",
              t("Alerta personalizado (GB)", "Custom alert (GB)"),
            )}
            {field(
              "days",
              t(
                "Sugerir limpeza após dias (0 desativa)",
                "Review after days (0 disables)",
              ),
            )}
          </section>
          <h3>{t("Atalhos globais", "Global shortcuts")}</h3>
          <section className="fields">
            {[
              t("Região", "Region"),
              t("Tela inteira", "All screens"),
              t("Janela ativa", "Active window"),
              t("Gravar / Parar", "Record / Stop"),
              t("Painel de captura", "Capture panel"),
            ].map((label, i) => (
              <label key={i}>
                <span>{label}</span>
                <input
                  value={s.keys[i]}
                  onChange={(e) =>
                    update(
                      "keys",
                      s.keys.map((v, j) => (j === i ? e.target.value : v)),
                    )
                  }
                />
              </label>
            ))}
            <button
              onClick={() =>
                update("keys", [
                  "PrintScreen",
                  "Control+PrintScreen",
                  "Alt+PrintScreen",
                  "Control+Shift+R",
                  "Control+Shift+S",
                ])
              }
            >
              <RotateCcw />
              {t("Restaurar padrões", "Restore defaults")}
            </button>
          </section>
          <p>{t("Exemplo", "Example")} · Ctrl+Shift+F9</p>
          <h3>{t("Sobre", "About")}</h3>
          <section className="fields">
            <div>
              <b>SHEREX {initial.version} · THE SCREEN EATER.</b>
              <p>
                Developed by KaduDev Studios.
                <br />
                Copyright © 2026 KaduDev Studios.
              </p>
              <small>
                {t("Software proprietário", "Proprietary software")} · FFmpeg
                {t("opcional", "optional")} · Lucide · Inter
              </small>
            </div>
            <button onClick={() => call("website")}>
              {t("Site oficial do SHEREX", "Official SHEREX website")} ↗
            </button>
            {field("link", t("Link pessoal (HTTPS)", "Personal link (HTTPS)"))}
            {initial.settings.link && (
              <button onClick={() => call("link")}>
                {t("Abrir link pessoal", "Open personal link")} ↗
              </button>
            )}
          </section>
        </>
      )}
      <div className="row sticky">
        <button
          onClick={async () => {
            await commit(s);
            toast(t("Preferências salvas", "Preferences saved"));
          }}
        >
          <Save />
          {t("Salvar ajustes", "Save settings")}
        </button>
        {(capture || video) && (
          <button
            className="primary"
            disabled={
              pending ||
              !modes.some((m) => m[0] === mode) ||
              (video && installed === false) ||
              (video && s.video !== "gif" && missing.length > 0)
            }
            onClick={run}
          >
            {video ? <CircleDot /> : <ScanLine />}
            {video
              ? t("Iniciar gravação", "Start recording")
              : t("Capturar", "Capture")}
          </button>
        )}
      </div>
    </div>
  );
}
