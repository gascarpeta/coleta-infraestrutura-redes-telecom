# Escopo do projeto CIRT

A **Coleta de Infraestrutura de Redes de Telecom** é um projeto de software para preencher, validar e exportar a Coleta de Infraestrutura de Redes de Transporte. A interface será em português do Brasil e terá como referência visual a tipografia, as cores e a navegação do site do Grupo Kafka. A marca e os dados de exemplo são do próprio projeto e fictícios.

## Como o formulário vira uma interface web

Na aba **Coleta de dados**, a navegação segue as três abas visíveis do formulário de 2026. **Definições** vira uma página de ajuda e orienta os rótulos dos campos. **Informações Gerais de Estação** agrupa prestadora, fornecedores, estações e equipamentos de radiofrequência, seguindo a ordem dos cabeçalhos da linha 24. **Informações de Enlaces** segue os cabeçalhos da linha 11, com origem, destino, meio, CNPJ da proprietária, swap, capacidade, abertura, localidades, WKT e SRID. A aba oculta **Lista** fornece opções aos seletores, como tipos de estação, meios de acesso e respostas S/N.

O site usa os mesmos registros da coleta para a grade editável, as escolhas de origem e destino, a validação e o mapa. Os arquivos de planilha permitem importar e exportar a coleta. O WKT e os arquivos KML/KMZ alimentam o desenho dos percursos e a geração do KMZ para Google Earth.

## Preparação dos arquivos para envio à Anatel

A CIRT ajuda o provedor a reunir, conferir e preparar os dados antes do envio pelo Sistema Coleta de Dados Anatel. A planilha é um formato de trabalho da equipe e o KMZ apoia a conferência visual. A exportação para envio segue um leiaute próprio.

- O manual associado ao Despacho Decisório nº 3/2024/SUE prevê arquivos CSV com UTF-8 com BOM, campos separados por `;` e linhas terminadas em CRLF. A implementação deve conferir a versão dos leiautes e listas oficiais aplicável ao ano-base.
- Preparar primeiro o CSV de **Estações**. Preparar os arquivos de **Enlaces Próprios** e **Enlaces Contratados** conforme os indicadores das estações. Uma estação deve indicar pelo menos um tipo de enlace, incluindo o caso de satélite. Os arquivos de enlaces referenciam IDs cadastrados no arquivo de estações.
- Mapear os campos da interface para os campos oficiais. O arquivo de estações exige coordenadas em SIRGAS 2000 e o código de município do IBGE quando aplicável. O arquivo de enlaces próprios inclui o percurso WKT e seu SRID. O leiaute de enlaces contratados identifica a prestadora fornecedora pelo CNPJ e dispensa a topologia da rede.
- Mostrar pendências por estação ou enlace antes da exportação. O provedor confere os arquivos e realiza o envio no sistema da Anatel na ordem indicada pelo manual.

