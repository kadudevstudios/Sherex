# Desenvolvimento e entrega

## Etapas

0. Auditar Windows, compiladores, SDKs, codificadores e caminhos de dados.
1. Validar persistência SQLite, capturas, atalhos e cálculo real de espaço.
2. Integrar ferramentas, edição não destrutiva, atraso, bandeja e ações após captura.
3. Gravar pixels reais, descontar pausas e verificar a saída com FFprobe.
4. Revisar acessibilidade, desempenho, interface, licenças e tratamento de erros.
5. Publicar x64, instalar, abrir, desinstalar e registrar as evidências. Manter o status de pré-lançamento enquanto a matriz de validação tiver lacunas.

## Ambiente

Windows x64 com sessão interativa desbloqueada, Node 24, npm, PowerShell 7, SDK .NET 10, WebView2 Runtime e FFmpeg full no PATH. O empacotador verifica a cópia de QA do FFmpeg full 9.0.2 de Gyan. O instalador não a inclui. Novos builds do codificador precisam de revisão de origem, licença, hash e regressão. O script baixa NSIS portátil e verifica o hash fixado. O executável publicado inclui runtime gerenciado. Mantenha ao lado dele as DLLs nativas e a UI. O gravador procura ffmpeg.exe nessa pasta.

## Rotina

Execute a preparação do README. Use `npm run build` para regenerar o ícone, verificar tipos e gerar dist. Use `dotnet build native -c Release` para verificar C#. Para executar a versão de desenvolvimento, use `npm start`. O host sempre lê a UI compilada.

Use `npm test` depois de compilar a UI. A suíte abre janelas reais. Deixe o desktop visível, sem outras janelas sobre a área de teste. Captura a área de trabalho em memória e grava trechos da janela laranja no diretório temporário indicado no log. Não grava áudio. O teste do clipboard é pulado se houver dados. O teste de interface cria outro perfil, verifica o WebView2 e salva build/overview.png. A suíte retorna erro em falhas de asserção.

Use `./build.ps1` para gerar release/2.0.0-alpha.1/win-x64 e release/2.0.0-alpha.1/Sherex-Setup.exe. O pacote anterior da pasta win-x64 é movido para build/previous-* para evitar resíduos. O parâmetro -SkipTests serve para iteração local. Não use esse parâmetro como evidência de validação.

## Checklist manual complementar

- Verificar atalhos em outro aplicativo, com SHEREX minimizado e com Print Screen reservado pelo Windows.
- Exercitar 100%, 125%, 150% e 200% de escala, telas com origem negativa, retrato e conexões a quente.
- Comparar os pixels de uma região com uma imagem conhecida. Conferir Z, Esc, atraso e rolagem em aplicativos diferentes.
- Usar mídia de teste consentida para microfone, loopback e mistura. Verificar sincronismo antes e depois de pausas e em sessões longas. Exercitar disco cheio, dispositivo desconectado e encerramento durante gravação.
- Conferir no editor todas as ferramentas, transparência e imagens grandes. Validar exclusão e revisão por idade em pasta descartável. Não usar dados reais nesses testes.
- Repetir instalação e remoção em Windows 10 e 11 limpos, com e sem WebView2, e revisar os avisos de terceiros antes da publicação.

## Ensaios opcionais

Use `dotnet run --project tests -- --loopback` apenas em ambiente de teste com uma saída secundária livre. A rotina exclui as saídas multimídia e de comunicação padrão, procura uma saída sem sessão ativa e usa silêncio digital para testar a captura WASAPI. Não usa microfone. A opção `--clipboard` tenta usar uma estação Windows independente, que pode ser recusada pelo sistema. A suíte comum testa o clipboard se estiver vazio. Não é necessário elevar o SHEREX.
 
## Validação adicional da RC

Use PowerShell 7. Verifique a origem do FFmpeg e do NSIS. A restauração normal usa native/packages.lock.json. A publicação autocontida usa native/packages.publish.lock.json para incluir ILLink sem alterar o lock comum. O build fixa os hashes das ferramentas usadas nesta avaliação e exige o lock NuGet. Para outra versão, revise a procedência, os avisos e a matriz de testes antes de mudar qualquer hash.

