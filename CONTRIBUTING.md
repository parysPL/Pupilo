# Zasady pracy z Git

## Gałęzie
- `main` jest chroniona: zmiany tylko przez Pull Request, po code review drugiej osoby i zielonym CI.
- Każde zadanie z backlogu ma własną gałąź `feature/<nr-issue>-krotki-opis` (poprawki: `fix/...`, dokumentacja: `docs/...`).

## Commity (Conventional Commits)
`<typ>(zakres): opis w trybie rozkazującym`, np. `feat(api): add pet endpoint`.
Typy: `feat`, `fix`, `docs`, `refactor`, `test`, `chore`, `ci`.

## Pull Request
1. Opisz zmianę i dodaj `Closes #<nr>`, aby issue było powiązane z PR.
2. Poczekaj na zielone CI (backend: testy; frontend: lint, build, testy).
3. Autor nie scala własnego PR bez zatwierdzenia drugiej osoby.

## Uruchomienie lokalne
- Baza: `docker compose up -d`
- Backend: `dotnet run --project backend/Pupilo.Api` (Swagger: http://localhost:5055/swagger)
- Frontend: `cd frontend && npm ci && npx ng serve` (http://localhost:4200)
