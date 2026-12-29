import { hydrateRoot, createRoot } from "react-dom/client";
import "./style.css";
import App from "./App";
const root = document.getElementById("root")!;
const pt = location.pathname.startsWith("/pt-br");
document.documentElement.lang = pt ? "pt-BR" : "en";
const app = <App pt={pt} />;
if (root.firstElementChild) hydrateRoot(root, app);
else createRoot(root).render(app);
