# Developer Evaluation Project

`READ CAREFULLY`

## Instructions
**The test below will have up to 7 calendar days to be delivered from the date of receipt of this manual.**

- The code must be versioned in a public Github repository and a link must be sent for evaluation once completed
- Upload this template to your repository and start working from it
- Read the instructions carefully and make sure all requirements are being addressed
- The repository must provide instructions on how to configure, execute and test the project
- Documentation and overall organization will also be taken into consideration

## Use Case
**You are a developer on the DeveloperStore team. Now we need to implement the API prototypes.**

As we work with `DDD`, to reference entities from other domains, we use the `External Identities` pattern with denormalization of entity descriptions.

Therefore, you will write an API (complete CRUD) that handles sales records. The API needs to be able to inform:

* Sale number
* Date when the sale was made
* Customer
* Total sale amount
* Branch where the sale was made
* Products
* Quantities
* Unit prices
* Discounts
* Total amount for each item
* Cancelled/Not Cancelled

It's not mandatory, but it would be a differential to build code for publishing events of:
* SaleCreated
* SaleModified
* SaleCancelled
* ItemCancelled

If you write the code, **it's not required** to actually publish to any Message Broker. You can log a message in the application log or however you find most convenient.

### Business Rules

* Purchases above 4 identical items have a 10% discount
* Purchases between 10 and 20 identical items have a 20% discount
* It's not possible to sell above 20 identical items
* Purchases below 4 items cannot have a discount

These business rules define quantity-based discounting tiers and limitations:

1. Discount Tiers:
   - 4+ items: 10% discount
   - 10-20 items: 20% discount

2. Restrictions:
   - Maximum limit: 20 items per product
   - No discounts allowed for quantities below 4 items

## Arquitetura e Stack Tecnológica

Este projeto foi desenvolvido seguindo os princípios de **Domain-Driven Design (DDD)** e implementa uma arquitetura em camadas com separação clara de responsabilidades.

### Arquitetura

O projeto utiliza uma **arquitetura em camadas** baseada em DDD, com as seguintes camadas:

- **Domain Layer** (`Ambev.DeveloperEvaluation.Domain`): Contém as entidades de domínio, eventos, especificações, repositórios e serviços de domínio. Esta camada é independente de frameworks e tecnologias externas.
- **Application Layer** (`Ambev.DeveloperEvaluation.Application`): Contém a lógica de aplicação, handlers de comandos/queries (CQRS), validações e mapeamentos.
- **Infrastructure Layer** (`Ambev.DeveloperEvaluation.ORM`): Implementa a persistência de dados usando Entity Framework Core e PostgreSQL.
- **Presentation Layer** (`Ambev.DeveloperEvaluation.WebApi`): Camada de apresentação com controllers, middlewares e configurações da API.
- **Common Layer** (`Ambev.DeveloperEvaluation.Common`): Funcionalidades compartilhadas como logging, segurança, validação e health checks.
- **IoC Layer** (`Ambev.DeveloperEvaluation.IoC`): Configuração de injeção de dependências e resolução de módulos.

### Padrões de Design Implementados

#### 1. **CQRS (Command Query Responsibility Segregation)**
- Separação clara entre comandos (operações de escrita) e queries (operações de leitura)
- Cada operação possui seu próprio handler dedicado
- Implementado através do MediatR

#### 2. **Mediator Pattern**
- Uso do **MediatR** para desacoplar handlers de comandos/queries dos controllers
- Facilita a manutenção e testabilidade do código
- Permite adicionar behaviors (pipeline) como validação automática

#### 3. **Repository Pattern**
- Abstração da camada de persistência através de interfaces no Domain
- Implementação concreta na camada ORM
- Facilita testes e possíveis mudanças de tecnologia de persistência

#### 4. **Specification Pattern**
- Implementação de especificações de domínio para regras de negócio complexas
- Permite composição de regras e reutilização

