# Sprint 1: Pupil i statystyki (30.11 - 13.12.2026)

**Cel sprintu:** pupil z czterema statystykami spadającymi w czasie rzeczywistym (liczonymi po stronie serwera) i widok odświeżany na żywo przez SignalR.

## Kontrakt API dla frontendu
- `POST /api/pets` `{ "name": "Burek", "variant": "a" }` -> `201` + `PetDto`; pusta lub zbyt długa (>50) nazwa albo wygląd inny niż `a`/`b` -> `400`; brak `variant` oznacza `a`.
- `GET /api/pets/{id}` -> `200` + `PetDto` (stan doliczony do chwili zapytania) lub `404`.
- `PetDto { id, name, variant, hunger, energy, mood, hygiene }`, wartości 0-100 (100 = potrzeba w pełni zaspokojona), zaokrąglone do 0,1.
- SignalR: hub `/hubs/pet`. Po połączeniu klient wywołuje `Subscribe(petId)` i dostaje zdarzenie `PetUpdated` z `PetDto` po każdym ticku serwera.

## Zasady naliczania
- `nowa = max(0, stara - tempo_na_godzinę * godziny_od_LastUpdatedAt)`; tempa w `appsettings.json`, sekcja `Decay` (głód 6, humor 4, energia 3, higiena 3 pkt/h; tick co 10 s).

## Review
_Do uzupełnienia na koniec sprintu._

## Retrospektywa
_Do uzupełnienia na koniec sprintu._
