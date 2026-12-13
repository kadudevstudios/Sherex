# SHEREX 1.0.0-rc.2 · validação de pré-lançamento

## Atualizador · 13 de dezembro de 2026

- Build da UI e publicação win-x64. Suíte executada separadamente com **106 PASS e 1 SKIP**. O clipboard estava ocupado. As 13 verificações adicionais cobrem comparação de versões, tags, canal estável, origem dos ativos, redirecionamento, hash, tamanho, preferências antigas e controle de busca na interface.
- Consulta real à API do repositório com a versão local 1.0.0-rc.2. Nenhuma versão superior detectada. Foram verificadas 18 combinações de tela nas duas configurações de tema, idioma e tamanho.
- Um ensaio no Chrome com a ponte de mensagens simulada mostrou o aviso de código-fonte sem instalar, adiamento, verificação manual, progresso e cancelamento. O ensaio não executou instaladores.
- O ensaio de extração NSIS validou as versões e os hashes dos 42 arquivos. O instalador local tem 115.395.648 bytes e SHA-256 78379F0DDB271357D55A176528600033C47463D454A1526B954D266468A4600E.
- Falta testar uma atualização real entre duas versões publicadas com pacotes compatíveis em máquina descartável. A assinatura digital, revisão de redistribuição e critérios de estabilidade continuam em aberto.

## Histórico da 1.0.0-rc.1

## Ensaio de 13 de dezembro de 2026

Windows 11 x64, sessão interativa com WebView2. A versão é candidata. A avaliação abaixo cobre o aplicativo Windows. As métricas da seção histórica pertencem às versões anteriores.

- A rotina de empacotamento executou a suíte com **93 PASS e 1 SKIP**. O teste condicional do clipboard encontrou dados preexistentes. As cinco verificações novas cobrem pausa, retomada e cancelamento antes da inicialização, relógio após falha do codificador e o botão do site oficial.
- O ensaio separado do clipboard produziu **4 PASS** para imagem, colagem em WinForms e WPF em outro processo e restauração dos formatos e bytes originais.
- A revisão de nove telas em duas configurações de tema, idioma e tamanho não encontrou overflow horizontal nem botões sem nome na heurística usada. O cancelamento da captura com atraso não criou arquivo.
- Com a ausência simulada de ffmpeg.exe em uma cópia isolada, as mensagens em inglês e português foram verificadas, sem novos registros. Ao encerrar abruptamente o host de QA durante a gravação, o teste encontrou zero arquivos finais e zero registros. O próprio teste removeu o arquivo temporário restante. A limpeza automática após uma falha real ainda exige validação.
- npm audit e a verificação NuGet do projeto nativo com dependências transitivas não apontaram vulnerabilidades conhecidas nas fontes consultadas. As verificações não cobrem todos os componentes do FFmpeg.
- A verificação local com qa/Payload.ps1 confirmou as versões do instalador e do executável e os hashes SHA-256 dos 42 arquivos extraídos. Instalador de 115.403.092 bytes, sem assinatura, com SHA-256 4D6478FD550DDF9FC08A13D45612056A5C1EA64E9ED96BBD7267B5E7B0846944. Esse hash identifica somente o pacote local desta execução.
- A RC2 anterior já estava instalada. Para preservar essa instalação, a atualização e a desinstalação desta nova candidata ficaram pendentes.

O aceite da estável continua condicionado à matriz de compatibilidade, sessões de várias horas com áudio e vídeo, testes de atualização, acessibilidade e revisão de distribuição. Consulte os critérios ao final desta página.

## Registro histórico da 0.9.1-rc.2

## Resultados da RC2 em Windows 11 x64