#### 5. **Domain Events**
- Eventos de domínio para comunicação entre agregados
- Eventos implementados: `SaleCreatedEvent`, `SaleModifiedEvent`, `SaleCancelledEvent`, `ItemCancelledEvent`, `UserRegisteredEvent`
- Permite desacoplamento e extensibilidade do sistema

#### 6. **External Identities Pattern**
- Uso de identidades externas para referenciar entidades de outros domínios
- Denormalização de descrições de entidades externas
- Conforme especificado no desafio

#### 7. **Idempotência**
- Implementação de chaves de idempotência para operações críticas
- Garante que requisições duplicadas não causem efeitos colaterais
- Suportado através do campo `IdempotencyKey` nas entidades de venda

### Stack Tecnológica

#### Backend
- **.NET 8.0**: Framework principal da aplicação
- **ASP.NET Core**: Framework web para construção da API REST
- **Entity Framework Core 8.0.10**: ORM para acesso a dados
- **PostgreSQL 13**: Banco de dados relacional principal
- **MongoDB 8.0**: Banco de dados NoSQL (disponível no docker-compose)
- **Redis 7.4.1**: Cache em memória (disponível no docker-compose)

#### Frameworks e Bibliotecas

- **MediatR 12.4.1**: Implementação do padrão Mediator para CQRS
- **AutoMapper 13.0.1**: Mapeamento de objetos entre camadas
- **FluentValidation 11.10.0**: Validação de comandos e entidades
- **Serilog**: Sistema de logging estruturado
  - `Serilog.AspNetCore 8.0.3`
  - `Serilog.Exceptions 8.4.0`
  - `Serilog.Sinks.Console 6.0.0`
- **JWT Authentication**: Autenticação baseada em tokens
  - `Microsoft.AspNetCore.Authentication.JwtBearer 8.0.10`
- **BCrypt.Net-Next 4.0.3**: Hash de senhas
- **OneOf 3.0.271**: Tratamento de resultados com múltiplos tipos
- **Swashbuckle.AspNetCore 6.8.1**: Documentação Swagger/OpenAPI

#### Testes
- **Testes Unitários**: Testes isolados de componentes individuais
- **Testes de Integração**: Testes de repositórios e contexto de banco de dados
- **Testes Funcionais**: Testes end-to-end da API

#### Infraestrutura
- **Docker & Docker Compose**: Containerização da aplicação e serviços
- **Health Checks**: Monitoramento de saúde da aplicação
- **Migrations Automáticas**: Aplicação automática de migrations na inicialização

### Características Técnicas

- **Separação de Responsabilidades**: Cada camada tem uma responsabilidade bem definida
- **Testabilidade**: Arquitetura facilita a escrita de testes unitários e de integração
- **Manutenibilidade**: Código organizado e seguindo princípios SOLID
- **Escalabilidade**: Arquitetura preparada para crescimento e novas funcionalidades
- **Documentação**: Swagger/OpenAPI para documentação automática da API
- **Logging Estruturado**: Logs detalhados com Serilog para facilitar debugging e monitoramento
- **Validação em Pipeline**: Validação automática de comandos através de Pipeline Behaviors do MediatR
- **Tratamento de Exceções**: Middleware centralizado para tratamento de exceções de validação

## Overview
This section provides a high-level overview of the project and the various skills and competencies it aims to assess for developer candidates. 

See [Overview](/.doc/overview.md)

## Tech Stack
This section lists the key technologies used in the project, including the backend, testing, frontend, and database components. 

See [Tech Stack](/.doc/tech-stack.md)

## Frameworks
This section outlines the frameworks and libraries that are leveraged in the project to enhance development productivity and maintainability. 

See [Frameworks](/.doc/frameworks.md)

<!-- 
## API Structure
This section includes links to the detailed documentation for the different API resources:
- [API General](./docs/general-api.md)
- [Products API](/.doc/products-api.md)
- [Carts API](/.doc/carts-api.md)
- [Users API](/.doc/users-api.md)
- [Auth API](/.doc/auth-api.md)
-->

## Project Structure
This section describes the overall structure and organization of the project files and directories. 

See [Project Structure](/.doc/project-structure.md)