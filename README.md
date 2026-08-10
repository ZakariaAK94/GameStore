# 🎮 GameStore

A simple Game Store application built using **ASP.NET Core 8**, **Blazor**, **Minimal APIs**, **Entity Framework Core**, **SQL Server**, and **Clean Architecture**.

This project was created as a learning project to practice Clean Architecture, Repository Pattern, Dependency Injection, and Entity Framework Core.

---

## Features

- View all games
- Create a new game
- Edit existing games
- Delete games
- Browse game genres
- SQL Server database
- Clean Architecture implementation

---

## Technologies

- ASP.NET Core 8
- Blazor
- Minimal APIs
- Entity Framework Core
- SQL Server
- C#
- Dependency Injection
- Repository Pattern
- Clean Architecture

---

## Project Structure

```text
GameStore
│
├── GameStore.API
├── GameStore.Application
├── GameStore.Domain
├── GameStore.Infrastructure
└── GameStore.Blazor
```

### Layer Responsibilities

#### Domain

- Entities

#### Application

- DTOs
- Interfaces
- Mapping

#### Infrastructure

- Entity Framework Core
- DbContext
- Repository implementations

#### API

- Minimal API Endpoints
- Dependency Injection
- Configuration

#### Blazor

- User Interface
- HTTP Client
- Pages
- Components

---

## Architecture

```text
Blazor UI
      │
      ▼
Minimal API
      │
      ▼
Application Layer
      │
      ▼
Infrastructure Layer
      │
      ▼
SQL Server
```

---

## Database

This project uses **SQL Server** together with **Entity Framework Core**.

Example connection string:

```json
"ConnectionStrings": {
  "Connection": "Server=(localdb)\\MSSQLLocalDB;Database=GameStore;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

---

## Running the Project

### 1. Clone the repository

```bash
git clone https://github.com/YourUsername/GameStore.git
```

### 2. Configure the database

Update the connection string inside:

```text
GameStore.API/appsettings.json
```

### 3. Apply migrations

```powershell
Update-Database
```

### 4. Run the API

```text
GameStore.API
```

### 5. Run the Blazor project

```text
GameStore.Blazor
```

---

## Future Improvements

- Authentication & Authorization
- Docker support
- Azure deployment
- Unit Testing
- Logging
- Pagination
- Search
- Validation
- CI/CD
