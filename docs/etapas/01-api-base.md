\# Etapa 01 | Criando projeto base



\- \*\*Plataforma e Treinamento:\*\* \[DIO](dio.me) | Criando uma API Utilizando C#

\- \*\*Release:\*\* \[`v1.0.0`](../../../releases/tag/v1.0.1)



\---



\## Fundação e Infraestrutura | Primeiro Passo



\- \*\*Criação do Projeto\*\*</br>

Uso de \*\*ASP.NET Core Web API\*\* em C# com .NET 10, OpenAPI e EF Core Tools.



\- \*\*Estruturação Inicial das Pastas\*\*</br>

`Models`, `Views`, `Controllers` e `Database`.



\- \*\*Injeção de Dependência do Banco\*\*</br>

Criação do contexto de banco herdando de `DbContext` e registrado como `Scoped` no `Program.cs`. As classes que solicitam o contexto no construtor recebem a instância automaticamente sem conhecer detalhes do provedor MySQL.



\- \*\*Fluxo MVC em API\*\*</br>

`Controllers` expõem rotas e métodos que recebem payloads convertidos em `Models` (anotadas para o EF Core), processam a requisição e retornam `IActionResult` contendo entidades ou `Views`.



\- \*\*Migrations\*\*</br>

Configuração do `dotnet-ef` para gerar e aplicar alterações incrementais do esquema no MySQL (`dotnet ef migrations add` / `dotnet ef database update`).



\---



\## 2. Evolução Estrutural e Decisões de Engenharia | Segundo Passo



\- \*\*Camada de Serviços (`Service/`)\*\*</br>

Extração das regras de negócio e operações de banco dos `Controllers` para classes de serviço.



\- \*\*Desacoplamento por Interfaces\*\*</br>

Os `Services` passaram a implementar interfaces registradas via `AddScoped` no `Program.cs`, preparando tanto `Services` quanto `Controllers` para testes unitários isolados.



\- \*\*Exceções de Domínio (`Models/Erros/`)\*\*</br>

Substituição de `Exceptions` genéricas por exceções tipadas por entidade, lançadas diretamente nas validações dos `Services`.



\- \*\*Otimização de Memória e JIT\*\*

&#x20; - `sealed class` nas `Models` para bloquear herança indevida e permitir \*devirtualization\* pelo compilador JIT.



&#x20; - `sealed record` nos DTOs para transporte imutável e ágil de dados, que é também adequado para eventos/mensageria.



&#x20; - `record struct` em `Views` curtas (até 16 bytes e até 4 campos primitivos) para alocação direta na \*stack\*, evitando alocações na heap e mantendo `class` apenas para estruturas maiores.



\- \*\*Paginação\*\*</br>

Implementação de listagem paginada via `Skip` e `Take` sobre `IQueryable`.



\---



\## Pontos de Melhoria Detectados nesta Etapa

\- \[ ] \*\*Assincronicidade:\*\* Migrar operações e listagens de banco síncronas (`ToList()`) para fluxo assíncrono (`async/await` + `ToListAsync()`).

\- \[ ] \*\*Contratos Públicos (DTOs):\*\* Isolar entidades do banco dos contratos externos da API criando DTOs dedicados de entrada (`Create` / `Update`) e saída (`Response`), evitando exposição acidental de propriedades.

\- \[ ] \*\*Padronização de Erros:\*\* Uniformizar erros de validação do EF Core e exceções da API no formato padrão (`ErrorView` / `ProblemDetails`).

\- \[ ] \*\*Testes Automatizados:\*\* Criar projeto de testes unitários cobrindo as regras principais nos `Services` e fluxos dos `Controllers`.

