# Streamer - Music Streaming Platform

Sistema de streaming de musica desenvolvido em ASP.NET Core 8, com arquitetura em camadas, Entity Framework Core, Identity + JWT, Azure Blob Storage para armazenamento de audio e frontend MVC.

## Arquitetura

A solution esta organizada em **4 camadas** (class libraries) + 2 projetos de apresentacao:

```
Streamer.sln
├── src/
│   ├── Streamer.Domain/        # Camada de Dominio (entidades POCO, enums, interfaces de repositorio)
│   ├── Streamer.Data/          # Camada de Acesso a Dados (DbContext, Fluent API, Migrations, Repository, UoW)
│   ├── Streamer.Services/      # Camada de Servicos (casos de uso, DTOs, BlobStorageService, interfaces + implementacoes)
│   ├── Streamer.Api/           # Web API (Controllers REST, Swagger, JWT, upload/stream de audio)
│   └── Streamer.Web/           # Frontend MVC (Controllers, Views, autenticacao via Session)
├── scripts/
│   ├── azure-provision.sh      # Script de provisionamento de recursos Azure (CLI)
│   └── azure-deploy.sh         # Script de deploy no Azure App Service
└── .github/workflows/
    └── azure-deploy.yml        # GitHub Actions para CI/CD no Azure
```

### Fluxo de Dependencias

```
Apresentacao (Api/Web) → Services → Data → Domain
                                     ↑
                            Domain (interfaces)
```

## Servicos Azure Utilizados

| Servico | Uso no projeto |
|---------|---------------|
| **Azure SQL Database** | Banco de dados relacional principal em producao |
| **Azure Blob Storage** | Armazenamento de arquivos de audio (MP3, WAV, OGG) e midia |
| **Azure App Service** | Hospedagem da API e do frontend MVC |

## Como Rodar com Docker (recomendado)

### Pre-requisitos

