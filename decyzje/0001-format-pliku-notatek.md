# 0001 — Format pliku z notatkami

**Kontekst:** Zgodnie z pkt 2 konstytucji notatki muszą znajdować się w zwykłym pliku tekstowym czytelnym w dowolnym edytorze bez udziału aplikacji. Plik ma być czytelny dla człowieka i jednoznaczny do odczytu przez program.

**Decyzja:** Wszystkie notatki trzymamy w jednym pliku `notatki.md` w kodowaniu UTF-8. Każda notatka zaczyna się od nagłówka drugiego poziomu w formacie `## RRRR-MM-DD GG:MM — Tytuł`, a pod nim znajduje się wielowierszowa treść notatki. Najnowsza notatka jest dopisywana na samej górze pliku.

**Odrzucone:**
- Format JSON — wygodny dla programu, ale nieczytelny przy ręcznej edycji w zwykłym edytorze tekstu.
- Osobny plik tekstowy dla każdej notatki — utrudnia szybki przegląd wszystkich notatek w jednym miejscu i zaśmieca katalog po kilkudziesięciu wpisach.

**Skutki:**
- Plik można otworzyć i poprawić w dowolnym edytorze tekstu lub podglądzie Markdown.
- Umieszczenie najnowszej notatki na górze wymusza wczytanie i przepisanie całego pliku przy każdym zapisie, co stwarza ryzyko utraty danych przy błędzie zapisu lub gdy plik jest w tym czasie otwarty i zablokowany w innym programie.
- Program musi radzić sobie z drobnymi zmianami wprowadzonymi ręcznie przez użytkownika w pliku `notatki.md`.
