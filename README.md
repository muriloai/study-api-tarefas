# API de Tarefas

## Workflow de Desenvolvimento

### Etapa Inicial até commit: 1e6980837b85845990cbba7f6ec4c98ae5d852e5

- Criação do projeto ASP.NET Core Web Api em C#.
- Instalação de EF Core + OpenAPI + EF Core Tools + MySQL EF Core;
- Criação de pastas: Models + Views + Controllers + Database;
- Preparação da conexão com MySQL;
- Uso de MVC em API: **Controller** possui rotas e métodos que formam as URLs/endpoints as quais podem receber **payloads** que serão convertidos em **Models** (que são preparados para com notations de banco de dados perante EF) para serem processados dentro dos métodos e estes retornam sempre um **IActionResult** com algum resultado seja ele um único ou uma coleção de Models ou uma única **View**;
- Criação das Models + Views + Controllers;
- Criação de classe `TarefasDbContext` em database/ que herda **DbContext** do EF, esta classe não sabe qual banco está trabalhando, e avisa para injeção de dependência de contexto de banco que seu contexto reponde pelo seu tipo: TarefasDbContext;
- Foi configurado no Program.cs uma injeção de contexto de banco dados que responde pelo tipo **TarefasDbContext** por padrão `Scoped`, então a classe que no construtor requererer pela classe TarefasDbContext irá receber esta instância automaticamente, e por acaso está conectada em banco MySQL;
- A classe TarefasDbContext contêm os DbSet para cada Model existente;
- Instalar o EF Tools para mexer com migrations;
- Criar e aplicar migrations a cada etapa que for construindo e alterando os Models;
- Após isso tudo, vai funcionar automaticamente: acessando endpoint e efetuando ações.

### Etapa de Evolução Estrutural

- **Controllers** acumularam muitas responsabilidades, portanto foi criada a pasta **Service** e ali foram criados os serviços que desacoplam a parte de banco de dados dos Controllers;
- Os **Services** passa a não trabalhar com puras `Exceptions` nas validações de seus métodos, portanto foi criada a pasta **Models/Erros** e ali existem classes que herdam de Exceptions e definem erros por nome de cada Model, sendo chamadas nos throws em seus referentes Services, e com isso, foi habilitada a injeção de dependência dos Services com addScoped em Program.cs para que todas as classes que os requerem no construtor irão receber uma instância deles por escopo, sendo as classes de Controllers umas destas beneficiárias;
- Uso de `sealed` em algumas classes para ganho de velocidade no JIT, então todas Models agora usam `sealed class` que são bloqueadas para herança;
- Criação de DTOs e com uso de `sealed record` em vez de `class`, onde `record` é um tipo de classe ágil para transporte e representação de dados, boa também para mensagens de fila/eventos, e resultados de consultas e ainda possui o benefício do `sealed`;
- Views curtas usam `record struct` em vez de `class` que é ideal para classes de até 16 bytes com no máximo até 4 campos primitivos, pois assim não alocam memória heap e não poderão usar Reflections nesta solução, mas se estrutura conter muitas propriedades então deverá usar `class` mesmo;
- Services implementam interfaces as quais são agora recebidas nos controlers em vez de instância direta, não muda nada ao rodar aplicação, porém **libera** o Service e Controller para testes;
- Listagem agora é paginada porém síncrona, usando ToList() sib skip + take do IQueryable, vai ter que implementar operações assíncronas depois;
- Validação e erros sem padronização: erros de validação do EF não são no formato esperado ErrorView, vai ser necessário definir regras e formato consistente;
- O Model é entidade do banco e contrato público da API: mudança afeta clientes, todas as propriedades ficam expostas, deverá criar DTOs para criação atualização e respota entregando mais controle no contrato público.
- Solução não possui ainda testes: criar testes unitários nas áreas principais;

## Tecnologias
- .NET 10
- ASP.NET Core
- MySQL
- Entity Framework 10

## Ambiente de Desenvolvimento

Instalar o EF Tools que se equipare a versao usada no EF deste projeto:

`dotnet tool install --global dotnet-ef`

Rodar migrations:

`dotnet ef database update`

### Ao Desenvolver no dia-a-dia

Ao atualizar entidades de banco de dados, criar as migrations novas com:

`dotnet ef migrations add NomeDaMigration`