- A suíte registrou **88 PASS e 1 SKIP**. Mantivemos os testes originais e acrescentamos 11 verificações desde a RC1, incluindo mudanças no arquivo antes da exclusão, exportação, dados locais inválidos e atalhos. O teste condicional poupou o clipboard ocupado.
- Em execução separada, **4 PASS** confirmaram dimensões e cor da imagem no clipboard real, colagem em processos WinForms e WPF e restauração dos formatos e bytes originais.
- A revisão da interface cobriu 18 combinações de tela, idioma, tema e tamanho. O cancelamento da captura com atraso não criou arquivo.
- Uma extração do código versionado compilou a interface e o host e produziu o pacote autocontido com as dependências externas instaladas. A compilação nativa terminou sem erros ou avisos.
- O teste do instalador passou em 12 verificações, incluindo os hashes dos 42 arquivos, abertura do painel em 3.085 ms, bloqueio de reinstalação com Preview aberta, bandeja, segunda instância, desinstalação e retenção do perfil.
- Instalador local de 115.402.159 bytes, 30,5% menor que o original. SHA-256 do instalador em avaliação `72E1CCBFF8C56F1B8F08908478D0EDC1210522932DEC82EFA194ECC3526DB5B0`. O executável exige os demais arquivos da pasta publicada.

## Registro histórico da RC1

As medições de desempenho, áudio, duração e instalação a seguir se referem à RC1 e à base 0.9.0. Os logs completos ficam fora do repositório para preservar a privacidade. Consulte [desenvolvimento](DEVELOPMENT.md) para repetir os ensaios.

**Decisão em 12/12/2026 — manter a prévia.** A versão 1.0.0 ainda depende de compatibilidade em hardware adicional, testes de duração e revisão de distribuição. Os binários da 0.9.0 foram preservados.

## Ambiente e método

Windows 11 Pro x64, build 26300, uma tela física 1920 × 1080, 96 DPI reportados pelo sistema, RTX 4060, 16 processadores lógicos. WebView2 Runtime 159.0.4402.55, .NET 10, FFmpeg full 9.0.2. Não foram alteradas as configurações de vídeo ou volume do usuário. Uma instalação 0.9.0 permaneceu em execução. Os testes usaram dados temporários e a Preview possui perfil separado.

**Suíte executada na build** — 77 PASS e um SKIP. As 50 verificações originais foram mantidas. As 27 novas cobrem caminhos, extensões, imagens, preferências, geometria, área ativa, migração, concorrência, áudio indisponível, falha de codificador e cancelamento. O SKIP pertence ao teste original que evita sobrescrever o clipboard ocupado. Um ensaio independente de cópia e colagem real passou. Não some as execuções repetidas para calcular a cobertura.

O primeiro teste de pixels encontrou uma superfície branca sobre a janela laranja. A suíte registrou falha. O teste passou a aguardar a cor conhecida em dois pontos antes de persistir arquivos, com espera limitada. A validação original continua ativa. Uma tentativa de medição com a janela de QA escondida também foi interrompida sem produzir resultado de desempenho.

## Resultados funcionais

