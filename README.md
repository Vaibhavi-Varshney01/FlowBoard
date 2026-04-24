# FlowBoard — Task Management & Collaboration Platform (.NET Edition)

> A microservices-based task management platform built with ASP.NET Core 8, Entity Framework Core, and PostgreSQL.

---

## Microservices Overview

| # | Service | Status | Port |
|---|---|---|---|
| 1 | **Auth/User-Service** (UC1) | ✅ Complete | `http://localhost:5151` |
| 2 | **Workspace-Service** (UC2) | ✅ Complete | `http://localhost:5195` |
| 3 | **Board-Service** (UC3) | ✅ Complete | `http://localhost:5231` |
| 4 | **List/Column-Service** (UC4) | ✅ Complete | `http://localhost:5004` |
| 5 | **Task/Card-Service** (UC5) | ✅ Complete | `http://localhost:5005` |
| 6 | Notification-Service | 🔜 Upcoming | — |
| 7 | File/Attachment-Service | 🔜 Upcoming | — |
| 8 | Activity/Audit-Service | 🔜 Upcoming | — |
| 9 | Email-Service | 🔜 Upcoming | — |

---

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 8 |
| ORM | Entity Framework Core 8 |
| Database | PostgreSQL (via Npgsql) |
| Auth | JWT Bearer Tokens |
| Password Hashing | ASP.NET Core Identity PasswordHasher |
| API Docs | Swagger / Swashbuckle |

---

## Solution Structure

```
FlowBoard/
├── FlowBoard.sln
├── FlowBoard.Auth/                  # UC1 — Auth/User Service
│   ├── Config/
│   │   └── JwtSettings.cs
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   └── OAuthController.cs
│   ├── DTOs/
│   │   ├── AuthResponse.cs
│   │   ├── ChangePasswordRequest.cs
│   │   ├── LoginRequest.cs
│   │   ├── RegisterRequest.cs
│   │   └── UpdateProfileRequest.cs
│   ├── Exceptions/
│   │   └── CustomExceptions.cs
│   ├── Infrastructure/
│   │   └── AuthDbContext.cs
│   ├── Middleware/
│   │   └── ExceptionMiddleware.cs
│   ├── Migrations/
│   ├── Models/
│   │   └── ApplicationUser.cs
│   ├── Repositories/
│   │   ├── IUserRepository.cs
│   │   └── UserRepository.cs
│   ├── Services/
│   │   ├── IAuthService.cs
│   │   └── AuthServiceImpl.cs
│   ├── appsettings.json
│   └── Program.cs
│
└── FlowBoard.Workspace/             # UC2 — Workspace Service
    ├── Controllers/
    │   └── WorkspaceController.cs
    ├── DTOs/
    │   ├── CreateWorkspaceRequest.cs
    │   ├── UpdateWorkspaceRequest.cs
    │   └── AddMemberRequest.cs
    ├── Exceptions/
    │   ├── CustomExceptions.cs
    │   └── ExceptionMiddleware.cs
    ├── Infrastructure/
    │   └── WorkspaceDbContext.cs
    ├── Migrations/
    ├── Models/
    │   ├── Workspace.cs
    │   └── WorkspaceMember.cs
    ├── Repositories/
    │   ├── IWorkspaceRepository.cs
    │   └── WorkspaceRepository.cs
    ├── Services/
    │   ├── IWorkspaceService.cs
    │   └── WorkspaceServiceImpl.cs
    ├── appsettings.json
    └── Program.cs
│
└── FlowBoard.Board/                 # UC3 — Board Service
    ├── Authorization/
    │   ├── BoardVisibilityRequirement.cs
    │   └── BoardVisibilityHandler.cs
    ├── Controllers/
    │   └── BoardController.cs
    ├── DTOs/
    ├── Exceptions/
    ├── Infrastructure/
    │   └── BoardDbContext.cs
    ├── Migrations/
    ├── Models/
    │   ├── Board.cs
    │   └── BoardMember.cs
    ├── Repositories/
    │   ├── IBoardRepositories.cs
    │   └── BoardRepository.cs
    ├── Services/
    │   ├── IBoardService.cs
    │   └── BoardServiceImpl.cs
    ├── appsettings.json
    └── Program.cs
│
└── FlowBoard.Column/                # UC4 — List/Column Service
    ├── Controllers/
    │   └── ListController.cs
    ├── DTOs/
    ├── Exceptions/
    ├── Infrastructure/
    │   └── ListDbContext.cs
    ├── Migrations/
    ├── Models/
    │   └── TaskList.cs
    ├── Repositories/
    │   ├── IListRepository.cs
    │   └── ListRepository.cs
    ├── Services/
    │   ├── IListService.cs
    │   └── ListServiceImpl.cs
    ├── appsettings.json
    └── Program.cs
```

