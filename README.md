# SHEREX — THE SCREEN EATER.

A modern screenshot and screen recording application developed by KaduDev Studios.

Built for speed, productivity and a little bit of chaos.

**0.9.1-rc.1 · pré-lançamento para Windows x64 · Copyright © 2026 KaduDev Studios**

A Preview usa uma biblioteca independente. A versão 0.9.0 existente permanece separada. Consulte [notas da versão](RELEASE_NOTES.md), [segurança](SECURITY.md) e [licenças](LICENSES.md).

## Instalar e abrir

Use `release/0.9.1-rc.1/Sherex-Setup.exe` para instalar no perfil do Windows e abrir pelo menu Iniciar. Para rodar a versão portátil, mantenha toda a pasta `release/0.9.1-rc.1/win-x64` junta e abra `Sherex.exe`. O .NET e o FFmpeg vêm no pacote. É preciso ter o Microsoft Edge WebView2 Runtime. O instalador não o baixa. Os binários não têm assinatura Authenticode.

A janela fecha para a bandeja por padrão. Clique duas vezes no ícone para restaurar, ou escolha **Sair** no menu antes de desinstalar. Use Aplicativos instalados do Windows para remover o programa. O desinstalador preserva a biblioteca e os arquivos pessoais.

## Primeira captura

1. Em **Captura**, escolha a tela, o monitor, a janela ativa, uma região ou a rolagem. Se necessário, configure um atraso e alterne para a janela desejada.
2. Para região, arraste com o mouse. **Z** alterna a lupa, **Enter** confirma e **Esc** cancela.
3. Em **Fluxos de trabalho**, escolha o prefixo, a pasta e a ação depois de salvar. As ações disponíveis são copiar, editar ou abrir a pasta.
4. Em **Histórico**, abra a miniatura para localizar, copiar, exportar, renomear, editar ou enviar à lixeira. Um arquivo movido é marcado como ausente. Nesse caso é possível esquecer o registro.
5. No editor, escolha a ferramenta e arraste na imagem. Texto e numeração são posicionados por clique. O editor salva cópias com prefixo e sufixo exclusivo. Para converter, escolha o formato da cópia. Para redimensionar, informe largura e altura em pixels e aplique.

## Gravação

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

A raiz padrão é `%LOCALAPPDATA%\KaduDev\Sherex-Preview`. A biblioteca fica em `library.db`, as imagens e gravações em `Captures`, e o perfil do WebView2 em `web`. O banco contém miniaturas e os textos que você escolheu guardar, sem criptografia adicional. Não guarde senhas. Não há envio de arquivos pelo aplicativo. Uma pasta sincronizada escolhida pelo usuário pode ser enviada pelo provedor de sincronização.

O painel soma arquivos registrados existentes e os demais arquivos diretamente na pasta atual, sem percorrer subpastas. O gráfico guarda a última medição de cada dia de uso, até 30 pontos exibidos. O limite por idade gera uma sugestão de revisão. A remoção exige seleção e confirmação.

## Desenvolvimento

Com Node 24, SDK .NET 10, PowerShell 7, WebView2 e FFmpeg full no PATH, execute na raiz do projeto.

```powershell
npm ci
New-Item -ItemType Directory -Force build
Copy-Item (Get-Command ffmpeg.exe).Source build/ffmpeg.exe
npm start
```

Feche o aplicativo pelo menu da bandeja antes dos testes. Use `npm run build` e `npm test` para testar com desktop interativo. Use `./build.ps1` para compilar, testar, publicar e empacotar.

## Limitações conhecidas

- Validado localmente no Windows 11 com um monitor. Windows 10, DPI misto e vários monitores ainda exigem testes físicos.
- A janela ativa é a área visível em foco quando o atraso termina. A gravação usa um retângulo fixo. Sobreposições podem aparecer, e conteúdo protegido pode ficar preto. O cursor não é composto nos quadros.
- A rolagem usa até 12 passos e compara áreas sobrepostas. Selecione conteúdo estático sem cabeçalhos fixos. Mover o mouse interrompe a sequência. Não há garantia de união correta com animações ou padrões repetidos.
- FPS é uma meta. Carga elevada pode gerar repetição de quadros. Teste clipes curtos antes de gravações longas. Áudio usa WAV temporário e está sujeito ao limite do formato. A estimativa por bitrate não inclui áudio nem overhead.
- O editor trabalha com imagens estáticas. Importar GIF usa o primeiro quadro. A prévia do histórico usa miniaturas. A reprodução usa o aplicativo associado no Windows.
- O idioma inglês cobre a interface principal. Algumas mensagens nativas e frases de personalidade permanecem em português. Não há atualização automática.
- Esta build está em avaliação. Antes de distribuição pública, revisar licenças e fontes correspondentes, assinatura, áudio e a matriz de compatibilidade.

Consulte [arquitetura](ARCHITECTURE.md), [desenvolvimento](DEVELOPMENT.md), [validação](VALIDATION.md), [créditos](THIRD-PARTY.md) e [mudanças](CHANGELOG.md).
