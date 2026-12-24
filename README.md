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
| Mensageria | RabbitMQ, MassTransit, Request/Response |
| Aplicação | MediatR, FluentValidation, Mapster |
| Persistência | PostgreSQL, pgAdmin, Entity Framework Core, Migrations |
| Documentação e PDF | Swagger/OpenAPI, QuestPDF |
| Infraestrutura | Docker, Docker Compose, Nginx |
| Testes | Testes unitários, NUnit |

## 🏗️ Arquitetura

<div align="center">
  <img src="arquitetura.webp" alt="Arquitetura do Digital Wallet" width="900" />
</div>

O Angular não conhecerá os endereços dos microsserviços. O Nginx disponibiliza os arquivos compilados do Angular e encaminha as requisições de `/api/` ao API Gateway (YARP), que direciona cada requisição ao microsserviço responsável.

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

Responsável pelo processamento assíncrono, geração e disponibilização dos comprovantes em PDF.

## 🐳 Execução com Docker

### Pré-requisitos

- Docker Desktop instalado e em execução.
- `Dockerfile` e `docker-compose.yml` na raiz do repositório.

### Subir toda a aplicação

**Sempre execute o comando abaixo na raiz do projeto para construir/reconstruir as imagens e iniciar toda a aplicação e sua infraestrutura:**

```bash
docker compose up -d --build
```

São iniciados 10 containers: Angular/Nginx, API Gateway, Transactions.API, Categories.API, Documents.API, Documents.Worker, RabbitMQ, dois PostgreSQL e pgAdmin.

### Endereços e credenciais locais

| Serviço | Endereço | Usuário | Senha |
| --- | --- | --- | --- |
| Digital Wallet (Angular) | http://localhost:4200 | — | — |
| API Gateway | http://localhost:8080 | — | — |
| Transactions (via Gateway) | http://localhost:8080/api/transaction | — | — |
| Categories (via Gateway) | http://localhost:8080/api/category | — | — |
| Documents (via Gateway) | `http://localhost:8080/api/document/{transactionId}/download` | — | — |
| pgAdmin | http://localhost:5050 | `admin@digitalwallet.com` | `admin` |
| RabbitMQ Management | http://localhost:15672 | `wallet` | `wallet` |
| RabbitMQ AMQP | `localhost:5672` | `wallet` | `wallet` |
| PostgreSQL Transactions | `localhost:5433` | `transactions` | `transactions` |
| PostgreSQL Categories | `localhost:5434` | `categories` | `categories` |

## 📂 Estrutura do projeto

<details>
<summary>Visualizar estrutura completa de diretórios</summary>

