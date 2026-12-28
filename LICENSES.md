# Licenças e distribuição — SHEREX Alpha 2.0.0-alpha.1

Copyright © 2026 KaduDev Studios. O código próprio é proprietário. Esta prévia serve à avaliação local. A publicação do código não concede licença de código aberto. Os binários locais não têm assinatura digital.

| Componente | Referência e tratamento |
| --- | --- |
| .NET Desktop 10, Microsoft.Data.Sqlite | MIT e avisos de terceiros do runtime. A publicação é autocontida para win-x64. |
| SQLite, SQLitePCLRaw | SQLite em domínio público. Conferir termos das bibliotecas de interoperação e componentes transitivos no inventário NuGet. |
| WebView2 SDK | Termos e NOTICE da Microsoft incluídos quando presentes no pacote. O runtime Evergreen pertence à instalação do Windows e não é baixado pelo SHEREX. |
| SkiaSharp e Skia | MIT e avisos BSD e de terceiros aplicáveis aos binários nativos. |
| NAudio 2.2.1 | MIT. Áudio por WASAPI. |
| React, React DOM, qrcode | MIT. |
| Inter, Lucide | OFL 1.1 e licenças ISC/MIT, respectivamente. |
| FFmpeg full 9.0.2 Gyan | Processo independente. Obtido à parte. O instalador não inclui FFmpeg. SHA-256 do binário utilizado em build.ps1. |
| NSIS portátil 3.04 | Ferramenta de empacotamento. Ver build/COPYING e termos dos módulos antes de distribuição. |
| Vite, TypeScript, Prettier, CSharpier e geradores do ícone | Ferramentas de desenvolvimento. Não fazem parte da execução normal do aplicativo. |

O pacote leva inventários package-lock.json e packages.lock.json e os avisos localizados pelo script de empacotamento. Essa coleta não constitui uma auditoria jurídica ou prova de completude. Os inventários incluem dependências de desenvolvimento e alvos de outras plataformas. Conferir separadamente os avisos do runtime, DLLs nativas, código JavaScript transitivo e instalador.

## Antes de distribuir o FFmpeg junto com o aplicativo

Registrar a origem e a receita exata do binário FFmpeg e as configurações de todas as bibliotecas habilitadas. Providenciar as fontes correspondentes à compilação e cumprir os termos aplicáveis. Conferir restrições específicas de codecs e patentes nos territórios de distribuição. Não tratar links genéricos ou um arquivo de licença isolado como conclusão dessa etapa. Consulte a [orientação do projeto FFmpeg](https://ffmpeg.org/legal.html) e o [canal de builds Gyan](https://www.gyan.dev/ffmpeg/builds/). Resolver pendências de redistribuição e assinatura antes de publicar a versão estável.
