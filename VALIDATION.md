# SHEREX 2.0.0-alpha.1 · Validação local

Windows 11 Pro x64 build 26300, um monitor 1920 × 1080, 16 processadores lógicos. A versão para Windows foi compilada com .NET 10.0.403 e WebView2. Os ensaios de gravação usaram o FFmpeg local Gyan 9.0.2 full. O pacote público não inclui esse executável.

## Resultado por ensaio

| Comando ou verificação | Resultado observado |
| --- | --- |
| `npm run build` e `dotnet build native -c Release` | Código 0. Avisos do empacotador sobre diretivas de módulos Lucide. |
| `npm test` | Código 0. 128 PASS, 1 SKIP por clipboard ocupado, sem remover os testes anteriores. Inclui OCR real de uma imagem com texto conhecido, seleção, monitores, SQLite, favoritos e coleções reabertos, gravação, cancelamento e editor em WebView2. |
| `dotnet run --project qa -c Debug -- review` | 18 combinações de tela em WebView2. Português escuro em 1204 px e inglês claro em 804 px. Nenhuma rolagem horizontal do conteúdo principal ou botão visível sem identificação pelo critério do script. Atraso cancelado sem gerar arquivo. |
| `dotnet run --project qa -c Release -- clipboard` | Conferidos pixels RGB e dimensões. Colagem em WinForms e WPF em outro processo. Verificados bytes e formatos restaurados. O teste alternativo `tests -- --clipboard` encontrou acesso negado ao criar uma estação isolada. |
| `dotnet run --project tests -- --loopback` | Saída WASAPI secundária ociosa, sinal de silêncio, MP4 e WebM finalizados. Não mede sincronismo ou inteligibilidade. |
| `dotnet run --project tests -- --mic` | Vídeo H.264 de 2 s e AAC estéreo 48 kHz de 1,984 s segundo ffprobe. Clipe removido pelo teste. |
| `dotnet run --project qa -c Release -- interrupt` | Host de QA encerrado durante gravação. Zero arquivos finais e zero registros. Um arquivo temporário ficou no diretório de teste e foi removido pelo ensaio. |
| `dotnet run --project qa -c Release -- updates` | Consulta pública ao GitHub sem versão Alpha superior naquele momento. Comparação de tags, isolamento de canais e hash também cobertos localmente. |
| `QA.exe encoder build/ffmpeg.exe` em diretório de teste limpo | Binário incorreto rejeitado. Arquivo aprovado instalado com hash idêntico e sem temporário remanescente. |
| `./build.ps1 -SkipTests` e `./qa/Payload.ps1` | Empacotamento final realizado após a suíte, corrigindo a grafia do arquivo LICENSE do Windows Desktop. Versões e hashes dos 45 arquivos conferidos via 7-Zip. SHA-256 do instalador DAB00C79DD721EDDFEDB5487FA3054A29F012447077A80217FE2D3B91ABA8A19. |
| `./qa/Recovery.ps1` | Seção de troca do NSIS em pasta isolada com payload mínimo. Sucesso com código 0 e duas falhas simuladas com código 4. Cópia antiga restaurada na falha de troca e na falha de criação de processo. FFmpeg preservado nos três casos. |
| `./qa/Install.ps1` | Código 0, 12 verificações aprovadas. O script passou a abrir a janela visível para UI Automation. Instalação real por perfil, 45 hashes, menu Iniciar, janela pronta em 3.173 ms, bloqueio de reinstalação em uso, bandeja, segunda instância e restauração. A remoção preservou o perfil e retirou os arquivos do aplicativo, atalho e registro de desinstalação. |

## Medições

Duas amostras curtas com janela animada de QA em 640 × 360, 30 FPS, sem áudio. Comandos `dotnet run --project qa -c Release -- 7` e `dotnet run --project qa -c Release -- 7 nvenc`. A opção NVENC foi confirmada pelo gravador. O tempo de sondagem reduz o período gravado na janela fixa de teste.

| Métrica | CPU x264 | NVIDIA NVENC |
| --- | ---: | ---: |
| Pronto no host QA | 2607 ms | 2607 ms |
| RAM do host ocioso | 83,8 MiB | 84,0 MiB |
| Mediana de captura | 20,00 ms | 19,98 ms |
| Mediana de gravação de PNG | 9,85 ms | 9,96 ms |
| Listagem de 1016 itens | 13,29 ms | 12,65 ms |
| Pico de RAM do host | 131,3 MiB | 131,9 MiB |
| Pico de RAM do FFmpeg | 49,1 MiB | 167,2 MiB |
| CPU combinada | 2,25% | 2,74% |
| Clipe H.264 | 7 s, 210 quadros, 95.174 bytes | 6,60 s, 198 quadros, 28.758 bytes |

A RAM do host exclui os subprocessos do WebView2. A CPU inclui o codificador observado pela rotina de amostragem. A utilização da GPU em percentual não foi medida. Os números não demonstram aceleração universal nem qualidade equivalente.

No teste adicional `dotnet run --project qa -c Debug -- 120 nvenc`, ffprobe confirmou H.264, 119,633 s, 3.589 quadros e 880.951 bytes. Decodificação integral com FFmpeg e -xerror retornou 0. Essa execução não equivale a um teste de várias horas.

## Antes da versão estável

- Validar Windows 10 x64 a partir do build 19041, outros dispositivos, ausência de áudio, telas físicas em DPI misto e gravações de várias horas com sincronismo de microfone e sistema.
- Validar troca real entre duas versões públicas, recuperação após queda de energia, instalador com pouco espaço e falha de inicialização depois da criação do processo.
- Concluir revisão de avisos e assinatura Authenticode. Os binários desta Alpha permanecem sem assinatura. O FFmpeg é opcional e fornecido separadamente.
- Repetir a revisão com leitor de tela, alto contraste e perfis de idiomas sem OCR.

Os resultados históricos da RC2 estão disponíveis na tag v1.0.0-rc.2.
