# Product Backlog

Źródło prawdy: issues na GitHubie. Waga to Story Points (Fibonacci). Stan z 2026-12-12.

## M0 Analiza, makiety, szkielet (termin 2026-11-29, 21 SP)

Analiza wymagań, makiety UI, szkielet projektu, konfiguracja Git i SCRUM (T1-T3).

| Issue | Zadanie | SP | Osoba |
|---|---|---|---|
| #1 | Analiza wymagań i spisanie Product Backlogu | 3 | parysPL |
| #2 | Makiety UI: ekran gry, logowanie, sklep, ranking | 5 | parysPL |
| #3 | Szkielet backendu: ASP.NET Core Web API + EF Core + baza | 5 | parysPL |
| #4 | Szkielet frontendu: aplikacja Angular (SPA) | 3 | parysPL |
| #5 | Git: ochrona main, szablon PR, Conventional Commits, CI build | 3 | parysPL |
| #6 | SCRUM: tablica GitHub Projects, Definition of Done, rotacja ról | 2 | parysPL |

## Sprint 1: Pupil i statystyki (termin 2026-12-13, 41 SP)

Inkrement: pupil z 4 statystykami spadającymi w czasie rzeczywistym, widok na żywo przez SignalR (T4-T5).

| Issue | Zadanie | SP | Osoba |
|---|---|---|---|
| #7 | Encja Pet z czterema statystykami i znacznikiem LastUpdatedAt | 3 | parysPL |
| #8 | API: utworzenie i pobranie pupila | 3 | parysPL |
| #9 | Serwis naliczania spadku statystyk wg czasu rzeczywistego | 5 | parysPL |
| #10 | BackgroundService okresowo aktualizujący pupile | 3 | parysPL |
| #11 | SignalR: hub wysyłający zmiany statystyk do klienta | 5 | parysPL |
| #12 | Angular: widok pupila i paski statystyk | 5 | KropaPL |
| #13 | Angular: klient SignalR i odświeżanie widoku na żywo | 5 | KropaPL |
| #14 | Test: statystyki spadają także po zamknięciu przeglądarki | 3 | parysPL |
| #15 | Sprint 1: review i retrospektywa | 1 | parysPL |
| #43 | Angular: ekran tworzenia pupila (imię, wybór wyglądu) | 3 | KropaPL |
| #44 | Grafiki pupila i animacje bazowe (sprite'y/SVG) | 3 | KropaPL |
| #45 | Globalna obsługa błędów i logowanie po stronie serwera | 2 | KropaPL |

## Sprint 2: Opieka i logowanie (termin 2026-12-27, 37 SP)

Inkrement: logowanie, zapis stanu, karmienie, sen, mycie, zabawa (T6-T7).

| Issue | Zadanie | SP | Osoba |
|---|---|---|---|
| #16 | Rejestracja i logowanie (ASP.NET Core Identity + JWT) | 8 | KropaPL |
| #17 | Angular: ekrany logowania/rejestracji, guard i interceptor | 5 | KropaPL |
| #18 | Powiązanie pupila z użytkownikiem i trwały zapis stanu | 3 | KropaPL |
| #19 | Karmienie pupila (API + przycisk w UI) | 3 | parysPL |
| #20 | Sen: usypianie, wybudzanie, wzrost energii | 5 | parysPL |
| #21 | Mycie pupila | 3 | parysPL |
| #22 | Zabawa z pupilem | 3 | parysPL |
| #23 | Konfigurowalny balans: tempa spadku i efekty akcji | 3 | parysPL |
| #24 | Stany wizualne pupila zależne od statystyk | 3 | KropaPL |
| #25 | Sprint 2: review i retrospektywa | 1 | KropaPL |

## Sprint 3: Mini-gry i sklep (termin 2027-01-10, 39 SP)

Inkrement: monety, mini-gra, sklep, osiągnięcia, ranking, powiadomienia (T8-T9).

| Issue | Zadanie | SP | Osoba |
|---|---|---|---|
| #26 | Monety i portfel gracza | 3 | parysPL |
| #27 | Mini-gra nagradzająca monetami | 5 | KropaPL |
| #28 | Sklep z jedzeniem i dodatkami (katalog + zakup) | 8 | parysPL |
| #29 | Ekwipunek: użycie kupionego jedzenia, założenie dodatków | 5 | parysPL |
| #30 | Osiągnięcia | 5 | KropaPL |
| #31 | Ranking graczy | 5 | KropaPL |
| #32 | Powiadomienia o stanie pupila | 5 | KropaPL |
| #33 | Sprint 3: review i retrospektywa | 1 | parysPL |
| #46 | Dane początkowe sklepu (seed): jedzenie i dodatki | 2 | parysPL |

## Testy i poprawki (termin 2027-01-17, 26 SP)

Testy, poprawki, dopracowanie i instrukcja uruchomienia (T10).

| Issue | Zadanie | SP | Osoba |
|---|---|---|---|
| #34 | Testy integracyjne API i logiki statystyk | 5 | parysPL |
| #35 | Testy E2E głównej ścieżki gracza | 5 | KropaPL |
| #36 | Poprawki błędów wykrytych w testach | 5 | KropaPL |
| #37 | Dopracowanie UX: responsywność, komunikaty błędów, dostępność | 3 | KropaPL |
| #38 | README: instrukcja uruchomienia i opis architektury | 3 | parysPL |
| #47 | Wdrożenie wersji demo (hosting API, frontendu i bazy) | 5 | parysPL |

## Raport i prezentacja końcowa (termin 2027-01-24, 14 SP)

Dokumentacja Git i SCRUM, raport, prezentacja (T11).

| Issue | Zadanie | SP | Osoba |
|---|---|---|---|
| #39 | Dokumentacja użycia Git | 3 | parysPL |
| #40 | Dokumentacja SCRUM | 3 | KropaPL |
| #41 | Raport końcowy | 5 | KropaPL, parysPL |
| #42 | Prezentacja końcowa i demo | 3 | KropaPL, parysPL |

