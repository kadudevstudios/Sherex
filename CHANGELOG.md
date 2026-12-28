# Histórico de versões

## 2.0.0-alpha.1

- Canal Alpha separado, OCR do Windows, ajustes da seleção por teclado, MP4 NVENC e importação verificada do codificador.
- Camadas de texto, prévia da exportação, efeitos, fundos, favoritos e coleções.
- Mascote interativo, temas de destaque e controle de movimento. O instalador preserva a pasta anterior nas atualizações.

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

## 0.9.1-rc.2 · 12 de dezembro de 2026

- Revalidação de presença, caminho, tamanho e datas após confirmação de exclusão. Exportação por arquivo temporário exclusivo.
- Validação de textos locais, IDs do histórico e teclas modificadoras. Liberação explícita dos canvases descartados.
- Lock NuGet específico para publicação autocontida. Onze verificações novas e teste de colagem externa mais rigoroso.
- Importação do código histórico da versão 0.9.0 para a tag v0.9.0.

## 0.9.1-rc.1 · 12 de dezembro de 2026

- Proteções contra gravação interrompida, validação de mídia, gerenciamento de tempo de espera do FFmpeg e revisão do canal WebView2.
- Listagem otimizada, atalhos do editor, melhor tratamento de DPI e estado de áudio.
- Prévia com instalação paralela, LZMA, conferência de dependências e ensaios de falha.
- Consulte [notas da versão](RELEASE_NOTES.md) e [validação](VALIDATION.md).

## 0.9.0 · 12 de dezembro de 2026

Primeiro pré-lançamento Windows x64 da KaduDev Studios.

- Captura de tela, região congelada com lupa, janela ativa, monitor, temporizador e rolagem experimental.
- Biblioteca SQLite, miniaturas sob demanda, armazenamento diário e revisão de arquivos antigos.
- Editor, fluxos de captura, ferramentas locais, atalhos configuráveis e bandeja.
- Gravador FFmpeg com pausa, formatos MP4, WebM e GIF, seleção WASAPI e barra de controles.
- Interface em português e inglês, temas escuro e claro, identidade original e instalador NSIS por usuário.
- Corrigida a ordem de fechamento do fluxo de vídeo para aguardar o FFmpeg antes da remoção dos arquivos temporários.

Consulte VALIDATION.md para o alcance dos testes.
