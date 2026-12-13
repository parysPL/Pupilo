# SCRUM w projekcie Pupilo

## Role
| Rola | Osoba | Odpowiada za |
|---|---|---|
| Product Owner | d3f1n173lycp7n3m0 | Product Backlog, priorytety, kryteria akceptacji, odbiór inkrementu |
| Scrum Master | czainska | wydarzenia SCRUM, notatki z review i retrospektywy, tablica, usuwanie przeszkód |
| Developer | parysPL | ścieżka: rdzeń |
| Developer | KropaPL | ścieżka: UI |

Rotacja ról PO i SM: do ustalenia przez zespół na planningu.
Code review robią developerzy sobie nawzajem.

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
- Kod w PR scalonym do `main` po code review drugiego developera. Testy uruchomione lokalnie (workflow CI jest obecnie wyłączony).
- Testy dla nowej logiki (spadek statystyk, akcje, auth, zakupy).
- Brak znanych błędów krytycznych; README/docs zaktualizowane, jeśli zmienia się uruchomienie.

## Szablony notatek (`docs/sprints/sprint-N.md`)
```
# Sprint N
Cel sprintu:
## Review  (zrealizowane / niezrealizowane / uwagi PO)
## Retrospektywa  (co działa / co poprawić / akcje)
```