---

## UC1 — Auth/User Service

### Responsibilities
- User registration & login with JWT authentication
- OAuth2 social login (Google & GitHub)
- JWT token generation, validation & refresh
- User profile management (view, update, change password)
- Account deactivation & user search

### API Endpoints

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/api/auth/register` | ❌ | Register a new user |
| POST | `/api/auth/login` | ❌ | Login, returns JWT token |
| POST | `/api/auth/logout` | ✅ | Logout current session |
| POST | `/api/auth/refresh` | ❌ | Refresh JWT token |
| GET | `/api/auth/profile` | ✅ | Get current user profile |
| PUT | `/api/auth/profile` | ✅ | Update user profile |
| PUT | `/api/auth/password` | ✅ | Change password |
| GET | `/api/auth/search?query=` | ✅ | Search users by name |
| DELETE | `/api/auth/deactivate` | ✅ | Deactivate account |
| GET | `/api/auth/oauth/google` | ❌ | Initiate Google OAuth |
| GET | `/api/auth/oauth/github` | ❌ | Initiate GitHub OAuth |
| GET | `/api/auth/oauth/callback` | ❌ | OAuth callback handler |

### Setup — Auth Service

#### 1. Configure `appsettings.json`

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

#### 2. Apply migrations & run

```bash
cd FlowBoard.Auth
dotnet ef database update
dotnet run
```

Swagger UI: `http://localhost:5151/swagger`

---

## UC2 — Workspace Service

### Responsibilities
- Full workspace CRUD (create, read, update, delete)
- Workspace visibility control (PUBLIC / PRIVATE)
- Anonymous access gating — private workspaces return 403 to unauthenticated callers
- Member management — add, remove, update role (ADMIN / MEMBER)
- Owner is automatically added as ADMIN on workspace creation
- Owner cannot be removed from a workspace
- Only ADMIN members can remove other members

### Key Components

| Component | Role |
|---|---|
| `Workspace` | Entity — WorkspaceId, Name, Description, OwnerId, Visibility, LogoUrl, CreatedAt, UpdatedAt |
| `WorkspaceMember` | Entity — MemberId, WorkspaceId, UserId, Role, JoinedAt |
| `IWorkspaceRepository` | Data access interface |
| `WorkspaceRepository` | EF Core implementation |
| `IWorkspaceService` | Business logic interface |
| `WorkspaceServiceImpl` | Business logic implementation |
| `WorkspaceController` | REST API — exposes `/api/workspaces` |
| `ExceptionMiddleware` | Global error handler — maps exceptions to HTTP status codes |

