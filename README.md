# API de Tarefas

## Workflow de Desenvolvimento

- Criação do projeto ASP.NET Core Web Api em C#.
- Instalação de EF Core + OpenAPI + EF Core Tools + MySQL EF Core;
- Criação de pastas: Models + Views + Controllers + Database;
- Preparação da conexão com MySQL;
- Uso de MVC em API: **Controller** possui rotas e métodos que formam as URLs/endpoints as quais podem receber **payloads** que serão convertidos em **Models** (que são preparados para com notations de banco de dados perante EF) para serem processados dentro dos métodos e estes retornam sempre um **IActionResult** com algum resultado seja ele um único ou uma coleção de Models ou uma única **View**;
- Criação das Models + Views + Controllers;
- Criar classe em /database que herda DbContext, injetar no construtor DbContextOptions o qual trará do builder a conexão do MySQL automaticamente e nesta classe também colocar todos DbSet dos Models criados;
- Instalar o EF Tools para mexer com migrations;
- Criar e aplicar migrations a cada etapa que for construindo e alterando os Models;
- Após isso tudo, vai funciona automaticamente: acessando ednpoint e efetuando ações.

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

