# SHEREX 0.9.0 · validação local

12/12/2026 · Windows 11 Pro x64 · 1 monitor · Node 24.19.0 · .NET SDK 10.0.403 · FFmpeg 9.0.2 full · NSIS 3.04

**Resultado** — Pré-lançamento funcional. O aceite final para distribuição pública permanece aberto.

## Evidência de build

TypeScript, Vite e compilação C# Release concluídos. A compilação nativa terminou sem erros ou avisos. Vite avisou sobre a diretiva use client de lucide-react. Os ícones apareceram no WebView2. npm audit não apontou vulnerabilidades na instalação local. A primeira execução de vídeo revelou um fechamento prematuro do canal do FFmpeg. O ajuste foi validado com novas gravações.

- [Registro da build](release-build.log) com 43 verificações PASS antes da publicação.
- [Suíte de integração ampliada](verification.log) com 50 verificações PASS e um SKIP. Ela inclui as 43 anteriores. Somente os testes foram ampliados depois da publicação.
- [Teste adicional WASAPI](loopback.log) em saída secundária ociosa, sem microfone.
- [Prévia da janela de testes](build/overview.png). As miniaturas laranja correspondem à janela usada para medir os pixels de captura.

## Cobertura

| Área | Resultado observado |
| --- | --- |
| Captura | Dimensões da tela inteira e do monitor disponível, cor conhecida em área de 320 × 180, origem negativa por teste geométrico e arraste com Enter no overlay por eventos de teste. |
| Imagens | Escrita e releitura de PNG, JPEG e WebP, renomeação, verificação de nomes inválidos, registro ausente após mover arquivo e detecção de 30 pixels de rolagem em imagens controladas. |
| Dados | SQLite reaberto, preferências, miniaturas sob demanda, tamanho diário igual à soma em disco e persistência da ação de edição. |
| Interface | Dashboard WebView2, oito destinos adicionais, prévia de histórico, editor, resize, desfazer, refazer, salvar cópia, QR de 512 px, mudança de idioma e fluxo em inglês. |
| Atalhos | Conversão dos cinco padrões e colisão de registro Ctrl+Shift+F9. A janela instalada não reportou conflito. O disparo físico de cada combinação com outros apps em foco ainda precisa de teste. |
| Vídeo | 320 × 180, 15 FPS, pausa, retomada, parada e cancelamento real. FFprobe confirmou H.264 em MP4 com 1,333 s, VP9 em WebM com 1,400 s e GIF com 1,400 s. |
| Áudio | Seis saídas e duas entradas enumeradas. Loopback WASAPI com silêncio digital em dispositivo secundário sem sessão ativa. FFprobe confirmou H.264 + AAC a 48 kHz e VP9 + Opus a 48 kHz, cerca de 1,53 s cada. Não comprova volume, fidelidade ou sincronia perceptual. |
| Clipboard | Ignorado para preservar conteúdo existente. A estação isolada de teste recebeu acesso negado pelo Windows. Não houve elevação. |
| Instalação | Instalação silenciosa por usuário com saída 0. SHA-256 dos 32 arquivos instalados idêntico ao da árvore publicada. Atalho e registro do Windows conferidos, fabricante KaduDev Studios, versão 0.9.0. |
| Inicialização | Executável instalado abriu, respondeu e exibiu a tela inicial vazia em português, conferida via UI Automation. A janela foi fechada para a bandeja e uma segunda abertura restaurou a instância já existente. |
| Remoção | Processo de teste na bandeja encerrado pelo teste antes da remoção. Desinstalador com saída 0. Pasta, atalho e registro de desinstalação removidos. Banco em LocalAppData preservado. O programa não ficou instalado. |

## Artefatos

- `release/Sherex-Setup.exe` · 165.987.192 bytes · SHA-256 `FF782194816D86A57DCCAD69AA388078785CC73D89626056E05EDC66E35D2352`
- `release/win-x64/Sherex.exe` · SHA-256 `BC90020A71C486097D9A2F9770D21BDD6F1E3D098C668868A82ABCD293266995`. A pasta completa contém 420.964.270 bytes.

## Pendências para aceite

Executar os testes manuais em DEVELOPMENT.md, principalmente microfone e mistura, clipboard em perfil vazio, Windows 10, múltiplos monitores e escalas diferentes. Exercitar rolagem ponta a ponta, gatilhos físicos, edição completa e sessões longas. O instalador foi validado em modo silencioso em uma máquina com WebView2. Não houve teste dos diálogos do assistente em máquina limpa. A cobertura de inglês é parcial. Faltam assinatura digital, revisão dos avisos de terceiros e preparação das fontes correspondentes do FFmpeg para publicação. Nenhuma distribuição externa foi realizada.