| Área | Evidência e limite |
| --- | --- |
| Tela e região | Dimensões reais do desktop e do monitor, cor da região, limites de janela ativa e arraste com Enter pelo seletor. Foram testados cálculos de coordenadas físicas e origem negativa entre 100% e 200%. Não houve troca real de DPI nem conexão de um segundo monitor. |
| Temporizador e rolagem | O teste de interface iniciou atraso de 3 s e cancelou sem criar arquivo. A união de quadros foi verificada com deslocamento conhecido. Falta matriz de aplicativos reais com rolagem. |
| Imagens | PNG, JPEG e WebP foram codificados, reabertos e renomeados. Em uma amostra laranja originalmente RGB 255,140,0, a decodificação externa retornou 255,140,0 no PNG, 254,138,0 no JPEG e 253,139,0 no WebP. O arquivo movido foi marcado ausente. |
| Clipboard | Cópia pelo método de produção de imagem 144 × 81. Conferidos tamanho e pixel. O processo receptor executou Paste em RichTextBox WinForms e WPF e detectou imagem incorporada em RTF e XAML. Os bytes dos formatos preexistentes foram restaurados e conferidos em memória. Não foram testados Paint, Office ou aplicativos de mensagens. |
| Gravação sem áudio | MP4 H.264, WebM VP9 e GIF em 320 × 180 a 15 FPS. Pausar, retomar, parar, cancelar e cancelar em pausa. FFprobe confirmou 1,333 s, 1,400 s e 1,400 s, respectivamente. |
| Microfone | Dispositivo padrão real. Vídeo H.264 de 1,933 s e faixa AAC estéreo 48 kHz de 1,920 s. Arquivo descartado após conferência. Sem reprodução, inspeção de fala ou avaliação de fidelidade. |
| Sistema | Loopback WASAPI de uma saída secundária ociosa com silêncio digital. AAC e Opus a 48 kHz. Seis saídas e duas entradas enumeradas. IDs inválidos foram recusados sem publicar arquivos. Ainda falta testar mistura simultânea, som não silencioso, remoção física e computador sem endpoints. |
| Falhas | A suíte encerrou apenas o FFmpeg do processo de teste em gravação. A tarefa falhou e não surgiram novos arquivos finais ou registros. Outro ensaio encerrou abruptamente o host de QA. Zero arquivos finais e zero registros, com resíduo temporário que o teste removeu. Não foi simulada perda de energia. |
| SQLite | Banco anterior com registro de teste preservado após criação da projeção, miniatura recuperável, exclusão sincronizada, 12 gravações paralelas, reabertura, preferências e consumo em disco. Não houve migração do perfil pessoal. |
| Interface | 18 combinações de nove telas em 1204 × 771, tema escuro PT-BR, e 804 × 551, tema claro EN. Sem overflow horizontal do painel principal e sem botão visível sem nome pela heurística do teste. Não substitui testes com leitor de tela. Histórico, prévia, editor, redimensionar, desfazer/refazer, salvar, QR, idioma e workflow foram exercitados. |
| Atalhos | Conversão dos padrões e detecção real de colisão. Não se confirmou cada atalho físico em todos os aplicativos. A versão anterior pode reter as combinações até sair da bandeja. |

## Desempenho

O par abaixo foi executado em sequência depois do empacotamento, com o mesmo programa de medição em Release e uma pasta nova para cada versão. Evidências da 0.9.0 e da 0.9.1-rc.1. Abertura mede da criação da janela à presença do painel no DOM. RAM é o conjunto de trabalho do host de QA, sem somar os processos WebView2. CPU é a soma amostrada do tempo de CPU do host e FFmpeg dividida pelo tempo de parede e pelos 16 processadores lógicos. A janela de teste também desenha uma animação. Os tempos de captura, salvamento e listagem são medianas de 15 repetições após aquecimento.

| Medida | 0.9.0 | 0.9.1-rc.1 |
| --- | ---: | ---: |
| Painel pronto | 2.707 ms | 2.674 ms |
| RAM em repouso | 76,7 MiB | 77,3 MiB |
| CPU do host em repouso, 3 s | 0,00% | 0,00% |
| Captura 1920 × 1080 em memória | 20,31 ms | 20,42 ms |
| Salvar PNG 640 × 360 com registro | 8,87 ms | 9,94 ms |
| Listar 1.016 registros | 51,27 ms | 11,65 ms |
| Pico amostrado do host ao gravar | 123,5 MiB | 123,9 MiB |
| Pico amostrado do FFmpeg | 50,5 MiB | 50,8 MiB |
| CPU média durante o clipe | 1,88% | 2,28% |
| MP4 640 × 360, 30 FPS, 12 s | 182.372 bytes | 187.156 bytes |
| Instalador | 165.987.192 bytes | 115.398.819 bytes |

A lista ficou 77,3% mais rápida nesse cenário de 16 arquivos existentes e 1.000 referências ausentes na mesma pasta. É a chamada de listagem nativa, sem renderização das miniaturas. A primeira tentativa com validação de cada caminho e consultas individuais levou 56,62 ms. A correção agrupa a enumeração por diretório e preserva a validação. Não extrapolar para bibliotecas de milhares de arquivos reais em discos diferentes.

