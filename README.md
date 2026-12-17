# 💳 Digital Wallet

Sistema de gerenciamento financeiro pessoal que permite registrar receitas e despesas, gerenciar categorias e gerar comprovantes de movimentações em PDF.

## 🎯 Objetivo

O foco do projeto não é a complexidade das regras de negócio, mas a aplicação prática de uma arquitetura composta por três microsserviços, um API Gateway e uma aplicação Angular.

## 🚀 Tecnologias utilizadas

| Área | Tecnologias e conceitos |
| --- | --- |
| Front-end | Angular v22 |
| Back-end | C# 15, .NET 11 |
| Arquitetura | Microsserviços, API Gateway, YARP, CQRS |
| Mensageria | RabbitMQ, MassTransit, Message Bus, Event Bus |
| Aplicação | MediatR, FluentValidation, Mapster |
| Persistência | PostgreSQL, pgAdmin, Entity Framework Core, Migrations |
| Documentação e PDF | Swagger/OpenAPI, QuestPDF |
| Infraestrutura | Docker, Docker Compose |
| Testes | Testes unitários, NUnit |

## 🏗️ Arquitetura

<div align="center">
  <img src="arquitetura.webp" alt="Arquitetura do Digital Wallet" width="900" />
</div>

O Angular não conhecerá os endereços dos microsserviços. Todas as requisições externas serão realizadas através do API Gateway.

- **Comunicação síncrona:** HTTP.
- **Comunicação assíncrona:** RabbitMQ para geração de documentos.
- **Persistência:** bancos de dados próprios para Transactions e Categories.

## 🧩 Microsserviços

> [IMPORTANT]
> Nenhum microsserviço deverá acessar diretamente o banco de dados de outro. Com isso, não haverá chaves estrangeiras entre os bancos de dados, terão apenas referências lógicas.

### Transactions Service

Responsável por cadastrar, editar, excluir e consultar transações, além de calcular o saldo.

**Banco de dados:** `wallet_transactions`.

### Categories Service

Responsável por cadastrar, editar, excluir e consultar categorias.

**Banco de dados:** `wallet_categories`.

### Documents Service

Responsável pelo processamento assíncrono, geração e disponibilização dos comprovantes em PDF. Possui uma API e um Worker pertencentes ao mesmo microsserviço.

## 📂 Estrutura do projeto

<details>
<summary>Visualizar estrutura completa de diretórios</summary>

