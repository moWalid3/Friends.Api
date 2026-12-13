# Friends API

A production-oriented ASP.NET Core Web API for a full-stack social discovery and messaging platform.

Friends API manages member profiles, authentication, likes, photo uploads and moderation, direct messaging, read receipts, and real-time presence. It is designed to work with a separate frontend application, while exposing a REST API and SignalR hubs for HTTP and real-time interactions.

## Highlights

- Secure authentication and refresh-token flow with ASP.NET Core Identity and JWT
- Role-based authorization for Member, Moderator, and Administrator accounts
- Searchable and filterable member discovery with sorting and pagination
- Like, mutual-like, sent-like, and received-like functionality
- Cloudinary-backed photo upload, deletion, main-photo selection, and moderation
- Real-time private chat, read receipts, and member presence with SignalR
- FluentValidation request validation and RFC-style Problem Details responses
- Entity Framework Core with SQL Server and migration-managed database schema
- Scalar/OpenAPI API documentation in the development environment
- Layered architecture with controllers, services, DTOs, mappings, validators, and contracts

## Technology Stack

| Area | Technologies |
|---|---|
| Framework | ASP.NET Core / .NET 11 |
| API | REST controllers, OpenAPI, Scalar |
| Authentication | ASP.NET Core Identity, JWT Bearer, secure refresh-token cookies |
| Real-time | ASP.NET Core SignalR |
| Data access | Entity Framework Core 11, SQL Server |
| Validation | FluentValidation |
| Error handling | ErrorOr and global exception handling |
| Media storage | CloudinaryDotNet |

## Architecture

```text
HTTP/SignalR Client
		|
		v
Controllers / SignalR Hubs
		|
		v
Application Services
		|
		v
EF Core DbContext / Identity / Cloudinary
		|
		v
SQL Server / Cloudinary
```

The application is organized to keep transport concerns separate from business logic:

- `Controllers/` - REST endpoints and HTTP response mapping
- `Hubs/` - real-time chat and presence behavior
- `Services/` - application and domain workflows
- `Services/Contracts/` - service interfaces
- `DTOs/` - API request and response models
- `Entities/` - persistence entities
- `DataAccess/` - DbContext and EF Core entity configurations
- `Mapping/` - entity-to-DTO mappings
- `Validators/` - FluentValidation rules
- `RequestParameters/` - filtering, sorting, and pagination models
- `Errors/` - typed application errors
- `Middleware/` - global exception handling

## Features

### Authentication and Authorization

- Registration with Identity-managed credentials
- Login and JWT issuance
- HttpOnly, Secure refresh-token cookie rotation
- Access-token refresh and logout
- Member, Moderator, and Administrator roles
- JWT authentication support for REST and SignalR connections

### Member Profiles

- Member registration and profile information
- Member search, filtering, sorting, and pagination
- Profile detail and profile update endpoints
- Member name, location, gender, date of birth, description, and photo support

### Likes

- Toggle member likes
- View sent likes
- View received likes
- Discover mutual likes
- Prevent self-likes

### Photos

- Upload JPG, JPEG, PNG, or WEBP files up to 5 MB
- Transform and store approved images through Cloudinary
- Set a profile main photo
- Delete member photos
- Moderator/Administrator photo approval queue

### Messaging and Presence

- Paginated direct-conversation history
- Conversation summaries with latest message and unread counts
- Read-receipt updates
- Real-time message delivery through SignalR
- Real-time online/offline presence tracking
- SignalR support for JWT access tokens supplied through query parameters

### Administration

- List users and assigned roles
- Add or remove Administrator, Moderator, and Member roles
- Review pending photos
- Approve or reject uploaded photos

## API Overview

All protected endpoints require a valid JWT Bearer token.

| Area | Route | Authorization |
|---|---|---|
| Authentication | `POST /Auth/register` | Public |
| Authentication | `POST /Auth/login` | Public |
| Authentication | `POST /Auth/refresh-token` | Refresh-token cookie |
| Authentication | `POST /Auth/logout` | Authenticated |
| Members | `GET /Members` | Authenticated |
| Members | `GET /Members/{id}` | Authenticated |
| Members | `PUT /Members` | Authenticated |
| Likes | `POST /Likes/{memberId}` | Authenticated |
| Likes | `GET /Likes/sent` | Authenticated |
| Likes | `GET /Likes/received` | Authenticated |
| Likes | `GET /Likes/mutual` | Authenticated |
| Photos | `GET /Photos/{memberId}` | Authenticated |
| Photos | `POST /Photos` | Authenticated |
| Photos | `PUT /Photos/{photoId}/set-main` | Authenticated |
| Photos | `DELETE /Photos/{photoId}` | Authenticated |
| Messages | `GET /Messages/conversations` | Authenticated |
| Messages | `GET /Messages/{otherMemberId}` | Authenticated |
| Messages | `POST /Messages` | Authenticated |
| Messages | `POST /Messages/{otherMemberId}/read` | Authenticated |
| Administration | `/Admin/*` | Administrator or Moderator |

