# API de Tarefas

API RESTful para gerenciamento de tarefas desenvolvida em **.NET 10** e **MySQL**, construída de forma incremental ao longo de treinamentos práticos na [DIO](https://www.dio.me/) para consolidar arquitetura em camadas, boas práticas em C# e evolução contínua de código.

---

## Stack Tecnológica

- **.NET 10** / **ASP.NET Core Web API**
- **Entity Framework Core 10**
- Conector MySQL `MySql.EntityFrameworkCore`
- Entity Framework Core Tools `Microsoft.EntityFrameworkCore.Tools`
- **MySQL 8.3**
- **OpenAPI** (`/openapi/v1.json`)

---

## Arquitetura e Decisões Técnicas

**Separação de Responsabilidades**  
`Controllers` enxutos delegando regras de negócio e persistência para a camada de `Services` via interfaces sob `Scoped` DI.

**Modelagem Otimizada**  
Uso de `sealed class` em entidades, `sealed record` para DTOs imutáveis e `record struct` em projeções leves (até 16 bytes / 4 campos primitivos) para alocação na stack e redução de pressão no Garbage Collector.

**Tratamento de Domínio**  
Exceções customizadas em `Models/Erros` para regras de negócio específicas lançadas pelos `Services`.

**Paginação**  
Listagem paginada via `IQueryable` (`Skip` / `Take`).

---

## Evolução do Projeto

| Versão                                  | Treinamento / Etapa | Principais Entregas                                                                                            | Notas Técnicas                                                  |
| :-------------------------------------- | :------------------ | :------------------------------------------------------------------------------------------------------------- | :-------------------------------------------------------------- |
| **[v1.0.0](../../releases/tag/v1.0.0)** | Etapa 01            | CRUD de tarefas, EF Core + MySQL, camada `Services`, interfaces, `sealed`/`record`/`record struct` e paginação | [Ver diário e insights](docs/etapas/01-api-base.md) |

---

## Como Executar Localmente?

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/)
- Servidor **MySQL 8.3** ativo
- **EF Core Tools** compatível com a versão do EF deste projeto:

      dotnet tool install --global dotnet-ef

### Configuração e Execução

Aplique as migrations para criar o banco de dados:

       dotnet ef database update

Inicie a aplicação:

       dotnet run

### Ao Desenvolver no Dia a Dia

Sempre que criar ou atualizar entidades de banco de dados em `Models/`, gere uma nova migration antes de aplicar no banco:

    dotnet ef migrations add NomeDaMigration
    dotnet ef database update