- `dotnet run --project qa -c Release -- 12` mede inicialização da janela, memória do processo de teste, captura, persistência, listagem e codificação. Mantenha a janela laranja livre de sobreposições.
- `dotnet run --project qa -c Release -- 300` e `dotnet run --project qa -c Release -- 120 webm` exercitam gravações sem áudio. A última linha informa o caminho para ffprobe. O teste grava pixels reais. Não posicione informações privadas na frente da janela de teste.
- `dotnet run --project qa -c Release -- interrupt` termina apenas um processo filho de QA que grava uma área controlada. Confere a ausência de publicação e inspeciona resíduos.
- `dotnet run --project qa -c Release -- review` percorre todas as telas com dois perfis de exibição e testa o cancelamento do atraso.
- `dotnet run --project qa -c Release -- clipboard` substitui brevemente a área de transferência do Windows e tenta restaurá-la. Use em perfil de testes sem conteúdo importante. A rotina rejeita formatos que não consegue preservar. Uma alteração externa durante o teste pode impedir a restauração. O receptor é outro processo de QA com WinForms e WPF.
- `dotnet run --project tests -- --mic` é opcional. Captura cerca de dois segundos do microfone padrão. Execute apenas em ambiente consentido. A mídia é removida após a inspeção com ffprobe.
- `./qa/Install.ps1` faz instalação real para o usuário atual, compara hashes, testa a interface e a segunda instância e desinstala a Alpha. Execute sem instalação Alpha preexistente. Ele preserva o perfil de dados.

Os relatórios locais em qa/results podem incluir nomes de pasta do Windows. Não publique os logs brutos.

- `./qa/Recovery.ps1` compila a seção de troca do NSIS com arquivos de teste dentro de build. Exercita troca bem-sucedida e falhas simuladas de renomeação e início de processo.
- `dotnet run --project qa -c Release -- 7 nvenc` testa NVENC. Verifique a saída gpu=True e inspecione a mídia com ffprobe.
- O empacotamento demanda FFmpeg para a suíte local. O binário fica fora do instalador público.

## Conferir o pacote sem instalar

Depois de compilar, execute `./qa/Payload.ps1` no PowerShell 7 com o 7-Zip instalado. Para indicar outro caminho, use o parâmetro `-SevenZip`. A verificação confere a versão do instalador e do aplicativo, extrai o pacote NSIS em uma pasta temporária e compara os hashes SHA-256 dos arquivos da pasta win-x64. A comparação não substitui o teste de instalação, atualização e remoção em um perfil descartável.

## Preparar a prévia local

Execute `./qa/PrepareRelease.ps1` após o empacotamento. A rotina verifica o conteúdo, prepara os três anexos em `release/2.0.0-alpha.1/GitHub` e coloca a descrição ao lado da pasta. Use o título SHEREX 2.0.0-alpha.1, tag v2.0.0-alpha.1 e marque pré-lançamento. Não inclua arquivos da pasta build nem o perfil local.

## Publicar atualizações compatíveis

A versão vem de AssemblyInformationalVersion, sem o sufixo de compilação. Use tags vX.Y.Z-alpha.N com o indicador de pré-lançamento no GitHub. A consulta cobre as 100 releases mais recentes da API. A Alpha ignora RCs e estáveis. Estáveis ignoram candidatas e pré-lançamentos. Se a versão mais nova não tiver instalador, o cliente oferece apenas as notas. Nunca substitua uma versão já distribuída pela mesma tag.

Depois da aprovação da distribuição, publique o instalador como Sherex-Setup.exe na release correspondente. Confira o digest SHA-256 informado pela API. Preserve ProductName SHEREX Alpha, CompanyName KaduDev Studios, FileVersion igual à versão sem v e suporte ao argumento /SHEREXUPDATE nos instaladores compatíveis. O NSIS aguarda até 15 segundos pela liberação do mutex, instala no perfil e reabre o aplicativo. Se a edição estável mudar de produto, diretório ou perfil, defina a migração antes de habilitar esse caminho.

Execute `dotnet run --project qa -c Release -- updates` para uma consulta real sem instalação. Em uma máquina descartável, valide um upgrade com dois pacotes aprovados, backup do perfil, recusa, interrupção de rede, instalador adulterado, gravação em andamento e reabertura após o aceite.