```text
DigitalWallet/
├── back/
│   └── services/
│       ├── Transactions/
│       │   ├── Transactions.API/
│       │   │   ├── Controllers/
│       │   │   │   └── TransactionController.cs
│       │   │   └── Middleware/
│       │   │       └── ExceptionHandlingMiddleware.cs
│       │   ├── Transactions.Application/
│       │   │   ├── Enums/
│       │   │   ├── Interfaces/
│       │   │   │   ├── IMapper.cs
│       │   │   │   └── IRepository.cs
│       │   │   ├── Responses/
│       │   │   │   ├── GenericDataResponse.cs
│       │   │   │   ├── GenericNoDataResponse.cs
│       │   │   │   └── ListPagedResponse.cs
│       │   │   ├── Services/
│       │   │   │   └── Mapper.cs
│       │   │   └── UseCases/
│       │   │       └── Transaction
│       │   │           ├── Commands/
│       │   │           │   ├── Create/
│       │   │           │   │   ├── CreateTransactionCommand.cs
│       │   │           │   │   └── CreateTransactionCommandValidator.cs
│       │   │           │   ├── Update/
│       │   │           │   │   ├── UpdateTransactionCommand.cs
│       │   │           │   │   └── UpdateTransactionCommandValidator.cs
│       │   │           │   ├── TransactionCommandBase.cs
│       │   │           │   └── TransactionCommandBaseValidator.cs
│       │   │           ├── Mapper/
│       │   │           │   └── TransactionMapper.cs
│       │   │           ├── Queries/
│       │   │           │   ├── Get/
│       │   │           │   │   ├── GetTransactionByIdQuery.cs
│       │   │           │   │   └── GetTransactionsQuery.cs
│       │   │           │   └── List/
│       │   │           │       └── ListTransactionsQuery.cs
│       │   │           └── Response/
│       │   │               └── TransactionResponse.cs
│       │   ├── Transactions.Domain/
│       │   │   └── Entities/
│       │   │       └── Transaction.cs
│       │   ├── Transactions.Infrastructure/
│       │   │   ├── Configurations/
│       │   │   │   └── TransactionConfiguration.cs
│       │   │   ├── TransactionContext.cs
│       │   │   ├── Migrations/
│       │   │   └── Repositories/
│       │   │       └── Repository.cs
│       │   └── Transactions.Test/
│       ├── Categories/
│       │   ├── Categories.API/
│       │   │   ├── Controllers/
│       │   │   │   └── CategorieController.cs
│       │   │   └── Middleware/
│       │   │       └── ExceptionHandlingMiddleware.cs
│       │   ├── Categories.Application/
│       │   │   ├── Enums/
│       │   │   ├── Interfaces/
│       │   │   │   ├── IMapper.cs
│       │   │   │   └── IRepository.cs
│       │   │   ├── Responses/
│       │   │   │   ├── GenericDataResponse.cs
│       │   │   │   ├── GenericNoDataResponse.cs
│       │   │   │   └── ListPagedResponse.cs
│       │   │   ├── Services/
│       │   │   │   └── Mapper.cs
│       │   │   └── UseCases/
│       │   │       └── Categorie
│       │   │           ├── Commands/
│       │   │           │   ├── Create/
│       │   │           │   │   ├── CreateCategorieCommand.cs
│       │   │           │   │   └── CreateCategorieCommandValidator.cs
│       │   │           │   ├── Update/
│       │   │           │   │   ├── UpdateCategorieCommand.cs
│       │   │           │   │   └── UpdateCategorieCommandValidator.cs
│       │   │           │   ├── CategorieCommandBase.cs
│       │   │           │   └── CategorieCommandBaseValidator.cs
│       │   │           ├── Mapper/
│       │   │           │   └── CategorieMapper.cs
│       │   │           ├── Queries/
│       │   │           │   ├── Get/
│       │   │           │   │   ├── GetCategorieByIdQuery.cs
│       │   │           │   │   └── GetCategoriesQuery.cs
│       │   │           │   └── List/
│       │   │           │       └── ListCategoriesQuery.cs
│       │   │           └── Response/
│       │   │               └── CategorieResponse.cs
│       │   ├── Categories.Domain/
│       │   │   └── Entities/
│       │   │       └── Categorie.cs
│       │   ├── Categories.Infrastructure/
│       │   │   ├── Configurations/
│       │   │   │   └── CategorieConfiguration.cs
│       │   │   ├── CategorieContext.cs
│       │   │   ├── Migrations/
│       │   │   └── Repositories/
│       │   │       └── Repository.cs
│       │   └── Categories.Test/
│       └── Documents/
│           ├── Documents.API/
│           │   ├── Controllers/
│           │   │   └── DocumentController.cs
│           │   └── Middleware/
│           │       └── ExceptionHandlingMiddleware.cs
│           ├── Documents.Worker/
│           └── Documents.Test/
├── front/
│   └── src/
│       ├── app/
│       │   └── modules/
│       │       ├── pages/
│       │       │   ├── transaction/
│       │       │   │   ├── cadastro/
│       │       │   │   │   ├── transaction-cadastro.component.html
│       │       │   │   │   └── transaction-cadastro.component.ts
│       │       │   │   └── listagem/
│       │       │   │       ├── transaction-listagem.component.html
│       │       │   │       └── transaction-listagem.component.ts
│       │       │   └── categorie/
│       │       │       ├── cadastro/
│       │       │       │   ├── categorie-cadastro.component.html
│       │       │       │   └── categorie-cadastro.component.ts
│       │       │       └── listagem/
│       │       │           ├── categorie-listagem.component.html
│       │       │           └── categorie-listagem.component.ts
│       │       └── shared/
│       │           ├── components/
│       │           │   ├── crud-page/
│       │           │   │   ├── structure/
│       │           │   │   │   ├── crud-page.controll.ts
│       │           │   │   │   ├── crud-page.factory.ts
│       │           │   │   │   └── crud-page.type.ts
│       │           │   │   ├── crud-page.component.html
│       │           │   │   ├── crud-page.component.scss
│       │           │   │   └── crud-page.component.ts
│       │           │   ├── input/
│       │           │   │   ├── structure/
│       │           │   │   │   ├── input.controll.ts
│       │           │   │   │   ├── input.factory.ts
│       │           │   │   │   └── input.type.ts
│       │           │   │   ├── input.component.html
│       │           │   │   ├── input.component.scss
│       │           │   │   └── input.component.ts
│       │           │   ├── input-number/
│       │           │   │   ├── structure/
│       │           │   │   │   ├── input-number.controll.ts
│       │           │   │   │   ├── input-number.factory.ts
│       │           │   │   │   └── input-number.type.ts
│       │           │   │   ├── input-number.component.html
│       │           │   │   ├── input-number.component.scss
│       │           │   │   └── input-number.component.ts
│       │           │   ├── list-page/
│       │           │   │   ├── structure/
│       │           │   │   │   ├── list-page.controll.ts
│       │           │   │   │   ├── list-page.factory.ts
│       │           │   │   │   └── list-page.type.ts
│       │           │   │   ├── list-page.component.html
│       │           │   │   ├── list-page.component.scss
│       │           │   │   └── list-page.component.ts
│       │           │   ├── modal/
│       │           │   │   ├── structure/
│       │           │   │   │   ├── modal.controll.ts
│       │           │   │   │   ├── modal.factory.ts
│       │           │   │   │   └── modal.type.ts
│       │           │   │   ├── modal.component.html
│       │           │   │   ├── modal.component.scss
│       │           │   │   └── modal.component.ts
│       │           │   └── select/
│       │           │       ├── structure/
│       │           │       │   ├── select.controll.ts
│       │           │       │   ├── select.factory.ts
│       │           │       │   └── select.type.ts
│       │           │       ├── select.component.html
│       │           │       ├── select.component.scss
│       │           │       └── select.component.ts
│       │           ├── enums/
│       │           ├── interfaces/
│       │           ├── pipes/
│       │           ├── services/
│       │           ├── types/
│       │           ├── utils/
│       │           └── shared.module.ts
│       ├── assets/
│       ├── index.html
│       ├── main.ts
│       └── styles.scss
├── .gitignore
├── README.md
├── DigitalWallet.slnx
└── docker-compose.yml
```
</details>