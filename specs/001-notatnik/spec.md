# 001 — Notatnik: zapis i przegląd notatek

## Cel
Jedna osoba zapisuje krótkie notatki i szybko wraca do wcześniejszych wpisów. Program ma być szybszy w użyciu niż ręczne otwieranie i dopisywanie na początku pliku w edytorze tekstu oraz nie może niszczyć jego czytelności.

## Dla kogo
Dla użytkownika, który zapisuje kilka krótkich notatek dziennie po polsku na jednym komputerze.

## Co robi
1. Pokazuje pole na jednowierszowy tytuł, pole na wielowierszową treść oraz akcję zapisu notatki.
2. Wyświetla listę zapisanych notatek (znacznik czasu i tytuł), od najnowszej na górze.
3. Po zapisie przycina początkowe i końcowe białe znaki tytułu i dopisuje notatkę na początek pliku `notatki.md` w bieżącym folderze roboczym programu (UTF-8 bez BOM, z jedną pustą linią odstępu między wpisami, format z decyzji 0001), najnowszą na górze. Notatka z niepustym tytułem i pustą treścią również jest zapisywana (sam nagłówek bez linii treści; decyzja 0002). Po udanym zapisie czyści pola formularza, usuwa ewentualny komunikat błędu i zaznacza nową notatkę na górze listy.
4. Po ponownym uruchomieniu wczytuje wszystkie wpisy z `notatki.md` (każda linia zaczynająca się od `## ` rozpoczyna wpis; przy ręcznie dopisanym nagłówku bez standardowej daty lub z łącznikiem `-` zachowuje jego treść na liście, a tekst przed pierwszym `## ` pomija). Jeśli istniejącego pliku nie można odczytać, program uruchamia się z pustą listą i pokazuje komunikat błędu po polsku bez nadpisywania pliku.
5. Po wybraniu notatki z listy pokazuje jej pełną treść w polu podglądu.
6. Jeśli zapis pliku `notatki.md` nie powiedzie się (np. plik jest zablokowany), program nie zmienia pliku, nie czyści pól formularza i pokazuje komunikat błędu po polsku (decyzja 0002).

## Czego nie robi
- Nie wyszukuje i nie filtruje notatek.
- Nie edytuje ani nie usuwa zapisanych notatek — do tego służy zwykły edytor tekstu.
- Nie posiada ustawień, motywów, kont użytkowników ani synchronizacji sieciowej.

## Kryteria akceptacji
K1. Kiedy zapiszę notatkę z tytułem „Zakupy” i treścią „mleko”, to na początku pliku `notatki.md` pojawia się wpis `## RRRR-MM-DD GG:MM — Zakupy` z linią `mleko` pod nim, a pola tytułu i treści zostają wyczyszczone i są gotowe na kolejny wpis. Sprawdzenie: otworzyć `notatki.md` w edytorze tekstu i sprawdzić pierwszy wpis oraz puste pola formularza.
K2. Kiedy zapiszę kolejno pięć notatek, to w pliku `notatki.md` znajduje się pięć wpisów, a pierwszym nagłówkiem od góry jest piąta notatka. Sprawdzenie: policzyć nagłówki `## ` w pliku i porównać pierwszy z ostatnio zapisanym.
K3. Kiedy zapiszę notatkę z tytułem „Żółć” i treścią „zażółć gęślą jaźń”, to zarówno w `notatki.md`, jak i na liście w programie widać dokładne polskie znaki bez zniekształceń. Sprawdzenie: otworzyć plik w UTF-8 oraz sprawdzić listę w programie.
K4. Kiedy zamknę i uruchomię program ponownie, to lista w programie pokazuje dokładnie tyle samo notatek, ile wpisów znajduje się w pliku `notatki.md`. Sprawdzenie: porównać liczbę wpisów w pliku i pozycji na liście.
K5. Kiedy pole tytułu jest puste lub zawiera same białe znaki, to akcja zapisu jest nieaktywna i nie zmienia pliku `notatki.md`. Sprawdzenie: spróbować zapisać bez tytułu oraz sprawdzić zawartość i czas modyfikacji pliku.
K6. Kiedy plik `notatki.md` nie istnieje w chwili uruchomienia, to program uruchamia się bez błędu z pustą listą, a pierwszy zapis tworzy ten plik. Sprawdzenie: usunąć `notatki.md`, uruchomić program, a następnie zapisać jedną notatkę.
K7. Zbudowanie projektu poleceniem `dotnet build` kończy się bez błędów. Sprawdzenie: uruchomić `dotnet build` i odczytać kod wyjścia oraz liczbę błędów.

## Do ustalenia
Brak otwartych pytań (zamknięte decyzją 0002).
