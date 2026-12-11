# Progresso da Coleta de Infraestrutura de Redes de Telecom

## Demonstração

- CRUD de estações em C# e Blazor Server, com dados fictícios em memória.
- Campos básicos alinhados à aba Informações Gerais de Estação do formulário de 2026.
- Busca, validação de identificação duplicada e aceitação de ponto ou vírgula em coordenadas e altitude.
- Verificado no navegador com cadastro, edição, busca, exclusão e entradas inválidas.
- Grade com filtro por tipo e ordenação crescente ou decrescente por identificação ou município.
- Testes xUnit para CRUD, identificação duplicada e limites de coordenadas. O GitHub Actions verifica compilação, testes e formatação dos arquivos C# em pull requests.
- Interface alinhada à referência do Grupo Kafka, com Source Sans 3, paleta marfim e oliva, cabeçalho fixo e foco no formulário ao abrir uma ação da grade.
- Identidade do projeto atualizada na interface e no título do navegador.
- Navegação da coleta alinhada às abas Definições, Informações Gerais de Estação e Informações de Enlaces da planilha. Os exemplos de prestadora, fornecedores e enlaces são apenas de consulta.

## Projeto oficial

O [escopo completo](docs/escopo.md) descreve o projeto de software. A demonstração ainda não inclui autenticação, banco de dados, cadastro de enlaces, exportação ou o validador da coleta.

Em 11 de dezembro de 2026, foi preparado o [plano de implementação](docs/plano-implementacao.md) para aprovação. Ele define a primeira entrega e documenta os critérios para substituir os dados ilustrativos por uma rede fictícia coerente. A compatibilidade com `.xls` e os leiautes da Anatel aplicáveis ao ano-base seguem pendentes de confirmação.

Os quatro testes do CRUD passaram nesta sessão. A rede fictícia e os arquivos de envio ainda precisam ser implementados e verificados.
