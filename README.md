# Employee and Department Management System

A web app for managing a company's employees and departments, built with ASP.NET Core MVC in three layers.

![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4) ![EF Core](https://img.shields.io/badge/EF%20Core-512BD4) ![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927)

## Features

- Add, view, edit and delete employees and departments
- Assign each employee to a department and upload a photo
- Search employees by name
- Register and sign in with ASP.NET Core Identity
- View, edit and delete user accounts
- Employee, department and user pages open only after sign-in

## Structure

| Project | Contents |
|---|---|
| `Demo.PL` | MVC controllers, views, view models and AutoMapper profiles |
| `Demo.BLL` | Generic repository and unit of work |
| `Demo.DAL` | EF Core context, models and migrations |

## Run it locally

You need the .NET 9 SDK and SQL Server on Windows. The connection string in `Demo.PL/appsettings.json` points to a local SQL Server.

```bash
git clone https://github.com/Salmanhamdy/Employee-Department-Management-System.git
cd Employee-Department-Management-System

dotnet tool install --global dotnet-ef   # once
dotnet ef database update --project Demo.DAL --startup-project Demo.PL
dotnet run --project Demo.PL --launch-profile https
```

Then open `https://localhost:7183` and register an account.

## Next steps

- Add roles, so only admins can manage users
- Add sign-out and password reset
- Check the type and size of uploaded photos