### API Endpoints

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/api/workspaces` | ✅ | Create workspace (owner auto-added as ADMIN) |
| GET | `/api/workspaces/{id}` | ⚠️ | Get by ID (PUBLIC = open, PRIVATE = auth required) |
| GET | `/api/workspaces/owner/{ownerId}` | ✅ | Get all workspaces by owner |
| GET | `/api/workspaces/member/{userId}` | ✅ | Get all workspaces user is a member of |
| GET | `/api/workspaces/public` | ❌ | Get all public workspaces |
| PUT | `/api/workspaces/{id}` | ✅ | Update workspace details |
| DELETE | `/api/workspaces/{id}` | ✅ | Delete workspace (owner only) |
| POST | `/api/workspaces/{id}/members` | ✅ | Add a member with role |
| DELETE | `/api/workspaces/{id}/members/{userId}` | ✅ | Remove a member (ADMIN only) |
| PUT | `/api/workspaces/{id}/members/{userId}/role` | ✅ | Update member role |
| GET | `/api/workspaces/{id}/members` | ✅ | List all members |

### Setup — Workspace Service

#### 1. Configure `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=flowboard_workspace;Username=postgres;Password=YOUR_PASSWORD"
  },
  "Jwt": {
    "Secret": "YourSuperSecretKeyMustBeAtLeast32CharactersLong!"
  }
}
```

> ⚠️ The `Jwt:Secret` must be **identical** to the one in `FlowBoard.Auth/appsettings.json` — tokens are issued by Auth and validated by Workspace.

#### 2. Apply migrations & run

```bash
cd FlowBoard.Workspace
dotnet ef database update
dotnet run
```

Swagger UI: `http://localhost:5195/swagger`

#### 3. Authenticating in Swagger

1. Run `FlowBoard.Auth` and call `POST /api/auth/login` to get a JWT token.
2. Open `http://localhost:5195/swagger`.
3. Click **Authorize** (top right).
4. Paste **only the token** — no `Bearer ` prefix. Swagger adds it automatically.
5. Click **Authorize** → all protected endpoints are now unlocked.

---

## UC3 — Board Service

### Responsibilities
- Full Board CRUD with visibility levels (PUBLIC / PRIVATE)
- Fine-grained board member management (ADMIN, MEMBER, OBSERVER)
- Authorization policy: Only members or creator can view PRIVATE boards
- Ownership logic: Only the creator or an ADMIN can edit, close, or delete a board
- Role-based actions: Only ADMINs can add/remove members or change roles
- Creator is automatically added as ADMIN on creation

### API Endpoints

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/api/boards` | ✅ | Create a new board (owner auto-added as ADMIN) |
| GET | `/api/boards/{id}` | ⚠️ | Get board (PUBLIC = open, PRIVATE = member only) |
| GET | `/api/boards/workspace/{id}` | ✅ | List all boards in a specific workspace |
| GET | `/api/boards/my` | ✅ | List all boards the current user is a member of |
| PUT | `/api/boards/{id}` | ✅ | Update board name/description (ADMIN only) |
| PUT | `/api/boards/{id}/close` | ✅ | Close a board (ADMIN only) |
| DELETE | `/api/boards/{id}` | ✅ | Delete a board (ADMIN only) |
| POST | `/api/boards/{id}/members` | ✅ | Add a new member (ADMIN only) |
| DELETE | `/api/boards/{id}/members/{uId}` | ✅ | Remove a member (ADMIN only) |
| PUT | `/api/boards/{id}/members/{uId}/role` | ✅ | Update member role (ADMIN only) |
| GET | `/api/boards/{id}/members` | ✅ | List all board members |

### Setup — Board Service

#### 1. Configure `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=flowboard_board;Username=postgres;Password=YOUR_PASSWORD"
  },
  "Jwt": {
    "Secret": "YourSuperSecretKeyMustBeAtLeast32CharactersLong!"
  }
}
```

#### 2. Apply migrations & run

```bash
cd FlowBoard.Board
dotnet ef database update
dotnet run
```

Swagger UI: `http://localhost:5231/swagger`

---

## UC4 — List/Column Service

### Responsibilities
- Manage vertical columns (Lists) within a Board.
- Support for reordering lists within a board.
- Archival system — move lists to an archive instead of immediate deletion.
- Board Transfer — move an entire list (and eventually its tasks) to another board.
- **SAGA Implementation**: Automatically deletes all associated lists when a Board is deleted (triggered by Board Service).