- [Docker](https://www.docker.com/products/docker-desktop/) instalado e rodando

### Um unico comando

```bash
docker-compose up --build
```

Isso sobe automaticamente:
- **SQL Server** (Azure SQL Edge, compativel com ARM/Apple Silicon) na porta `1433`
- **Azurite** (emulador local do Azure Blob Storage) nas portas `10000-10002`
- **API + Swagger** em `http://localhost:5002/swagger`
- **Frontend MVC** em `http://localhost:5001`

As migrations, seed data e o container de blobs sao criados automaticamente na inicializacao.

Para parar:
```bash
docker-compose down
```

Para limpar tudo (inclusive o banco e blobs):
```bash
docker-compose down -v
```

---

## Como Rodar Localmente (sem Docker)

### Pre-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) ou superior
- SQL Server LocalDB / Express (ou alterar a connection string para outro SQL Server)
- [Azurite](https://learn.microsoft.com/azure/storage/common/storage-use-azurite) para emular o Blob Storage localmente:
  ```bash
  npm install -g azurite
  azurite --silent --location ./azurite-data --debug ./azurite-debug.log
  ```

### Passos

1. **Clone o repositorio** e navegue ate a pasta raiz.

2. **Restaure os pacotes:**
   ```bash
   dotnet restore Streamer.sln
   ```

3. **Inicie o Azurite** (em outro terminal):
   ```bash
   azurite --silent
   ```

4. **Aplique as migrations (cria o banco):**
   ```bash
   dotnet ef database update --project src/Streamer.Data/Streamer.Data.csproj --startup-project src/Streamer.Api/Streamer.Api.csproj
   ```

5. **Execute a API (Swagger disponivel):**
   ```bash
   dotnet run --project src/Streamer.Api/Streamer.Api.csproj
   ```
   Acesse: `http://localhost:5194/swagger` (porta padrao do launchSettings)

6. **Execute o Frontend MVC (em outro terminal):**
   ```bash
   dotnet run --project src/Streamer.Web/Streamer.Web.csproj
   ```
   Acesse: `http://localhost:5116` (porta padrao do launchSettings)

### Credenciais de Teste

Registre um novo usuario pela interface (Register) ou via API:
```json
POST /api/Account/register
{
  "fullName": "Teste User",
  "email": "teste@teste.com",
  "password": "Teste123"
}
```

## Configuracao Azure (Producao)

### Connection Strings

Em producao, as connection strings sao configuradas via **App Settings** do Azure App Service (nunca commitadas no codigo):

**Azure SQL Database:**
```
Server=tcp:<seu-servidor>.database.windows.net,1433;Initial Catalog=StreamerDb;Persist Security Info=False;User ID=<usuario>;Password=<senha>;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
```

**Azure Blob Storage:**
```
DefaultEndpointsProtocol=https;AccountName=<sua-storage-account>;AccountKey=<sua-chave>;EndpointSuffix=core.windows.net
```

Localmente, o `appsettings.Development.json` aponta para SQL LocalDB e `UseDevelopmentStorage=true` (Azurite).

### Variaveis de Ambiente / App Settings

| Variavel | Descricao |
|----------|-----------|
| `ConnectionStrings__DefaultConnection` | Connection string do Azure SQL Database |
| `AzureBlobStorage__ConnectionString` | Connection string do Azure Blob Storage |
| `AzureBlobStorage__ContainerName` | Nome do container de blobs (padrao: `media`) |
| `Jwt__Key` | Chave secreta para JWT (minimo 32 caracteres) |
| `Jwt__Issuer` | Emissor do JWT (padrao: `StreamerApi`) |
| `Jwt__Audience` | Audiencia do JWT (padrao: `StreamerApp`) |

## Deploy no Azure - Passo a Passo

### 1. Provisionamento de Recursos (executar uma vez)

```bash
# Autenticar na conta Azure
az login

# Rodar o script de provisionamento
chmod +x scripts/azure-provision.sh
./scripts/azure-provision.sh
```

O script cria automaticamente:
- Resource Group
- Azure SQL Server + Database (tier S0)
- Storage Account + container "media" com acesso blob publico
- App Service Plan (Linux, B1)
- 2 Web Apps (API + Web) com todas as App Settings configuradas

### 2. Aplicar Migrations no Azure SQL

```bash
dotnet ef database update \
  --project src/Streamer.Data/Streamer.Data.csproj \
  --startup-project src/Streamer.Api/Streamer.Api.csproj \
  --connection "Server=tcp:<seu-servidor>.database.windows.net,1433;Initial Catalog=StreamerDb;User ID=<usuario>;Password=<senha>;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
```

> As migrations tambem sao aplicadas automaticamente no startup da aplicacao (`db.Database.Migrate()` em `Program.cs`).

### 3. Publicar no App Service

**Opcao A - Script manual:**
```bash
# Ajuste as variaveis WEBAPP_API_NAME e WEBAPP_WEB_NAME no script
chmod +x scripts/azure-deploy.sh
./scripts/azure-deploy.sh
```

**Opcao B - GitHub Actions (CI/CD automatico):**
1. No portal Azure, baixe o Publish Profile de cada Web App
2. No GitHub, adicione os seguintes Secrets:
   - `AZURE_WEBAPP_API_NAME` = nome do Web App da API
   - `AZURE_WEBAPP_WEB_NAME` = nome do Web App do MVC
   - `AZURE_API_PUBLISH_PROFILE` = conteudo do publish profile da API
   - `AZURE_WEB_PUBLISH_PROFILE` = conteudo do publish profile do Web
3. Pushes na branch `main` disparam o deploy automaticamente

### 4. Verificar

- API + Swagger: `https://<api-name>.azurewebsites.net/swagger`
- Frontend MVC: `https://<web-name>.azurewebsites.net`

## Modelo de Dados

### Entidades

| Entidade | Descricao |
|----------|-----------|
| `ApplicationUser` | Usuario (Identity) com nome completo |
| `Plan` | Plano de assinatura (Free, Premium, Family) |
| `Subscription` | Assinatura do usuario a um plano |
| `Band` | Banda musical |
| `Album` | Album de uma banda |
| `Song` | Musica de um album (com referencia ao blob de audio) |
| `Playlist` | Playlist de um usuario |
| `PlaylistSong` | Relacao N:N entre Playlist e Song |
| `FavoriteSong` | Musica favoritada por um usuario |
| `FavoriteBand` | Banda favoritada por um usuario |
| `Transaction` | Transacao de pagamento |
| `Merchant` | Comerciante (recebe pagamentos) |
| `Notification` | Notificacao (usuario ou comerciante) |

### Seed Data

O banco ja vem populado com:
- 5 bandas (Metallica, Pink Floyd, Led Zeppelin, Nirvana, Queen)
- 7 albuns com 20 musicas
- 3 planos (Free, Premium R$19.90, Family R$34.90)
- 1 comerciante (Streamer Music Store)

## Endpoints da API (Swagger)

| Metodo | Rota | Descricao | Auth |
|--------|------|-----------|------|
| POST | `/api/Account/register` | Registrar usuario | Nao |
| POST | `/api/Account/login` | Login (retorna JWT) | Nao |
| GET | `/api/Music/bands` | Listar bandas | Nao |
| GET | `/api/Music/bands/{id}` | Banda com albuns | Nao |
| GET | `/api/Music/albums/{id}` | Album com musicas | Nao |
| GET | `/api/Music/search?q=` | Buscar bandas/musicas | Nao |
| POST | `/api/Music/songs/upload` | Upload de musica (audio → Blob Storage) | JWT |
| GET | `/api/Music/songs/{id}/stream` | Stream de audio (do Blob Storage) | Nao |
| GET | `/api/Playlist` | Minhas playlists | JWT |
| GET | `/api/Playlist/{id}` | Detalhes da playlist | JWT |
| POST | `/api/Playlist` | Criar playlist | JWT |
| POST | `/api/Playlist/{id}/songs` | Adicionar musica a playlist | JWT |
| DELETE | `/api/Playlist/{id}/songs/{songId}` | Remover musica da playlist | JWT |
| DELETE | `/api/Playlist/{id}` | Excluir playlist | JWT |
| POST | `/api/Favorite/songs/{songId}` | Favoritar/desfavoritar musica | JWT |
| POST | `/api/Favorite/bands/{bandId}` | Favoritar/desfavoritar banda | JWT |
| GET | `/api/Favorite/songs` | Musicas favoritas | JWT |
| GET | `/api/Favorite/bands` | Bandas favoritas | JWT |
| GET | `/api/Subscription/plans` | Listar planos | Nao |
| GET | `/api/Subscription/my` | Minha assinatura ativa | JWT |
| POST | `/api/Subscription/subscribe` | Assinar plano | JWT |
| POST | `/api/Transaction/authorize` | Autorizar transacao | JWT |

## Funcionalidades do Frontend MVC

- **Home:** Pagina inicial com links para navegar
- **Register/Login:** Criar conta e entrar
- **Bands:** Listar todas as bandas, ver albuns e musicas
- **Search:** Buscar bandas e musicas por nome
- **Favorites:** Favoritar/desfavoritar musicas e bandas
- **Playlists:** Criar, gerenciar playlists e adicionar/remover musicas
- **Plans:** Ver planos disponiveis e assinar

## Regras de Negocio - Transacoes

O `TransactionService` implementa as seguintes validacoes ao autorizar uma transacao:

1. **Comerciante valido:** verifica se o `MerchantId` existe
2. **Valor positivo:** rejeita valores <= 0
3. **Anti-duplicidade:** recusa transacoes identicas (mesmo usuario, comerciante e valor) dentro de 2 minutos
4. **Assinatura ativa:** exige que o usuario tenha uma assinatura vigente
5. **Notificacao:** ao aprovar, notifica tanto o usuario quanto o comerciante via `NotificationService`

## Seguranca

- Segredos (connection strings, chaves JWT) sao configurados via **App Settings do Azure** em producao — nunca commitados
- `appsettings.json` contem apenas valores de desenvolvimento (LocalDB, Azurite)
- Suporte a **Azure Key Vault** e **Managed Identity** para gerenciamento avanvado de credenciais (configurar no App Service > Identity > System assigned)
- Blob Storage suporta **SAS tokens** para acesso temporario e seguro aos arquivos de audio

## Mapeamento Rubrica → Implementacao

| Rubrica | Requisito | Arquivo/Classe |
|---------|-----------|----------------|
| **1 - Arquitetura em Camadas** | Separacao real em projetos | `Streamer.sln` com 5 projetos (Domain, Data, Services, Api, Web) |
| **1 - Domain** | Entidades POCO sem dependencia EF | `src/Streamer.Domain/Entities/*.cs` |
| **1 - Data** | DbContext, Fluent API, Repository, UoW | `src/Streamer.Data/Context/`, `Configurations/`, `Repositories/` |
| **1 - Services** | Servicos com interfaces + DI | `src/Streamer.Services/Interfaces/` e `Implementations/` |
| **1 - Apresentacao** | Controllers API e MVC | `src/Streamer.Api/Controllers/` e `src/Streamer.Web/Controllers/` |
| **2 - Cadastro/Login** | Registro e autenticacao | `AccountService.cs`, `AccountController.cs` (Api + Web) |
| **2 - JWT** | Emissao de token JWT | `AccountService.GenerateJwtToken()`, `Program.cs` (Api) |
| **2 - Identity** | ASP.NET Core Identity | `ApplicationDbContext : IdentityDbContext`, `Program.cs` |
| **3 - EF Code First** | Migrations + Fluent API | `src/Streamer.Data/Configurations/*.cs`, `Migrations/` |
| **3 - Repository** | Padrao Repository generico + especificos | `Repository<T>.cs`, `BandRepository.cs`, `SongRepository.cs`, etc. |
| **3 - Unit of Work** | UoW coordenando repositorios | `UnitOfWork.cs` |
| **3 - DI** | Injecao de dependencia no container | `Program.cs` (Api e Web) |
| **3 - Indices de Busca** | HasIndex para performance | `BandConfiguration.cs` (Name), `SongConfiguration.cs` (Title) |
| **Azure - Compreensao** | Uso pratico de 3 servicos Azure | Scripts em `scripts/`, workflow em `.github/workflows/`, `BlobStorageService.cs`, configs em `appsettings.json` |
| **Azure - Armazenamento** | Azure Blob Storage para arquivos de audio | `BlobStorageService.cs` (upload/download/SAS), `MusicController.cs` (endpoints upload/stream), `Song.AudioBlobName` |
| **Azure - SQL** | Azure SQL Database como banco principal | Connection string configuravel em `appsettings.json`, migration `AddAudioBlobToSong`, `Program.cs` com retry policy |
| **Azure - App Service** | Hospedagem da aplicacao web | `scripts/azure-provision.sh` (cria App Service), `scripts/azure-deploy.sh` (publica), `.github/workflows/azure-deploy.yml` |
| **Transacao** | Autorizacao de transacao | `TransactionService.cs`, `TransactionController.cs` |
| **Notificacao** | Notificacao de transacao | `NotificationService.cs` (persiste em tabela + log) |
| **Favoritar** | Favoritar musicas/bandas | `FavoriteService.cs`, `FavoriteController.cs` (Api + Web) |
| **Busca** | Busca paginada de bandas/musicas | `MusicService.SearchAsync()`, `BandRepository.SearchByNameAsync()`, `SongRepository.SearchByTitleAsync()` |
| **Playlists** | CRUD de playlists + associar musicas | `PlaylistService.cs`, `PlaylistController.cs` (Api + Web) |
| **Assinatura** | Escolher plano e assinar | `SubscriptionService.cs`, `SubscriptionController.cs` (Api + Web) |
| **Swagger** | Documentacao da API | `Program.cs` (Api) com Swashbuckle |
| **DTOs** | Separacao de entidades da API | `src/Streamer.Services/DTOs/*.cs` |
| **Seed Data** | Dados de exemplo | `BandConfiguration.cs`, `SongConfiguration.cs`, `PlanConfiguration.cs`, `MerchantConfiguration.cs` |
| **Frontend** | Interface funcional | `src/Streamer.Web/Views/` (Account, Music, Playlist, Favorite, Subscription) |
# StreamerPlatform
