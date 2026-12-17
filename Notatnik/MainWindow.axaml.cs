using System;
using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Notatnik.Models;
using Notatnik.Services;

namespace Notatnik;

public partial class MainWindow : Window
{
    private readonly MagazynNotatek _magazyn = new();
    private readonly ObservableCollection<Notatka> _notatki = new();

    public MainWindow()
    {
        InitializeComponent();

        ListaNotatek.ItemsSource = _notatki;
        ListaNotatek.SelectionChanged += ListaNotatek_SelectionChanged;
        TytulPole.PropertyChanged += TytulPole_PropertyChanged;
        ZapiszPrzycisk.Click += ZapiszPrzycisk_Click;

        WczytajNotatki();
        AktualizujStanPrzyciskuZapisu();
    }

    private void WczytajNotatki()
    {
        try
        {
            var wczytane = _magazyn.Wczytaj();
            _notatki.Clear();
            foreach (Notatka notatka in wczytane)
            {
                _notatki.Add(notatka);
            }

            UkryjBlad();
        }
        catch (Exception ex)
        {
            _notatki.Clear();
            PokazBlad($"Nie udało się odczytać pliku notatki.md: {ex.Message}");
        }
    }

    private void ListaNotatek_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        PodgladTresci.Text = ListaNotatek.SelectedItem is Notatka wybrana
            ? wybrana.Tresc
            : string.Empty;
    }

    private void TytulPole_PropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == TextBox.TextProperty)
        {
            AktualizujStanPrzyciskuZapisu();
        }
    }

    private void AktualizujStanPrzyciskuZapisu()
    {
        ZapiszPrzycisk.IsEnabled = !string.IsNullOrWhiteSpace(TytulPole.Text);
    }

    private void ZapiszPrzycisk_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TytulPole.Text))
        {
            AktualizujStanPrzyciskuZapisu();
            return;
        }

        try
        {
            Notatka nowa = _magazyn.Zapisz(TytulPole.Text, TrescPole.Text);
            _notatki.Insert(0, nowa);
            ListaNotatek.SelectedIndex = 0;

            TytulPole.Text = string.Empty;
            TrescPole.Text = string.Empty;
            UkryjBlad();
            AktualizujStanPrzyciskuZapisu();
        }
        catch (Exception ex)
        {
            PokazBlad($"Nie udało się zapisać notatki do pliku notatki.md: {ex.Message}");
        }
    }

    private void PokazBlad(string komunikat)
    {
        KomunikatBledu.Text = komunikat;
        KomunikatBledu.IsVisible = true;
    }

    private void UkryjBlad()
    {
        KomunikatBledu.Text = string.Empty;
        KomunikatBledu.IsVisible = false;
    }
}
