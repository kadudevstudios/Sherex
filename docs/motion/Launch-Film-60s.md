# SHEREX 2 · Official launch film

KaduDev Studios · Windows x64 · v2.0.0-alpha.1

## Creative and production brief

Create a complete, renderable 60-second launch film for SHEREX 2. Take the role of a product film director and motion engineer. Inspect the supplied assets first, implement the composition and verify the result. Deliver the editable project and rendered outputs supported by your environment. State exactly which files you rendered and which exports are pending.

Use Brazilian Portuguese as the primary language, with a separate English version. The kit contains matching PT-BR and EN screenshots numbered 01 through 10 at 1440 × 922, a vector logo and a mascot with a separate eyes group. In the repository the equivalent screenshots are website/public/pt-0.png through pt-9.png and en-0.png through en-9.png. The screen index starts at zero there. Preserve screen proportions and spelling. Only use synthetic sample content for demonstrations. Do not include personal files or invented performance claims.

### Direction

Combine the quiet staging of a premium hardware reveal with the clarity of a software walkthrough. Start with a black studio, a narrow orange rim light and a silhouette. Present the app as a physical surface with slim beveled edges and a soft contact shadow. Keep the UI readable. Let the light reveal form as the camera travels. Use orange waves to carry momentum between scenes. Keep the Windows identity and SHEREX branding throughout.

Use Inter Variable, bold headlines with tight optical spacing, short lines, white type and a single orange emphasis. Use #070708 for the studio, #0D0E12 for the app background, #16171D for surfaces, #FF6B00 and #FF873E for light and controls. Reserve #51E6C2 and #BB9EFF for customization. Keep bloom away from text. Allow visual rests after each major reveal.

Reconstruct controls as vectors for close-ups. Separate the frame, navigation, thumbnails, text layers, cursor and controls into coherent planes. Match their geometry to the screenshots. Give each plane proper occlusion and lighting. A cursor must land on a control before its state changes. Use 35–85 mm equivalent lenses and controlled 4–18 degree rotations. Return to a frontal view for reading. Keep motion blur on fast transitions only.

### Timeline at 60 fps

1. **0000–0239 · Awakening.** Hold black for half a second. A point of orange light stretches across the frame, traces the supplied logo and reveals a faint reflection. A single soft pulse introduces “KaduDev Studios apresenta”.
2. **0240–0539 · Reveal.** Push through the logo. Reveal “Apresentamos”, then “SHEREX 2.” in monumental white type with an orange numeral and period. Flowing waves move behind the letters. Settle on “Sua tela. Nossa fome.”
3. **0540–0899 · Overview, image 01.** Start close to the sidebar logo. Build navigation, welcome panel, mascot, statistics and thumbnails in sequence. Pull back to a floating three-quarter view, then level out. “Uma nova experiência.” Hold the interface long enough to read.
4. **0900–1259 · Capture, image 02.** Track a click on Região. Dim a landscape outside the selection, animate the orange bounds and dimension labels, show a fine keyboard adjustment and lift the selection into the foreground. “Capture com precisão.” W frames the active window, M the monitor.
5. **1260–1559 · OCR, image 07.** Scan the selected text once. Carry matching characters into the real OCR dialog. Show the copy action with quiet feedback. “Da imagem ao texto.” Use the Windows local OCR claim only.
6. **1560–1979 · Recorder, image 03.** Match the confirmation indicator to a recording light. Focus on MP4, H.264 and NVIDIA NVENC. Trace parallel processing paths in the background. Demonstrate start, pause, resume and stop. Show “MP4 · WebM · GIF” and “NVENC para MP4”. Keep “A gravação requer instalação separada do FFmpeg” readable. Avoid GPU claims for WebM or GIF.
7. **1980–2459 · Editor, images 05 and 06.** Start on the sunset canvas. Animate text position, opacity and gradient. Separate background, shadow, base image and text into planes. Move between them and reassemble the exact export preview. “Camada por camada.” Show “Até 16 camadas de texto”. Export a flattened copy.
8. **2460–2759 · Library, image 04.** Shrink the exported image into its thumbnail. Align the surrounding images into the grid. Star a capture, select a collection and filter the grid. Preserve the selected thumbnail through the transition. “Tudo no lugar.”
9. **2760–3059 · Personalization, images 08–10.** Sweep the accent from orange to mint to iris and back. Match the rim light to the selected color. Cut between theme, QR generation and post-capture actions. “Do seu jeito.”
10. **3060–3299 · The Screen Eater.** Float the supplied mascot out of the welcome panel. Animate the eyes, antenna and head independently. Let it follow a thumbnail, playfully consume it and release a trail of orange particles. Resolve into “THE SCREEN EATER.”
11. **3300–3599 · Finale.** Reveal the logo with a thin rim light. Arrange the main screens around the product, then clear the composition. Hold “SHEREX 2.”, “Disponível agora para Windows”, “v2.0.0-alpha.1” and “sherexapp.netlify.app” for the last three seconds. Credit KaduDev Studios. Fade gently to black.

### Engineering and delivery

Use React, TypeScript and Remotion or an equivalent deterministic renderer. Drive every transition from the frame index. Seed particles, preload fonts and images, centralize language strings, camera paths and audio cues. Use separate scene components with a shared product surface, cursor, typography, waves and lighting system. Provide play, pause, restart, scrub, fullscreen and language controls in preview only.

Time microinteractions at 150–350 ms, UI transitions at 400–900 ms and cinematic moves at 1.5–3.5 seconds. Use restrained springs and cubic-bezier(0.16,1,0.3,1). Stagger related items. Provide readable still moments. Avoid random zooms, stock glitches, overexposure and pseudo-3D distortion of flat screenshots.

Use an original or appropriately licensed instrumental soundtrack with atmospheric synths, restrained percussion and a clear final resolution. Synchronize soft clicks, shutter, scanner, recording activation and logo impact. Target 48 kHz stereo, about −14 LUFS integrated and a peak below −1 dBTP. If audio is unavailable provide a silent master and timed cue sheet.

Deliver the 3840 × 2160 master and 1920 × 1080 preview at 60 fps, H.264, Rec.709. Verify all 3,600 frames, playback duration, screenshot proportions, Portuguese spelling, website, version, asset loading and sound synchronization. Include build, preview and render commands. After the main film, produce a separately reframed 30-second vertical trailer, a 15-second teaser, a silent looping 8–12 second WebM for the website and a 4K cover if supported. Label every export as an Alpha campaign.
