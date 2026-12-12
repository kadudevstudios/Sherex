# Contribuições

Desenvolva em uma pasta isolada no Windows. Siga DEVELOPMENT.md para preparar as dependências.

1. Descreva o comportamento e inclua um caso reproduzível com dados descartáveis.
2. Preserve o contrato entre src/api.ts e native/Commands.cs. Novos comandos devem limitar origens, tipos, caminhos e permissões.
3. Não adicione telemetria, captura implícita, leitura contínua do clipboard ou remoção sem confirmação. Mostre o estado real das operações.
4. Revise textos em português e inglês, foco por teclado, contraste, estados de erro e os dois temas.
5. Use Prettier no frontend e CSharpier no host e nos testes. Execute a suíte e documente o que ficou sem cobertura.
6. Não versionar mídia pessoal, banco de dados, perfis WebView2, chaves, certificados ou diretórios de saída.

A autoria do produto é da KaduDev Studios. Consulte os termos de cada dependência antes de incorporar novos componentes.

Abra uma issue com versão do Windows, arquitetura, escala de cada tela, formato de saída e passos de reprodução. Use dados descartáveis. Para falhas de segurança siga [SECURITY.md](SECURITY.md) e evite detalhes sensíveis em issues públicas. Aponte mudanças para `main`, descreva os testes realizados e confira `git diff --cached`. O repositório não concede licença de redistribuição do produto.