O salvamento de PNG custou 1,07 ms a mais no par final e a CPU de gravação subiu 0,40 ponto percentual. O novo fluxo usa arquivo temporário, flush, renomeação e atualização da projeção. Não há evidência para atribuir toda a variação a uma causa. Houve dispersão entre repetições, incluindo uma rodada sob carga e uma rodada após o empacotamento. Valores de 0,00% são arredondados. O conteúdo de cada clipe varia com o agendamento e a superfície visível.

## Gravações mais longas

- MP4 sem áudio, 640 × 360 a 30 FPS, 299,967 s, 8.999 quadros decodificados e 2.347.022 bytes. Amostras mostram 87,2 MiB de pico do processo e 53,6 MiB do FFmpeg. CPU de 1,93%. O ensaio ocorreu durante o desenvolvimento da RC, antes dos últimos ajustes de biblioteca e da nomenclatura do arquivo intermediário.
- WebM sem áudio, mesma resolução e FPS, 119,966 s, 3.599 quadros decodificados e 1.379.898 bytes. Amostras mostram picos de 86,3 MiB e 90,2 MiB e CPU de 2,10%. Foi executado durante a compressão do instalador.
- GPU em 60 amostras do nvidia-smi durante o ensaio MP4. Média global de 1,6%, pico de 6% e utilização do encoder da GPU de 0%. O FFmpeg usa codificadores por software. Os dados incluem outros processos do desktop. Não há linha de base comparável de GPU para a 0.9.0.

Não foi comprovada estabilidade em jornadas de horas, 4K, 60 FPS, HDR, disco cheio, suspensão, troca de dispositivo, bloqueio de sessão ou vários monitores. As medições não excluem vazamentos lentos.

## Distribuição e integridade

O teste do instalador usou modo silencioso no Windows 11 com WebView2 presente. O pacote instalou com código 0, publicou a chave e o atalho corretos e os 42 arquivos instalados coincidiram por SHA-256. O dashboard instalado ficou observável em 3.095 ms via UI Automation. Reexecutar o instalador com a Preview aberta retornou código 3. Fechar para bandeja e reabrir funcionaram. O teste encerrou sua instância e desinstalou com código 0. Pasta, registro e atalho da Preview foram removidos e o perfil local foi mantido. A instalação original continuou aberta.

O instalador é 30,5% menor com LZMA e retirada dos XMLs de documentação WebView2. A árvore publicada ocupa 420.550.208 bytes. FFmpeg permaneceu completo. A verificação Authenticode informou NotSigned. Os hashes foram comparados novamente após instalar.

Os relatórios npm e NuGet não apontaram vulnerabilidades conhecidas nas fontes consultadas. Isso não cobre falhas inéditas ou uma auditoria dos binários nativos. Vite apresentou avisos sobre a diretiva use client de Lucide, sem impedir o build ou a exibição dos ícones.

## Critérios em aberto

1. Repetir em Windows 10 e 11 limpos, com e sem WebView2, monitores físicos múltiplos, DPI misto e resoluções variadas.
2. Validar várias horas de gravação com movimento e áudio consentido, incluindo mistura, sincronia, desconexão, falhas de disco e recuperação de temporários. Verificar se a regressão de CPU e escrita se reproduz em ambiente controlado.
3. Testar rolagem, todos os instrumentos do editor, atalhos reais em segundo plano, acessibilidade com leitor de tela e cenários de atualização e remoção interativos.
4. Revisar superfície de rede em execução e obrigações de licenças, preparar fontes correspondentes, assinatura e novo teste dos binários assinados. Ver [segurança](SECURITY.md) e [licenças](LICENSES.md).

Até concluir essas etapas, a recomendação é uso local de avaliação. Os binários estão restritos à avaliação local.
