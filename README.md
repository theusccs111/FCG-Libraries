# FCG-Libraries

## 📋 Introdução

**FCG-Libraries** é um microserviço responsável pela gestão das bibliotecas pessoais de jogos de cada usuário. Este serviço permite que usuários adicionem, removam, organizem e gerenciem seus jogos em uma coleção pessoal, oferecendo uma experiência integrada com o catálogo central de jogos.

## 🎯 Objetivos

- Gerenciar bibliotecas pessoais de jogos para cada usuário
- Integrar dados de usuários e catálogo de jogos
- Oferecer funcionalidades de organização (pastas, categorias, etc.)
- Sincronizar com eventos de criação e atualização de jogos
- Fornecer recomendações baseadas na biblioteca do usuário

## 🏗️ Arquitetura

### Padrão Clean Architecture

O projeto segue a arquitetura em camadas com separação clara de responsabilidades:

```
FCG-Libraries/
├── FCG-Libraries.Api/           # Camada de Apresentação (Controllers, Endpoints)
├── FCG-Libraries.Application/   # Camada de Aplicação (UseCases, DTOs, Services)
├── FCG-Libraries.Domain/        # Camada de Domínio (Entidades, Interfaces)
├── FCG-Libraries.Infrastructure # Camada de Infraestrutura (BD, Externos)
└── FCG-Libraries.Consumer/      # Processador de Mensagens (Worker Service)
```

### Fluxo de Dados

```
Cliente HTTP
    ↓
Controllers (FCG-Libraries.Api)
    ↓
Application Services (Lógica)
    ↓
Chamadas a APIs Externas (Games, Users)
    ↓
Domain/Repository Pattern (Dados)
    ↓
MongoDB + Azure Service Bus
```

## 🔧 Stack Tecnológico

- **Framework**: ASP.NET Core 8.0
- **Autenticação**: JWT Bearer
- **Banco de Dados**: MongoDB 5.0+
- **Persistência**: Entity Framework Core
- **Mensageria**: Azure Service Bus
- **API Documentation**: Swagger/OpenAPI
- **Docker**: Containerização
- **CI/CD**: Azure Pipelines
- **HttpClient**: Integração com APIs externas

## 📨 Microserviços e Mensageria

### Integração com Outros Serviços (HTTP)

**FCG-Libraries** se comunica sincronamente com:

1. **FCG-Games** (via HttpClient)
   - Busca informações de jogos
   - Valida dados de games
   - Sincroniza metadados de jogos

2. **FCG-Users** (via HttpClient)
   - Valida dados de usuários
   - Obtém perfil do usuário
   - Integra informações de preferências

### Azure Service Bus - Mensageria Assíncrona

O projeto usa **Azure Service Bus** para comunicação assíncrona baseada em eventos:

#### Consumer Service (FCG-Libraries.Consumer)
- **Tipo**: Worker Service (Host Service)
- **Responsabilidade**: Processa eventos de games e pagamentos
- **Padrão**: Listen & Process
- **Eventos Consumidos**: 
  - `GameCreatedEvent`: Novo jogo adicionado ao catálogo
  - `GameUpdatedEvent`: Jogo atualizado (preço, disponibilidade, etc.)
  - `GameDeletedEvent`: Jogo removido do catálogo
  - `PaymentCompletedEvent`: Pagamento confirmado (para adicionar à biblioteca)

#### Publisher Service
- **Localização**: `FCG.Shared.EventService.Publisher`
- **Função**: Publica eventos para outros microserviços
- **Eventos Publicados**:
  - `LibraryGameAddedEvent`: Quando um jogo é adicionado à biblioteca
  - `LibraryGameRemovedEvent`: Quando um jogo é removido
  - `LibraryUpdatedEvent`: Quando a biblioteca é atualizada

### Fluxo de Integração

```
FCG-Libraries.Api (Usuário adiciona game)
    ↓
[Valida com FCG-Games via HTTP]
    ↓
[Valida com FCG-Users via HTTP]
    ↓
[Persiste em MongoDB]
    ↓
EventService.Publisher
    ↓
Azure Service Bus Topic
    ↓
FCG-Users.Consumer (atualiza recomendações)
FCG-Games.Consumer (atualiza popularidade)
```

