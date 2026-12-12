# SHEREX Preview 0.9.1-rc.2

12 de dezembro de 2026 · KaduDev Studios · Windows x64

Pré-lançamento para validação local. A versão 1.0.0 continua em avaliação. O executável e o instalador não têm assinatura digital.

## Para quem usa a 0.9.0

A Preview usa outro diretório de instalação, outro perfil de dados, outra entrada do menu Iniciar e outra chave de inicialização. As capturas originais permanecem na biblioteca anterior. Não há importação automática nesta prévia. Se as duas edições permanecerem abertas, os atalhos registrados pela primeira poderão aparecer como indisponíveis na segunda. Saia pela bandeja da edição que não pretende usar.

## Novidades da RC2

- O SHEREX interrompe a remoção se detectar que o arquivo mudou após a seleção.
- Exportações incompletas não assumem o nome de destino. Arquivos existentes são preservados.
- A janela principal abre com aviso se os textos guardados estiverem corrompidos. O conteúdo original é mantido.
- A suíte agora cobre 88 verificações, com teste adicional de colagem entre processos.

## Mudanças acumuladas

- A janela ativa usa os limites visíveis do DWM quando disponíveis. Uma seleção usa também a posição de soltura do mouse. A lista de monitores é atualizada ao recuperar o foco, e o temporizador verifica se a tela escolhida continua conectada.
- A gravação trata término inesperado do codificador, tempo de espera excessivo, dispositivo indisponível e erro na faixa WAV. O histórico ignora arquivos parciais. A parada pode incluir repetição de quadros para manter duração. Atraso acima de dez segundos interrompe a operação com erro.
- O histórico usa uma projeção SQLite ordenada sem miniaturas, agrupamento de consultas ao disco e lotes de 60 itens na interface. Os registros originais permanecem no banco.
- PNG é escrito diretamente no fluxo, e JPEG e WebP recebem pixels do bitmap. A imagem é validada antes da decodificação completa. Limites de 128 MiB no arquivo de entrada, 50 milhões de pixels e 32.767 pixels por eixo. Dimensões extremas ainda podem ultrapassar limites do ambiente.
- Navegação compacta, atualização com indicação de progresso, tratamento de respostas fora de ordem, diálogos com foco nativo e Esc, Ctrl+Z e Ctrl+Y no editor, avisos de áudio ausente e preferência por movimento reduzido.
- Instalador por usuário, com compressão LZMA, detecção do WebView2 e bloqueio durante uso da Preview. O FFmpeg completo continua incluído.

## Antes de instalar

Use a pasta release/0.9.1-rc.2. Compare os arquivos com SHA256SUMS.txt. Mantenha os arquivos ao lado do executável na versão portátil. Consulte [validação](VALIDATION.md), [segurança](SECURITY.md) e [licenças](LICENSES.md) para limitações e critérios de liberação.
