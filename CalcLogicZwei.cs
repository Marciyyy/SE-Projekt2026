

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SoftwareEngineering_v1
{
    internal class CalcLogicZwei
    {
        private Adress_Class address;
        private PV_Class pv;
        private Coordinates_Class coordi;
        private double longintude;
        private double latitude;
        private double result;
        private WeatherHistory history;
        private bool calculationCompleted;

        private string AdresseNeu;


        public CalcLogicZwei(String addressInput, PV_Class pvInput)
        {
            this.AdresseNeu = addressInput;
            this.pv = pvInput;
            this.coordi = new Coordinates_Class(0, 0);
            this.calculationCompleted = false;
        }

        public async Task calc()
        {
            this.calculationCompleted = false;
            //locationAPI();
            //weatherhistoryAPI();

            var api = new APIProcess();
            this.coordi = await api.CoordinatesFromAPI(this.AdresseNeu);
            Task.Delay(1100);
            this.history = await api.WeatherHistoryFromAPI(this.coordi);

            calcEnergy();

            this.calculationCompleted = true;
            return;
        }

        public void locationAPI()
        {
            // macht seine sachen - Nicks Code
            //Coordinates coords = await api.CoordinatesFromAPI(location.Adress);

            //bekommt longintude und latitude
            //longintude =
            //latitude =

            coordi = new Coordinates_Class(longintude, latitude);

        }

        public void weatherhistoryAPI()
        {
            //nicks Code
        }

        public void calcEnergy()
        {
            //Hier kommt Emils Code
            this.result = this.history.getSunshineDurationHours().Sum() * this.pv.getPowerOfModules() / 1000;
        }

        public double getSunshineHours()
        {
            return this.history.getSunshineDurationHours().Sum();
        }


        //zwei getter-Methode um in GUI auzurufen
        public Coordinates_Class getCoordi()
        {
            return coordi;
        }

        public double getResult()
        {
            return result;
        }

        public bool getCalculationCompleted()
        {
            return this.calculationCompleted;
        }
    }
}


