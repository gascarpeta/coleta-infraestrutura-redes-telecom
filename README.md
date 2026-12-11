# Coleta de Infraestrutura de Redes de Telecom (CIRT)

Projeto de software que ajuda provedores de telecomunicações a preparar a coleta anual de infraestrutura de redes de transporte antes do envio à Anatel. O escopo contempla autenticação, acesso multiempresa, estações, fornecedores, enlaces, validação, planilhas de trabalho, diagrama KMZ e exportação CSV para envio. Veja o [escopo completo](docs/escopo.md).

A versão atual é uma demonstração local em C# e Blazor Server com .NET 10. A navegação segue a planilha de 2026. O CRUD de estações funciona com dados fictícios, e a prestadora, os fornecedores e os enlaces aparecem como exemplos para conferir a estrutura.

## Executar

Com o SDK do .NET 10 ou superior, abra um terminal nesta pasta e execute:

```powershell
dotnet run --urls http://127.0.0.1:5191
```

Abra `http://127.0.0.1:5191`. Use **Nova estação** para cadastrar e as ações da tabela para editar ou excluir. A busca por identificação, município ou endereço pode ser combinada com o filtro por tipo e a ordenação por identificação ou município. `Ctrl+C` encerra a aplicação.

A tela usa um formulário Blazor, e `StationStore.cs` guarda as estações em memória. Ao reiniciar o processo, o cadastro volta aos quatro registros de exemplo. Os campos obrigatórios e a identificação duplicada são verificações do cadastro da demonstração. As regras da coleta CIRT ficam para o projeto oficial.

## Referências de layout

O Manual Operacional CIRT 2026 e a linha 24 da aba **Informações Gerais de Estação** do formulário de 2026 orientaram os rótulos e a ordem dos campos. A demo aceita ponto e vírgula como separadores decimais e exibe vírgula na grade. Os cadastros de prestadora, fornecedores, equipamentos de radiofrequência e enlaces ficam para o projeto oficial. O arquivo recebido é `.xls`; a compatibilidade com esse formato deve ser decidida junto do requisito de importação e exportação `.xlsx`.
