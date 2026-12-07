using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;

namespace desktopowa
{
    public class Album
    {
        public string Wykonawca { get; set; }
        public string Tytul { get; set; }
        public int LiczbaUtworow { get; set; }
        public int RokWydania { get; set; }
        public long LiczbaPobran { get; set; }

        public Album(string wykonawca, string tytul, int liczbaUtworow, int rokWydania, long liczbaPobran)
        {
            Wykonawca = wykonawca;
            Tytul = tytul;
            LiczbaUtworow = liczbaUtworow;
            RokWydania = rokWydania;
            LiczbaPobran = liczbaPobran;
        }
    }

    public partial class MainWindow : Window
    {
        private readonly List<Album> _albumy = new List<Album>();
        private int _aktualnyIndeks = 0;

        public MainWindow()
        {
            InitializeComponent();
            Title = "MojeDźwięki, Wykonał: 00000000000"; // wpisz swój PESEL
            WczytajObrazy();
            WczytajDane();
            OdswiezWidok();
        }

        private string? ZnajdzPlik(string nazwaPliku)
        {
            string[] sciezki =
            {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, nazwaPliku),
                Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\", nazwaPliku)),
                Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\", nazwaPliku))
            };

            return sciezki.FirstOrDefault(File.Exists);
        }

        private BitmapImage? UtworzBitmape(string nazwaPliku)
        {
            string? sciezka = ZnajdzPlik(nazwaPliku);
            if (sciezka is null) return null;

            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(sciezka, UriKind.Absolute);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            bitmap.Freeze();
            return bitmap;
        }

        private void WczytajObrazy()
        {
            ImgLewo.Source = UtworzBitmape("obraz2.png");
            ImgPlyta.Source = UtworzBitmape("obraz.png");
            ImgPrawo.Source = UtworzBitmape("obraz3.png");
        }

        private void WczytajDane()
        {
            string? sciezka = ZnajdzPlik("Data.txt") ?? ZnajdzPlik("Dane.txt");
            if (sciezka is null)
            {
                MessageBox.Show("Nie znaleziono pliku Data.txt ani Dane.txt.", "Błąd");
                return;
            }

            string[] linie = File.ReadAllLines(sciezka)
                                 .Select(l => l.Trim())
                                 .Where(l => !string.IsNullOrEmpty(l))
                                 .ToArray();

            for (int i = 0; i + 4 < linie.Length; i += 5)
            {
                string wykonawca = linie[i];
                string tytul = linie[i + 1];
                int liczbaUtworow = int.Parse(linie[i + 2]);
                int rokWydania = int.Parse(linie[i + 3]);
                long liczbaPobran = long.Parse(linie[i + 4]);

                _albumy.Add(new Album(wykonawca, tytul, liczbaUtworow, rokWydania, liczbaPobran));
            }
        }

        private void OdswiezWidok()
        {
            if (_albumy.Count == 0) return;

            Album aktualny = _albumy[_aktualnyIndeks];
            TxtWykonawca.Text = aktualny.Wykonawca;
            TxtTytul.Text = aktualny.Tytul;
            TxtUtwory.Text = $"{aktualny.LiczbaUtworow} utworów";
            TxtRok.Text = aktualny.RokWydania.ToString();
            TxtPobrania.Text = aktualny.LiczbaPobran.ToString();
        }

        private void BtnLewo_Click(object sender, RoutedEventArgs e)
        {
            if (_albumy.Count == 0) return;
            _aktualnyIndeks = (_aktualnyIndeks - 1 + _albumy.Count) % _albumy.Count;
            OdswiezWidok();
        }

        private void BtnPrawo_Click(object sender, RoutedEventArgs e)
        {
            if (_albumy.Count == 0) return;
            _aktualnyIndeks = (_aktualnyIndeks + 1) % _albumy.Count;
            OdswiezWidok();
        }

        private void BtnPobierz_Click(object sender, RoutedEventArgs e)
        {
            if (_albumy.Count == 0) return;
            _albumy[_aktualnyIndeks].LiczbaPobran++;
            OdswiezWidok();
        }
    }
}
