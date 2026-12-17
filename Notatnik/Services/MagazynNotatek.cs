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
