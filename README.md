# SHEREX — THE SCREEN EATER.

A modern Windows screenshot and screen recording application developed by KaduDev Studios.

Built for speed, productivity and a little bit of chaos.

**2.0.0-alpha.1 · pré-lançamento para Windows x64 · Copyright © 2026 KaduDev Studios**

[Site oficial](https://sherexapp.netlify.app/) · [Notas da Alpha](RELEASE_NOTES.md)

O SHEREX é um produto oficial da **KaduDev Studios** para capturar, editar, gravar e organizar a tela no Windows. O repositório publica o código-fonte. A [release histórica 0.9.0](https://github.com/kadudevstudios/Sherex/releases/tag/v0.9.0) é uma referência anterior. Use a tag correspondente ao pacote para consultar seus fontes.

![Visão geral do SHEREX Alpha com biblioteca de teste vazia](docs/screenshots/alpha-overview.png)

## Novidades da Alpha

- Personalize o tema, as cores e o movimento em **Configurações**. Clique no mascote para descobrir dicas de seleção.
- Use **OCR** para ler uma região ou a imagem base no editor. Revise o texto antes de copiar. O Windows precisa de reconhecimento de texto para o idioma do perfil.
- Ao selecionar uma região, **W** enquadra a janela que estava em foco e **M** usa o monitor sob o cursor. Use as setas para mover, **Shift** para redimensionar e **Ctrl** para passos de dez pixels.
- Na miniatura do histórico, escolha uma coleção e marque a estrela. Clique em **Aplicar**. Combine a busca por nome ou coleção com o filtro de favoritos.
- No editor, abra **Camadas e acabamento** para criar até 16 camadas de texto, ordenar, ocultar e ajustar a opacidade. Escolha um efeito, uma margem e um fundo. A última camada fica na frente. A cópia é uma imagem única. As camadas são mantidas somente na edição atual.

## Funcionalidades

- Capture todos os monitores, uma janela, um monitor ou uma região. Use atraso, lupa e rolagem experimental.
- Grave em MP4, WebM ou GIF. Pause, retome e finalize pela barra flutuante ou bandeja.
- Anote com setas, texto, numeração, desfoque e destaque. Exporte PNG, JPEG ou WebP.
- Encontre arquivos no histórico local, acompanhe espaço em disco e confirme a limpeza por idade.
- Automatize a ação após a captura. Gere códigos QR, selecione cores e guarde textos manualmente.

## Tecnologias e requisitos

O host em C# usa .NET 10, WinForms e WebView2. React, TypeScript e Vite produzem a interface local. SQLite armazena o histórico, SkiaSharp processa imagens, NAudio acessa WASAPI e FFmpeg codifica vídeo.

O ambiente validado é Windows 11 x64 com Microsoft Edge WebView2 Runtime e uma tela. Windows 10 x64 continua na matriz de validação. Para desenvolvimento, use Node 24, npm, SDK .NET 10, PowerShell 7 e FFmpeg full com FFprobe.

A Alpha exige Windows 10 build 19041 ou superior, em x64. Tem instalação, perfil e canal próprios. A biblioteca da RC2 permanece separada. Faça backup antes de experimentar uma prévia.

## Atualizações pelo GitHub

A partir da **2.0.0-alpha.1**, o SHEREX consulta as releases públicas de kadudevstudios/Sherex ao abrir e a cada seis horas. Em **Configurações**, use **Verificar agora** ou desmarque **Buscar atualizações no GitHub** e salve. O SHEREX continua funcionando sem conexão.

Quando houver uma versão mais recente, a visão geral exibe **Atualização disponível**. Use **Mais tarde** para ocultar o aviso nessa sessão. A opção permanece em Configurações. As versões portáteis direcionam ao GitHub. Releases que só oferecem fontes ou não têm pacote verificável não fornecem instalação pelo aplicativo.

Em uma instalação padrão, clique em **Atualizar agora** para baixar o instalador disponível. Você pode cancelar o download. Salve as edições e finalize gravações antes de confirmar a instalação e o reinício. O instalador prepara a nova pasta antes da troca e tenta restaurar a anterior se a troca ou a criação do processo falhar. A cópia anterior fica em `%LOCALAPPDATA%\Programs\*.SHEREX-Alpha.previous`. Uma falha posterior à abertura ou um problema no banco requer recuperação manual. Mantenha backup do perfil.

## Instalar e abrir

Instale **Sherex-Setup.exe** manualmente para entrar no canal Alpha. A Alpha consulta apenas tags no formato `vX.Y.Z-alpha.N`. O .NET acompanha a instalação. É necessário ter o Microsoft Edge WebView2 Runtime. Os binários estão sem assinatura Authenticode. Para uso portátil, mantenha toda a pasta `release/2.0.0-alpha.1/win-x64` junta e abra `Sherex.exe`.

A janela fecha para a bandeja por padrão. Clique duas vezes no ícone para restaurar, ou escolha **Sair** no menu antes de desinstalar. Use Aplicativos instalados do Windows para remover o programa. O desinstalador preserva a biblioteca e os arquivos pessoais.

## Primeira captura

1. Em **Captura**, escolha a tela, o monitor, a janela ativa, uma região ou a rolagem. Se necessário, configure um atraso e alterne para a janela desejada.
2. Para região, arraste com o mouse. **Z** alterna a lupa, **Enter** confirma e **Esc** cancela.
3. Em **Fluxos de trabalho**, escolha o prefixo, a pasta e a ação depois de salvar. As ações disponíveis são copiar, editar ou abrir a pasta.
4. Em **Histórico**, abra a miniatura para localizar, copiar, exportar, renomear, editar ou enviar à lixeira. Um arquivo movido é marcado como ausente. Nesse caso é possível esquecer o registro.
5. No editor, escolha a ferramenta e arraste na imagem. Texto e numeração são posicionados por clique. O editor salva cópias com prefixo e sufixo exclusivo. Para converter, escolha o formato da cópia. Para redimensionar, informe largura e altura em pixels e aplique.

## Gravação

O FFmpeg é opcional e separado. No gravador, abra **Baixar** e extraia o pacote estático Gyan 9.0.2 full. Use **Selecionar ffmpeg.exe** para importar o executável da pasta bin. A compilação deve corresponder ao [hash aprovado](packaging/Recording.txt). MP4 oferece x264 ou NVENC com retorno à CPU se a sondagem inicial falhar. A indicação na tela mostra qual foi usado.

Escolha área, formato, largura, FPS, bitrate e dispositivos em **Gravador de tela**. O padrão é sem áudio. Clique em **Iniciar gravação**. Clique no cronômetro da barra flutuante para acessar todos os controles. Use os botões da barra para pausar ou parar. O cancelamento pede confirmação. GIF não inclui áudio.

| Atalho padrão | Ação |
| --- | --- |
| Print Screen | Selecionar região |
| Ctrl + Print Screen | Todas as telas |
| Alt + Print Screen | Janela em foco |
| Ctrl + Shift + R | Iniciar ou parar gravação da área de trabalho inteira |
| Ctrl + Shift + S | Abrir captura |

Conflitos aparecem na janela. Troque a combinação em Configurações ou deixe o campo vazio para desativá-la.

## Dados e privacidade

A raiz padrão é `%LOCALAPPDATA%\KaduDev\Sherex-Alpha`. A biblioteca fica em `library.db`, as imagens e gravações em `Captures`, e o perfil do WebView2 em `web`. O banco contém miniaturas e os textos que você escolheu guardar, sem criptografia adicional. Não guarde senhas. Não há envio de arquivos pelo aplicativo. Uma pasta sincronizada escolhida pelo usuário pode ser enviada pelo provedor de sincronização.

O painel soma arquivos registrados existentes e os demais arquivos diretamente na pasta atual, sem percorrer subpastas. O gráfico guarda a última medição de cada dia de uso, até 30 pontos exibidos. O limite por idade gera uma sugestão de revisão. A remoção exige seleção e confirmação.

## Execução local

Com Node 24, SDK .NET 10, PowerShell 7, WebView2 e FFmpeg full no PATH, execute na raiz do projeto.

```powershell
git clone https://github.com/kadudevstudios/Sherex.git
Set-Location Sherex
npm ci
New-Item -ItemType Directory -Force build
Copy-Item (Get-Command ffmpeg.exe).Source build/ffmpeg.exe
npm start
```

## Compilação e testes

Feche a Alpha pelo menu da bandeja. Use um desktop interativo sem conteúdo privado visível. Os testes exercitam a captura real. A suíte padrão não grava áudio.

```powershell
npm run build
dotnet restore native --locked-mode
dotnet build native -c Release
npm test
```

Para gerar o pacote Windows, rode `./build.ps1`. O empacotamento exige o build Gyan full 9.0.2 do FFmpeg e verifica os hashes do codificador e do NSIS. Veja [instruções de desenvolvimento](DEVELOPMENT.md) para os ensaios opcionais e versões fixadas.

## Limitações conhecidas

- Validado localmente no Windows 11 com um monitor. Windows 10, DPI misto e vários monitores ainda exigem testes físicos.
- A janela ativa é a área visível em foco quando o atraso termina. A gravação usa um retângulo fixo. Sobreposições podem aparecer, e conteúdo protegido pode ficar preto. O cursor não é composto nos quadros.
- A rolagem usa até 12 passos e compara áreas sobrepostas. Selecione conteúdo estático sem cabeçalhos fixos. Mover o mouse interrompe a sequência. Não há garantia de união correta com animações ou padrões repetidos.
- FPS é uma meta. Carga elevada pode gerar repetição de quadros. Teste clipes curtos antes de gravações longas. Áudio usa WAV temporário e está sujeito ao limite do formato. A estimativa por bitrate não inclui áudio nem overhead.
- O editor trabalha com imagens estáticas. Importar GIF usa o primeiro quadro. A prévia do histórico usa miniaturas. A reprodução usa o aplicativo associado no Windows.
- O idioma inglês cobre a interface principal. Algumas mensagens nativas e frases de personalidade permanecem em português.
- Esta build está em avaliação. Antes de distribuição pública, revisar licenças e fontes correspondentes, assinatura, áudio e a matriz de compatibilidade.

Consulte [arquitetura](ARCHITECTURE.md), [desenvolvimento](DEVELOPMENT.md), [validação](VALIDATION.md), [créditos](THIRD-PARTY.md) e [mudanças](CHANGELOG.md).

## Homologação para a versão estável

- Testar escalas mistas, monitores adicionais, Windows 10 e instalações limpas.
- Validar gravações de várias horas e sincronização de microfone com áudio do sistema.
- Melhorar recuperação após interrupção, navegação por teclado e compatibilidade com leitores de tela.
- Concluir a revisão de licenças e verificar assinatura digital antes de distribuir instaladores.

## Créditos e uso do código

Developed by KaduDev Studios. Copyright © 2026 KaduDev Studios. Código proprietário publicado para consulta. Não foi concedida uma licença de código aberto. Consulte [licenças e componentes](LICENSES.md) e [como contribuir](CONTRIBUTING.md).
