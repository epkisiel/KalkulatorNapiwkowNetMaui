namespace KalkulatorNapiwkowNetMaui
{
    public partial class MainPage : ContentPage
    {
        double kwota=0;
        double napiwek = 0;
        double suma = 0;
        double osoby = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void ZmianyDanych()
        {
            /*
            ******************************************
            nazwa funkcji: ZmianyDanych
            opis funkcji: aktualizuje wartości napiwku i sumy oraz zmienia kontrolki NapiwekLabel i SumaLabel, by je wyświetlały, wywołuje fuknkcję ZmianyDanychOsob
            parametry: brak
            zwracany typ i opis: brak
            autor: E.P.
            ********************************************
            */
            if (double.TryParse(KwotaEntry.Text, out kwota) && kwota >= 0)
            {
                napiwek = kwota * (int)ProcentSlider.Value / 100;
                suma = napiwek + kwota;

                NapiwekLabel.Text = "Napiwek: " + Math.Round(napiwek,2).ToString() + " zł";
                SumaLabel.Text = "Suma: " + Math.Round(suma,2).ToString() + " zł";

                ZmianyDanychOsob();
            }
            else
            {
                NapiwekLabel.Text = "Napiwek: 0 zł";
                SumaLabel.Text = "Suma: 0 zł";
                NaOsobeLabel.Text = "Na osobę: 0 zł";
                kwota = 0;
                napiwek = 0;
                suma = 0;
            }
        }

        private void ZmianyDanychOsob()
        {
            /*
            ******************************************
            nazwa funkcji: ZmianyDanychOsob
            opis funkcji: aktualizuje wartość kwoty na osobę i zmienia tekst NaOsobeLabel by ją wyświetlał
            parametry: brak
            zwracany typ i opis: brak
            autor: E.P.
            ********************************************
            */
            if (double.TryParse(OsobyEntry.Text, out osoby) && osoby > 0)
            {
                double naOsobe = suma / osoby;
                NaOsobeLabel.Text = "Na osobę: " + Math.Round(naOsobe,2).ToString() + " zł";
            }
            else
            {
                NaOsobeLabel.Text = "Na osobę: 0 zł";
                osoby = 0;
            }
        }

        private void onKwotaEntryTextChanged(object sender, TextChangedEventArgs e)
        {
            /*
            ******************************************
            nazwa funkcji: onKwotaEntryTextChanged
            opis funkcji: wywołuje funkcję ZmianyDanych
            parametry: sender, e
            zwracany typ i opis: brak
            autor: E.P.
            ********************************************
            */
            ZmianyDanych();
        }

        private void onButton10Clicked(object sender, EventArgs e)
        {
            /*
            ******************************************
            nazwa funkcji: onButton10Clicked
            opis funkcji: zmienia wartość ProcentSlider na 10
            parametry: sender, e
            zwracany typ i opis: brak
            autor: E.P.
            ********************************************
            */
            ProcentSlider.Value = 10;
        }
        private void onButton15Clicked(object sender, EventArgs e)
        {
            /*
            ******************************************
            nazwa funkcji: onButton15Clicked
            opis funkcji: zmienia wartość ProcentSlider na 15
            parametry: sender, e
            zwracany typ i opis: brak
            autor: E.P.
            ********************************************
            */
            ProcentSlider.Value = 15;
        }
        private void onButton20Clicked(object sender, EventArgs e)
        {
            /*
            ******************************************
            nazwa funkcji: onButton20Clicked
            opis funkcji: zmienia wartość ProcentSlider na 20
            parametry: sender, e
            zwracany typ i opis: brak
            autor: E.P.
            ********************************************
            */
            ProcentSlider.Value = 20;
        }

        private void onSliderValueChanged(object sender, ValueChangedEventArgs e)
        {
            /*
            ******************************************
            nazwa funkcji: onSliderValueChanged
            opis funkcji: zmienia tekst ProcentLabel, żeby wyświetlał aktualną wartość ProcentSlider i wywołuje funkcję ZmianaDanych
            parametry: sender, e
            zwracany typ i opis: brak
            autor: E.P.
            ********************************************
            */
            ProcentLabel.Text = "Aktualny procent : " + (int)ProcentSlider.Value + "%";
            ZmianyDanych();
        }

        private void onSwitchToggled(object sender, ToggledEventArgs e)
        {
            /*
            ******************************************
            nazwa funkcji: onSwitchToggled
            opis funkcji: zmienia widoczność OsobyEntry i NaOsobeLabel
            parametry: sender, e
            zwracany typ i opis: brak
            autor: E.P.
            ********************************************
            */
            OsobyEntry.IsVisible = !OsobyEntry.IsVisible;
            NaOsobeLabel.IsVisible = !NaOsobeLabel.IsVisible;
        }

        private void onOsobyEntryTextChanged(object sender, TextChangedEventArgs e)
        {
            /*
            ******************************************
            nazwa funkcji: onOsobyEntryTextChanged
            opis funkcji: wywołuje funkcję ZmianyDanychOsob
            parametry: sender, e
            zwracany typ i opis: brak
            autor: E.P.
            ********************************************
            */
            ZmianyDanychOsob();
        }
    }
}
