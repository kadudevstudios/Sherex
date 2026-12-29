import { useState, useEffect, useRef } from "react";
import {
  ArrowUpRight,
  ArrowRight,
  ChevronDown,
  Globe2,
  Download,
  Menu,
  X,
  Scan,
  Video,
  PenTool,
  History,
  HardDrive,
  Workflow,
  Keyboard,
  Maximize2,
  ChevronLeft,
  ChevronRight,
  FileArchive,
  Minus,
  Square,
  Play,
  Pause,
  ZoomIn,
  ZoomOut,
} from "lucide-react";
import { Motion } from "./Motion";
import { Signal, Git, Windows, Eater } from "./Art";

const studio = "https://github.com/kadudevstudios";
const repo = studio + "/Sherex";
const releases = repo + "/releases";
const version = "2.0.0-alpha.1";
const tag = "v" + version;
const files = releases + "/download/" + tag + "/";
const installer = files + "Sherex-Setup.exe";
const source = repo + "/archive/refs/tags/" + tag + ".zip";
const notes = releases + "/tag/" + tag;
function Brand() {
  return (
    <a className="brand" href="#top">
      <img src="/mark.svg" width="34" height="34" alt="" />
      SHEREX
    </a>
  );
}
export default function App({ pt }: { pt: boolean }) {
  const t = (en: string, br: string) => (pt ? br : en);
  const [menu, setMenu] = useState(false),
    [language, setLanguage] = useState(false),
    [shot, select] = useState(0);
  const [paused, setPaused] = useState(false);
  const motionLabel = paused
    ? t("Play background", "Animar fundo")
    : t("Pause background", "Pausar fundo");
  const [actual, setActual] = useState(false);
  const zoom = useRef<HTMLDialogElement>(null);
  const privacy = useRef<HTMLDialogElement>(null);
  const header = useRef<HTMLElement>(null);
  const shots = pt
    ? [
        "Visão geral",
        "Captura",
        "Gravador",
        "Histórico",
        "Editor",
        "Camadas",
        "OCR local",
        "Personalização",
        "Ferramentas",
        "Fluxos de trabalho",
      ]
    : [
        "Overview",
        "Capture",
        "Recorder",
        "History",
        "Editor",
        "Layers",
        "Local OCR",
        "Personalization",
        "Tools",
        "Workflows",
      ];
  const path = (i: number) => "/" + (pt ? "pt" : "en") + "-" + i + ".png";
  const step = (n: number) =>
    select((i) => (i + shots.length + n) % shots.length);
  const close = () => {
    setMenu(false);
    setLanguage(false);
  };
  useEffect(() => {
    function escape(e: KeyboardEvent) {
      if (e.key === "Escape") close();
    }
    function outside(e: Event) {
      if (!header.current?.contains(e.target as Node)) close();
    }
    document.addEventListener("keydown", escape);
    document.addEventListener("pointerdown", outside);
    const observer = new IntersectionObserver((entries) =>
      entries.forEach((entry) => {
        if (entry.isIntersecting) {
          entry.target.classList.add("in");
          observer.unobserve(entry.target);
        }
      }),
    );
    document
      .querySelectorAll(
        ".reveal, .block h2, .gallery, .change, .download .actions",
      )
      .forEach((el) => observer.observe(el));
    return () => {
      observer.disconnect();
      document.removeEventListener("keydown", escape);
      document.removeEventListener("pointerdown", outside);
    };
  }, []);
  const nav = (
    <>
      <a href="#features">{t("Features", "Recursos")}</a>
      <a href="#screenshots">{t("Screenshots", "Telas")}</a>
      <a href="#changelog">{t("Changelog", "Novidades")}</a>
      <a href={repo}>
        GitHub <ArrowUpRight size={14} />
      </a>
    </>
  );
  const features = [
    [
      Scan,
      t("Capture & OCR", "Captura e OCR"),
      t(
        "Select a region and extract text with Windows OCR. Review it before copying.",
        "Selecione uma região e extraia o texto com o OCR do Windows. Revise antes de copiar.",
      ),
    ],
    [
      Video,
      t("Screen recording", "Gravação de tela"),
      t(
        "Record MP4, WebM or GIF with FFmpeg. Choose x264 or NVIDIA NVENC for MP4.",
        "Grave em MP4, WebM ou GIF com FFmpeg. Para MP4, escolha x264 ou NVIDIA NVENC.",
      ),
    ],
    [
      PenTool,
      t("Text layers", "Camadas de texto"),
      t(
        "Stack up to 16 text layers. Adjust opacity, add a gradient and export a copy.",
        "Combine até 16 camadas de texto. Ajuste a opacidade, escolha um fundo e exporte uma cópia.",
      ),
    ],
    [
      History,
      t("Favorites & collections", "Favoritos e coleções"),
      t(
        "Star your best shots, group them in collections and filter your local history.",
        "Marque favoritos, agrupe capturas em coleções e filtre o histórico local.",
      ),
    ],
    [
      HardDrive,
      t("Local library", "Biblioteca local"),
      t(
        "Review disk usage by file type. Your Alpha library stays separate from Preview.",
        "Veja o espaço usado por tipo de arquivo. A Alpha mantém sua biblioteca separada da Preview.",
      ),
    ],
    [
      Workflow,
      t("Workflows", "Fluxos de trabalho"),
      t(
        "Choose where to save and what happens after a capture. Copy, edit or open the folder.",
        "Defina onde salvar e o que fazer após capturar. Copie, edite ou abra a pasta.",
      ),
    ],
    [
      Keyboard,
      t("Precise selection", "Seleção precisa"),
      t(
        "Press W for the active window or M for a monitor. Use the arrow keys to fine-tune the frame.",
        "Use W para enquadrar a janela ou M para o monitor. Ajuste a seleção com as setas.",
      ),
    ],
    [
      Windows,
      t("Make it yours", "Do seu jeito"),
      t(
        "Switch between light and dark. Choose Ember, Mint or Iris, adjust motion and meet the mascot.",
        "Alterne entre claro e escuro. Escolha laranja, menta ou íris, ajuste as animações e conheça o mascote.",
      ),
    ],
  ] as const;
  const changes = [
    [
      version,
      t("The first SHEREX 2 Alpha", "Primeira Alpha do SHEREX 2"),
      t(
        "Local OCR, text layers, favorites, collections and NVIDIA encoding. The new Alpha channel keeps the previous installation folder for recovery.",
        "OCR local, camadas de texto, favoritos, coleções e codificação NVIDIA. O novo canal Alpha guarda a pasta da instalação anterior para recuperação.",
      ),
    ],
    [
      "1.0.0-rc.2",
      t("GitHub updates", "Atualizações pelo GitHub"),
      t(
        "Get notified about new releases and verify the installer before restarting.",
        "Receba avisos de novas versões e confira o instalador antes de reiniciar.",
      ),
    ],
    [
      "1.0.0-rc.1",
      t("Release candidate", "Versão candidata"),
      t(
        "A Windows preview for testing capture, recording and local editing.",
        "Prévia para Windows com captura, gravação e edição local.",
      ),
    ],
  ];
  const download = t("Download", "Baixar");
  const full = t("Expand screenshot", "Ampliar tela");
  const exit = t("Close", "Fechar");
  const arrows = (
    <>
      <button
        onClick={() => step(-1)}
        aria-label={t("Previous screenshot", "Tela anterior")}
      >
        <ChevronLeft />
      </button>
      <button
        onClick={() => step(1)}
        aria-label={t("Next screenshot", "Próxima tela")}
      >
        <ChevronRight />
      </button>
    </>
  );
  return (
    <>
      <a className="skip" href="#main">
        {t("Skip to content", "Ir ao conteúdo")}
      </a>
      <Motion paused={paused} topLabel={t("Back to top", "Voltar ao topo")} />
      <header ref={header}>
        <div className="wrap bar">
          <Brand />
          <nav className={menu ? "open" : ""} onClick={close}>
            {nav}
          </nav>
          <div className="tools">
            <div className="lang">
              <button
                aria-label={t("EN · Language", "PT · Idioma")}
                aria-expanded={language}
                onClick={() => {
                  setLanguage(!language);
                  setMenu(false);
                }}
              >
                <Globe2 size={17} />
                {pt ? "PT" : "EN"}
                <ChevronDown size={14} />
              </button>
              {language && (
                <div className="choices" onClick={close}>
                  <a lang="en" href={"/" + location.hash}>
                    English
                  </a>
                  <a lang="pt-BR" href={"/pt-br/" + location.hash}>
                    Português (BR)
                  </a>
                </div>
              )}
            </div>
            <a className="btn small" href="#download" onClick={close}>
              <Download size={16} />
              {download}
            </a>
            <button
              className="hamburger"
              aria-label="Menu"
              aria-expanded={menu}
              onClick={() => {
                setMenu(!menu);
                setLanguage(false);
              }}
            >
              {menu ? <X /> : <Menu />}
            </button>
          </div>
        </div>
      </header>
      <main id="main">
        <section className={paused ? "intro paused" : "intro"} id="top">
          <Signal />
          <button
            className="wave-control"
            aria-label={motionLabel}
            title={motionLabel}
            onClick={() => setPaused(!paused)}
          >
            {paused ? <Play size={14} /> : <Pause size={14} />}
          </button>
          <div className="headline">
            <div className="eyebrow">THE SCREEN EATER · V2 ALPHA</div>
            <h1>
              <span>
                SHEREX<span className="dot">.</span>
              </span>
            </h1>
            <p className="slogan">
              {t("Your screen.", "Sua tela.")}{" "}
              <em>{t("Our hunger.", "Nossa fome.")}</em>
            </p>
            <p className="deck">
              {t(
                "Capture your screen, extract text and edit in layers. Record with NVIDIA NVENC and organize your favorites in one local library.",
                "Capture a tela, extraia textos e edite em camadas. Grave com NVIDIA NVENC e organize seus favoritos na biblioteca local.",
              )}
            </p>
            <div className="actions">
              <a className="btn primary" href={installer}>
                <Windows />
                {t("Download for Windows", "Baixar para Windows")}
              </a>
              <a className="btn" href={notes}>
                <Git />
                {t("Release notes", "Notas da versão")}
              </a>
            </div>
            <div className="note">
              {tag} <i /> Windows x64 <i /> {t("83.93 MB", "83,93 MB")}
            </div>
          </div>
          <a
            className="window"
            href="#screenshots"
            aria-label={t(
              "SHEREX 2 Alpha · Explore screenshots",
              "SHEREX 2 Alpha · Ver telas do aplicativo",
            )}
          >
            <div className="titlebar" aria-hidden="true">
              <img width="16" height="16" src="/mark.svg" alt="" />
              SHEREX 2 Alpha <Minus />
              <Square />
              <X />
            </div>
            <img
              className="screen"
              width="1440"
              height="922"
              fetchPriority="high"
              src={path(0)}
              alt={shots[0] + " · SHEREX " + tag}
            />
          </a>
        </section>
        <section className="wrap block" id="features">
          <div className="label">{t("Features", "Recursos")}</div>
          <h2>
            {t(
              "From first click to final cut",
              "Do primeiro clique ao corte final",
            )}
            <em>.</em>
          </h2>
          <div className="grid">
            {features.map(([Icon, title, body], i) => (
              <article
                className="reveal"
                key={title}
                onPointerMove={(e) => {
                  if (e.pointerType !== "mouse") return;
                  const card = e.currentTarget;
                  const box = card.getBoundingClientRect();
                  card.style.setProperty(
                    "--px",
                    ((e.clientX - box.left) / box.width) * 100 + "%",
                  );
                  card.style.setProperty(
                    "--py",
                    ((e.clientY - box.top) / box.height) * 100 + "%",
                  );
                }}
              >
                <div>
                  <Icon />
                  <small>0{i + 1}</small>
                </div>
                <h3>{title}</h3>
                <p>{body}</p>
              </article>
            ))}
          </div>
        </section>
        <section id="screenshots" className="show">
          <div className="wrap block">
            <div className="label">
              {t("Screenshots", "Telas")} / {tag}
            </div>
            <h2>
              {t("Inside SHEREX", "Por dentro do SHEREX")}
              <em>.</em>
            </h2>
            <div className="gallery">
              <div className="tabs">
                {shots.map((name, i) => (
                  <button
                    key={name}
                    aria-pressed={shot === i}
                    onClick={() => select(i)}
                  >
                    {name}
                    <ArrowRight size={17} />
                  </button>
                ))}
              </div>
              <div>
                <button
                  className="picture"
                  aria-label={full + " · " + shots[shot]}
                  onClick={() => zoom.current?.showModal()}
                >
                  <img
                    className="screen"
                    loading="lazy"
                    width="1440"
                    height="922"
                    key={shot}
                    src={path(shot)}
                    alt={shots[shot]}
                  />
                  <Maximize2 />
                </button>
                <div className="caption">
                  <span aria-live="polite">
                    {String(shot + 1).padStart(2, "0")} / {shots.length} ·{" "}
                    {shots[shot]}
                  </span>
                  {arrows}
                </div>
              </div>
            </div>
            <p className="fine">
              {t(
                "Actual app screens with sample files.",
                "Telas reais do aplicativo com arquivos de exemplo.",
              )}
            </p>
            <dialog
              ref={zoom}
              onClose={() => setActual(false)}
              aria-label={full}
              onKeyDown={(e) => {
                if (e.key === "ArrowLeft") step(-1);
                if (e.key === "ArrowRight") step(1);
              }}
              onClick={(e) => {
                if (e.target === e.currentTarget) zoom.current?.close();
              }}
            >
              <div className="caption">
                <span aria-live="polite">{shots[shot]}</span>
                {arrows}
                <button
                  aria-label={t("Actual size", "Tamanho real")}
                  aria-pressed={actual}
                  onClick={() => setActual(!actual)}
                >
                  {actual ? <ZoomOut /> : <ZoomIn />}
                </button>
                <button aria-label={exit} onClick={() => zoom.current?.close()}>
                  <X />
                </button>
              </div>
              <div
                className={actual ? "pan actual" : "pan"}
                tabIndex={actual ? 0 : undefined}
              >
                <img
                  className="big"
                  loading="lazy"
                  key={shot}
                  src={path(shot)}
                  alt={shots[shot]}
                />
              </div>
            </dialog>
          </div>
        </section>
        <section className="wrap joke reveal">
          <div>
            <div className="label">The screen eater</div>
            <h2>
              {t("WHO’S EATING 28 GIGABYTES?", "QUEM TÁ COMENDO 28 GIGABYTES?")}
              <br />
              <em>{t("IT’S SHEREX!", "É O SHEREX!")}</em>
            </h2>
            <p>
              {t(
                "One more screenshot? The storage monitor is keeping score.",
                "Só mais uma captura? O monitor de armazenamento está de olho.",
              )}
            </p>
          </div>
          <Eater />
        </section>
        <section id="changelog" className="wrap block">
          <div className="label">{t("Changelog", "Histórico de versões")}</div>
          <h2>
            {t("What’s new", "Novidades")}
            <em>.</em>
          </h2>
          {changes.map(([version, title, body]) => (
            <a
              className="change"
              key={version}
              href={releases + "/tag/v" + version}
            >
              <strong>SHEREX {version}</strong>
              <div>
                <b>{title}</b>
                <p>{body}</p>
              </div>
              <ArrowUpRight />
            </a>
          ))}
          <a className="more" href={releases}>
            {t("All GitHub releases", "Todas as versões no GitHub")}{" "}
            <ArrowUpRight size={16} />
          </a>
        </section>
        <section className="download" id="download">
          <div className="wrap block">
            <div className="label">
              <Windows /> Windows x64
            </div>
            <h2>
              {download} SHEREX<em>.</em>
            </h2>
            <p>
              {tag} ·{" "}
              {t(
                "83.93 MB · Unsigned pre-release",
                "83,93 MB · Pré-lançamento sem assinatura digital",
              )}
            </p>
            <div className="actions">
              <a className="btn primary" href={installer}>
                <Download /> {t("Download installer", "Baixar instalador")}
              </a>
              <a className="btn" href={source}>
                <FileArchive size={19} />
                {t("Download Source Code", "Baixar código-fonte")}
              </a>
              <a className="btn" href={notes}>
                <Git />
                {t("GitHub release", "Versão no GitHub")}
              </a>
            </div>
            <div className="requirements">
              <p>
                {t(
                  "Tested on Windows 11 x64. Requires WebView2. Install Alpha manually alongside Preview.",
                  "Testado no Windows 11 x64. Requer WebView2. Instale a Alpha manualmente ao lado da Preview.",
                )}
              </p>
              <p>
                {t(
                  "Recording requires a separate FFmpeg installation. Capture, OCR and editing work without it.",
                  "Para gravar, instale o FFmpeg separadamente. Captura, OCR e edição funcionam sem ele.",
                )}
              </p>
              <div className="resources">
                <a href={files + "Recording.txt"}>
                  {t("FFmpeg setup", "Configurar FFmpeg")}{" "}
                  <ArrowUpRight size={15} />
                </a>
                <a href={files + "SHA256SUMS.txt"}>
                  {t("Verify SHA-256", "Conferir SHA-256")}{" "}
                  <ArrowUpRight size={15} />
                </a>
              </div>
            </div>
          </div>
        </section>
      </main>
      <footer className="wrap">
        <div>
          <Brand />
          <a href="#features">{t("Features", "Recursos")}</a>
          <a href={repo}>GitHub</a>
          <a href={releases}>{t("Releases", "Versões")}</a>
          <a href={repo + "/tree/" + tag + "#readme"}>
            {t("Documentation", "Documentação")}
          </a>
          <button onClick={() => privacy.current?.showModal()}>
            {t("Privacy", "Privacidade")}
          </button>
          <a href={studio}>KaduDev Studios</a>
        </div>
        <div>
          <span>
            {t(
              "SHEREX is proudly developed by KaduDev Studios.",
              "SHEREX é desenvolvido com orgulho pela KaduDev Studios.",
            )}
          </span>
          <span>Copyright © 2026 KaduDev Studios.</span>
        </div>
      </footer>
      <dialog ref={privacy} aria-labelledby="privacy-title" className="privacy">
        <div className="caption">
          <h3 id="privacy-title">{t("Privacy", "Privacidade")}</h3>
          <button aria-label={exit} onClick={() => privacy.current?.close()}>
            <X />
          </button>
        </div>
        <p>
          {t(
            "This site uses no analytics or tracking cookies. The hosting provider may log requests. GitHub handles repository visits and downloads.",
            "Este site não usa análises de tráfego ou cookies de rastreamento. O provedor de hospedagem pode registrar acessos. O GitHub processa visitas ao repositório e downloads.",
          )}
        </p>
        <p>
          {t(
            "SHEREX stores captures and history locally. A synced folder can upload files through your sync provider.",
            "O SHEREX armazena capturas e histórico localmente. Uma pasta sincronizada pode enviar arquivos pelo serviço de sincronização escolhido.",
          )}
        </p>
        <a className="more" href={repo + "/blob/" + tag + "/SECURITY.md"}>
          {t("Security", "Segurança")} <ArrowUpRight />
        </a>
      </dialog>
    </>
  );
}
