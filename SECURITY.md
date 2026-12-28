# Segurança e privacidade · 2.0.0-alpha.1

## Escopo da revisão

Foram revisados os fontes próprios em native, src, tests, qa, a política do index.html, o gerador de ícone, os projetos .NET, scripts de build e NSIS. As dependências foram avaliadas por inventário, licenças encontradas e avisos de vulnerabilidade disponíveis. Esta revisão não cobre linha por linha os projetos de terceiros, os binários do Windows ou o runtime do navegador.

## Alterações na Alpha

O OCR usa o mecanismo local do Windows e recebe os pixels selecionados. O texto só vai para a área de transferência por uma ação explícita. Outros programas e recursos de sincronização do Windows podem ler essa área. Os nomes de coleção ficam no banco local. O seletor do FFmpeg valida o SHA-256 da cópia antes de publicá-la. O gravador continua aceitando um ffmpeg.exe instalado diretamente na pasta do programa. Proteja essa pasta. A validação do seletor não impede alterações posteriores.

## Limites de confiança

- Somente conteúdo empacotado em ui é mapeado para o host virtual. A navegação externa, novas janelas, drops, downloads e pedidos de permissão do WebView2 são bloqueados. A origem e a página corrente devem corresponder ao index.html. A política de conteúdo limita scripts à origem local e usa `connect-src 'none'`. O host usa comandos definidos no código, sem interface genérica de shell.
- Captura e gravação são iniciadas por ações da interface, bandeja ou combinações registradas. O aplicativo usa os direitos do usuário da sessão. O microfone e o loopback são opcionais e começam desativados. A interface avisa sobre conflitos de atalhos. O Windows pode negar o acesso. Não há tentativa de contornar conteúdo protegido.
- A revisão estática não encontrou rotina de upload ou telemetria de capturas. O link configurável exige HTTPS e uma ação explícita. Não foi feita auditoria de tráfego do sistema. WebView2, Windows, sincronização de pastas e histórico do clipboard possuem políticas próprias. Use pasta local sem sincronização quando necessário.
- O FFmpeg é resolvido junto ao executável. O processo é iniciado sem shell e com argumentos separados. Os formatos, parâmetros e nomes são restritos. O script verifica hashes das entradas FFmpeg e NSIS e a restauração NuGet bloqueada. Esses hashes identificam os arquivos locais revisados e não atestam, sozinhos, a origem ou a integridade após instalação.
- O histórico recebe IDs e consulta o banco com parâmetros. Há validação de tipo, extensão, nome e caminho local. Arquivos virtuais ou links no componente final podem ser recusados. Não há isolamento contra adulteração pelo mesmo usuário, troca de arquivos entre checagem e acesso ou junções em diretórios ancestrais. Use uma pasta exclusiva sob seu controle. Não execute elevado.
- A remoção revalida os metadados observados antes de exibir a confirmação. Se um arquivo ausente reaparecer ou um arquivo selecionado mudar, a operação é interrompida. Arquivos indistinguíveis pelos metadados e trocas após a última verificação ainda são riscos residuais.
- O arquivo final de uma gravação só é disponibilizado após parada, saída bem-sucedida, validação de tamanho e eventual multiplexação. A mudança de nome ocorre no diretório final. A biblioteca é atualizada em seguida. Se o SQLite falhar nesse último passo, a mídia pronta pode existir sem registro. Não há transação distribuída entre NTFS e SQLite.
- Os temporários de mídia e áudio são locais. O encerramento normal limpa a pasta temporária específica. Falha de energia ou encerramento forçado do host podem deixar resíduos em %TEMP% e arquivos .partial no destino. Estes não são cadastrados como gravações prontas. A prévia não recupera sessões interrompidas. Não remova temporários de outro processo ou de uma gravação ativa.
- O perfil em %LOCALAPPDATA%\KaduDev\Sherex-Alpha contém o banco, miniaturas, configurações, perfil do navegador e até 50 textos adicionados pelo usuário. Eles não recebem criptografia adicional. Remover uma entrada não garante apagamento forense. Não armazene credenciais. O desinstalador preserva dados pessoais. Logs de QA podem conter caminhos locais, versões e métricas. Redija-os antes de compartilhar.

