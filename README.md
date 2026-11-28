# API de Tarefas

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

