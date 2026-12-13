import { useState, useEffect } from "react";
import { Download, RefreshCw, ArrowUpRight } from "lucide-react";
import { call, events, type Init, type T } from "./api";

type Result = {
  status: "skip" | "available" | "current" | "offline";
  tag?: string;
  installable?: boolean;
  portable?: boolean;
};

export function UpdatePanel({
  initial,
  page,
  t,
  recording,
}: {
  initial: Init;
  page: number;
  t: T;
  recording: boolean;
}) {
  const [info, setInfo] = useState<Result>();
  const [checking, setChecking] = useState(false);
  const [percent, progress] = useState<number>();
  const [later, dismiss] = useState<string>();
  const auto = initial.automaticChecks && initial.settings.autoUpdates;
  async function check(automatic: boolean) {
    if (!automatic) setChecking(true);
    try {
      const result = await call<Result>("updates", { automatic });
      if (result.status !== "skip")
        setInfo((prev) =>
          result.status === "offline" && automatic && prev?.tag ? prev : result,
        );
    } finally {
      if (!automatic) setChecking(false);
    }
  }
  useEffect(() => {
    if (!auto) return;
    const first = setTimeout(() => check(true), 5000);
    const timer = setInterval(() => check(true), 6 * 3600000);
    return () => {
      clearTimeout(first);
      clearInterval(timer);
    };
  }, [auto]);
  useEffect(() => {
    const onProgress: Parameters<typeof events.add>[0] = (e) => {
      if (e.eventName === "download") progress(e.percent);
    };
    events.add(onProgress);
    return () => {
      events.delete(onProgress);
    };
  }, []);
  async function install() {
    progress(0);
    try {
      await call("installUpdate", { tag: info?.tag });
    } finally {
      progress(undefined);
    }
  }
  const settings = page === 7;
  if (!settings && (page !== 0 || !info?.tag || later === info.tag))
    return null;
  return (
    <section className="panel updates">
      <div role="status">
        <strong>
          {info?.tag
            ? t("Atualização disponível", "Update available") + " · " + info.tag
            : t("Atualizações", "Updates") + " · v" + initial.version}
        </strong>
        <p>
          {checking
            ? t("Consultando o GitHub…", "Checking GitHub…")
            : percent !== undefined
              ? t("Baixando e verificando", "Downloading and verifying") +
                " · " +
                percent +
                "%"
              : info?.tag
                ? info.portable
                  ? t(
                      "Versão portátil. Consulte os arquivos no GitHub.",
                      "Portable copy. See the files on GitHub.",
                    )
                  : info.installable
                    ? t(
                        "Salve suas edições. A instalação pede confirmação e reinicia o SHEREX.",
                        "Save your edits. Installation asks for confirmation and restarts SHEREX.",
                      )
                    : t(
                        "Ainda não há instalador verificável para esta versão.",
                        "No verifiable installer is available for this version yet.",
                      )
                : info?.status === "current"
                  ? t("Você está na versão mais recente.", "You’re up to date.")
                  : info?.status === "offline"
                    ? t(
                        "Não foi possível consultar o GitHub. Tente novamente mais tarde.",
                        "Could not reach GitHub. Try again later.",
                      )
                    : auto
                      ? t(
                          "Verificação automática ao abrir e a cada 6 horas.",
                          "Automatic checks at startup and every 6 hours.",
                        )
                      : t(
                          "Verificação automática desligada.",
                          "Automatic checks are off.",
                        )}
        </p>
      </div>
      <div className="row">
        {percent !== undefined ? (
          <button onClick={() => call("cancelUpdate")}>
            {t("Cancelar", "Cancel")}
          </button>
        ) : (
          <>
            {info?.installable && (
              <button
                className="primary"
                disabled={recording || checking}
                onClick={install}
              >
                <Download />
                {recording
                  ? t("Finalize a gravação", "Finish recording")
                  : t("Atualizar agora", "Update now")}
              </button>
            )}
            {info?.tag && (
              <button onClick={() => call("release")}>
                GitHub <ArrowUpRight />
              </button>
            )}
            {settings ? (
              <button disabled={checking} onClick={() => check(false)}>
                <RefreshCw />
                {t("Verificar agora", "Check now")}
              </button>
            ) : (
              <button onClick={() => dismiss(info?.tag)}>
                {t("Mais tarde", "Later")}
              </button>
            )}
          </>
        )}
      </div>
    </section>
  );
}