## 📁 Estrutura do Projeto

### FCG-Libraries.Api
- **Program.cs**: Configuração do host e injeção de dependências
- **Controllers/**: Endpoints HTTP
  - `LibraryController.cs`: CRUD de bibliotecas
  - `LibraryGameController.cs`: Gestão de jogos na biblioteca
- **ApimAuthenticationHandler.cs**: Middleware de autenticação JWT

### FCG-Libraries.Application
- **Services/**: Lógica de negócios
  - `LibraryService.cs`: Operações de biblioteca
  - `LibraryIntegrationService.cs`: Chamadas a APIs externas
- **DTOs/**: Data Transfer Objects
- **Validators/**: Validação de dados
- **Interfaces/**: Contratos de serviços
- **Shared/**: Helpers e utilitários compartilhados

### FCG-Libraries.Domain
- **Entities/**: Modelos de domínio
  - `Library.cs`: Biblioteca do usuário
  - `LibraryGame.cs`: Jogo na biblioteca
- **Interfaces/**: Contratos de repositório
- **Enums/**: Enumerações

### FCG-Libraries.Infrastructure
- **Context/**: DbContext do Entity Framework
- **Repositories/**: Implementação de acesso a dados
- **Services/**: Serviços de infraestrutura
- **HttpClients/**: Clientes para chamadas a APIs externas
  - `GamesApiClient.cs`: Integração com FCG-Games
  - `UsersApiClient.cs`: Integração com FCG-Users

### FCG-Libraries.Consumer
- **Program.cs**: Configuração do Worker Service
- **Worker.cs**: Lógica principal do processador
- **EventHandlers/**: Processadores de eventos
- **DependencyInjection.cs**: Setup de DI

## 🚀 Como Executar

### Pré-requisitos
- .NET 8.0 SDK
- MongoDB rodando (local ou cloud)
- Azure Service Bus configurado
- FCG-Games rodando (API)
- FCG-Users rodando (API)
- Docker (opcional)

### Desenvolvimento Local

1. **Clonar o repositório**
   ```bash
   git clone https://github.com/theusccs111/FCG-Libraries.git
   cd FCG-Libraries
   ```

2. **Configurar appsettings.json**
   ```json
   {
     "ConnectionStrings": {
       "MongoDB": "mongodb://localhost:27017/fcg-libraries"
     },
     "Services": {
       "GamesApi": "http://localhost:5000",
       "UsersApi": "http://localhost:5002"
     },
     "AzureServiceBus": {
       "ConnectionString": "your-service-bus-connection-string"
     }
   }
   ```

3. **Restaurar dependências e executar**
   ```bash
   dotnet restore
   dotnet run --project FCG-Libraries.Api
   ```

4. **Executar Consumer**
   ```bash
   dotnet run --project FCG-Libraries.Consumer
   ```

### Docker

```bash
docker-compose up --build
```

## 🔐 Autenticação

- **Tipo**: JWT Bearer Token
- **Issuer**: Serviço FCG-Users
- **Validação**: ApimAuthenticationHandler
- **Escopo**: Validação por claims de usuário

## 🔄 Integração com APIs

### Exemplo: Adicionar Jogo à Biblioteca

1. Cliente envia POST `/api/libraries/{userId}/games/{gameId}`
2. API valida JWT do usuário
3. Chama `GamesApiClient.GetGameAsync(gameId)` para validar jogo
4. Chama `UsersApiClient.GetUserAsync(userId)` para validar usuário
5. Persiste em MongoDB
6. Publica `LibraryGameAddedEvent` no Service Bus
7. Retorna 201 Created

## 📚 Documentação de API

Acesse o Swagger em: `http://localhost:5001/swagger/index.html`

Principais endpoints:
- `GET /api/libraries/{userId}` - Obter biblioteca do usuário
- `POST /api/libraries/{userId}/games/{gameId}` - Adicionar jogo
- `DELETE /api/libraries/{userId}/games/{gameId}` - Remover jogo
- `GET /api/libraries/{userId}/games` - Listar jogos da biblioteca
