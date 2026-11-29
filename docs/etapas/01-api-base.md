# Etapa 01 | Criando projeto base

- **Plataforma:** [DIO](dio.me)
- **Treinamentos:**
  - Criando uma API Utilizando C# - Danilo Aparecido | Fundador, Didox Business & Technology
  - Resolvendo desafios de código em C# - Venilton Flavo Jr | Tech Lead na DIO

---

## Fundação e Infraestrutura | Primeiro Passo

- **Setup do Projeto:** Criação da **ASP.NET Core Web API** em **.NET 10** com **Entity Framework Core 10** (`MySql.EntityFrameworkCore`), **OpenAPI** e **EF Core Tools**.
- **Organização Inicial:** Estruturação do projeto nas pastas `Models`, `Views`, `Controllers` e `Database`.
- **Contexto de Banco Desacoplado (`TarefasDbContext`):** Classe em `Database/` que herda de `DbContext`, expõe os `DbSet<T>` das entidades e recebe `DbContextOptions<TarefasDbContext>` via construtor, mantendo o domínio desacoplado do provedor de banco de dados.
- **Injeção de Dependência (`Scoped`):** Registro de `TarefasDbContext` no `Program.cs` via `AddDbContext` apontando para o MySQL, garantindo uma instância isolada por requisição HTTP injetada automaticamente nos construtores dependentes.
- **Fluxo HTTP em Web API:** `Controllers` definem rotas e endpoints que recebem payloads JSON convertidos via _Model Binding_ em `Models` (anotadas para mapeamento relacional e validação), delegam o processamento e retornam `IActionResult` contendo o status HTTP adequado e o resultado serializado (entidade, coleção ou `View`).
- **Migrations:** Versionamento incremental do esquema no MySQL utilizando `dotnet ef migrations add` e `dotnet ef database update`.

---

## Evolução Estrutural e Decisões de Engenharia | Segundo Passo

- **Camada de Serviços (`Service/`):** Extração das regras de negócio e consultas ao banco para classes de serviço dedicadas, deixando os `Controllers` responsáveis apenas pelo contrato HTTP.
- **Inversão de Dependência com Interfaces:** Os `Services` passaram a implementar interfaces registradas com `AddScoped` no `Program.cs`. Embora não altere o comportamento em execução, o desacoplamento viabiliza testes unitários isolados com _mocks_ para `Services` e `Controllers`.
- **Exceções de Domínio (`Models/Erros/`):** Substituição de `Exception` genéricas por exceções tipadas por entidade, lançadas nas validações de negócio dentro dos `Services`.
- **Otimizações de Tipagem, Memória e JIT:**
  - **`sealed class` nas Entidades (`Models`):** Bloqueia herança indevida e permite ao compilador JIT aplicar _devirtualization_ e _inlining_ em chamadas de métodos.
  - **`sealed record` nos DTOs:** Empregado para transporte e projeção de dados imutáveis (adequado também para mensagens de fila e eventos), unindo igualdade baseada em valor (_value-based equality_) e sintaxe enxuta aos benefícios de `sealed`.
  - **`record struct` em Projeções Curtas (`Views`):** Usado como _value type_ para estruturas pequenas (até **16 bytes** e no máximo **4 campos primitivos**), evitando alocações individuais na _heap_ e pressão no Garbage Collector sem penalidade de cópia por valor, além de gerar comparações de igualdade em tempo de compilação (evitando o _fallback_ via _Reflection_ do `ValueType.Equals` tradicional). Estruturas maiores permanecem como `class` ou `record`.
- **Paginação Executada no Banco:** Listagem paginada aplicando `Skip()` e `Take()` diretamente sobre `IQueryable` antes da materialização com `ToList()`, garantindo que `OFFSET` e `LIMIT` sejam traduzidos para SQL e executados pelo MySQL em vez de paginar registros em memória.

---

## Pontos de Melhoria Detectados nesta Etapa

- [ ] **Execução Assíncrona:** Migrar consultas e operações de persistência síncronas (`ToList()`, `SaveChanges()`) para fluxo assíncrono (`ToListAsync()`, `SaveChangesAsync()` com `async/await`), evitando bloqueio de _threads_ durante operações de I/O.
- [ ] **Separação entre Entidades e Contratos Públicos:** Desacoplar as `Models` de persistência dos contratos expostos na API criando DTOs dedicados para criação (`Create`), atualização (`Update`) e resposta (`Response`), evitando exposição acidental de propriedades e quebra de clientes em alterações internas.
- [ ] **Padronização de Erros e Validação:** Unificar exceções de domínio, erros de validação de entrada e falhas do EF Core (`DbUpdateException`) em um formato de resposta consistente (`ErrorView` / `ProblemDetails`).
- [ ] **Testes Automatizados:** Criar suíte de testes unitários cobrindo as regras de negócio nos `Services` e os fluxos dos `Controllers`.
