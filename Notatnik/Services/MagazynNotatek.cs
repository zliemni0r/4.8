using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Notatnik.Models;

namespace Notatnik.Services;

/// <summary>
/// Odpowiada za odczyt i zapis notatek w pliku Markdown w kodowaniu UTF-8 bez BOM.
/// </summary>
public sealed class MagazynNotatek
{
    public const string DomyslnaNazwaPliku = "notatki.md";
    private const string PrefiksNaglowka = "## ";
    private static readonly Encoding Utf8BezBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    private readonly string _sciezkaPliku;

    public MagazynNotatek(string sciezkaPliku = DomyslnaNazwaPliku)
    {
        _sciezkaPliku = sciezkaPliku;
    }

    public IReadOnlyList<Notatka> Wczytaj()
    {
        if (!File.Exists(_sciezkaPliku))
        {
            return Array.Empty<Notatka>();
        }

        string[] linie = File.ReadAllLines(_sciezkaPliku, Utf8BezBom);
        var notatki = new List<Notatka>();
        string? aktualnyNaglowek = null;
        var linieTresci = new List<string>();

        foreach (string linia in linie)
        {
            if (linia.StartsWith(PrefiksNaglowka, StringComparison.Ordinal))
            {
                if (aktualnyNaglowek is not null)
                {
                    notatki.Add(ZbudujNotatke(aktualnyNaglowek, linieTresci));
                }

                aktualnyNaglowek = linia.Substring(PrefiksNaglowka.Length).Trim();
                linieTresci.Clear();
                continue;
            }

            if (aktualnyNaglowek is not null)
            {
                linieTresci.Add(linia);
            }
        }

        if (aktualnyNaglowek is not null)
        {
            notatki.Add(ZbudujNotatke(aktualnyNaglowek, linieTresci));
        }

        return notatki;
    }

    public Notatka Zapisz(string tytul, string? tresc = null, DateTime? czas = null)
    {
        string oczyszczonyTytul = (tytul ?? string.Empty)
            .Replace("\r", " ", StringComparison.Ordinal)
            .Replace("\n", " ", StringComparison.Ordinal)
            .Trim();

        if (string.IsNullOrWhiteSpace(oczyszczonyTytul))
        {
            throw new ArgumentException("Tytuł notatki nie może być pusty.", nameof(tytul));
        }

        DateTime znacznikCzasu = czas ?? DateTime.Now;
        string naglowek = $"{znacznikCzasu:yyyy-MM-dd HH:mm} — {oczyszczonyTytul}";
        string znormalizowanaTresc = NormalizujTresc(tresc);

        string nowyWpis = string.IsNullOrEmpty(znormalizowanaTresc)
            ? $"{PrefiksNaglowka}{naglowek}"
            : $"{PrefiksNaglowka}{naglowek}{Environment.NewLine}{znormalizowanaTresc}";

        string pelnaSciezka = Path.GetFullPath(_sciezkaPliku);
        string? katalog = Path.GetDirectoryName(pelnaSciezka);
        if (!string.IsNullOrEmpty(katalog))
        {
            Directory.CreateDirectory(katalog);
        }

        string istniejacaTresc = File.Exists(pelnaSciezka)
            ? File.ReadAllText(pelnaSciezka, Utf8BezBom).TrimStart('\r', '\n')
            : string.Empty;

        string docelowaTresc = string.IsNullOrEmpty(istniejacaTresc)
            ? nowyWpis + Environment.NewLine
            : $"{nowyWpis}{Environment.NewLine}{Environment.NewLine}{istniejacaTresc}";

        string plikTymczasowy = Path.Combine(
            katalog ?? ".",
            $".{Path.GetFileName(pelnaSciezka)}.{Guid.NewGuid():N}.tmp");

        try
        {
            File.WriteAllText(plikTymczasowy, docelowaTresc, Utf8BezBom);
            File.Move(plikTymczasowy, pelnaSciezka, overwrite: true);
        }
        finally
        {
            if (File.Exists(plikTymczasowy))
            {
                try
                {
                    File.Delete(plikTymczasowy);
                }
                catch
                {
                    // Ignorujemy błąd sprzątania pliku tymczasowego, aby nie zamaskować właściwego wyjątku.
                }
            }
        }

        return new Notatka(naglowek, znormalizowanaTresc);
    }

    private static string NormalizujTresc(string? tresc)
    {
        if (string.IsNullOrEmpty(tresc))
        {
            return string.Empty;
        }

        return tresc
            .Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace("\r", "\n", StringComparison.Ordinal)
            .Replace("\n", Environment.NewLine, StringComparison.Ordinal)
            .TrimEnd('\r', '\n');
    }

    private static Notatka ZbudujNotatke(string naglowek, List<string> linieTresci)
    {
        int ostatniaNiepusta = linieTresci.Count - 1;
        while (ostatniaNiepusta >= 0 && string.IsNullOrEmpty(linieTresci[ostatniaNiepusta]))
        {
            ostatniaNiepusta--;
        }

        if (ostatniaNiepusta < 0)
        {
            return new Notatka(naglowek, string.Empty);
        }

        string tresc = string.Join(Environment.NewLine, linieTresci.GetRange(0, ostatniaNiepusta + 1));
        return new Notatka(naglowek, tresc);
    }
}
