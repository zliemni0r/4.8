# Dziennik — 001-notatnik

## 2026-12-17 — T01: szablon
Wygenerowano projekt `Notatnik` szablonem `avalonia.app`, zmieniono `TargetFramework` z `net11.0` na `net10.0` (zainstalowane SDK to 9.0 i 10.0) oraz dodano `.gitignore` dla `bin/`, `obj/` i `notatki.md`.
Sprawdzenie: `dotnet build Notatnik` → `Kompilacja powiodła się. Ostrzeżenia: 0, Liczba błędów: 0`; `dotnet run --project Notatnik --no-build` uruchomiło proces okna bez błędu (`WindowProcessAlive=True`).