## Verificação e resposta

Use `npm audit`, `dotnet package list --project native --vulnerable --include-transitive`, `dotnet restore native --locked-mode` e os testes de falha descritos em VALIDATION.md. Em caso de incidente, interrompa a gravação, preserve uma cópia do banco e informe versão, ambiente, passos e efeito à KaduDev Studios por canal privado verificado. Não inclua capturas pessoais, conteúdo do clipboard ou tokens. Não há canal de divulgação pública configurado nesta prévia.

## Assinatura planejada

A build RC é **não assinada**. O campo CompanyName não fornece identidade verificada pelo Windows. Para produção, use um certificado de assinatura de código da organização em armazenamento protegido, com permissões mínimas no ambiente de release. Não inclua PFX ou senha no repositório.

1. Validar o pacote e verificar assinaturas dos binários de terceiros sem modificá-los.
2. Assinar Sherex.exe após dotnet publish e antes do NSIS. Exemplo em um agente de release onde o certificado está no repositório do usuário e as variáveis foram provisionadas.
3. Configurar assinatura do desinstalador na etapa NSIS de produção, assinar o instalador gerado, executar verificação e regenerar SHA256SUMS.txt somente após as assinaturas.
4. Repetir instalação, execução e desinstalação em máquinas limpas, conferindo o nome do signatário e o carimbo de tempo. Rejeitar publicação se qualquer verificação falhar.

```powershell
signtool sign /sha1 $env:SIGN_CERT_THUMBPRINT /fd SHA256 /tr $env:RFC3161_URL /td SHA256 $arquivo
signtool verify /pa /all /v $arquivo
```

O argumento /sha1 seleciona a impressão digital do certificado. O resumo de assinatura e o carimbo usam SHA-256. Consulte [SignTool](https://learn.microsoft.com/en-us/windows/win32/seccrypto/signtool) e as [orientações de segurança do WebView2](https://learn.microsoft.com/en-us/microsoft-edge/webview2/concepts/security).

## Publicação do código-fonte

Antes de cada push, revise o índice e as referências, incluindo tags. Execute `git status --short`, `git diff --cached --check` e `gitleaks git . --log-opts=--all --redact`. Examine separadamente as mídias e o inventário de objetos. Não adicione logs locais, bancos, arquivos de ambiente, certificados, chaves ou artefatos compilados. Caso encontre um segredo, pare a publicação e providencie revogação, remoção do histórico afetado e nova verificação.

## Atualizações

O host consulta a API pública do GitHub via HTTPS sem autenticação nem cookies. A requisição inclui o IP da conexão e o User-Agent SHEREX com a versão. Não inclui arquivos, capturas, histórico ou preferências. A consulta automática é ativada por padrão e pode ser desligada em Configurações.

O WebView2 não escolhe o endereço do instalador nem o caminho do arquivo. O host aceita somente o ativo Sherex-Setup.exe do repositório oficial, com redirecionamento HTTPS limitado a release-assets.githubusercontent.com. Há limite de 512 MiB e dez minutos. O instalador é conferido em arquivo aberto para leitura antes de pedir confirmação. Versão, empresa e produto são metadados declaratórios. O SHA-256 fornecido pela mesma API identifica o conteúdo, mas não protege contra comprometimento da conta publicadora. Ainda não há validação Authenticode pelo atualizador. Não instale caso não confie na publicação.

O pacote usa a subpasta Updates do perfil da Alpha. Uma falha ou cancelamento dispara tentativa de limpeza. Pacotes restantes com nomes GUID são removidos na próxima abertura, quando possível. A atualização da Alpha mantém a pasta anterior e tenta restaurá-la se a substituição ou o início do processo falhar. O instalador não reverte mudanças no perfil, falhas após a abertura ou quedas de energia. Podem restar pastas de preparação. Testar recuperação de falhas e assinatura antes do lançamento estável.