### API Endpoints

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/api/lists` | ✅ | Create a new list on a board |
| GET | `/api/lists/{id}` | ✅ | Get list details |
| GET | `/api/lists/board/{id}` | ✅ | Get all active lists for a board |
| GET | `/api/lists/board/{id}/archived` | ✅ | Get archived lists for a board |
| PUT | `/api/lists/{id}` | ✅ | Update list name/color |
| PUT | `/api/lists/board/{id}/reorder` | ✅ | Bulk reorder list positions |
| PUT | `/api/lists/{id}/move` | ✅ | Move list to a different board |
| POST | `/api/lists/{id}/archive` | ✅ | Archive a list |
| POST | `/api/lists/{id}/unarchive` | ✅ | Restore an archived list |
| DELETE | `/api/lists/{id}` | ✅ | Permanently delete a list |

### Setup — List Service

#### 1. Configure `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=flowboard_list;Username=postgres;Password=YOUR_PASSWORD"
  },
  "Jwt": {
    "Secret": "YourSuperSecretKeyMustBeAtLeast32CharactersLong!"
  }
}
```

#### 2. Apply migrations & run

```bash
cd FlowBoard.Column
dotnet ef database update
dotnet run
```

Swagger UI: `http://localhost:5004/swagger`

---

## UC5 — Task/Card Service

### Responsibilities
- Manage individual task cards within lists.
- **Activity Logging**: Automatically logs every action (created, moved, assigned, priority change).
- **Background Worker**: `OverdueCardWorker` runs every hour to scan for and log overdue tasks.
- **Filtering**: Multi-criteria search by assignee, priority, status, and due date.
- **Move & Reorder**: Support for moving cards between lists and reordering within a list.
- **SAGA Implementation**: Deletes all cards when a List or Board is deleted.

### API Endpoints

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/api/cards` | ✅ | Create a new card |
| GET | `/api/cards/{id}` | ✅ | Get card details |
| GET | `/api/cards/list/{id}` | ✅ | Get all cards in a list |
| GET | `/api/cards/board/{id}` | ✅ | Get all cards on a board |
| GET | `/api/cards/overdue` | ✅ | Get all overdue cards |
| GET | `/api/cards/{id}/activity` | ✅ | Get the activity history for a card |
| GET | `/api/cards/filter` | ✅ | Search cards with filters |
| PUT | `/api/cards/{id}/move` | ✅ | Move card to another list/board |
| PUT | `/api/cards/{id}/assignee` | ✅ | Assign or unassign a user |
| PUT | `/api/cards/{id}/priority` | ✅ | Change card priority |

### Setup — Task Service

#### 1. Configure `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=flowboard_card;Username=postgres;Password=YOUR_PASSWORD"
  }
}
```

#### 2. Apply migrations & run

```bash
cd FlowBoard.Task
dotnet ef database update
dotnet run
```

Swagger UI: `http://localhost:5005/swagger`

---

## Running the Architecture

To run the full stack, open five terminals:

```bash
# Terminal 1 — Auth
cd FlowBoard/FlowBoard.Auth && dotnet run

# Terminal 2 — Workspace
cd FlowBoard/FlowBoard.Workspace && dotnet run

# Terminal 3 — Board
cd FlowBoard/FlowBoard.Board && dotnet run

# Terminal 4 — List (Column)
cd FlowBoard/FlowBoard.Column && dotnet run

# Terminal 5 — Task (Card)
cd FlowBoard/FlowBoard.Task && dotnet run
```




Both databases are created automatically on first run via `db.Database.Migrate()` in `Program.cs`.

---

## Environment Variables (Production)

Never commit real secrets. Use environment variables in production:

```bash
# Auth Service
export ConnectionStrings__DefaultConnection="Host=...;Database=flowboard_auth;..."
export Jwt__Secret="your-production-secret-min-32-chars"
export OAuth__Google__ClientId="..."
export OAuth__Google__ClientSecret="..."
export OAuth__GitHub__ClientId="..."
export OAuth__GitHub__ClientSecret="..."

# Workspace Service
export ConnectionStrings__DefaultConnection="Host=...;Database=flowboard_workspace;..."
export Jwt__Secret="your-production-secret-min-32-chars"
```

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL 14+](https://www.postgresql.org/download/)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/) with C# extension