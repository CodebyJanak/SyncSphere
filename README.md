# SyncSphere

**A Auhtentication page work with C#, ASP.NET MVC and Web APIs.**

[GitHub Repository](https://github.com/CodebyJanak/SyncSphere)

---

## Why I started this project

I wanted to learn how APIs actually work in real-world applications, especially when working with C# and ASP.NET MVC.
Most of my earlier practice projects were focused on basic CRUD operations. They helped me understand how to create, read, update and delete records, but I wanted to go a little further.
I wanted to build something that has a proper database structure, user authentication, API endpoints and a foundation that could eventually support communication between different users.

That's how **SyncSphere** started.

The idea is to build a user authentication where employee and manager login or register.
I'm developing it step by step, using each phase to understand a different part of building an application.

## What is SyncSphere?

SyncSphere is a Authentication for employee and mangers platform built using ASP.NET MVC 5 and Web API 2.

The current implementation focuses on the database foundation, entity relationships and user authentication.

I'm building it as a practical learning project rather than trying to implement everything at once.

## Current progress

| Phase | Description | Status |
|---|---|---|
| Phase 1 | Database configuration with EF6 | Completed |
| Phase 2 | Entity models and database relationships | Completed |
| Phase 3 | User authentication | Completed |

## Features implemented

### User authentication

- Employee account registration.
- User login and logout.
- Bearer-token-based API authentication.
- Authenticated user profile.
- Change password functionality.
- Password complexity validation.
- Remember me option on the login page.
- Invalid login feedback.
- Passwords stored as hashes rather than plain text.

### Database foundation

- SQL Server database integration.
- Entity Framework 6 Code First.
- Explicit Code First migrations.
- Entity relationships and foreign keys.
- Unique email constraint.
- Configured delete behavior to avoid accidental cascading deletions.

### Application interface

- Registration page.
- Login page.
- User profile page.
- Change password page.
- Navigation that changes based on authentication state.

## Screenshots

These screenshots are from my local development environment.

### 1. User registration

Users can create an employee account by providing their name, email and password.

![SyncSphere Registration](docs/screenshots/register.png)

### 2. Sign page

Existing users can sign in using their registered email and password.

![SyncSphere Login](docs/screenshots/login.png)

### 3. Invalid login

The application displays a validation message when the supplied credentials are incorrect.

![Invalid Login](docs/screenshots/invalid-login.png)

### 4. User profile

After signing in, users can view their account information, including their name, email, role and membership date.

![User Profile](docs/screenshots/profile.png)

### 5. Database

SyncSphereDB contains the application's database tables, including users, roles, teams, tasks, conversations and related entities.

![SQL Server Database](docs/screenshots/database.png)

## Technology stack

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| ASP.NET MVC 5 | Web application and MVC architecture |
| ASP.NET Web API 2 | HTTP API endpoints |
| .NET Framework 4.8 | Application framework |
| Entity Framework 6 | Object-relational mapping |
| SQL Server | Database |
| Bootstrap | Frontend styling |
| Razor | Server-rendered views |
| Visual Studio | Development environment |
| Git & GitHub | Version control |

## How the application is structured

I'm using MVC for the web application and Web API 2 for HTTP-based API functionality.

The database layer is handled through Entity Framework 6.

The overall architecture looks like this:

```mermaid
flowchart TD
    A[User / Browser]
    B[ASP.NET MVC 5]
    C[ASP.NET Web API 2]
    D[Entity Framework 6]
    E[SQL Server - SyncSphereDB]

    A --> B
    A --> C
    B --> D
    C --> D
    D --> E
```

The MVC application handles the web interface, while Web API controllers handle API requests. Entity Framework communicates with SQL Server through the application's DbContext.

## Database design

The database is named `SyncSphereDB`.

It uses Entity Framework 6 Code First, with explicit migrations to manage database schema changes.

The database includes entities for:

- **Users and Roles:** Account information and role records.
- **Teams:** Team information and team membership.
- **Work Tasks:** Tasks, comments and attachment metadata.
- **Conversations:** Conversations, participants and messages.
- **Notifications:** User notification records.
- **Issues:** Issue tracking and issue comments.
- **Activity Logs:** Records of user-related activity.
- **Revoked Access Tokens:** Token revocation records.

The relationships are configured using Entity Framework navigation properties and Fluent API mappings.

For example, team membership and conversation membership are represented through separate join entities.

## Authentication API endpoints

The authentication API currently includes the following endpoints:

| Method | Endpoint | Purpose |
|---|---|---|
| POST | `/api/auth/register` | Register an account |
| POST | `/api/auth/login` | Authenticate a user |
| POST | `/api/auth/logout` | Log out |
| GET | `/api/auth/me` | Get authenticated user details |
| POST | `/api/auth/change-password` | Change account password |

These endpoints represent the current authentication API scope.

The API uses bearer-token authentication. The actual request and response formats can be explored in the corresponding API controllers and DTOs in the source code.

## Getting started

The project currently runs locally and does not have a public hosted demo.

### Prerequisites

Before running SyncSphere, make sure you have:

- Visual Studio with .NET Framework 4.8 development support.
- SQL Server LocalDB or a compatible SQL Server instance.
- SQL Server Management Studio (SSMS).
- Entity Framework 6 package.
- Git.

### 1. Clone the repository

```bash
git clone https://github.com/CodebyJanak/SyncSphere.git
```

Open the solution in Visual Studio.

### 2. Create the database

Open SQL Server Management Studio and connect to your SQL Server instance.

For my local development setup, I'm using:

```text
(localdb)\MSSQLLocalDB
```

Create a database named:

```text
SyncSphereDB
```

### 3. Configure the connection string

Open the root `Web.config` file and locate the `SyncSphereDB` connection string.

For the default LocalDB setup, the connection should point to:

```text
Data Source=(localdb)\MSSQLLocalDB;
Initial Catalog=SyncSphereDB;
Integrated Security=True;
```

If you're using another SQL Server instance, update the connection string accordingly.

### 4. Restore NuGet packages

Restore the NuGet packages through Visual Studio.

Make sure Entity Framework 6 is installed.

### 5. Apply database migrations

Open the Package Manager Console in Visual Studio.

Select `SyncSphere` as the default project and startup project.

Run:

```powershell
Update-Database -ConfigurationTypeName SyncSphere.Migrations.Configuration -ProjectName SyncSphere -StartUpProjectName SyncSphere -Verbose
```

This applies the existing migrations to the database.

Do not create another database or manually recreate the application tables.

### 6. Run the application

Build the solution and run the project using Visual Studio.

The application should open in your browser.

You can register an employee account and explore the available authentication features.

## What I've learned so far

Building SyncSphere has helped me understand several concepts that are difficult to fully understand through theory alone.

Some of the things I've worked with include:

- How MVC and Web API 2 fit into an ASP.NET application.
- How HTTP endpoints receive requests and return responses.
- How Entity Framework 6 connects C# classes with SQL Server tables.
- How Code First migrations manage database changes.
- How foreign keys and navigation properties represent relationships.
- How user registration and login work.
- Why passwords should never be stored as plain text.
- How bearer tokens are used for API authentication.
- How to organize a project into different development phases.

I've also learned that building an application is not just about writing code. Database design, configuration, debugging and testing are equally important.

## Development tools

I primarily develop SyncSphere using Visual Studio and C#.

---

**Built by Janak Vasani**

[GitHub: @CodebyJanak](https://github.com/CodebyJanak)

*Learning by building, one phase at a time.*