### SignalR Hubs

| Hub | URL | Purpose |
|---|---|---|
| Chat | `/hubs/chat` | Message delivery and read receipts |
| Presence | `/hubs/presence` | Online/offline status and active members |

SignalR hubs require authentication. Use a JWT access token in the `access_token` query parameter.

## Running Locally

### Prerequisites

- .NET 11 SDK
- SQL Server or SQL Server Express
- A Cloudinary account for photo storage
- A frontend configured to use `http://localhost:5092` or `https://localhost:7025`

### 1. Clone the repository

```bash
git clone <repository-url>
cd Friends.Api
```

### 2. Configure SQL Server

The default local connection string uses SQL Server Express:

```text
Server=localhost\SQLEXPRESS;Database=friendsdb;Integrated Security=True;Encrypt=False;Trust Server Certificate=True
```

Update `ConnectionStrings:FriendsDb` in `Friends.Api/appsettings.json` or through configuration/environment variables if your SQL Server instance differs.

### 3. Configure secrets

Store local secrets with .NET User Secrets from the project directory:

```bash
cd Friends.Api
dotnet user-secrets init
dotnet user-secrets set "JwtSettings:Key" "<long-random-secret-at-least-32-characters>"
dotnet user-secrets set "CloudinarySettings:CloudName" "<cloudinary-cloud-name>"
dotnet user-secrets set "CloudinarySettings:ApiKey" "<cloudinary-api-key>"
dotnet user-secrets set "CloudinarySettings:ApiSecret" "<cloudinary-api-secret>"
```

For deployments, use environment variables or a managed secret store. The double-underscore syntax maps nested configuration keys, for example:

```text
JwtSettings__Key
JwtSettings__Issuer
JwtSettings__Audience
CloudinarySettings__CloudName
CloudinarySettings__ApiKey
CloudinarySettings__ApiSecret
ConnectionStrings__FriendsDb
```

Never commit real JWT signing keys, database passwords, or Cloudinary credentials.

### 4. Apply migrations

The repository already contains EF Core migrations. Create/update the database with:

```bash
dotnet ef database update --project Friends.Api/Friends.Api.csproj
```

If the EF tools are not available, install them with:

```bash
dotnet tool install --global dotnet-ef
```

### 5. Run the API

```bash
dotnet run --project Friends.Api/Friends.Api.csproj --launch-profile https
```

When running in Development, OpenAPI and Scalar are available from the application base URL. With the HTTPS launch profile, Scalar is typically available at:

```text
https://localhost:7025/scalar
```

The HTTP profile runs on:

```text
http://localhost:5092
```

## Frontend Integration

The API is configured to accept requests from `http://localhost:4200` and sends credentials through CORS. Update `Cors:AllowedOrigins` for additional frontend URLs or deployment environments.

The frontend can integrate through:

- JWT Bearer headers for REST requests
- HttpOnly refresh-token cookies with credentials enabled
- SignalR JavaScript or framework client connections
- Pagination metadata returned in `Pagination-Total-Count` and `Pagination-Total-Pages` response headers

## Database

Entity Framework Core manages the following core tables and relationships:

- ASP.NET Identity users and roles
- Members
- Member likes
- Photos
- Messages

The model also seeds Member, Moderator, and Administrator roles and a default Administrator account through EF Core migrations. Replace or remove seeded credentials before deploying to a public environment.

## Security Notes

- Keep JWT signing keys and Cloudinary secrets outside source control
- Use HTTPS for cookies and authenticated traffic
- Restrict CORS origins to trusted frontend hosts
- Rotate any credentials that have previously been committed or shared
- Add rate limiting and stronger account lockout policies before public deployment
- Replace development database credentials and seeded administrator credentials for production use

## Build

```bash
dotnet build Friends.Api.slnx
dotnet run --project Friends.Api/Friends.Api.csproj
```

## Project Structure

```text
Friends.Api/
├── Friends.Api/
│   ├── Controllers/
│   ├── Common/
│   ├── CustomResults/
│   ├── DataAccess/
│   ├── DTOs/
│   ├── Entities/
│   ├── Errors/
│   ├── Extensions/
│   ├── Filters/
│   ├── Hubs/
│   ├── Mapping/
│   ├── Migrations/
│   ├── RequestParameters/
│   ├── Services/
│   ├── Validators/
│   ├── Middleware/
│   ├── Program.cs
│   ├── DependencyInjection.cs
│   ├── appsettings.json
│   └── Friends.Api.csproj
├── Friends.Api.slnx
└── README.md
```

## License

Add the appropriate license for the repository before distribution.