```text
DigitalWallet/
├── Backend/
│   ├── Gateway/
│   │   ├── ApiGateway/
│   │   └── ApiGateway.Test/
│   └── Services/
│       ├── Transactions/
│       │   ├── Transactions.API/
│       │   │   ├── Controllers/
│       │   │   │   └── TransactionController.cs
│       │   │   └── Middleware/
│       │   │       └── ExceptionHandlingMiddleware.cs
│       │   ├── Transactions.Application/
│       │   │   ├── Interfaces/
│       │   │   │   ├── IMapper.cs
│       │   │   │   └── IRepository.cs
│       │   │   ├── Responses/
│       │   │   │   ├── GenericDataResponse.cs
│       │   │   │   ├── GenericNoDataResponse.cs
│       │   │   │   └── GenericListPagedResponse.cs
│       │   │   ├── Services/
│       │   │   │   ├── DependencyInjection.cs
│       │   │   │   ├── Mapper.cs
│       │   │   │   └── ValidationBehavior.cs
│       │   │   └── UseCases/
│       │   │       └── Transactions/
│       │   │           ├── Commands/
│       │   │           │   ├── Create/
│       │   │           │   │   ├── CreateTransactionCommand.cs
│       │   │           │   │   └── CreateTransactionCommandValidator.cs
│       │   │           │   ├── Update/
│       │   │           │   │   ├── UpdateTransactionCommand.cs
│       │   │           │   │   └── UpdateTransactionCommandValidator.cs
│       │   │           │   ├── Delete/
│       │   │           │   │   ├── DeleteTransactionCommand.cs
│       │   │           │   │   └── DeleteTransactionCommandValidator.cs
│       │   │           │   ├── TransactionCommandBase.cs
│       │   │           │   └── TransactionCommandBaseValidator.cs
│       │   │           ├── Mapper/
│       │   │           │   └── TransactionMapper.cs
│       │   │           ├── Queries/
│       │   │           │   ├── Get/
│       │   │           │   │   ├── GetTransactionByIdQuery.cs
│       │   │           │   │   └── GetTransactionByIdQueryValidator.cs
│       │   │           │   ├── GetAll/
│       │   │           │   │   └── GetTransactionsQuery.cs
│       │   │           │   ├── List/
│       │   │           │   │   ├── ListTransactionsQuery.cs
│       │   │           │   │   └── ListTransactionsQueryValidator.cs
│       │   │           │   └── GetSaldo/
│       │   │           │       └── GetSaldoQuery.cs
│       │   │           └── Responses/
│       │   │               └── TransactionResponse.cs
│       │   ├── Transactions.Domain/
│       │   │   └── Entities/
│       │   │       └── Transaction.cs
│       │   ├── Transactions.Infrastructure/
│       │   │   ├── Configurations/
│       │   │   │   └── TransactionConfiguration.cs
│       │   │   ├── Context/
│       │   │   │   └── TransactionsDbContext.cs
│       │   │   ├── DependencyInjection.cs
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
│       │   │   ├── Interfaces/
│       │   │   │   ├── IMapper.cs
│       │   │   │   └── IRepository.cs
│       │   │   ├── Responses/
│       │   │   │   ├── GenericDataResponse.cs
│       │   │   │   ├── GenericNoDataResponse.cs
│       │   │   │   └── GenericListPagedResponse.cs
│       │   │   ├── Services/
│       │   │   │   ├── DependencyInjection.cs
│       │   │   │   ├── Mapper.cs
│       │   │   │   └── ValidationBehavior.cs
│       │   │   └── UseCases/
│       │   │       └── Categories/
│       │   │           ├── Commands/
│       │   │           │   ├── Create/
│       │   │           │   │   ├── CreateCategoryCommand.cs
│       │   │           │   │   └── CreateCategoryCommandValidator.cs
│       │   │           │   ├── Update/
│       │   │           │   │   ├── UpdateCategoryCommand.cs
│       │   │           │   │   └── UpdateCategoryCommandValidator.cs
│       │   │           │   ├── Delete/
│       │   │           │   │   ├── DeleteCategoryCommand.cs
│       │   │           │   │   └── DeleteCategoryCommandValidator.cs
│       │   │           │   ├── CategoryCommandBase.cs
│       │   │           │   └── CategoryCommandBaseValidator.cs
│       │   │           ├── Mapper/
│       │   │           │   └── CategoryMapper.cs
│       │   │           ├── Queries/
│       │   │           │   ├── Get/
│       │   │           │   │   ├── GetCategoryByIdQuery.cs
│       │   │           │   │   └── GetCategoryByIdQueryValidator.cs
│       │   │           │   ├── GetAll/
│       │   │           │   │   └── GetCategoriesQuery.cs
│       │   │           │   └── List/
│       │   │           │       ├── ListCategoriesQuery.cs
│       │   │           │       └── ListCategoriesQueryValidator.cs
│       │   │           └── Responses/
│       │   │               └── CategoryResponse.cs
│       │   ├── Categories.Domain/
│       │   │   └── Entities/
│       │   │       └── Category.cs
│       │   ├── Categories.Infrastructure/
│       │   │   ├── Configurations/
│       │   │   │   └── CategoryConfiguration.cs
│       │   │   ├── Context/
│       │   │   │   └── CategoriesDbContext.cs
│       │   │   ├── DependencyInjection.cs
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
├── Frontend/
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
│       │       │   └── category/
│       │       │       ├── cadastro/
│       │       │       │   ├── category-cadastro.component.html
│       │       │       │   └── category-cadastro.component.ts
│       │       │       └── listagem/
│       │       │           ├── category-listagem.component.html
│       │       │           └── category-listagem.component.ts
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
├── Dockerfile
└── docker-compose.yml
```
</details>