import { ReadText, Scout } from "./Focus";
import { memo, useState, useEffect, useRef } from "react";
import {
  Image,
  Star,
  Film,
  FolderOpen,
  Clock3,
  HardDrive,
  ArrowUpRight,
  ScanLine,
  Video,
  History,
  Copy,
  Pencil,
  Trash2,
  Download,
  ExternalLink,
  LayoutGrid,
  List,
  Search,
  X,
  FilePenLine,
  Images,
  ChevronRight,
} from "lucide-react";
import {
  call,
  duration,
  nameOf,
  size,
  toast,
  type Entry,
  type T,
  type Library,
  type Settings,
} from "./api";
type Props = {
  db: Library;
  s: Settings;
  t: T;
  go: (i: number) => void;
  edit: (e: Entry) => void;
  shoot: (m: string) => void;
};
function Thumb({ entry }: { entry: Entry }) {
  const ref = useRef<HTMLImageElement>(null);
  useEffect(() => {
    const img = ref.current!;
    const observer = new IntersectionObserver(
      (rows) => {
        if (rows[0].isIntersecting) {
          observer.disconnect();
          call<string>("thumb", { key: entry.id }).then((data) => {
            if (ref.current !== img) return;
            img.src = "data:image/jpeg;base64," + data;
          });
        }
      },
      { rootMargin: "150px" },
    );
    observer.observe(img);
    return () => observer.disconnect();
  }, [entry.id]);
  return <img ref={ref} alt="" />;
}
const Terrain = memo(function Terrain() {
  return (
    <svg
      className="terrain"
      viewBox="0 0 550 220"
      preserveAspectRatio="none"
      aria-hidden="true"
    >
      <defs>
        <linearGradient id="fade">
          <stop stopColor="var(--accent)" stopOpacity="0" />
          <stop offset=".46" stopColor="var(--accent)" />
          <stop offset="1" stopColor="var(--glow)" />
        </linearGradient>
      </defs>
      {Array.from({ length: 36 }, (_, i) => (
        <path
          key={i}
          d={Array.from({ length: 111 }, (_, j) => {
            let x = j * 5,
              y =
                145 +
                i * 2.8 -
                40 * Math.exp(-(((x - 135 - i * 4) / 65) ** 2)) -
                115 * Math.exp(-(((x - 359 - i * 2.4) / (64 + i)) ** 2)) -
                45 * Math.exp(-(((x - 542) / 65) ** 2)) +
                Math.sin(j * 0.14 + i * 0.14) * 7;
            return (j ? "L" : "M") + x + " " + y.toFixed(1);
          }).join(" ")}
          fill="none"
          stroke="url(#fade)"
          strokeWidth="1"
          opacity={1 - i / 44}
        />
      ))}
    </svg>
  );
});
export function LibraryPage({
  db,
  s,
  t,
  go,
  edit,
  shoot,
  page,
}: { page: number } & Props) {
  const [selected, select] = useState<Entry>(),
    [grid, setGrid] = useState(true),
    [q, query] = useState(""),
    [filter, setFilter] = useState(""),
    [sort, order] = useState("new"),
    [collection, setCollection] = useState(""),
    [favorites, setFavorites] = useState(false),
    [folder, setFolder] = useState(""),
    [star, setStar] = useState(false),
    [rename, setName] = useState("");
  const [limit, setLimit] = useState(60);
  useEffect(() => {
    setLimit(60);
  }, [q, sort, filter, collection, favorites]);
  const dialog = useRef<HTMLDialogElement>(null);
  useEffect(() => {
    if (selected) dialog.current?.showModal();
  }, [selected]);
  const live = db.items.filter((i) => i.bytes >= 0),
    videos = live.filter((i) => i.kind === "video"),
    shots = live.filter((i) => i.kind === "shot");
  const groups = [["shot", "image"], ["video"], ["gif"], []].map((keys, i) =>
    i === 3
      ? db.other
      : live.reduce((a, e) => (keys.includes(e.kind) ? a + e.bytes : a), 0),
  );
  const total = groups.reduce((x, y) => x + y, 0),
    count = live.length + db.count;
  const labels = [
    t("Imagens", "Images"),
    t("Vídeos", "Videos"),
    "GIFs",
    t("Outros", "Other"),
  ];
  const colors = ["#ff6b00", "#9b89ff", "#4fcfc0", "#888"];
  const date = (e: Entry) =>
    new Date(e.time).toLocaleString(s.lang === "pt" ? "pt-BR" : "en-US", {
      day: "2-digit",
      month: "short",
      hour: "2-digit",
      minute: "2-digit",
    });
  const home = page === 0,
    storage = page === 8;
  const folders = Array.from(
    new Set(db.items.map((i) => i.collection || "").filter(Boolean)),
  ).sort();
  const items = home
    ? live.slice(0, 4)
    : storage
      ? [...live].sort((a, b) => b.bytes - a.bytes).slice(0, 10)
      : db.items
          .filter(
            (i) =>
              (!favorites || i.favorite) &&
              (!collection || i.collection === collection) &&
              (nameOf(i) + " " + (i.collection || ""))
                .toLowerCase()
                .includes(q.trim().toLowerCase()) &&
              (!filter ||
                i.kind === filter ||
                (filter === "old" && i.time < Date.now() - s.days * 86400000)),
          )
          .sort((a, b) =>
            sort === "size"
              ? b.bytes - a.bytes
              : sort === "old"
                ? a.time - b.time
                : b.time - a.time,
          );
  function inspect(e: Entry) {
    select(e);
    setFolder(e.collection || "");
    setStar(!!e.favorite);
    setName(nameOf(e).replace(/\.[^.]+$/, ""));
  }
  const e = selected;
  const stats = [
    [Image, t("Capturas", "Screenshots"), shots.length],
    [Film, t("Vídeos", "Videos"), videos.length],
    [FolderOpen, t("Arquivos", "Files"), count],
    [
      Clock3,
      t("Tempo gravado", "Time recorded"),
      live.reduce((n, i) => n + i.seconds, 0),
    ],
  ] as const;
  return (
    <>
      {home && (
        <>
          <section className="hero">
            <Terrain />
            {s.fun && <Scout t={t} />}
            <div className="eyebrow">
              <span /> THE SCREEN EATER
            </div>
            <h1>
              {t("Boas-vindas ao", "Welcome to")} SHEREX<em>.</em>
            </h1>
            <p>
              {t(
                "Sua tela. Suas capturas. Seu controle.",
                "Your screen. Your captures. Your control.",
              )}
            </p>
            <div className="row">
              <button className="primary" onClick={() => shoot("region")}>
                <ScanLine />
                {t("Capturar região", "Take Screenshot")}{" "}
                {s.keys[0] && !s.keys[0].includes("+") && (
                  <kbd>{s.keys[0] === "PrintScreen" ? "PrtSc" : s.keys[0]}</kbd>
                )}
              </button>
              <button onClick={() => go(2)}>
                <Video />
                {t("Gravar tela", "Record Screen")}
              </button>
              <ReadText t={t} />
              <button onClick={() => go(3)}>
                <History />
                {t("Ver histórico", "Open History")}
              </button>
            </div>
          </section>
          <div className="stats">
            {stats.map(([Icon, label, value], i) => (
              <div key={label}>
                <small>
                  <Icon />
                  {label}
                </small>
                <strong>{i === 3 ? duration(value) : value}</strong>
              </div>
            ))}
          </div>
        </>
      )}
      {(home || storage) && (
        <section className="panel storage">
          <div className="row">
            <HardDrive />
            <b>{t("Armazenamento", "Storage")}</b>
            <small className="push">THE SHEREX HAS CONSUMED</small>
            {home && (
              <button
                className="icon"
                title={t("Detalhes", "Details")}
                onClick={() => go(8)}
              >
                <ArrowUpRight />
              </button>
            )}
          </div>
          <div className="usage">
            <strong>{size(total)}</strong>
            <div className="grow">
              <div className="bar">
                {groups.map((n, i) => (
                  <div
                    key={i}
                    style={{
                      background: colors[i],
                      width: (n / Math.max(total, 1)) * 100 + "%",
                    }}
                  />
                ))}
              </div>
              <div className="row legend">
                {groups.map((n, i) => (
                  <small key={i}>
                    <i style={{ background: colors[i] }} />
                    {labels[i]} <b>{size(n)}</b>
                  </small>
                ))}
              </div>
            </div>
          </div>
          {storage && (
            <>
              <p>
                {count} {t("arquivos", "files")} · {s.folder}
              </p>
              <h3>{t("Uso diário", "Daily usage")}</h3>
              <div className="chart">
                {db.days.map((d) => (
                  <div
                    key={d.day}
                    title={d.day + " · " + size(d.size)}
                    style={{
                      height:
                        Math.max(
                          2,
                          (100 * d.size) /
                            Math.max(1, ...db.days.map((x) => x.size)),
                        ) + "%",
                    }}
                  />
                ))}
              </div>
              <small>
                {db.days[0]?.day} — {db.days.at(-1)?.day}
              </small>
            </>
          )}
          {db.warning && <p>{db.warning}</p>}
        </section>
      )}
      <div className="sectionTitle">
        <h3>
          {home
            ? t("Atividade recente", "Recent activity")
            : storage
              ? t("Maiores arquivos", "Largest files")
              : t("Biblioteca", "Library")}
        </h3>
        {home ? (
          <>
            <small>{live[0] && date(live[0])}</small>
            <button className="flat push" onClick={() => go(3)}>
              {t("Ver tudo", "View all")}
              <ChevronRight />
            </button>
          </>
        ) : (
          <button
            className="push"
            title={
              grid
                ? t("Exibir lista", "Show list")
                : t("Exibir grade", "Show grid")
            }
            onClick={() => setGrid(!grid)}
          >
            {grid ? <List /> : <LayoutGrid />}
          </button>
        )}
      </div>
      {page === 3 && (
        <div className="row filters">
          <button
            aria-pressed={favorites}
            className={favorites ? "chosen" : ""}
            title={t("Favoritos", "Favorites")}
            onClick={() => setFavorites(!favorites)}
          >
            <Star fill={favorites ? "currentColor" : "none"} />
          </button>
          <select
            aria-label={t("Coleção", "Collection")}
            value={collection}
            onChange={(ev) => setCollection(ev.target.value)}
          >
            <option value="">{t("Coleções", "Collections")}</option>
            {folders.map((f) => (
              <option key={f}>{f}</option>
            ))}
          </select>
          <Search />
          <input
            className="grow"
            placeholder={t("Buscar por nome", "Search by name")}
            value={q}
            onChange={(e) => query(e.target.value)}
          />
          <select value={filter} onChange={(e) => setFilter(e.target.value)}>
            <option value="">{t("Todos", "All")}</option>
            <option value="shot">{t("Capturas", "Screenshots")}</option>
            <option value="video">{labels[1]}</option>
            <option value="gif">GIFs</option>
            <option value="image">{labels[0]}</option>
            {s.days > 0 && (
              <option value="old">
                &gt; {s.days} {t("dias", "days")}
              </option>
            )}
          </select>
          <select value={sort} onChange={(e) => order(e.target.value)}>
            <option value="new">{t("Recentes", "Newest")}</option>
            <option value="old">{t("Antigos", "Oldest")}</option>
            <option value="size">{t("Tamanho", "Size")}</option>
          </select>
        </div>
      )}
      {items.length ? (
        <div className={grid ? "grid" : "list"}>
          {items.slice(0, limit).map((i) => (
            <button
              key={i.id}
              className="item"
              onClick={() => inspect(i)}
              title={i.path}
            >
              <Thumb entry={i} />
              <div>
                <b>
                  {i.favorite && <Star className="star" fill="currentColor" />}
                  {nameOf(i)}
                </b>
                <small>
                  {i.collection && i.collection + " · "}
                  {date(i)} ·{" "}
                  {i.bytes < 0 ? t("Ausente", "Missing") : size(i.bytes)}
                </small>
              </div>
            </button>
          ))}
        </div>
      ) : (
        <div className="empty">
          <Images />
          <div>
            <b>
              {db.items.length
                ? t("Sem resultados", "No results")
                : t("Nenhuma captura ainda", "No captures yet")}
            </b>
            <p>
              {t(
                "Selecione uma região para começar sua coleção.",
                "Select a region to start your collection.",
              )}
            </p>
          </div>
          <button onClick={() => shoot("region")}>
            <ScanLine />
            {t("Capturar", "Capture")}
          </button>
        </div>
      )}
      {items.length > limit && (
        <button className="more" onClick={() => setLimit((n) => n + 60)}>
          {t("Mostrar mais", "Show more")} · {items.length - limit}
        </button>
      )}
      {e && (
        <div
          className="veil"
          onMouseDown={(ev) => {
            if (ev.target === ev.currentTarget) select(undefined);
          }}
        >
          <dialog
            className="panel modal"
            aria-label={nameOf(e)}
            ref={dialog}
            onCancel={() => select(undefined)}
            onClick={(ev) => {
              if (ev.target === ev.currentTarget) {
                const r = ev.currentTarget.getBoundingClientRect();
                if (
                  ev.clientX < r.left ||
                  ev.clientX > r.right ||
                  ev.clientY < r.top ||
                  ev.clientY > r.bottom
                )
                  select(undefined);
              }
            }}
          >
            <div className="row">
              <b>{nameOf(e)}</b>
              <button
                aria-label={t("Fechar", "Close")}
                className="push"
                onClick={() => select(undefined)}
              >
                <X />
              </button>
            </div>
            <Thumb entry={e} />
            <p>{e.path}</p>
            <small>
              {e.w} × {e.h} · {size(e.bytes)} ·{" "}
              {new Date(e.time).toLocaleString()} · {duration(e.seconds)}
            </small>
            <div className="row">
              <button
                title={t("Favorito", "Favorite")}
                aria-pressed={star}
                onClick={() => setStar(!star)}
              >
                <Star
                  className={star ? "star" : ""}
                  fill={star ? "currentColor" : "none"}
                />
              </button>
              <input
                list="collections"
                maxLength={48}
                value={folder}
                onChange={(ev) => setFolder(ev.target.value)}
                placeholder={t(
                  "Criar ou escolher coleção",
                  "Create or choose collection",
                )}
              />
              <datalist id="collections">
                {folders.map((f) => (
                  <option key={f} value={f} />
                ))}
              </datalist>
              <button
                onClick={async () => {
                  await call("organize", {
                    key: e.id,
                    favorite: star,
                    collection: folder,
                  });
                  select(undefined);
                  setCollection("");
                  toast(t("Organização salva", "Library updated"));
                }}
              >
                {t("Aplicar", "Apply")}
              </button>
            </div>
            {e.bytes >= 0 && (
              <>
                <div className="row">
                  <input
                    value={rename}
                    onChange={(ev) => setName(ev.target.value)}
                  />
                  <button
                    onClick={async () => {
                      await call("rename", { key: e.id, name: rename });
                      select(undefined);
                    }}
                  >
                    <FilePenLine />
                    {t("Renomear", "Rename")}
                  </button>
                </div>
                <div className="row">
                  {[
                    ["open", ExternalLink, t("Abrir", "Open")],
                    ["locate", FolderOpen, t("Pasta", "Folder")],
                    ["copy", Copy, t("Copiar", "Copy")],
                    ["export", Download, t("Exportar", "Export")],
                  ].map(([cmd, I, label]) => {
                    const Icon = I as typeof Copy;
                    return (
                      <button
                        key={String(cmd)}
                        onClick={async () => {
                          await call(String(cmd), { key: e.id });
                          if (cmd === "copy") toast(t("Copiado", "Copied"));
                        }}
                      >
                        <Icon />
                        {String(label)}
                      </button>
                    );
                  })}
                  {e.kind !== "video" && e.kind !== "gif" && (
                    <button
                      onClick={() => {
                        select(undefined);
                        edit(e);
                      }}
                    >
                      <Pencil />
                      {t("Editar", "Edit")}
                    </button>
                  )}
                </div>
              </>
            )}
            <button
              className="danger"
              onClick={async () => {
                await call("delete", { key: e.id });
                select(undefined);
              }}
            >
              <Trash2 />
              {t("Excluir", "Delete")}
            </button>
          </dialog>
        </div>
      )}{" "}
    </>
  );
}
