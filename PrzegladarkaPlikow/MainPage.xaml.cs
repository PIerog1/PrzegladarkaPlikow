namespace PrzegladarkaPlikow
{
    public partial class MainPage : ContentPage
    {
        string sciezkaTekstu => Path.Combine(
        FileSystem.Current.AppDataDirectory, "moj_tekst.txt");

        public MainPage()
        {
            InitializeComponent();
        }

        async void OnZapiszTekstClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ZapisEntry.Text))
            {
                await DisplayAlertAsync("Błąd", "Wpisz tekst do zapisania.", "OK");
                return;
            }

            await File.WriteAllTextAsync(sciezkaTekstu, ZapisEntry.Text);

            ZapisEntry.Text = "";
            await DisplayAlertAsync("Sukces", "Tekst zapisany w pliku moj_tekst.txt", "OK");
        }


       
        async void OnOdczytajTekstClicked(object sender, EventArgs e)
        {

            if (File.Exists(sciezkaTekstu))
            {

                string tresc = await File.ReadAllTextAsync(sciezkaTekstu);

                OdczytanyTekstLabel.Text = tresc;
                OdczytanyTekstLabel.TextColor = Colors.Black;
            }
            else
            {
                OdczytanyTekstLabel.Text = "(plik nie istnieje — zapisz coś najpierw)";
                OdczytanyTekstLabel.TextColor = Colors.Red;
            }
        }
        void OnPokazKatalogiClicked(object sender, EventArgs e)
        {

            string appData = FileSystem.Current.AppDataDirectory;

            string cache = FileSystem.Current.CacheDirectory;

            KatalogiInfoLabel.Text =
                $"AppDataDirectory:\n{appData}\n\n" +
                $"CacheDirectory:\n{cache}";


            string[] pliki = Directory.GetFiles(appData);

            if (pliki.Length == 0)
            {
                ListaPlkowLabel.Text = "Brak plików w AppDataDirectory";
            }
            else
            {
                var lista = new List<string>();
                long lacznyRozmiar = 0;

                foreach (string sciezka in pliki)
                {

                    string nazwa = Path.GetFileName(sciezka);

                    long rozmiar = new FileInfo(sciezka).Length;
                    lacznyRozmiar += rozmiar;

                    string rozmiarTekst = rozmiar < 1024
                        ? $"{rozmiar} B"
                        : $"{rozmiar / 1024.0:F1} KB";

                    lista.Add($"• {nazwa} ({rozmiarTekst})");
                }

                string rozmiarLaczny = lacznyRozmiar < 1024
                    ? $"{lacznyRozmiar} B"
                    : $"{lacznyRozmiar / 1024.0:F1} KB";

                ListaPlkowLabel.Text =
                    $"Pliki ({pliki.Length}, łącznie {rozmiarLaczny}):\n" +
                    string.Join("\n", lista);
            }
        }
    }
}
