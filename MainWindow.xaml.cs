


using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Linq;
using System.Diagnostics;
using System.Net;
using Microsoft.Win32;


namespace SoftwareEngineering_v1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<int> Items { get; set; }
        private Adress_Class? adress;
        private int NrOfModules;
        private int TotalPower;
        private PV_Class? pv;
        private string AdresseNeu;

        private CalcLogic_Class calcLogic;
        private Export_Class export;
        private Coordinates_Class coordi;
        private double result;

        private CalcLogicZwei calcLogic2;


        private bool LetzteBerechnungErfolgreich = false;       //Wird nicht mehr Benötigt, da der Speichern Button deaktiviert wird, wenn keine Prognose vorliegt
        public MainWindow()
        {
            InitializeComponent();
            Items = new ObservableCollection<int>();
            ModulListBox.ItemsSource = Items;
            RefreshPdfList();

            StadtBox.Visibility = Visibility.Collapsed;
            StraßeBox.Visibility = Visibility.Collapsed;
            HausnrBox.Visibility = Visibility.Collapsed;
        }


        //TextBox Fokusse (Zeigt Text in Textbox an wenn diese Leer ist):#
        #region Fokusse
        private void LandBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (LandBox.Text == "Location")
            {
                LandBox.Text = "";
                LandBox.Foreground = Brushes.Black;
            }
        }

        private void LandBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LandBox.Text))
            {
                LandBox.Text = "Location";
                LandBox.Foreground = Brushes.Gray;
            }
        }


        private void StadtBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (StadtBox.Text == "Stadt")
            {
                StadtBox.Text = "";
                StadtBox.Foreground = Brushes.Black;
            }
        }
        private void StadtBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(StadtBox.Text))
            {
                StadtBox.Text = "Stadt";
                StadtBox.Foreground = Brushes.Gray;
            }
        }



        private void StraßeBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (StraßeBox.Text == "Straße")
            {
                StraßeBox.Text = "";
                StraßeBox.Foreground = Brushes.Black;
            }
        }

        private void StraßeBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(StraßeBox.Text))
            {
                StraßeBox.Text = "Straße";
                StraßeBox.Foreground = Brushes.Gray;
            }
        }

        private void HausnrBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (HausnrBox.Text == "Hausnummer")
            {
                HausnrBox.Text = "";
                HausnrBox.Foreground = Brushes.Black;
            }
        }

        private void HausnrBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(HausnrBox.Text))
            {
                HausnrBox.Text = "Hausnummer";
                HausnrBox.Foreground = Brushes.Gray;
            }
        }


        private void ModulEintragBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (ModulEintragBox.Text == "Modul Leistung eintragen")
            {
                ModulEintragBox.Text = "";
                ModulEintragBox.Foreground = Brushes.Black;
            }
        }

        private void ModulEintragBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ModulEintragBox.Text))
            {
                ModulEintragBox.Text = "Modul Leistung eintragen";
                ModulEintragBox.Foreground = Brushes.Gray;
            }
        }

        #endregion






        //Alles rund um die Modul Leistungs Liste: 

        #region PV Modul Liste

        //Checke ob Listeineinträge nur Zahlen enthalten (Ganze zahlen weil in Watt):
        //Diese Funktion wurde von einer KI erstelt
        private void ModulEintragBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            TextBox tb = (TextBox)sender;

            string futureText = tb.Text.Insert(tb.CaretIndex, e.Text);

            e.Handled = !int.TryParse(futureText, out int value) || value < 0;
        }

        //Hinzufügen der Leistung von Solar-Modulen (Über den Button oder per "Enter"-Taste möglich
        private void HinzufügenButton_Click(object sender, RoutedEventArgs e)
        {
            AddModulEintrag();
        }

        private void ModulEintragBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                AddModulEintrag();
                e.Handled = true;
            }
        }

        private void AddModulEintrag()
        {
            if (int.TryParse(ModulEintragBox.Text, out int value) && value > 0)     //Wandelt den string inhalt aus der Textbox in eine Zahl die in "Value" gespecihert wird, und prüft ob es eine gültige, ganzzahlig-positive Zahl ist
            {
                Items.Add(value);
                ModulEintragBox.Text = "";
            }
            else
            {
                MessageBox.Show("Bitte einen gültigen, ganzzahlig-positiven Watt-Wert eingeben");
            }
        }

        //Löschen von Leistungen aus der Liste (per Löschen Button und per "ENTF"-Taste möglich):
        private void LöschenButton_Click(object sender, RoutedEventArgs e)
        {
            if (ModulListBox.SelectedItem is int selectedValue)
            {
                Items.Remove(selectedValue);
                ModulListBox.SelectedItem = null;
            }
            else
            {
                MessageBox.Show("Bitte einen Eintrag zum Löschen auswählen!");
            }
        }

        private void ModulListBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Delete && ModulListBox.SelectedItem is int value)
            {
                Items.Remove(value);
            }
        }
        #endregion


        //Prognose Erstellungs Button Methods:

        #region Prognose Erstellung

        private async void BerechnungStartenButton_Click(object sender, RoutedEventArgs e)
        {
            this.LetzteBerechnungErfolgreich = false; // Setze den Status der letzten Berechnung zurück, bevor die neue Berechnung gestartet wird
            SpeicherButton.IsEnabled = false;

            if (CheckeTextEingabe())
            {

                //Config: Starte Berechnung, indem adress klasse übergeben wird
                this.adress = new Adress_Class(HausnrBox.Text, StraßeBox.Text, StadtBox.Text, LandBox.Text); ;
                this.NrOfModules = GetModulListe().Count;
                this.TotalPower = GetModulListe().Sum(); // Dafür wird : Using Linq benötigt
                this.pv = new PV_Class(this.NrOfModules, this.TotalPower);
                //calcLogic = new CalcLogic_Class(adress, pv);

                this.AdresseNeu = LandBox.Text;
                calcLogic2 = new CalcLogicZwei(this.AdresseNeu, this.pv);
                
                BerechnungStartenButton.IsEnabled = false;
                //await calcLogic.calc();
                await calcLogic2.calc();




                //HIER JZ CONFIG

                ErgebnisseAnzeigen();
                BerechnungStartenButton.IsEnabled = true;

                this.LetzteBerechnungErfolgreich = true; // Setze den Status der letzten Berechnung auf erfolgreich, nachdem die Berechnung und Anzeige der Ergebnisse abgeschlossen ist. Damit kann die Prognose gespeichert werden
                SpeicherButton.IsEnabled = true;


            }
        }

        public void ErgebnisseAnzeigen()
        {
            /*
            if (adress != null && pv != null)        //Hinzugefüt, damit Warning weggeht, ist aber von derr Logik her nicht nötig, da die Funktion nur aufgerufen wird, wenn beide Objekte erstellt wurden
            {
                if (calcLogic.getCoordi().getLatitude() == 0 && calcLogic.getCoordi().getLongitude() == 0)
                {
                    AdressErgebnisBlock.Text = "Null Island";
                }
                else
                {
                    AdressErgebnisBlock.Text = adress.getCountry() + ", " + adress.getCity() + ", " + adress.getStreet() + ", " + adress.getHousnr();
                }
                //Koordinaten hinzufügen
                PVErgebnisBlock.Text = "Anzahl Module: " + pv.getNrOfModules() + "; Gesamt Leistung: " + pv.getPowerOfModules() + " Watt";
                //Ergebnis hinzufügen

                KoordinatenErgebnisBlock.Text = "Latitude: " + this.calcLogic.getCoordi().getLatitude() + "   Longitude: " + this.calcLogic.getCoordi().getLongitude();

                ErgebnisErgebnisBlock.Text = "" + Math.Round(calcLogic.getResult(), 1) + "kWh/Jahr";
            }
            */

            if(AdresseNeu != null && pv != null)
            {
                if (calcLogic2.getCoordi().getLatitude() == 0 && calcLogic2.getCoordi().getLongitude() == 0)
                {
                    AdressErgebnisBlock.Text = "Null Island";
                }
                else
                {
                    AdressErgebnisBlock.Text = this.AdresseNeu;
                }
                PVErgebnisBlock.Text = "Anzahl Module: " + pv.getNrOfModules() + "; Gesamt Leistung: " + pv.getPowerOfModules() + " Watt  ";
                KoordinatenErgebnisBlock.Text = "Latitude: " + this.calcLogic2.getCoordi().getLatitude() + "   Longitude: " + this.calcLogic2.getCoordi().getLongitude();
                ErgebnisErgebnisBlock.Text = "" + Math.Round(calcLogic2.getResult(), 1) + "kWh/Jahr";
                SonnenstundenBlock.Text = Math.Round(calcLogic2.getSunshineHours(), 1) + " h/year";

            }



        }

        #endregion

        //Checke ob User eingaben Gültig sind:
        #region Checke Eingaben
        private bool CheckeTextEingabe()
        {
            if (!CheckeLandEingabe())
            { return false; }

            /*
            else if (!CheckeStadtEingabe())
            { return false; }

            else if (!CheckeStraßeEingabe())
            { return false; }

            else if (!CheckeHausnummerEingabe())
            { return false; }
            */
            else if (!CheckeModulListe())
            { return false; }

            else
            { return true; }
        }

        private bool CheckeLandEingabe()
        {
            string land = LandBox.Text;
                        

            // Überprüfen, ob Eingabe leer oder nur aus Leerzeichen besteht
            if (string.IsNullOrWhiteSpace(land) || land == "Location")
            {
                //MessageBox.Show("Bitte ein Land eingeben");
                MessageBox.Show("Bitte eine Location eingeben");
                return false;
            }

            // Überprüfen, dass es nur Buchstaben sind und, dass einzelne Leerzeichen erlaubt sind
            /*if (!land.All(c => char.IsLetter(c) || c == ' '))
            {
                MessageBox.Show("Bitte nur Buchstaben & Leerzeichen bei der Land-Eingabe benutzen");
                return false;
            }*/
            else
            { return true; }


        }

        private bool CheckeStadtEingabe()
        {
            string stadt = StadtBox.Text;

            // Überprüfen, ob Eingabe leer oder nur aus Leerzeichen besteht
            if (string.IsNullOrWhiteSpace(stadt) || stadt == "Stadt")
            {
                MessageBox.Show("Bitte eine Stadt eingeben");
                return false;
            }

            // Buchstaben + Leerzeichen + Bindestrich
            if (!stadt.All(c => char.IsLetter(c) || c == ' ' || c == '-'))
            {
                MessageBox.Show("Bitte nur Buchstaben, Leerzeichen und Bindestriche bei der Stadt-Eingabe benutzen");
                return false;
            }
            else
            { return true; }
        }

        private bool CheckeStraßeEingabe()
        {
            string strasse = StraßeBox.Text;

            // Überprüfen, ob Eingabe leer oder nur aus Leerzeichen besteht
            if (string.IsNullOrWhiteSpace(strasse) || strasse == "Straße")
            {
                MessageBox.Show("Bitte eine Straße eingeben");
                return false;
            }

            // Buchstaben + Leerzeichen + Bindestrich + Punkt
            if (!strasse.All(c => char.IsLetter(c) || c == ' ' || c == '-' || c == '.'))
            {
                MessageBox.Show("Bitte nur Buchstaben, Leerzeichen, Bindestriche oder Punkte bei der Stadt-Eingabe benutzen");
                return false;
            }
            else
            { return true; }
        }

        private bool CheckeHausnummerEingabe()
        {
            string hausnr = HausnrBox.Text;

            // Überprüfen, ob Eingabe leer oder nur aus Leerzeichen besteht
            if (string.IsNullOrWhiteSpace(hausnr) || hausnr == "Hausnummer")
            {
                MessageBox.Show("Bitte eine Hausnummer eingeben");
                return false;
            }

            // Erlaubt sind: Zahlen (12), Zahlen mit Buchstaben (12a), Zahlenbereiche (12-14)
            if (!System.Text.RegularExpressions.Regex.IsMatch(hausnr, @"^[0-9]+[a-zA-Z]?$"))
            {
                MessageBox.Show("Bitte nur Zahlen, Zahlen mit Buchstaben oder Zahlenbereiche bei der Hausnummer-Eingabe benutzen");
                return false;
            }
            else
            { return true; }
        }

        private bool CheckeModulListe()
        {

            if (!GetModulListe().Any())
            {
                MessageBox.Show("Bitte die Leistung von mindestens einem Solar-Modul eingeben");
                return false;
            }
            else
            { return true; }
        }

        #endregion




        //Getter Methode um die Liste der Modul Leistungen zu erhalten; Hier direkt als List und nicht als ObservableCollection (für weitere Verarbeitung nicht nötig):
        public List<int> GetModulListe()
        {
            return Items.ToList();
        }


        //SpeichernButton Funktion
        //PDFS werden in Folgendem Verzeichnis gespeichert: Projekt Ordner - Bin - debug - net10windows - SavedReports 

        private void SpeichernButton_Click(object sender, RoutedEventArgs e)
        {
            if (this.LetzteBerechnungErfolgreich)
            {
                try
                {
                    coordi = calcLogic2.getCoordi();
                    result = calcLogic2.getResult();
                    double sunshineHours = calcLogic2.getSunshineHours();

                    // TODO Marcel (a): hier deine echten Objekte aus der Berechnung einsetzen:
                    var export = new Export_Class(AdresseNeu, pv, coordi, result, sunshineHours);
                    export.write_pdf();
                    RefreshPdfList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Konnte den Report nicht speichern: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Bitte zuerst eine erfolgreiche Berechnung durchführen, " +
                                "bevor Sie die Prognose speichern können.");
            }
        }

        private void RefreshPdfList()
        {
            PdfSpeicherListBox.ItemsSource = Export_Class.get_pdf_list();
        }

        //ResetButton:
        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            //Reset der TextBoxen:
            LandBox.Text = "Adresse";
            LandBox.Foreground = Brushes.Gray;

            StadtBox.Text = "Stadt";
            StadtBox.Foreground = Brushes.Gray;

            StraßeBox.Text = "Straße";
            StraßeBox.Foreground = Brushes.Gray;

            HausnrBox.Text = "Hausnummer";
            HausnrBox.Foreground = Brushes.Gray;

            ModulEintragBox.Text = "Modul Leistung eintragen";
            ModulEintragBox.Foreground = Brushes.Gray;

            //Reset der Modul Liste:
            Items.Clear();

            //Reset der Ergebnis Blöcke:
            AdressErgebnisBlock.Text = "---";
            KoordinatenErgebnisBlock.Text = "---";
            PVErgebnisBlock.Text = "---";
            ErgebnisErgebnisBlock.Text = "---";
            SonnenstundenBlock.Text = "---";

            //Buttons resetten:
            SpeicherButton.IsEnabled = false;
        }


        //PDF Listbox Doppelklick Event, um PDF zu öffnen (Hier wird nur der Pfad angezeigt, da die PDF Export Funktion noch nicht implementiert ist):
        private void PdfListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }


        // Pdf-Eintrag löschen -> nur den ausgewählten Eintrag entfernen
        private void PdfLöschenButton_Click(object sender, RoutedEventArgs e)
        {
            if (PdfSpeicherListBox.SelectedItem is PdfEntry entry)
            {
                try
                {
                    Export_Class.delete_pdf(entry);
                    PdfSpeicherListBox.SelectedItem = null;
                    RefreshPdfList();
                }
                catch (Exception ex) { MessageBox.Show("Konnte den Eintrag nicht löschen: " + ex.Message); }
            }
            else
            {
                MessageBox.Show("Bitte einen Eintrag zum Löschen auswählen!");
            }
        }



        /*private void PdfListeLöschenButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Möchten Sie wirklich alle gespeicherten Prognosen löschen?", "Bestätigung", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                PdfSpeicherListBox.Items.Clear();
            }

        }*/

        // Listen Reset -> ganze Liste leeren
        // TODO Marcel (b): Methodennamen ggf. an deinen vorhandenen Reset-Button anpassen.
        private void PdfListeLöschenButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                MessageBoxResult result = MessageBox.Show("Möchten Sie wirklich alle gespeicherten Prognosen löschen?", "Bestätigung", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    Export_Class.clear_pdf_list();
                    RefreshPdfList();
                }
            }
            catch (Exception ex) { MessageBox.Show("Konnte die Liste nicht leeren: " + ex.Message); }
        }


        // ViewSingle_PDF -> ausgewählten Eintrag im Standard-PDF-Viewer öffnen
        private void ViewSinglePDFButton_Click(object sender, RoutedEventArgs e)
        {
            if (PdfSpeicherListBox.SelectedItem is PdfEntry entry)
            {
                try { Export_Class.view_pdf(entry); }
                catch (Exception ex) { MessageBox.Show("Konnte das PDF nicht öffnen: " + ex.Message); }
            }
            else
            {
                MessageBox.Show("Bitte einen Eintrag zum Anzeigen auswählen!");
            }
        }



        // SavePDF_As -> ausgewählten Eintrag per "Speichern unter"-Dialog woanders ablegen
        private void Save_PDF_As_Button_Click(object sender, RoutedEventArgs e)
        {
            if (PdfSpeicherListBox.SelectedItem is PdfEntry entry)
            {
                var dialog = new SaveFileDialog
                {
                    Title = "PDF speichern unter",
                    Filter = "PDF document (*.pdf)|*.pdf",
                    DefaultExt = ".pdf",
                    FileName = entry.FileName,
                };
                if (dialog.ShowDialog(this) != true) return;

                try { Export_Class.save_as_pdf(entry, dialog.FileName); }
                catch (Exception ex) { MessageBox.Show("Konnte das PDF nicht speichern: " + ex.Message); }
            }
            else
            {
                MessageBox.Show("Bitte einen Eintrag zum Speichern auswählen!");
            }
        }




    }
}