# Plano de implementação da CIRT

O projeto transforma o formulário de 2026 em um fluxo web para o provedor preencher, validar e preparar a coleta. A primeira entrega implementa a base da aplicação indicada no [escopo](escopo.md). A demonstração em memória continua disponível enquanto essa base é preparada.

## Primeira entrega

1. Organizar a solução .NET 10 em Web, Application, Domain, Infrastructure e Tests. Preservar o CRUD de estações como demonstração e executar as verificações existentes no GitHub Actions.
2. Modelar empresa, usuário e vínculo com a empresa, com perfis de administrador e colaborador. Integrar ASP.NET Core Identity, EF Core e PostgreSQL e criar a migração inicial.
3. Criar a coleta por empresa e ano-base, com status de rascunho. O servidor obtém a empresa do vínculo autenticado. As consultas e alterações verificam esse vínculo a cada acesso.
4. Verificar se a migração funciona em uma base vazia, se o rascunho permanece após reiniciar a aplicação e se usuários de uma empresa ficam impedidos de listar, abrir ou alterar coletas de outra empresa.

## Correspondência com as referências

| Referência | Uso na aplicação |
| --- | --- |
| Formulário de 2026 | Ordem das abas e dos campos, rótulos, ajuda de preenchimento e opções dos seletores. |
| Manual operacional | Etapas de trabalho da equipe, da coleta à conferência dos dados. |
| Manual de envio e leiautes da Anatel aplicáveis ao ano-base | Colunas, códigos permitidos, formatos, dependências entre arquivos e critérios da exportação. |

- A coleta reúne prestadora, fornecedores, estações e enlaces. Cada estação tem uma identificação única na coleta. As extremidades de um enlace referenciam estações da mesma coleta. Uma ponta de terceiro que precise constar no arquivo oficial é cadastrada como estação e vinculada ao fornecedor correspondente.
- Antes da exportação, conferir o ano-base e as versões oficiais dos leiautes e das listas. O manual fornecido descreve CSV com UTF-8 com BOM, separador `;` e CRLF. O arquivo de estações precede os arquivos de enlaces, que referenciam seus identificadores. O arquivo de enlaces próprios inclui WKT e SRID. Enlaces contratados identificam a prestadora fornecedora e dispensam a topologia do percurso.
- O exemplo de enlace contratado do manual, na página 13, apresenta a coluna `ANO` no cabeçalho e omite o valor na linha de exemplo. O mapeamento deverá ser conferido na tabela de campos e no leiaute aplicável ao ano-base antes de implementar o exportador.
- Definir a estratégia para o formulário legado `.xls` antes da importação. A planilha de trabalho e os arquivos para envio seguem os formatos descritos no [escopo](escopo.md).

## Dados de demonstração e critérios de conferência

- Criar uma rede sintética com duas estações próprias ligadas entre si e uma estação de terceiro ligada a uma das próprias por um enlace contratado. Os identificadores das pontas devem existir na coleta e os indicadores de enlace de cada estação devem corresponder à topologia.
- Usar municípios e códigos da lista do IBGE, coordenadas em SIRGAS 2000 compatíveis com o município e referências públicas para a conferência de CEP. Os pontos, nomes e vínculos da rede são criados para o teste. As extremidades do WKT devem coincidir com as estações. Usar CNPJs de teste com dígitos verificadores corretos e distinguir a verificação de formato da consulta de existência e outorga da prestadora.
- Manter casos de rejeição nos testes, incluindo identificador duplicado, ponta inexistente, município incoerente com a coordenada e indicador de enlace incompatível com a topologia. Registrar a origem e o resultado de cada regra verificada.
- As amostras atuais do CRUD usam municípios ilustrativos, CNPJs de preenchimento e pontas de enlace que ainda não referenciam a grade. A rede sintética acima substitui essas amostras quando passar pelas verificações correspondentes. Qualquer aceitação de arquivos pelo sistema da Anatel precisa ser confirmada no ambiente aplicável.

Após a primeira entrega, a sequência inclui estações e fornecedores, enlaces e mapa, validação da coleta, importação e exportação de planilhas, KMZ e CSV para envio. Cada entrega registra as verificações executadas e segue para a branch de trabalho no GitHub.
