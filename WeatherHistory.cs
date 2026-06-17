using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SoftwareEngineering_v1
{

    public class WeatherHistory
    {
        public List<string> Time { get; set; } = [];
        public List<double> SunshineDurationHours { get; set; } = [];





        public List<double> getSunshineDurationHours()
        {
            return SunshineDurationHours;
        }


    }




}