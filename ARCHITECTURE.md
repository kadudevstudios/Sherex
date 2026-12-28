# Arquitetura

## Decisão de plataforma

O projeto mantém a integração com Windows em C# no processo nativo, WinForms para o ciclo de vida, janelas auxiliares e bandeja, e WebView2 para React, TypeScript e Vite. A referência WPF compatibiliza WindowsBase com o pacote WebView2. Não há servidor HTTP, Tauri ou Electron. React e os recursos visuais são distribuídos localmente.

## Limites

- `native/Program.cs` mantém uma instância local. Uma segunda abertura sinaliza a janela existente.
- `Shell.cs` hospeda a interface e coordena captura, gravação, atalhos e bandeja. O perfil do WebView2 fica fora da instalação. O host virtual só permite navegação à página local. A política de conteúdo bloqueia conexões da interface. O site oficial configurável é aberto pelo Windows.
- `src/api.ts` correlaciona pedidos e respostas por número e recebe eventos de progresso. `Commands.cs` verifica a origem no recebimento pela janela e despacha uma lista fechada de comandos. O histórico é acessado por ID. Pastas novas passam pelo seletor nativo. A geração de nomes rejeita separadores e nomes reservados.
- `Desktop.cs` captura pixels físicos via GDI e trata a origem virtual negativa. O seletor recorta o quadro congelado para imagens. A rolagem usa correspondência amostral. `Countdown.cs` permite cancelar antes da captura.
- `Recorder.cs` envia BGRA pelo stdin de um processo FFmpeg com argumentos separados, sem shell. Um cronômetro monotônico desconta as pausas. NAudio coleta entradas WASAPI e loopback selecionados. O FFmpeg combina as faixas na finalização. A janela de controles não depende do renderer. Os arquivos intermediários ficam em uma pasta temporária por sessão.
- `Library.cs` centraliza SQLite, preferências, nomes, formatos e uso diário. Metadados JSON ficam indexados por ID. A tabela derivada listing é preenchida para registros antigos e atualizada por gatilhos transacionais de inserção, alteração e exclusão. A listagem omite o corpo das miniaturas, ordena por índice e agrupa a consulta ao sistema de arquivos. A interface mostra até 60 novos registros por ação. A interface pede as miniaturas próximas da área visível. SkiaSharp codifica JPEG e WebP e decodifica importações. PNG usa System.Drawing.
- `Cleanup.cs` apresenta arquivos antigos e exige confirmação. `FileReview.cs` atende à remoção individual e em lote, comparando o registro, a presença, o tamanho e as datas do arquivo com a seleção original. `MediaPaths.cs` valida caminhos e só expõe a cópia exportada após terminar a escrita. A lixeira é a do Windows. Se o usuário cancelar ou ocorrer erro, arquivos já enviados à lixeira não são restaurados automaticamente.
- `src/Editor.tsx` usa Canvas 2D com histórico limitado por quantidade de estados e pixels. `Library.tsx` renderiza dashboard, armazenamento e histórico. `Options.tsx` edita os parâmetros usados pelas operações. `main.tsx` integra navegação, ferramentas e notificações.

## Evolução

As mudanças de versão devem manter as configurações e migrar o banco com backup antes de mudanças incompatíveis. Atualizações futuras devem exigir assinatura e verificação de integridade. A versão atual não baixa nem executa atualizações. A RC mantém perfil, mutex, evento de ativação e instalador independentes da versão 0.9.0. O fluxo de publicação grava em área temporária, verifica o encerramento e usa .partial no destino antes da mudança de nome. Consulte SECURITY.md para as limitações de recuperação.

## Referências técnicas

[Conteúdo local WebView2](https://learn.microsoft.com/en-us/microsoft-edge/webview2/concepts/working-with-local-content), [RegisterHotKey](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-registerhotkey), [CopyFromScreen](https://learn.microsoft.com/en-us/dotnet/api/system.drawing.graphics.copyfromscreen), [afinidade de exibição](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-setwindowdisplayaffinity), [WASAPI loopback do NAudio](https://github.com/naudio/NAudio/blob/master/Docs/WasapiLoopbackCapture.md) e [formatos FFmpeg](https://ffmpeg.org/ffmpeg-formats.html).

## Alpha 2

Vision.cs adapta os pixels à dimensão máxima do Windows OCR e usa o idioma do perfil. Focus.tsx mostra a revisão antes da cópia. Compose.tsx compõe o canvas base com efeitos e textos na resolução de saída. Limita a prévia a 1100 × 720 e libera seu buffer ao recolher o painel. O histórico raster de desfazer é independente das camadas.

Favorite e Collection são metadados opcionais no JSON de items. O gatilho de listing reflete as alterações sem carregar as miniaturas. O atualizador separa tags alpha das demais. O NSIS extrai no volume do destino e mantém uma cópia da pasta antiga durante a troca. O perfil é separado dos binários.
