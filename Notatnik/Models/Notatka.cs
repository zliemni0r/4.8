namespace Notatnik.Models;

/// <summary>
/// Reprezentuje pojedynczą notatkę wczytaną z pliku lub utworzoną w programie.
/// </summary>
public sealed class Notatka
{
    public Notatka(string naglowek, string tresc)
    {
        Naglowek = naglowek;
        Tresc = tresc;
    }

    public string Naglowek { get; }

    public string Tresc { get; }

    public override string ToString() => Naglowek;
}
