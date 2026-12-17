# 0002 — Zapis przy błędzie dostępu i notatka bez treści

**Kontekst:** W przeglądzie specyfikacji pojawiły się dwa otwarte pytania: co zrobić, gdy `notatki.md` jest zablokowany przez inny program podczas zapisu, oraz czy dozwolony jest zapis notatki z samym tytułem (bez treści).

**Decyzja:**
1. Jeśli zapis do `notatki.md` nie powiedzie się (np. plik jest zablokowany przez inny proces), program nie nadpisuje i nie ucina pliku, wyświetla czytelny komunikat błędu po polsku oraz zachowuje wpisany tytuł i treść w polach formularza, aby użytkownik nie stracił notatki.
2. Notatka z niepustym tytułem i pustą treścią jest zapisywana normalnie (sam nagłówek `## RRRR-MM-DD GG:MM — Tytuł` bez linii treści poniżej).

**Odrzucone:**
- Ciche ignorowanie błędu zapisu lub czyszczenie pól mimo błędu — grozi utratą wpisu użytkownika.
- Wymaganie niepustej treści — utrudnia zapisanie krótkiego przypomnienia mieszczącego się w samym tytule.

**Skutki:**
- Zapis musi być odporny na błąd I/O (nie niszczy istniejącej zawartości `notatki.md` i nie czyści formularza przed potwierdzeniem zapisu).
- Parser odczytujący `notatki.md` musi poprawnie wczytać wpis, który ma pustą treść pod nagłówkiem.