[Página da coleta de infraestrutura de transporte da Anatel](https://www.gov.br/anatel/pt-br/dados/infraestrutura/coleta-de-dados-de-infraestrutura-de-transporte)

## Acesso e painel

- Cadastro, login e recuperação de senha, com perfis de administrador e colaborador.
- Isolamento entre empresas, com testes que demonstram que uma conta acessa apenas os dados da empresa autorizada.
- Painel com coletas por ano-base, percentual de preenchimento e status de rascunho, com pendências ou validada. Permitir duplicar a coleta do ano anterior.
- Tela de plano ilustrativa, sem assinatura, cobrança ou integração de pagamento.

## Coleta de dados

- Formulário em etapas, com autosalvamento, máscaras e ajuda contextual. Cadastro da prestadora declarante por razão social e CNPJ. Cadastro de múltiplos fornecedores de link por razão social, CNPJ e endereço.
- Estações com identificação única, logradouro, número, bairro, município/UF, CEP, latitude, longitude, altitude, tipo e meio de acesso. Município em branco somente para área não mapeada pelo IBGE. Coordenadas em graus decimais, aceitando ponto ou vírgula e exibindo vírgula na planilha.
- Tipos de estação: Própria, Terceira, Virtual e Nuvem. Meios de acesso e de enlace: `cabo_coaxial`, `cabo_metalico`, `fibra`, `radio` e `satelite`.
- Para radiofrequência no atendimento ou no enlace, registrar faixa, modelo/homologação do rádio, modelo/homologação da antena e altura da antena em relação ao solo. Aceitar número de homologação ou modelo e fabricante, conforme o formulário de referência. As opções são 902–907,5 MHz, 915–928 MHz, 2400–2483,5 MHz, 5150–5350 MHz, 5725–5850 MHz e `FREQ. LICENCIADA`, com aviso de licenciamento para esta última.
- Enlaces com estação transmissora e receptora selecionadas entre estações e fornecedores cadastrados, meio, CNPJ da proprietária, swap (S/N), capacidade instalada disponível em Gbps, abertura para transporte (S/N) e indicação de interligação de localidades (S/N). Para enlace próprio, usar o CNPJ da prestadora. Exemplo de conversão: 100 Mbps correspondem a 0,1 Gbps.
- Percurso com WKT `LINESTRING` e SRID. Permitir desenhar no mapa, colar WKT ou importar KML/KMZ. A ordem no WKT é longitude e latitude.
- Importar e exportar `.xlsx` com as abas **Informações Gerais de Estação** e **Informações de Enlaces**, usando os campos do formulário. O arquivo legado fornecido é `.xls`; decidir a estratégia de compatibilidade antes de implementar a importação.

## Validação da coleta

O botão **Validar CIRT** executa regras determinísticas em C#, com indicação do campo na tela. Cada ocorrência informa código, aba, linha, campo, valor, problema e formato esperado. O resultado lista as ocorrências e leva ao campo correspondente. Os valores digitados são preservados. O status **Validada** indica consistência com as regras implementadas; a interface informa que o status não representa homologação da Anatel.

Erros bloqueiam o status **Validada**.

- Campo obrigatório vazio ou valor fora de uma lista permitida.
- CNPJ com formato ou dígitos verificadores inválidos, CEP sem oito dígitos, latitude fora de −90 a 90 ou longitude fora de −180 a 180.
- Identificação de estação repetida.
- Enlace com ponta inexistente ou ligando a estação a ela mesma.
- WKT inválido ou extremidades do percurso acima da distância permitida das estações. Tolerância configurável, com padrão de 100 m.

Avisos pedem conferência.

- Coordenada fora do Brasil.
- Estação isolada ou sem rota até um fornecedor, por análise do grafo e destaque no mapa.
- Enlace duplicado.
- Indicador de interligação de localidades incoerente com os municípios das pontas.

O módulo de validação terá testes para casos válidos e inválidos e documentação em `docs/regras.md`. Qualquer regra que dependa de norma fora do material fornecido ficará registrada como ponto a confirmar.

## Diagrama KMZ

- Mapa com pinos por tipo de estação, linhas por meio de enlace e legenda.
- Exportação para Google Earth em KMZ, com KML organizado em pastas de estações, fornecedores e enlaces por meio. Incluir balões com dados e estilos por cor.
- Suportar SRIDs 4326 e 4674, com conversão para WGS84 quando necessário. Informar estações e fornecedores que ficaram fora por falta de coordenadas.
- No Chrome e no Edge, permitir que o usuário escolha a pasta e salve o KMZ em `REDE - INFRAESTRUTURA` pela File System Access API. Nos demais navegadores, baixar um ZIP com a mesma estrutura de pasta.

## Grade de estações

As telas internas da coleta contêm três abas: **Coleta de dados**, **Diagrama KMZ** e **Cadastro de estações**. O cadastro usa uma grade com edição em célula, filtros, ordenação, colagem de múltiplas linhas e exportação `.xlsx`. A grade e o formulário exibem a mesma base de dados de estações.

## Stack e etapas de entrega

- .NET 10, ASP.NET Core e Blazor com renderização interativa no servidor. Projetos Web, Application, Domain, Infrastructure e Tests.
- EF Core, Npgsql/PostgreSQL e ASP.NET Core Identity. FluentValidation para regras de entrada, NetTopologySuite para WKT e ProjNet para SRID.
- Leaflet e File System Access API via JS interop. ClosedXML para planilhas e bibliotecas do .NET para KML/KMZ. xUnit e Playwright for .NET para testes.
- Repositório GitHub público com `main`, `develop` e branches de mudança. PRs com verificação de compilação, testes e formatação. O código e os exemplos públicos usam dados fictícios. Segredos em user-secrets no desenvolvimento e em variáveis de ambiente em produção.

1. Revisar e aprovar o plano, definir arquitetura, dados, projeto base e documentação.
2. Implementar autenticação, isolamento multiempresa e painel.
3. Implementar estações, fornecedores e a grade de estações.
4. Implementar enlaces, mapa, WKT e SRID.
5. Implementar as regras de validação com testes.
6. Implementar KMZ/KML, pasta local, operações com planilhas e exportação CSV nos leiautes de envio.
7. Verificar os fluxos de ponta a ponta, revisar segurança e documentação, preparar o deploy e a versão `v0.1.0`.
