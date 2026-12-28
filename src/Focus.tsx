import { useRef, useState } from "react";
import { ScanText, Copy, X } from "lucide-react";
import { call, toast, type T } from "./api";

export function ReadText({ t, image }: { t: T; image?: () => string }) {
  const dialog = useRef<HTMLDialogElement>(null);
  const [busy, setBusy] = useState(false),
    [value, setValue] = useState("");
  async function read() {
    setBusy(true);
    try {
      const result = await (image
        ? call<string>("ocr", { data: image() })
        : call<string | null>("readRegion"));
      if (result === null) return;
      setValue(result);
      dialog.current?.showModal();
    } finally {
      setBusy(false);
    }
  }
  return (
    <>
      <button
        disabled={busy}
        onClick={read}
        title={t("Extrair texto localmente", "Extract text locally")}
      >
        <ScanText />
        {busy ? t("Lendo…", "Reading…") : "OCR"}
      </button>
      <dialog className="panel modal ocr" ref={dialog}>
        <div className="row">
          <ScanText />
          <b>{t("Texto reconhecido", "Recognized text")}</b>
          <button
            className="push"
            aria-label={t("Fechar", "Close")}
            onClick={() => dialog.current?.close()}
          >
            <X />
          </button>
        </div>
        <textarea
          aria-label="OCR"
          value={value}
          placeholder={t("Nenhum texto reconhecido.", "No text recognized.")}
          onChange={(e) => setValue(e.target.value)}
        />
        <button
          className="chosen"
          disabled={!value.trim()}
          onClick={async () => {
            await call("text", { text: value });
            toast(t("Copiado", "Copied"));
            dialog.current?.close();
          }}
        >
          <Copy />
          {t("Copiar texto", "Copy text")}
        </button>
      </dialog>
    </>
  );
}

export function Scout({ t }: { t: T }) {
  const [n, set] = useState(0);
  return (
    <button
      className={"scout " + (n % 5 === 4 ? "party" : "")}
      title={t("Acordar o SHEREX", "Wake SHEREX")}
      onClick={() => {
        set(n + 1);
        toast(
          [
            t("De olho nos pixels.", "Watching the pixels."),
            t("W seleciona a janela ativa.", "W selects the active window."),
            t("M seleciona o monitor.", "M selects the monitor."),
            t("Modo órbita desbloqueado!", "Orbit mode unlocked!"),
            t("De volta ao trabalho.", "Back to work."),
          ][n % 5],
        );
      }}
    >
      <svg viewBox="0 0 190 160" aria-hidden="true">
        <defs>
          <linearGradient id="case" x2=".3" y2="1">
            <stop stopColor="#676b7c" />
            <stop offset=".45" stopColor="#303341" />
            <stop offset="1" stopColor="#13141c" />
          </linearGradient>
          <linearGradient id="glass" x2=".5" y2="1">
            <stop stopColor="#36394b" />
            <stop offset=".55" stopColor="#090a0f" />
            <stop offset="1" stopColor="#181925" />
          </linearGradient>
        </defs>
        <g transform="rotate(-8 98 85)">
          <path d="M95 44V22" stroke="#858694" strokeWidth="5" />
          <circle cx="95" cy="19" r="7" fill="currentColor" />
          <rect
            x="19"
            y="67"
            width="152"
            height="36"
            rx="14"
            fill="currentColor"
          />
          <rect
            x="28"
            y="37"
            width="134"
            height="94"
            rx="39"
            fill="url(#case)"
            stroke="#828697"
          />
          <rect
            x="37"
            y="44"
            width="116"
            height="76"
            rx="32"
            fill="url(#glass)"
            stroke="#090a11"
          />
          <path
            d="M49 72Q53 52 76 52H114"
            stroke="#fff"
            opacity=".17"
            fill="none"
            strokeLinecap="round"
          />
          <g className="eyes" fill="currentColor">
            <rect x="64" y="68" width="14" height="27" rx="7" />
            <rect x="111" y="68" width="14" height="27" rx="7" />
          </g>
          <path
            d="M86 93Q94 102 102 93"
            stroke="currentColor"
            strokeWidth="4"
            strokeLinecap="round"
            fill="none"
          />
          <path
            d="M83 125H106"
            stroke="currentColor"
            strokeWidth="3"
            strokeLinecap="round"
          />
        </g>
        <path
          fill="currentColor"
          d="M15 29l3 9 9 3-9 3-3 9-3-9-9-3 9-3zM167 110l4 13 13 4-13 4-4 13-4-13-13-4 13-4z"
        />
      </svg>
    </button>
  );
}
