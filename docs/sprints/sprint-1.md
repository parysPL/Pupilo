# Sprint 1: Pupil i statystyki (30.11 - 13.12.2026)

**Cel sprintu:** pupil z czterema statystykami spadającymi w czasie rzeczywistym (liczonymi po stronie serwera) i widok odświeżany na żywo przez SignalR.

## Zasady przyjęte w implementacji
- Statystyki 0-100, gdzie 100 = potrzeba w pełni zaspokojona (Głód 100 = najedzony).
- Wzór: `nowa = max(0, stara - tempo_na_godzinę * godziny_od_LastUpdatedAt)`. Tempa w `appsettings.json`, sekcja `Decay` (głód 6, humor 4, energia 3, higiena 3 pkt/h; tick co 10 s).
- Stan jest doliczany przy odczycie (`GET /api/pets/{id}`) i cyklicznie przez `StatsWorker`, który wysyła `PetUpdated` do grupy SignalR `pet-{id}` (hub `/hubs/pet`, metoda `Subscribe(petId)`).
- Kontrakt dla frontendu: `PetDto { id, name, hunger, energy, mood, hygiene }`.

## Review
_Do uzupełnienia na koniec sprintu: zrealizowane / niezrealizowane, uwagi PO._

## Retrospektywa
_Do uzupełnienia: co działa / co poprawić / akcje na Sprint 2._
