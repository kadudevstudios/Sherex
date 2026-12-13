# SHEREX Preview 1.0.0-rc.2

13 de dezembro de 2026 · KaduDev Studios · Windows x64

Pré-lançamento para validação local. A versão 1.0.0 continua em avaliação. O executável e o instalador não têm assinatura digital.

## Atualizações pelo GitHub

A partir da **1.0.0-rc.2**, o SHEREX consulta as releases públicas de kadudevstudios/Sherex ao abrir e a cada seis horas. Em **Configurações**, use **Verificar agora** ou desmarque **Buscar atualizações no GitHub** e salve. O SHEREX continua funcionando sem conexão.

Quando houver uma versão mais recente, a visão geral exibe **Atualização disponível**. Use **Mais tarde** para ocultar o aviso nessa sessão. A opção permanece em Configurações. As versões portáteis direcionam ao GitHub. Releases que só oferecem fontes ou não têm pacote verificável não fornecem instalação pelo aplicativo.

Em uma instalação padrão, clique em **Atualizar agora** para baixar o instalador disponível. Você pode cancelar o download. Salve as edições e finalize gravações antes de confirmar a instalação e o reinício. A atualização não tem reversão automática. Mantenha uma cópia dos dados.

**Primeira instalação** — quem usa a 0.9.0, a série 0.9.1 ou a 1.0.0-rc.1 precisa instalar manualmente uma versão com o atualizador. O código publicado nesta candidata não inclui o binário. Consulte o README para compilar.

## Para quem usa a 0.9.0

A Preview usa outro diretório de instalação, outro perfil de dados, outra entrada do menu Iniciar e outra chave de inicialização. As capturas originais permanecem na biblioteca anterior. Não há importação automática nesta prévia. Se as duas edições permanecerem abertas, os atalhos registrados pela primeira poderão aparecer como indisponíveis na segunda. Saia pela bandeja da edição que não pretende usar.

## 1.0.0-rc.2 · 13 de dezembro de 2026

- Busca automática e manual no GitHub, com aviso na visão geral e opção de adiar.
- Comparação numérica de versões e separação dos canais Preview e estável.
- Download com progresso, cancelamento e validação do tamanho, SHA-256 e metadados do instalador. Confirmação antes de fechar o SHEREX e reiniciar.
- A edição portátil e as releases sem instalador compatível oferecem acesso às notas da versão.

## 1.0.0-rc.1 · 13 de dezembro de 2026

- Pausar durante a inicialização do gravador agora mantém o relógio parado até a retomada. Cancelar antes de iniciar evita abrir o codificador.
- O gravador sinaliza a ausência de ffmpeg.exe em português e inglês. A barra diferencia a espera da pausa.
- O botão do site oficial abre https://sherexapp.netlify.app/ por ação do usuário. A URL pessoal configurada continua separada.
- Cinco novas verificações automatizadas. Esta é a primeira candidata da série 1.0.0. As candidatas 0.9.1 pertencem à série anterior.

A série 0.9.1 Preview usa a mesma pasta de instalação e perfil. Para atualizar, preserve uma cópia da biblioteca, das capturas e das configurações. Saia pela bandeja antes de executar o instalador local.

## Histórico da 0.9.1-rc.2

- O SHEREX interrompe a remoção se detectar que o arquivo mudou após a seleção.
- Exportações incompletas não assumem o nome de destino. Arquivos existentes são preservados.
- A janela principal abre com aviso se os textos guardados estiverem corrompidos. O conteúdo original é mantido.
- Na 0.9.1-rc.2, a suíte passou a cobrir 88 verificações, com teste adicional de colagem entre processos.

## Mudanças acumuladas

- A janela ativa usa os limites visíveis do DWM quando disponíveis. Uma seleção usa também a posição de soltura do mouse. A lista de monitores é atualizada ao recuperar o foco, e o temporizador verifica se a tela escolhida continua conectada.
- A gravação trata término inesperado do codificador, tempo de espera excessivo, dispositivo indisponível e erro na faixa WAV. O histórico ignora arquivos parciais. A parada pode incluir repetição de quadros para manter duração. Atraso acima de dez segundos interrompe a operação com erro.
- O histórico usa uma projeção SQLite ordenada sem miniaturas, agrupamento de consultas ao disco e lotes de 60 itens na interface. Os registros originais permanecem no banco.
- PNG é escrito diretamente no fluxo, e JPEG e WebP recebem pixels do bitmap. A imagem é validada antes da decodificação completa. Limites de 128 MiB no arquivo de entrada, 50 milhões de pixels e 32.767 pixels por eixo. Dimensões extremas ainda podem ultrapassar limites do ambiente.
- Navegação compacta, atualização com indicação de progresso, tratamento de respostas fora de ordem, diálogos com foco nativo e Esc, Ctrl+Z e Ctrl+Y no editor, avisos de áudio ausente e preferência por movimento reduzido.
- Instalador por usuário, com compressão LZMA, detecção do WebView2 e bloqueio durante uso da Preview. O FFmpeg completo continua incluído.

## Antes de instalar

Use a pasta release/1.0.0-rc.2. Compare os arquivos com SHA256SUMS.txt. Mantenha os arquivos ao lado do executável na versão portátil. Consulte [validação](VALIDATION.md), [segurança](SECURITY.md) e [licenças](LICENSES.md) para limitações e critérios de liberação.
