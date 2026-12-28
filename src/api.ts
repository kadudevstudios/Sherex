export type Entry = {
  id: string;
  path: string;
  kind: "shot" | "video" | "gif" | "image";
  w: number;
  h: number;
  time: number;
  seconds: number;
  bytes: number;
  thumb: string;
  favorite?: boolean;
  collection?: string;
};
export type Settings = {
  lang: string;
  theme: string;
  folder: string;
  prefix: string;
  format: string;
  quality: number;
  delay: number;
  after: string;
  video: string;
  fps: number;
  width: number;
  rate: number;
  mic: string;
  sound: string;
  limit: number;
  days: number;
  keys: string[];
  link: string;
  fun: boolean;
  tray: boolean;
  minimize: boolean;
  startup: boolean;
  autoUpdates: boolean;
  encoder: string;
  motion: boolean;
  accent: string;
};
export type Init = {
  version: string;
  automaticChecks: boolean;
  settings: Settings;
  conflicts: string[];
  screens: { w: number; h: number }[];
  clips: string[];
  clipWarning?: string;
};
export type Library = {
  items: Entry[];
  other: number;
  count: number;
  days: { day: string; size: number }[];
  warning?: string;
};
export type Source = { src: string; name: string; bytes: number };
export type Clock = {
  gpu: boolean;
  paused: boolean;
  seconds: number;
  ending: boolean;
};
export type T = (pt: string, en: string) => string;
export const nameOf = (e: Entry) => e.path.split("\\").pop()!;
export const size = (n: number) =>
  n < 0
    ? "—"
    : n < 1024
      ? n + " B"
      : n < 1048576
        ? (n / 1024).toFixed(1) + " KB"
        : n < 1073741824
          ? (n / 1048576).toFixed(1) + " MB"
          : (n / 1073741824).toFixed(2) + " GB";
export const duration = (n: number) =>
  [Math.floor(n / 3600), Math.floor(n / 60) % 60, Math.floor(n) % 60]
    .map((x) => String(x).padStart(2, "0"))
    .join(":");
type Message = Clock & {
  percent: number;
  id: number;
  result: unknown;
  error?: string;
  eventName: string;
  message: string;
  page: number;
  entry: Entry;
};
const host = (
  window as unknown as {
    chrome: {
      webview: {
        postMessage: (v: object) => void;
        addEventListener: (
          event: string,
          cb: (msg: { data: Message }) => void,
        ) => void;
      };
    };
  }
).chrome.webview;
let seq = 0;
const pending = new Map<
  number,
  { resolve: (v: unknown) => void; reject: (e: Error) => void }
>();
export const events = new Set<(e: Message) => void>();
host.addEventListener("message", ({ data }) => {
  const task = pending.get(data.id);
  if (task) {
    pending.delete(data.id);
    if (data.error) task.reject(new Error(data.error));
    else task.resolve(data.result);
  } else events.forEach((fn) => fn(data));
});
export function call<R = void>(cmd: string, params: object = {}): Promise<R> {
  const id = ++seq;
  return new Promise((resolve, reject) => {
    pending.set(id, { resolve: (v) => resolve(v as R), reject });
    host.postMessage({ cmd, id, ...params });
  });
}
export const toast = (message: string) =>
  window.dispatchEvent(new CustomEvent("toast", { detail: message }));
window.addEventListener("unhandledrejection", (e) =>
  toast(e.reason?.message || String(e.reason)),
);
