# SkillShare

### Learn, Teach, and Connect

SkillShare is a web application developed by **The_Debuggers** for CSE 325 – .NET Software Development at Brigham Young University–Idaho.

## Project Overview

SkillShare is a platform that connects people who want to learn new skills with those willing to share their knowledge.

Users can create personal profiles, publish skills they can teach, discover learning opportunities, and connect with other users through learning requests.

The application provides a personalized experience with secure authentication, skill management, and a dashboard where users can manage their published skills.

## Key Features

- **User Authentication:** Secure registration, login, logout, and password management.
- **Profile Management:** Edit personal information, update account settings, and view public profiles.
- **Skill Management:** Create, view, update, and delete skills.
- **Skill Discovery:** Search, filter, and browse skills by category.
- **Personal Dashboard:** View and manage skills associated with the authenticated user.
- **Learning Requests:** Send learning requests to connect with skill providers.
- **User Authorization:** Restrict modifications to records owned by the authenticated user.

## Technologies

| Category | Technology |
|---|---|
| Programming Language | C# |
| Framework | .NET 10 – Blazor Web App |
| Authentication | ASP.NET Core Identity |
| Database | PostgreSQL (Supabase) |
| ORM | Entity Framework Core |
| Database Provider | Npgsql |
| Frontend | Razor Components, HTML, CSS, Bootstrap |

## Database

SkillShare uses **Supabase PostgreSQL** as its shared database.

Entity Framework Core manages database operations, while ASP.NET Core Identity handles user authentication and account management.

The database stores user accounts, profiles, skills, categories, and learning request information.

All team members connect to the same Supabase database during development.

## Getting Started

### Requirements

- .NET 10 SDK
- Git
- Visual Studio or Visual Studio Code
- Access to the project's Supabase PostgreSQL database

### Installation

**1. Clone the repository**

```bash
git clone https://github.com/arojases/The_Debuggers.git
cd The_Debuggers/SkillShare
```

**2. Restore dependencies**

```bash
dotnet restore
```

**3. Configure the Supabase connection**

Configure `ConnectionStrings:DefaultConnection` using the PostgreSQL connection string provided by the team.

For local development, the connection string can be stored securely using .NET User Secrets:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_SUPABASE_CONNECTION_STRING"
```

Database credentials must remain private and should never be committed to GitHub.

**4. Run the application**

```bash
dotnet run
```

Open the local URL displayed in the terminal.

The shared Supabase database is managed through Entity Framework Core migrations coordinated by the team.

## Testing and Quality Assurance

SkillShare was developed and tested against its functional and security requirements.

Testing included:

- User registration, login, and account management
- Profile editing and public profile access
- Skill creation, editing, viewing, and deletion
- Skill search and category filtering
- Personalized dashboard functionality
- User authorization and ownership restrictions
- Learning request workflows
- Application integration and functional validation

Testing activities and identified issues were managed through Jira.

## Team

**The_Debuggers**

Developed collaboratively by three students from Brigham Young University–Idaho.

## Project Status

**Status: Completed – Fall 2026**

SkillShare has been successfully developed and is ready for final submission.

The project includes user authentication, profile management, skill CRUD operations, search and filtering, personalized dashboards, learning requests, and user authorization.

Development, integration, and testing have been completed as part of CSE 325 – .NET Software Development at Brigham Young University–Idaho.

---

*Academic project developed for CSE 325 – .NET Software Development, BYU–Idaho, Fall 2026.*