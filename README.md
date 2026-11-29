# API de Tarefas

API RESTful para gerenciamento de tarefas desenvolvida em **.NET 10** e **MySQL**, construída de forma incremental ao longo de treinamentos práticos na [DIO](https://www.dio.me/) para consolidar arquitetura em camadas, boas práticas em C# e evolução contínua de código.

---

## Stack Tecnológica
- **.NET 10** / **ASP.NET Core Web API**
- **Entity Framework Core 10** (`MySql.EntityFrameworkCore`)
- **MySQL 8.3**
- **OpenAPI** (`/openapi/v1.json`)

---

## Arquitetura e Decisões Técnicas

**Separação de Responsabilidades**  
`Controllers` enxutos delegando regras de negócio e persistência para a camada de `Services` via interfaces (`Scoped` DI).

**Modelagem Otimizada**  
Uso de `sealed class` em entidades, `sealed record` para DTOs imutáveis e `record struct` em projeções leves para reduzir alocações na heap.

**Tratamento de Domínio**  
Exceções customizadas em `Models/Erros` para regras de negócio específicas.

**Paginação**  
Listagem paginada via `IQueryable` (`Skip` / `Take`).

---

## Evolução do Projeto

| Versão | Treinamento / Etapa | Principais Entregas | Notas Técnicas |
| :--- | :--- | :--- | :--- |
| **[v1.0.0](../../releases/tag/v1.0.0)** | Criando uma API Utilizando C# | CRUD de tarefas, EF Core + MySQL, camada `Services`, interfaces, `sealed`/`record` e paginação | [Ver diário da Etapa 01](docs/etapas/01-api-base.md) |

---

## Como Executar Localmente?

### Pré-requisitos
- [.NET 10 SDK](https://dotnet.microsoft.com/)
- Servidor **MySQL 8.3** ativo
- **EF Core Tools:**

    `dotnet tool install --global dotnet-ef`

### Configuração e Execução
- Opcionalmente, é possível configurar a string de conexão localmente via **User Secrets**:

       cd ApiTarefas
       dotnet user-secrets init
       dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=ApiTarefas;Uid=root;Pwd=sua_senha;"

- Aplique as migrations para criar o banco de dados:

       dotnet ef database update

3. Inicie a aplicação:

       dotnet run