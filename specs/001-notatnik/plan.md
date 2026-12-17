# Plan — 001 Notatnik

Wejście: konstytucja.md, specs/001-notatnik/spec.md. Nic więcej.

## Sprawdzenie z konstytucją
- **Punkt 1 (jedna osoba, zapisywanie i przeglądanie krótkich notatek na jednym komputerze):** Zgodne z punktami „Co robi” 1–5 oraz „Czego nie robi” — aplikacja obsługuje lokalny formularz zapisu, listę wpisów i podgląd dla pojedynczego stanowiska bez kont i ról użytkowników.
- **Punkt 2 (zwykły plik tekstowy w UTF-8, otwierany i poprawiany w dowolnym edytorze bez tego programu):** Zgodne z punktami „Co robi” 3–4, „Czego nie robi” oraz K1–K4 i K6 — dane są przechowywane wyłącznie w zwykłym pliku `notatki.md` w kodowaniu UTF-8 bez BOM, z nagłówkami `## RRRR-MM-DD GG:MM — Tytuł` i pustą linią odstępu między wpisami; parser przy odczycie obsługuje ręcznie dopisane nagłówki `## ` (w tym bez standardowej daty lub z łącznikiem `-`), pomija tekst przed pierwszym `## ` i nie nadpisuje pliku przy błędzie odczytu.
- **Punkt 3 (działanie wyłącznie lokalnie, zero wysyłania danych poza komputer):** Zgodne z punktami „Co robi” 3–4 i „Czego nie robi” — aplikacja odczytuje i zapisuje wyłącznie lokalny plik `notatki.md` w bieżącym folderze roboczym, bez komunikacji sieciowej, synchronizacji i telemetrii.
- **Punkt 4 (interfejs i komunikaty po polsku, z poprawnymi polskimi znakami):** Zgodne z „Co robi” 1, 4, 6 oraz K3 — etykiety formularza, przycisk zapisu, komunikaty błędów odczytu/zapisu oraz obsługa UTF-8 w `notatki.md` i na liście zachowują język polski i polskie znaki diakrytyczne.
- **Punkt 5 (brak dodatkowych zewnętrznych bibliotek poza szablonem narzędzia):** Zgodne przy wygenerowaniu projektu poleceniem `dotnet new avalonia.app -o Notatnik` z `TargetFramework` `net10.0` — projekt korzysta wyłącznie z paczek z domyślnego szablonu Avalonia oraz biblioteki standardowej .NET.
- **Punkt 6 (brak sprzeczności z konstytucją i brak jej zmian):** Wszystkie wymagania z `specs/001-notatnik/spec.md` („Co robi” 1–6, „Czego nie robi”, K1–K7) spełniają punkty 1–5 konstytucji i nie wymagają jej zmiany.

## Pliki
- `.gitignore` — wykluczenia dla projektu .NET (`bin/`, `obj/`, pliki IDE) oraz roboczego pliku `notatki.md`.
- `Notatnik/Notatnik.csproj` — definicja projektu z `dotnet new avalonia.app -o Notatnik`, z ustawionym `<TargetFramework>net10.0</TargetFramework>` i wyłącznie domyślnymi paczkami szablonu.
- `Notatnik/Program.cs` — punkt wejścia aplikacji Avalonia z szablonu.
- `Notatnik/App.axaml` — definicja aplikacji i standardowego motywu z szablonu.
- `Notatnik/App.axaml.cs` — uruchomienie `MainWindow` z szablonu.
- `Notatnik/app.manifest` — manifest Windows z szablonu (jeśli generowany przez SDK).
- `Notatnik/MainWindow.axaml` — główny widok okna po polsku: jednowierszowe pole tytułu, wielowierszowe pole treści, przycisk zapisu, obszar komunikatu błędu, lista notatek i pole podglądu.
- `Notatnik/MainWindow.axaml.cs` — logika okna: inicjalne wczytanie listy, walidacja tytułu, obsługa zapisu i błędów I/O, czyszczenie formularza, zaznaczanie nowej pozycji i prezentacja podglądu.
- `Notatnik/Models/Notatka.cs` — model wpisu przechowujący etykietę listy (znacznik czasu i tytuł lub treść ręcznego nagłówka) oraz pełną treść notatki.
- `Notatnik/Services/MagazynNotatek.cs` — odczyt i zapis `notatki.md` w bieżącym katalogu roboczym w kodowaniu UTF-8 bez BOM.

## Kolejność
1. Utworzenie `.gitignore`, wygenerowanie projektu poleceniem `dotnet new avalonia.app -o Notatnik` oraz ustawienie `<TargetFramework>net10.0</TargetFramework>` w `Notatnik/Notatnik.csproj` bez dodatkowych bibliotek zewnętrznych. **(K7)**
2. Utworzenie `Notatnik/Models/Notatka.cs` reprezentującego wpis notatki (etykieta na listę oraz pełna treść). **(K1, K4)**
3. Implementacja `Notatnik/Services/MagazynNotatek.cs` dla pliku `notatki.md` w bieżącym folderze roboczym w kodowaniu UTF-8 bez BOM (odczyt z obsługą braku pliku i ręcznych nagłówków `## `, zapis na początek pliku z obsługą pustej treści i błędów I/O). **(K1, K2, K3, K4, K6)**
4. Zbudowanie interfejsu po polsku w `Notatnik/MainWindow.axaml` (oraz konfiguracja w `Notatnik/App.axaml` i `Notatnik/App.axaml.cs`): jednowierszowe pole tytułu, wielowierszowe pole treści, przycisk zapisu, obszar komunikatu błędu, lista notatek oraz pole podglądu tylko do odczytu. **(K1, K3, K5)**
5. Implementacja obsługi zdarzeń w `Notatnik/MainWindow.axaml.cs`: wczytanie wpisów przy starcie, blokada zapisu przy pustym/białoznakowym tytule, zapis z czyszczeniem formularza i zaznaczeniem nowej pozycji (albo komunikatem błędu przy błędzie I/O) oraz podgląd treści po wybraniu pozycji. **(K1, K2, K3, K4, K5, K6)**
6. Wykonanie `dotnet build` i sprawdzenie wszystkich kryteriów akceptacji K1–K7 z zapisem dowodów w `dziennik.md`. **(K1, K2, K3, K4, K5, K6, K7)**

## Poza planem
- Wyszukiwanie i filtrowanie notatek.
- Edycja i usuwanie zapisanych notatek w aplikacji.
- Ustawienia, motywy, konta użytkowników oraz synchronizacja sieciowa.
