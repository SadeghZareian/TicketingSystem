# Offline Ticketing System API (.NET 8, SQLite)

A minimal ASP.NET Core 8 Web API for an offline/internal ticketing system. No external dependencies other than the .NET SDK.

## Features
- Users with roles: **Employee** and **Admin**
- JWT authentication (`POST /auth/login`)
- Ticketing
  - `POST /tickets` (Employee) – create
  - `GET /tickets/my` (Employee) – list own
  - `GET /tickets` (Admin) – list all
  - `PUT /tickets/{id}` (Admin) – update status/assignment/priority/title/description
  - `GET /tickets/stats` (Admin) – counts by status
  - **Bonus**: `GET /tickets/{id}` (creator or assigned admin)
  - **Bonus**: `DELETE /tickets/{id}` (Admin)

## Quickstart

**Requirements**: .NET SDK 8.0+

```bash
cd TicketingApi
dotnet restore
dotnet run
```

The API starts at:
- http://localhost:5151 (HTTP)

Swagger UI is available at `http://localhost:5151/swagger/index.html` (Development).

> On first run, seed data is inserted:
> - Admin: `admin@gmail.com` / `Admin@123`
> - Employee: `Sadegh@gmail.com` / `Sadegh@123`
