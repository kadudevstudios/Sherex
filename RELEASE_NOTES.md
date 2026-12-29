# SHEREX 2.0.0-alpha.1

KaduDev Studios · Windows x64 · Pré-lançamento experimental

**[Baixar o instalador Windows x64 · 83,93 MB](https://github.com/kadudevstudios/Sherex/releases/download/v2.0.0-alpha.1/Sherex-Setup.exe)** · [Conferir SHA-256](https://github.com/kadudevstudios/Sherex/releases/download/v2.0.0-alpha.1/SHA256SUMS.txt) · [Configurar FFmpeg](https://github.com/kadudevstudios/Sherex/releases/download/v2.0.0-alpha.1/Recording.txt)

## Instalação

Baixe **Sherex-Setup.exe** e confira o SHA-256 em **SHA256SUMS.txt**. O instalador inclui o .NET 10 e requer Microsoft Edge WebView2 Runtime. Esta prévia está sem assinatura digital.

Instale a Alpha manualmente ao lado da Preview. Ela usa uma biblioteca separada e recebe avisos apenas de novas Alphas. As capturas antigas continuam no perfil anterior. Evite manter as duas versões abertas com os mesmos atalhos globais.

## Experimente

- **Capture e leia.** Abra OCR na tela inicial, marque uma região e pressione Enter. Revise o texto antes de copiar. A leitura ocorre no Windows e depende do suporte de OCR para o idioma instalado.
- **Ajuste a seleção.** W enquadra a janela em foco, M escolhe o monitor sob o cursor e as setas deslocam a seleção. Combine com Shift para redimensionar e Ctrl para saltar dez pixels.
- **Edite uma cópia.** Adicione camadas de texto, ajuste a ordem, a posição e a transparência. Escolha efeito, fundo, margem e sombra. A prévia mostra a composição que será exportada. O projeto em camadas dura apenas durante a edição.
- **Organize a biblioteca.** Abra uma miniatura, marque a estrela ou digite uma coleção e clique em Aplicar. Combine filtros e busca.
- **Personalize.** Experimente laranja, menta ou íris, controle as animações e clique no mascote.
- **Grave em MP4.** O padrão é x264 por CPU. Em placas NVIDIA compatíveis, selecione NVENC. Se a sondagem inicial falhar, o aplicativo usa a CPU. Microfone e áudio do sistema são opcionais.

## Gravação e compatibilidade

O instalador não inclui FFmpeg. Siga **Recording.txt** ou use **Baixar** no gravador. O seletor exige o arquivo estático Gyan 9.0.2 full com o hash indicado. Outras versões podem ser recusadas. Capturas, OCR, histórico e editor funcionam separadamente.

Testes locais em Windows 11 x64 com um monitor. Ainda faltam Windows 10 build 19041 ou superior, DPI misto em monitores físicos, gravações de várias horas e atualização completa entre duas releases Alpha públicas. Rolagem permanece experimental. Uma interrupção forçada pode deixar mídia temporária no computador.

O instalador prepara uma pasta nova, guarda a anterior e tenta restaurá-la se a troca ou a criação do processo falhar. Essa recuperação não cobre erros depois que o aplicativo abriu. Faça backup do perfil antes de atualizar.

## Site e materiais de lançamento

- [Site para Netlify](https://github.com/kadudevstudios/Sherex/releases/download/v2.0.0-alpha.1/SHEREX-v2.0.0-alpha.1-Netlify.zip) · Pacote estático em português e inglês com `index.html` na raiz.
- [Kit de motion](https://github.com/kadudevstudios/Sherex/releases/download/v2.0.0-alpha.1/SHEREX-v2.0.0-alpha.1-Motion.zip) · 20 capturas reais da interface em 1440 × 922, logo e mascote em SVG, roteiro de 20 segundos e briefing de 60 segundos. O kit contém os materiais de produção, sem vídeo renderizado.
- [SHA-256 dos dois pacotes](https://github.com/kadudevstudios/Sherex/releases/download/v2.0.0-alpha.1/SHA256-Media.txt)
