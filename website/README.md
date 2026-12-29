# SHEREX — THE SCREEN EATER.

**Your screen. Our hunger.** Product website by KaduDev Studios.

This standalone project presents the [Windows application](https://github.com/kadudevstudios/Sherex). It contains no desktop runtime, capture engine or installer. The default route is English. Brazilian Portuguese is available at `/pt-br/`.

## Run locally

Use Node.js 24 and npm. Run these commands from the website directory.

```sh
npm ci
npm run dev
```

For the static preview, stop the development server and run the following commands.

```sh
npm run build
npm test
npm run preview
```

Open [the local preview](http://localhost:4173/) or the address Vite reports. Serve the files over HTTP. Opening the HTML directly from disk does not resolve root-relative assets.

## Deployment

Deploy the contents of `dist/` at the root of an HTTPS origin. Set `SITE_URL` in the build environment to the final origin, without a subdirectory. For PowerShell, enter the public origin when prompted.

```powershell
$env:SITE_URL = Read-Host 'Public HTTPS origin'
npm run build
npm test
```

Configure the host to serve directory index files for both routes. No server-side JavaScript is required. Check the two languages, image previews, robots.txt and sitemap.xml on the final domain. Without SITE_URL the build uses localhost and disables indexing. Never deploy that preview as the production build.

## Maintenance

- React, TypeScript and Vite power the site. `publish.mjs` prerenders both locales and emits metadata, canonical and alternate URLs, robots.txt and the sitemap. `verify.mjs` checks generated HTML, local anchors and assets.
- Edit both languages in `src/App.tsx`. Check version details against [CHANGELOG.md](https://github.com/kadudevstudios/Sherex/blob/v2.0.0-alpha.1/CHANGELOG.md).
- The v2.0.0-alpha.1 installer, hash manifest and FFmpeg instructions are linked directly from GitHub Releases. Update the version constant, sizes, release notes, metadata and tests together.
- Use SITE_URL=https://sherexapp.netlify.app for the Netlify build. Upload the contents of dist at the site root.
- The ten PNGs per locale are genuine SHEREX 2 Alpha WebView2 screens at 1440 × 922 from isolated profiles with synthetic landscape samples. The website adds a decorative window frame. Refresh public/share.png at 1200 × 630 when updating the branding.
- Check keyboard focus, Escape, gallery arrows and zoom, both languages, reduced motion, narrow phones, tablets and desktop widths before publication. Check all external links without authentication.
- No tracking scripts or external font requests. See `public/notices.txt` for dependency licenses.

Copyright © 2026 KaduDev Studios. All rights reserved.
