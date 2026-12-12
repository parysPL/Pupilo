# SCRUM w projekcie Pupilo

## Role
- **Product Owner** i **Scrum Master** rotują co sprint. Pozostali są zespołem deweloperskim.
- Rotacja: Sprint 1 PO: KropaPL, SM: parysPL; Sprint 2 odwrotnie; Sprint 3 jak Sprint 1. (Zespół może to zmienić na planningu.)

## Wydarzenia
| Wydarzenie | Częstotliwość | Wynik |
|---|---|---|
| Sprint | 2 tygodnie | Działający inkrement gry |
| Sprint Planning | początek sprintu | Sprint Backlog (milestone na GitHubie) |
| Daily | codziennie, 15 min | Krótka notatka w `docs/sprints/` (opcjonalnie) |
| Review | koniec sprintu | Demo i notatka w `docs/sprints/` |
| Retrospektywa | po review | Min. 1 usprawnienie na kolejny sprint |

## Artefakty
- **Product Backlog:** wszystkie issues repozytorium (zestawienie: [backlog.md](backlog.md)).
- **Sprint Backlog:** issues przypisane do milestone danego sprintu.
- **Inkrement:** wersja gry działająca po scaleniu wszystkich PR sprintu.

## Tablica
GitHub Projects, kolumny: `Backlog` → `Sprint` → `In progress` → `Review` → `Done`.
Wagi to Story Points w etykietach `SP-n`; ścieżki pracy to etykiety `ścieżka: rdzeń` i `ścieżka: UI`.

## Definition of Done
- Kryteria akceptacji z issue spełnione.
- Kod w PR scalonym do `main` po review drugiej osoby i zielonym CI.
- Testy dla nowej logiki (spadek statystyk, akcje, auth, zakupy).
- Brak znanych błędów krytycznych; README/docs zaktualizowane, jeśli zmienia się uruchomienie.

## Szablony notatek (`docs/sprints/sprint-N.md`)
```
# Sprint N
Cel sprintu:
## Review  (zrealizowane / niezrealizowane / uwagi PO)
## Retrospektywa  (co działa / co poprawić / akcje)
```
