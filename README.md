# FlowBoard — Auth/User Service

> Microservice #1 of the FlowBoard Task Management & Collaboration Platform (.NET Edition)

## Overview

The Auth/User Service is the security gateway for the entire FlowBoard platform. It handles:

- User registration & login with JWT authentication
- OAuth2 social login (Google & GitHub)
- JWT token generation, validation & refresh
- User profile management
- Password change
- Account deactivation
- User search

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 8 |
| ORM | Entity Framework Core 8 |
| Database | PostgreSQL (via Npgsql) |
| Auth | JWT Bearer + OAuth2 |
| Password Hashing | ASP.NET Core Identity PasswordHasher |
| API Docs | Swagger / Swashbuckle |

## Project Structure

```
FlowBoard.Auth/
├── Config/
│   └── JwtSettings.cs          # Strongly-typed JWT config
├── Controllers/
│   ├── AuthController.cs       # Core auth endpoints
│   └── OAuthController.cs      # Google & GitHub OAuth
├── DTOs/
│   ├── AuthResponse.cs
│   ├── ChangePasswordRequest.cs
│   ├── LoginRequest.cs
│   ├── RegisterRequest.cs
│   └── UpdateProfileRequest.cs
├── Exceptions/
│   └── CustomExceptions.cs     # Domain exceptions
├── Infrastructure/
│   └── AuthDbContext.cs        # EF Core DbContext
├── Middleware/
│   └── ExceptionMiddleware.cs  # Global error handling
├── Migrations/                  # EF Core migrations
├── Models/
│   └── ApplicationUser.cs      # POCO / Identity entity
├── Repositories/
│   ├── IUserRepository.cs
│   └── UserRepository.cs
├── Services/
│   ├── IAuthService.cs
│   └── AuthServiceImpl.cs
├── appsettings.json
└── Program.cs
```

## API Endpoints

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/api/auth/register` | ❌ | Register new user |
| POST | `/api/auth/login` | ❌ | Login, returns JWT |
| POST | `/api/auth/logout` | ✅ | Logout |
| POST | `/api/auth/refresh` | ❌ | Refresh JWT token |
| GET | `/api/auth/profile` | ✅ | Get current user profile |
| PUT | `/api/auth/profile` | ✅ | Update profile |
| PUT | `/api/auth/password` | ✅ | Change password |
| GET | `/api/auth/search?query=` | ✅ | Search users by name |
| DELETE | `/api/auth/deactivate` | ✅ | Deactivate account |
| GET | `/api/auth/oauth/google` | ❌ | Google OAuth login |
| GET | `/api/auth/oauth/github` | ❌ | GitHub OAuth login |
| GET | `/api/auth/oauth/callback` | ❌ | OAuth callback handler |

## Getting Started

### Prerequisites
- .NET 8 SDK
- PostgreSQL running locally

### 1. Configure `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=flowboard_auth;Username=postgres;Password=YOUR_PASSWORD"
  },
  "Jwt": {
    "Secret": "YourSuperSecretKeyMustBeAtLeast32CharactersLong!",
    "ExpiryHours": 24
  },
  "OAuth": {
    "Google": {
      "ClientId": "YOUR_GOOGLE_CLIENT_ID",
      "ClientSecret": "YOUR_GOOGLE_CLIENT_SECRET"
    },
    "GitHub": {
      "ClientId": "YOUR_GITHUB_CLIENT_ID",
      "ClientSecret": "YOUR_GITHUB_CLIENT_SECRET"
    }
  }
}
```

### 2. Apply Migrations

```bash
dotnet ef database update
```

### 3. Run

```bash
dotnet run
```

Swagger UI available at: `http://localhost:5000/swagger`

## Environment Variables (Production)

Never commit real secrets. Use environment variables in production:

```bash
export ConnectionStrings__DefaultConnection="Host=...;..."
export Jwt__Secret="your-production-secret"
export OAuth__Google__ClientId="..."
export OAuth__Google__ClientSecret="..."
export OAuth__GitHub__ClientId="..."
export OAuth__GitHub__ClientSecret="..."
```

## Part of FlowBoard Microservices

| # | Service | Status |
|---|---|---|
| 1 | Auth/User-Service | ✅ Complete |
| 2 | Project-Service | 🔜 |
| 3 | Board-Service | 🔜 |
| 4 | Task-Service | 🔜 |
| 5 | Comment-Service | 🔜 |
| 6 | Notification-Service | 🔜 |
| 7 | File/Attachment-Service | 🔜 |
| 8 | Activity/Audit-Service | 🔜 |
| 9 | Email-Service | 🔜 |