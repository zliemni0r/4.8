# Dziennik — 001-notatnik

## 2026-12-17 — T01: szablon
Wygenerowano projekt `Notatnik` szablonem `avalonia.app`, zmieniono `TargetFramework` z `net11.0` na `net10.0` (zainstalowane SDK to 9.0 i 10.0) oraz dodano `.gitignore` dla `bin/`, `obj/` i `notatki.md`.
Sprawdzenie: `dotnet build Notatnik` → `Kompilacja powiodła się. Ostrzeżenia: 0, Liczba błędów: 0`; `dotnet run --project Notatnik --no-build` uruchomiło proces okna bez błędu (`WindowProcessAlive=True`).

## 2026-12-17 — T02: model i odczyt notatek
Dodano `Notatnik/Models/Notatka.cs` oraz `MagazynNotatek.Wczytaj()` w `Notatnik/Services/MagazynNotatek.cs`.
Sprawdzenie: `dotnet build Notatnik --no-restore` → `Kompilacja powiodła się. Ostrzeżenia: 0, Liczba błędów: 0`; wczytanie brakującego pliku zwróciło `MissingCount=0`, a testowego pliku z trzema wpisami (w tym polskie znaki `Żółć`, pusta treść oraz ręczny nagłówek z `-`) zwróciło `LoadedCount=3` z zachowaniem pustej linii wewnątrz treści trzeciego wpisu.

## 2026-12-17 — T03: zapis na początek pliku
Zaimplementowano `MagazynNotatek.Zapisz()` z dopisywaniem najnowszej notatki na górę pliku w UTF-8 bez BOM (`File.Move` z pliku tymczasowego, aby nie uszkodzić `notatki.md` przy blokadzie pliku).
Sprawdzenie: `dotnet build Notatnik --no-restore` → `0` błędów; test zapisu 5 notatek: `K6_InitialMissingExists=False`, `K6_CreatedAfterSave=True`, `Utf8HasBom=False`, `K2_HeadingCount=5`, `K2_FirstHeading=## 2026-12-17 09:14 — Piąta`, `K3_LoadedPl=2026-12-17 09:11 — Żółć | zażółć gęślą jaźń`, `LockThrown=True, ContentUnchanged=True`.

## 2026-12-17 — T04: układ okna
Zbudowano układ w `Notatnik/MainWindow.axaml` po polsku: jednowierszowe pole `TytulPole`, wielowierszowe `TrescPole`, `ZapiszPrzycisk` (domyślnie nieaktywny), `KomunikatBledu`, `ListaNotatek` oraz `PodgladTresci` tylko do odczytu.
Sprawdzenie: `dotnet build Notatnik --no-restore` → `Ostrzeżenia: 0, Liczba błędów: 0`; `dotnet run --project Notatnik --no-build` → `WindowProcessAlive=True`.

## 2026-12-17 — T05: logika zapisu, listy i walidacji
Podłączono w `Notatnik/MainWindow.axaml.cs` wczytywanie notatek przy starcie, reaktywną blokadę `ZapiszPrzycisk` przez obserwację `TextBox.TextProperty` (poprawione względem `TextChanged`, które nie reagowało synchronicznie przy zmianie właściwości `Text`), zapis z czyszczeniem pól oraz obsługę błędów I/O po polsku.
Sprawdzenie: `dotnet build Notatnik --no-restore` → `Ostrzeżenia: 0, Liczba błędów: 0`; test okna `MainWindow`: `K6_StartEmptyList=0, FileExists=False`, `K5_EmptyTitleEnabled=False`, `K5_WhitespaceTitleEnabled=False`, `NonEmptyTitleEnabled=True`, `K1_AfterSaveFieldsCleared=True`, `K2_Headings=5`, `K4_RestartListCount=5, MatchesFile=True`, `K3_ZolcInList=True`.

## 2026-12-17 — T06: podgląd treści wybranej notatki
Podłączono `ListaNotatek.SelectionChanged` w `Notatnik/MainWindow.axaml.cs` do aktualizacji pola `PodgladTresci`.
Sprawdzenie: `dotnet build Notatnik --no-restore` → `Ostrzeżenia: 0, Liczba błędów: 0`; po zapisie dwóch notatek wybranie indeksu `1` pokazało `'Treść pierwszej'`, a wybranie indeksu `0` `'Treść drugiej'`.
