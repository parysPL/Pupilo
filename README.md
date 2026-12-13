# Pupilo

Przeglądarkowa gra typu Pou: wirtualny pupil, którego statystyki (głód, energia, humor, higiena) spadają w czasie rzeczywistym, także gdy gracza nie ma w grze.

**Stos:** Angular (SPA) + ASP.NET Core Web API + EF Core + PostgreSQL, SignalR do przesyłania zmian na żywo.

## Struktura
- Backend/ - API (ASP.NET Core, .NET 10) i testy
- Frontend/ - aplikacja Angular
- docs/ - [backlog](docs/backlog.md), [SCRUM](docs/scrum.md), [makiety](docs/mockups.md)

## Uruchomienie
Wymagane: .NET SDK 10, Node 22+, Docker.
```powershell
docker compose up -d
dotnet ef database update --project backend/Pupilo.Api
dotnet run --project backend/Pupilo.Api      # http://localhost:5055/swagger
cd frontend; npm ci; npx ng serve            # http://localhost:4200
```
Testy: `dotnet test backend/Pupilo.slnx` oraz `cd frontend; npx ng test`.

Zasady pracy z Git: [CONTRIBUTING.md](CONTRIBUTING.md).
