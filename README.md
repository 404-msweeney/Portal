# BW-Web-Portal

BW-Web-Portal is Bluewater District School Board's web-based portal application. It brings staff-facing information and tools together in one place, including portal announcements, banners, application links, news content, and job postings. The application also contains administrative screens for managing selected portal content.

## What the application provides

- **Staff portal:** An authenticated portal with regular and emergency banners, links, and other staff-oriented content.
- **Student portal entry point:** The authenticated portal recognizes student accounts, though the student experience is currently minimal.
- **Public portal entry point:** An anonymous public-facing route exists, but its page is marked as in development.
- **Portal administration:** Role-restricted tools for managing links, banners, job postings, and newsletter sections.
- **Content and data features:** Blazor components and data models support bulletins, news, job history, HR-related forms, and other portal content.
- **Identity integration:** Microsoft identity authentication and Microsoft Graph are used for sign-in and user information.

## Technology

- .NET 8 and Blazor Server
- ASP.NET Core authentication with Microsoft Identity Web and OpenID Connect
- Microsoft Graph
- SQL Server data access using Dapper
- MudBlazor, Blazor Bootstrap, and Fluent UI components

## Repository layout

- `Pages/` contains the Blazor routes and page-level components.
- `Shared/` contains shared layout and navigation components.
- `Data/Models/` contains the application’s data models.
- `Data/AccessService/` contains SQL, caching, mail, and link-preview services.
- `wwwroot/` contains static assets such as stylesheets and images.
- `Program.cs` configures services, authentication, and the ASP.NET Core request pipeline.

## Requirements

- .NET 8 SDK
- Access to the required Microsoft identity / Microsoft Graph configuration
- Access to the SQL Server databases used by the application, if database-backed features are needed

## Configuration

Provide environment-specific configuration outside source control. The application expects Microsoft identity settings under `AzureAD` and Graph settings under `MicrosoftGraph`. Database settings for the primary SQL service are read from the `DbConfig` configuration section; the secondary SER SQL service reads its password from the `SER_DB_PASSWORD` machine environment variable.

Do not commit passwords, client secrets, or other credentials. Use the approved secret store or environment-specific secret configuration for local development and deployment.

## Build and run

From the repository root:

```bash
dotnet restore
dotnet build
dotnet run
```

Configure the required identity and database settings before using features that depend on those services. The root route redirects to `/BW_Portal`; the portal route is `/BW_Portal`, and the public portal route is `/Public_Portal`.

## Current scope

The repository includes both implemented portal functionality and development or partial areas. In particular, the public portal is explicitly marked as in development, and the student portal currently has a basic placeholder. Available functionality can also depend on the signed-in user’s assigned portal roles and the connected identity and database services.
